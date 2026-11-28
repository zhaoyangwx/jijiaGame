namespace Jijia.Core;

public sealed record StoryUnitPose(int X, int Y, int Hp, bool Dormant, bool FacingLeft);
public sealed record StoryMotion(StoryUnitPose Before, StoryUnitPose After, int Ticks = 0, int Hits = 1, bool? FollowCamera = null);
public sealed record LegacyStageCue(LegacySceneInstruction Instruction, DialogueLine? Line);
public sealed record LegacyStageThread(string Id, LegacySceneInstruction Head, List<LegacyStageCue> Cues,
    bool Wins = false, bool Loses = false);

public sealed class LegacySceneOverlay
{
    public List<LegacyStageCue> Opening { get; set; } = [];
    public List<LegacyStageThread> Threads { get; set; } = [];
    public List<DialogueLine> Debrief { get; set; } = [];
    public List<DialogueLine>? Ending { get; set; }
}

internal static class LegacyCampaignFlow
{
    internal static readonly string[] StageMaps = ["m0", "m1", "m2", "m3", "m4", "m5", "m6", "m7", "m8", "m80"];
    internal static List<DialogueLine> Dialogue(IEnumerable<LegacySceneInstruction> ops, LegacyCatalog catalog, ScenarioDefinition? scene, ContentRegistry content) =>
        ops.Where(op => op.Opcode is 6 or 7 or 11 or 64 && !string.IsNullOrWhiteSpace(op.Text))
            .Select(op => op.Opcode is 6 or 7 ? LegacySceneScript.Dialogue(op, catalog, scene, content) : new DialogueLine(op.Text!)).ToList();

