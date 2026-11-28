using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

namespace Jijia.Core;

public sealed record RoomReaction(string AttackId, int Slot, bool Alternate = false, bool Automatic = false);
public sealed record RoomDefense(string AttackId, int Team, string Defender, CounterOption[] Options);
public sealed record RoomRequest(string Kind, string ContentHash = "", TacticalCommand? Command = null, RoomReaction? Reaction = null);
public sealed record RoomReply(bool Accepted, string Message, int AssignedTeam, TacticalState? State, List<BattleEvent>? Events = null, RoomDefense? Defense = null);
public static class RoomWire
{
    public const int Limit = 8 * 1024 * 1024;
    public static async Task Write<T>(Stream stream, T value, CancellationToken ct)
    {
        byte[] payload = JsonSerializer.SerializeToUtf8Bytes(value); if (payload.Length > Limit) throw new InvalidDataException("联机消息过大。");
        byte[] header = new byte[4]; BinaryPrimitives.WriteInt32BigEndian(header, payload.Length);
        await stream.WriteAsync(header, ct); await stream.WriteAsync(payload, ct);
    }
    public static async Task<T> Read<T>(Stream stream, CancellationToken ct)
    {
        byte[] header = new byte[4]; await stream.ReadExactlyAsync(header, ct); int count = BinaryPrimitives.ReadInt32BigEndian(header);
        if (count is < 1 or > Limit) throw new InvalidDataException("无效联机消息长度。");
        byte[] payload = new byte[count]; await stream.ReadExactlyAsync(payload, ct);
        return JsonSerializer.Deserialize<T>(payload) ?? throw new InvalidDataException("空联机消息。");
    }
}

// One authoritative battle; clients receive assigned teams, never supply authoritative state or RNG.
public sealed class TacticalRoom : IAsyncDisposable
{
    private readonly TcpListener listener;
    private readonly CancellationTokenSource cancel = new();
    private readonly object gate = new();
    private readonly HashSet<int> seats = [0];
    private readonly HashSet<TcpClient> connections = [];
    private readonly List<Task> clients = [];
    private readonly Task accept;
    private (TacticalCommand Attack, RoomDefense Request)? pendingDefense;
    public TacticalBattle Battle { get; }
    public int Port => ((IPEndPoint)listener.LocalEndpoint).Port;
    public TacticalRoom(TacticalBattle battle, IPAddress address, int port = 0)
    {
        if (battle.State.Mode != BattleMode.Free) throw new InvalidDataException("联机仅支持自由模式。");
        if (!battle.State.TurnOrder.Contains(0)) throw new InvalidDataException("房主需要队伍 0。");
        if (battle.State.Journal.Any(command => command.Kind == "cheat" || command.FreeGrowth)) throw new InvalidDataException("请新建未使用作弊指令的对局。");
        Battle = battle; listener = new(address, port); listener.Start(); accept = AcceptLoop();
    }
    public RoomReply Local(TacticalCommand? command = null, RoomReaction? reaction = null)
    {
        lock (gate)
            return reaction != null ? Defend(0, reaction) : command == null ? Reply(0, true, "sync") : Submit(0, command);
    }

    private RoomReply Reply(int team, bool accepted, string message, List<BattleEvent>? events = null) =>
        new(accepted, message, team, Battle.State.Clone(), events, pendingDefense?.Request);

    private RoomReply Submit(int team, TacticalCommand command)
    {
        if (command.Team != team || command.Kind == "cheat" || command.FreeGrowth || command.ReactionSlot.HasValue)
            return Reply(team, false, "不能代替其他队伍操作或使用作弊。");
        if (pendingDefense.HasValue) return Reply(team, false, "正在等待受击方选择反击。");
        if (command.Kind == "attack" && command.Target.Length > 0 &&
            Battle.State.Units.FirstOrDefault(unit => unit.Id == command.Unit) is { } actor &&
            Battle.State.Units.FirstOrDefault(unit => unit.Id == command.Target) is { } target &&
            command.Weapon >= 0 && command.Weapon < actor.Weapons.Count &&
            Battle.Weapon(actor, command.Weapon, command.AlternateMode).Pattern is not { Area.Count: > 0 })
        {
            var withoutCounter = command with { ReactionSlot = -1 };
            var trial = new TacticalBattle(Battle.Content, Battle.State);
            var checkedAttack = trial.Apply(withoutCounter);
            if (!checkedAttack.Accepted) return Reply(team, false, checkedAttack.Message);
            var beforeAttack = Battle;
            if (command.IncludesMove)
            {
                beforeAttack = new(Battle.Content, Battle.State);
                var moved = beforeAttack.MoveFirst(command);
                if (!moved.Accepted) return Reply(team, false, moved.Message);
                beforeAttack.DispatchSceneEvents("move", command, previousCell: new(actor.X, actor.Y),
                    movePath: Battle.SceneMovePath(actor, command.MoveX < 0 ? command.X : command.MoveX,
                        command.MoveY < 0 ? command.Y : command.MoveY));
                actor = beforeAttack.State.Units.First(unit => unit.Id == command.Unit);
                target = beforeAttack.State.Units.First(unit => unit.Id == command.Target);
            }
            var options = beforeAttack.CounterOptions(target, actor).ToArray();
            if (options.Length > 0)
            {
                if (!seats.Contains(target.Team)) return Reply(team, false, "请等待受击方加入房间。");
                pendingDefense = (command, new(command.Id, target.Team, beforeAttack.Blueprint(target).Name, options));
                return Reply(team, true, "等待受击方选择反击。");
            }
            command = withoutCounter;
        }
        var result = Battle.Apply(command);
        return Reply(team, result.Accepted, result.Message, result.Events);
    }