    public static void Attach(ContentRegistry content, LegacyCatalog catalog, Func<string, LegacySceneScript> scriptFor,
        Func<string, List<Deployment>> deploymentsFor)
    {
        if (!content.Campaigns.TryGetValue("original:campaign", out var campaign)) return;
        var homes = new Dictionary<int, string>();
        campaign.Stages = StageMaps.Select(map => "original:" + map).ToList();
        campaign.Name = "装甲特战队";
        var world = scriptFor("world.e");
        campaign.OpeningDialogue = Dialogue(world.Groups[0][0], catalog, null, content);
        campaign.Opening = campaign.OpeningDialogue.Select(line => line.Text).ToList();
        for (int index = 0; index < StageMaps.Length; index++)
        {
            var scene = content.Scenarios[campaign.Stages[index]];
            if (index < world.Groups.Count)
                campaign.PostMissionDialogue[scene.Id] = Dialogue(world.Groups[index].Where(thread => thread.FirstOrDefault()?.Opcode == 56)
                    .SelectMany(thread => thread), catalog, null, content);
            scene.CampaignName = catalog.Shops.FirstOrDefault(shop => shop.Id == 5 + index)?.Name;
            var script = scriptFor("ev" + StageMaps[index][1..]);
            var placements = deploymentsFor(StageMaps[index][1..]);
            var deployments = new List<UnitSpawn>();
            int serial = 0;
            foreach (var raw in placements)
            {
                bool template = raw.RecordKind == 0 && raw.Hp > 0;
                // The compatibility export calls the byte assigned to original c.B "AiMode".
                // c.B bit 0 controls deployment visibility; the following byte is the AI setting.
                bool dormant = (raw.AiMode & 1) != 0;
                if (template)
                {
                    var spawn = (scene.ImportedSpawns ?? scene.Spawns)[serial++];
                    var blueprint = content.Units[spawn.Blueprint];
                    if (spawn.Team == 0 && blueprint.Kind == 0) homes.TryAdd(raw.CharacterId, blueprint.Id);
                    deployments.Add(spawn with { Temporary = spawn.Team == 0 && blueprint.Kind != 0,
                        RosterOnly = index == 0 && spawn.Team == 0 && blueprint.Kind == 0, Dormant = dormant });
                }
                else if (raw.Team != 2 && homes.TryGetValue(raw.CharacterId, out string? id))
                    deployments.Add(new(id, 0, raw.X, raw.Y, raw.Team, RosterOnly: true, Dormant: dormant));
            }
            var opening = script.Groups.FirstOrDefault()?.FirstOrDefault() ?? [];
            scene.CampaignSpawns ??= deployments;
            List<LegacyStageCue> Cues(IEnumerable<LegacySceneInstruction> ops, bool omitEndingDialogue = false) =>
                ops.Select(op => new LegacyStageCue(op, omitEndingDialogue && op.Opcode == 7 ? null :
                    Dialogue([op], catalog, scene, content).SingleOrDefault())).ToList();
            scene.OpeningCues = Cues(opening);
            List<DialogueLine>? ending = null;
            int threadIndex = 0;
            foreach (var thread in script.Groups.Skip(1).SelectMany(group => group).Where(thread => thread.Count > 0))
            {
                int endingAt = thread.FindIndex(op => op.Opcode == 55);
                if (endingAt >= 0) ending = Dialogue(thread.Where(op => op.Opcode == 7), catalog, scene, content);
                scene.StoryThreads.Add(new($"legacy-thread-{threadIndex++}", thread[0],
                    Cues(thread, omitEndingDialogue: endingAt >= 0),
                    thread.Any(op => op.Opcode is 47 or 55), thread.Any(op => op.Opcode == 44)));
            }
            var imported = scene.ImportedScript = new LegacySceneOverlay
            {
                Opening = scene.OpeningCues, Threads = scene.StoryThreads,
                Debrief = campaign.PostMissionDialogue.GetValueOrDefault(scene.Id) ?? [], Ending = ending
            };
            var effective = scene.LegacyScript ?? imported;
            scene.OpeningCues = effective.Opening;
            scene.StoryThreads = effective.Threads;
            campaign.PostMissionDialogue[scene.Id] = effective.Debrief;
            if (effective.Ending != null) campaign.Ending = effective.Ending;
            if (!scene.UseSceneScripts)
            {
                MigrateEvents(scene, effective, "campaign");
                if (index == 0 && campaign.OpeningDialogue is { Count: > 0 } prologue)
                    scene.Conversations.Insert(0, new() { Phase = "prologue", Scope = "story", Lines = prologue });
                if (index < world.Groups.Count)
                {
                    var briefing = Dialogue(world.Groups[index].Where(thread => thread.FirstOrDefault()?.Opcode == 57)
                        .SelectMany(thread => thread), catalog, null, content);
                    if (briefing.Count > 0)
                        scene.Conversations.Add(new() { Phase = "before-sortie", Scope = index == 0 ? "replay" : "campaign", Lines = briefing });
                }
                if (effective.Debrief.Count > 0)
                    scene.Conversations.Add(new() { Phase = "success", Scope = "campaign", Lines = effective.Debrief });
                if (effective.Ending != null)
                    scene.Conversations.Add(new() { Phase = "ending", Scope = "campaign", Lines = effective.Ending });
            }
            if (index == 0)
            {
                campaign.OpeningDialogue = SceneRules.Dialogue(scene, "prologue", BattleMode.Campaign, false).ToList();
                campaign.Opening = campaign.OpeningDialogue.Select(line => line.Text).ToList();
            }
            campaign.PostMissionDialogue[scene.Id] = SceneRules.Dialogue(scene, "success", BattleMode.Campaign, false).ToList();
            if (index == StageMaps.Length - 1)
                campaign.Ending = SceneRules.Dialogue(scene, "ending", BattleMode.Campaign, false).ToList();
        }
    }

    public static void AttachPractice(ContentRegistry content, LegacyCatalog catalog, ScenarioDefinition scene, LegacySceneScript source)
    {
        List<LegacyStageCue> Cues(IEnumerable<LegacySceneInstruction> commands) => commands.Select(op =>
            new LegacyStageCue(op, Dialogue([op], catalog, scene, content).SingleOrDefault())).ToList();
        var imported = scene.ImportedScript = new()
        {
            Opening = Cues(source.Groups[0][0]),
            Threads = source.Groups.Skip(1).SelectMany(group => group).Where(thread => thread.Count > 0)
                .Select((thread, index) => new LegacyStageThread($"legacy-thread-{index}", thread[0], Cues(thread),
                    thread.Any(op => op.Opcode == 47), thread.Any(op => op.Opcode == 44))).ToList()
        };
        if (!scene.UseSceneScripts) MigrateEvents(scene, scene.LegacyScript ?? imported, "practice");
    }

    private static void MigrateEvents(ScenarioDefinition scene, LegacySceneOverlay script, string scope)
    {
        scene.Events.RemoveAll(rule => rule.Id == "opening-dialogue" || rule.SourceTrigger != null);
        if (script.Opening.Count > 0)
            scene.Events.Add(new() { Id = "opening-dialogue", Scope = scope, Effects = ConvertCues(script.Opening) });
        foreach (var thread in script.Threads)
            scene.Events.Add(new() { Id = thread.Id, Scope = scope, Trigger = "source-check", SourceTrigger = thread.Head,
                ResultAlliance = thread.Loses ? 1 : thread.Wins ? 0 : null, Effects = ConvertCues(thread.Cues) });
        scene.UseSceneScripts = true;
    }

    private static List<SceneEffect> ConvertCues(IReadOnlyList<LegacyStageCue> cues)
    {
        SceneEffect Convert(LegacyStageCue cue)
        {
            var instruction = cue.Instruction;
            var bytes = instruction.Operands;
            if (cue.Line != null)
                return new(instruction.Opcode == 11 ? "mission-briefing" : "message", cue.Line.Text, Dialogue: cue.Line);
            return instruction.Opcode switch
            {
                1 => new("camera", X: bytes[1], Y: bytes[2]),
                10 when bytes[0] > 0 => new("wait", Value: bytes[0]),
                _ => new("source-step", Source: instruction)
            };
        }

        var effects = new List<SceneEffect>();
        for (int index = 0, group = 0; index < cues.Count; index++)
        {
            var cue = cues[index];
            int end = cue.Instruction.Opcode == 25 ? cue.Instruction.Operands[0] * 256 + cue.Instruction.Operands[1] : -1;
            if (end <= index || end > cues.Count)
            {
                effects.Add(Convert(cue));
                continue;
            }
            var parallel = cues.Skip(index + 1).Take(end - index - 1).Select(Convert).ToArray();
            effects.AddRange(parallel.Any(step => step.Dialogue != null) ? parallel : parallel.Select(step => step with { Parallel = group + 1 }));
            group++;
            index = end - 1;
        }
        return effects;
    }
}

public sealed partial class TacticalBattle
{
    private void ApplySourceStep(LegacySceneInstruction op, List<BattleEvent>? events)
    {
        var a = op.Operands;
        switch (op.Opcode)
        {
            case 60: events?.Add(new("scene-blackout", "", Value: a[0] == 0 ? 1 : 0)); break;
            case 9: State.SourceFlags[a[0]] = a[1]; break;
            case 5: events?.Add(new("scene-wait", "", Value: Math.Max(1, a[0] * 50 / LegacyFloatMotion.TickMilliseconds))); break;
            case 58:
                if (StoryUnit(a[0]) is { Alive: true } shown) events?.Add(new("scene-camera", "", Aim: new(shown.X, shown.Y)));
                break;
            case 1: events?.Add(new("scene-camera", "", Aim: new(a[1], a[2]))); break;
            case 2:
                if (StoryUnit(a[0]) is { } posing) events?.Add(new("scene-pose", posing.Id, Value: a[1]));
                break;
            case 3: ApplyLegacyStrike(a, events ?? []); break;
            case 10: events?.Add(new("scene-wait", "", Value: a[0])); break;
            case 14: case 18: case 19: case 21: case 48: ApplyLegacyMovement(op, events ?? []); break;
            case 46:
                if (StoryUnit(a[0]) is { Hp: > 0 } actor)
                {
                    var step = a[2] switch { 1 => (1, 0), 2 => (0, 1), 3 => (-1, 0), 4 => (0, -1), _ => (0, 0) };
                    var before = Pose(actor);
                    int x = actor.X + a[1] * step.Item1, y = actor.Y + a[1] * step.Item2;
                    var requested = new GridOffset(x, y);
                    if (State.Map.Contains(x, y) && StoryPlacement(actor, requested) is { } destination)
                    {
                        actor.X = destination.X; actor.Y = destination.Y; actor.Dormant = false;
                        if (step.Item1 != 0) actor.FacingLeft = step.Item1 < 0;
                        events?.Add(new("scene-motion", actor.Id, Value: 18, Story: new(before, Pose(actor),
                            Ticks: Math.Max(1, (int)a[4]), FollowCamera: a[3] == 0)));
                    }
                }
                break;
            case 52:
                if (StoryUnit(a[0]) is { Hp: > 0 } turning && a[1] is 1 or 3)
                {
                    var before = Pose(turning);
                    turning.FacingLeft = a[1] == 3;
                    if (a[2] == 0) events?.Add(new("scene-camera", "", Aim: new(turning.X, turning.Y)));
                    events?.Add(new("scene-motion", turning.Id, Value: 52, Story: new(before, Pose(turning))));
                }
                break;
            case 59:
                for (int y = a[1]; y <= a[3]; y++)
                    for (int x = a[0]; x <= a[2]; x++)
                        events?.Add(new("scene-effect", "", Value: a[4], Aim: new(x, y)));
                break;
        }
    }