    private RoomReply Defend(int team, RoomReaction reaction)
    {
        if (pendingDefense is not { } pending || pending.Request.Team != team || pending.Request.AttackId != reaction.AttackId ||
            (reaction.Slot != -1 || reaction.Alternate) &&
            !pending.Request.Options.Any(option => option.Slot == reaction.Slot && option.Alternate == reaction.Alternate))
            return Reply(team, false, "反击请求已经结束或选项无效。");
        var result = Battle.Apply(reaction.Automatic ? pending.Attack : pending.Attack with { ReactionSlot = reaction.Slot, ReactionAlternate = reaction.Alternate });
        pendingDefense = null;
        return Reply(team, result.Accepted, result.Message, result.Events);
    }
    // Only the host presentation calls this after it has shown the completed turn.
    public RoomReply? AdvanceCompletedTurn(long expectedRevision)
    {
        lock (gate)
        {
            if (pendingDefense.HasValue || Battle.State.Revision != expectedRevision || !Battle.CanAutoAdvance) return null;
            var result = Battle.Apply(Battle.Command("end-turn"));
            return new(result.Accepted, result.Message, 0, Battle.State.Clone(), result.Events);
        }
    }
    private async Task AcceptLoop()
    {
        try
        {
            while (!cancel.IsCancellationRequested)
            {
                var client = await listener.AcceptTcpClientAsync(cancel.Token);
                lock (gate)
                {
                    if (connections.Count >= 8) { client.Dispose(); continue; }
                    clients.RemoveAll(t => t.IsCompleted); connections.Add(client); clients.Add(Serve(client));
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (SocketException) when (cancel.IsCancellationRequested) { }
        catch (ObjectDisposedException) when (cancel.IsCancellationRequested) { }
    }
    private async Task Serve(TcpClient client)
    {
        int team = -1;
        try
        {
            using var stream = client.GetStream();
            using var helloTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancel.Token); helloTimeout.CancelAfter(TimeSpan.FromSeconds(10));
            var hello = await RoomWire.Read<RoomRequest>(stream, helloTimeout.Token);
            RoomReply reply;
            lock (gate)
            {
                team = hello.Kind == "hello" && hello.ContentHash == Battle.Content.Fingerprint ? Battle.State.TurnOrder.Where(t => !seats.Contains(t)).DefaultIfEmpty(-1).First() : -1;
                if (team >= 0) seats.Add(team);
                reply = new(team >= 0, team >= 0 ? "已加入房间" : "内容指纹不一致或房间已满", team, team >= 0 ? Battle.State.Clone() : null);
            }
            await RoomWire.Write(stream, reply, cancel.Token); if (team < 0) return;
            while (!cancel.IsCancellationRequested)
            {
                var request = await RoomWire.Read<RoomRequest>(stream, cancel.Token);
                lock (gate)
                {
                    reply = request.Kind switch
                    {
                        "sync" => Reply(team, true, "sync"),
                        "reaction" when request.Reaction != null => Defend(team, request.Reaction),
                        "command" when request.Command != null => Submit(team, request.Command),
                        _ => Reply(team, false, "未知联机请求。")
                    };
                }
                await RoomWire.Write(stream, reply, cancel.Token);
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or OperationCanceledException or InvalidDataException or JsonException or ObjectDisposedException) { }
        finally
        {
            client.Dispose();
            lock (gate)
            {
                if (team >= 0) seats.Remove(team);
                if (pendingDefense is { } pending && (pending.Request.Team == team || pending.Attack.Team == team))
                    pendingDefense = null;
                connections.Remove(client);
            }
        }
    }
    public async ValueTask DisposeAsync()
    {
        cancel.Cancel(); listener.Stop(); lock (gate) foreach (var c in connections) c.Dispose();
        await accept; Task[] tasks; lock (gate) tasks = clients.ToArray(); await Task.WhenAll(tasks); cancel.Dispose();
    }
}

public sealed class TacticalClient : IAsyncDisposable
{
    private readonly TcpClient client = new();
    private readonly SemaphoreSlim serial = new(1, 1);
    public int Team { get; private set; } = -1;
    public async Task<RoomReply> Connect(string host, int port, string contentHash, CancellationToken ct = default)
    {
        await client.ConnectAsync(host, port, ct); var reply = await Request(new("hello", contentHash), ct);
        Team = reply.AssignedTeam; if (!reply.Accepted) { client.Dispose(); throw new InvalidDataException(reply.Message); } return reply;
    }
    public async Task<RoomReply> Request(RoomRequest request, CancellationToken ct = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct); timeout.CancelAfter(TimeSpan.FromSeconds(10));
        await serial.WaitAsync(timeout.Token);
        try { var s = client.GetStream(); await RoomWire.Write(s, request, timeout.Token); return await RoomWire.Read<RoomReply>(s, timeout.Token); }
        finally { serial.Release(); }
    }
    public ValueTask DisposeAsync() { client.Dispose(); return ValueTask.CompletedTask; }
}