    private bool SourceFlagsMatch(LegacySceneInstruction instruction)
    {
        var bytes = instruction.Operands;
        if (bytes.Length < 4 || bytes[2] > bytes.Length - 4) return false;
        int clearIndex = 3 + bytes[2];
        if (bytes[clearIndex] != bytes.Length - clearIndex - 1) return false;
        return bytes.Skip(3).Take(bytes[2]).All(flag => State.SourceFlags.GetValueOrDefault(flag) == 1) &&
            bytes.Skip(clearIndex + 1).All(flag => State.SourceFlags.GetValueOrDefault(flag) == 0);
    }

    private TacticalUnit? StoryUnit(int character) => State.Units.FirstOrDefault(unit => Blueprint(unit).CharacterId == character);
    private static StoryUnitPose Pose(TacticalUnit unit) => new(unit.X, unit.Y, unit.Hp, unit.Dormant, unit.FacingLeft);

    private void ApplyLegacyStrike(byte[] args, List<BattleEvent> events)
    {
        if (StoryUnit(args[0]) is not { Hp: > 0 } actor || StoryUnit(args[1]) is not { Hp: > 0 } target) return;
        int slot = actor.Weapons.FindIndex(weapon => Content.Weapons[weapon.Definition] is { Combat: not null, Type: < 9 });
        int hits = slot < 0 ? 1 : Math.Max(1, Weapon(actor, slot).Combat![2]);
        var before = Pose(target);
        int result = args[3] == 3 ? (Random100() < 60 ? 0 : 1) : args[3];
        bool critical = args[2] == 1 || args[2] == 2 && Random100() < 50;
        int damage = result == 1 ? 0 : Math.Max(0, (int)unchecked((short)(args[4] * 256 + args[5])));
        // Scripted volleys supply their own display damage and destruction flag.
        if (result == 2) target.Hp = 0;
        events.Add(new("scene-strike", actor.Id, target.Id, damage, critical, slot,
            Impact: result == 1 ? ImpactKind.None : slot >= 0 && Weapon(actor, slot).Type == 0 ? ImpactKind.Melee : ImpactKind.Ranged,
            Story: new(before, Pose(target), Hits: hits)));
    }

    private bool StoryCondition(LegacySceneInstruction head, TacticalCommand command)
    {
        var bytes = head.Operands;
        TacticalUnit? ByCharacter(int id) => State.Units.FirstOrDefault(unit => Blueprint(unit).CharacterId == id);
        TacticalUnit? character = head.Opcode is 15 or 33 or 49 or 51 ? ByCharacter(bytes[2]) : null;
        int Short(int i) => unchecked((short)(bytes[i] * 256 + bytes[i + 1]));
        bool CountFlag(TacticalUnit unit, int flags) => (flags & (unit.OriginalTeam switch { 0 => 2, 1 => 4, _ => 8 })) != 0 || (flags & 1) != 0;
        return head.Opcode switch
        {
            35 => (command.Kind is "end-turn" or "first-turn") && State.Team == 0 && Compare(State.Round, Short(3), bytes[2]),
            37 => Compare(State.Units.Count(u => u.Hp > 0 && !u.Dormant && CountFlag(u, bytes[2])), Short(4), bytes[3]),
            33 => character != null && bytes[3] == 12 && Compare(character.Hp, Short(5), bytes[4]),
            49 => command.Kind == "attack" && character != null && (character.Id == command.Unit || character.Id == command.Target),
            51 => character is { Hp: 0 },
            // Original q opcode 15 tests c.C == 2 (action finished) as well as the destination.
            15 => character is { Hp: > 0, Dormant: false, Acted: true } && character.X >= bytes[3] && character.X <= bytes[5] &&
                character.Y >= bytes[4] && character.Y <= bytes[6],
            _ => false
        };
    }

    private static bool Compare(int value, int threshold, int comparison) => comparison switch
    {
        0 => threshold < 0 ? value % -threshold == 0 : value == threshold,
        2 => value >= threshold,
        5 => value < threshold,
        _ => false
    };

    private void ApplyLegacyMovement(LegacySceneInstruction op, List<BattleEvent> events)
    {
        var args = op.Operands;
        if (op.Opcode == 21)
        {
            var departing = args[0] == 0 ? State.Units.Where(unit => unit == StoryUnit(args[1]) && unit.Alive)
                : State.Units.Where(unit => unit.Alive && unit.X >= args[1] && unit.Y >= args[2] &&
                    unit.X <= args[3] && unit.Y <= args[4] &&
                    (args[5] & (1 | (unit.OriginalTeam switch { 0 => 2, 1 => 4, _ => 8 }))) != 0);
            int count = 0, first = events.Count;
            foreach (var actor in departing.ToArray())
            {
                var previous = Pose(actor);
                actor.Dormant = true;
                events.Add(new("scene-motion", actor.Id, Value: 21, Story: new(previous, Pose(actor))));
                count++;
            }
            if (count > 1) events.Insert(first, new("scene-parallel", "", Value: count));
            return;
        }
        var unit = StoryUnit(args[0]);
        if (unit == null || unit.Hp <= 0) return;
        var before = Pose(unit);
        {
            int x = unchecked((sbyte)args[1]), y = unchecked((sbyte)args[2]);
            bool dormant = op.Opcode switch { 14 => args[5] == 0, 19 => args[6] == 0, _ => unit.Dormant };
            var requested = State.Map.Contains(x, y) ? new GridOffset(x, y) : new(unit.X, unit.Y);
            if (dormant)
            {
                unit.X = requested.X; unit.Y = requested.Y; unit.Dormant = true;
            }
            else if (StoryPlacement(unit, requested) is { } destination)
            {
                if (unit.Dormant && destination != requested) before = before with { X = requested.X, Y = requested.Y };
                unit.X = destination.X; unit.Y = destination.Y; unit.Dormant = false;
            }
            if (op.Opcode is 14 or 18 or 19 && args[3] is 1 or 3) unit.FacingLeft = args[3] == 3;
        }
        var after = Pose(unit);
        if (before.Dormant && !after.Dormant && unit.ScriptId != null && !State.DeployedSceneUnits.Contains(unit.ScriptId))
            State.DeployedSceneUnits.Add(unit.ScriptId);
        if (before != after || op.Opcode == 19)
            events.Add(new("scene-motion", unit.Id, Value: op.Opcode, Story: new(before, after,
                Ticks: op.Opcode is 18 or 19 ? Math.Max(1, (int)args[5]) : 0,
                FollowCamera: op.Opcode is 18 or 19 ? args[4] == 0 : null)));
    }

    private GridOffset? StoryPlacement(TacticalUnit unit, GridOffset requested)
    {
        var occupied = State.Units.Where(other => other != unit && other.Alive)
            .Select(other => (other.X, other.Y)).ToHashSet();
        var map = State.Map;
        int movement = Blueprint(unit).MovementType;
        if (CanPlace(requested)) return requested;
        // Original c.a(..., false, true) checks the four cardinal cells in this order.
        foreach (var (dx, dy) in new[] { (-1, 0), (0, -1), (0, 1), (1, 0) })
        {
            var adjacent = new GridOffset(requested.X + dx, requested.Y + dy);
            if (CanPlace(adjacent)) return adjacent;
        }
        return NearestDeployCell(map, requested, movement, occupied);

        bool CanPlace(GridOffset cell) => !occupied.Contains((cell.X, cell.Y)) &&
            map.Terrain.Cost(map, cell.X, cell.Y, movement) < 99;
    }
}
