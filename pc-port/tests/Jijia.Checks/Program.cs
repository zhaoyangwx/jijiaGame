using Jijia.Core;
using System.Text.Json;
using System.Runtime.CompilerServices;

string project = Path.GetFullPath(args.Length > 0 ? args[0] : ".");
string repo = Directory.GetParent(project)!.FullName;
string scratch = Path.Combine(project, ".local", "checks"); Directory.CreateDirectory(scratch);
int passed = 0, failed = 0;
void Check(string name, Action test)
{
    try { test(); passed++; Console.WriteLine("PASS " + name); }
    catch (Exception ex) { failed++; Console.WriteLine("FAIL " + name + ": " + ex.Message); }
}
void Assert(bool value, string message = "Assertion failed", [CallerLineNumber] int line = 0) { if (!value) throw new Exception($"{message} (line {line})"); }
void Reject(Action test) { try { test(); } catch (InvalidDataException) { return; } catch (EndOfStreamException) { return; } throw new Exception("Invalid input was accepted"); }

Check("PAK resource search and actual resource gaps", () =>
{
    var a = LegacyResources.ReadJar(Path.Combine(repo, "prototype", "装甲前线2.jar"));
    var b = LegacyResources.ReadJar(Path.Combine(repo, "prototype", "装甲特战队.jar"));
    Assert(a["100.spr"].Container == "4.pak"); Assert(b["100.spr"].Container == "JAR");
    Assert(a["100.spr"].Sha256 == b["100.spr"].Sha256);
    Assert(a.ContainsKey("ticon9.png") && !b.ContainsKey("ticon9.png"));
    Assert(a["m0"].Sha256 == b["m0"].Sha256);
    Assert(a["ground.png"].Sha256 != b["ground.png"].Sha256);
    var tiles = LegacyResources.ReadTilePack(b["m.p"].Data); Assert(tiles.Count == 205);
    Assert(tiles[0].SequenceEqual(File.ReadAllBytes(Path.Combine(project, "content", "tiles", "0.png"))));
});
Check("All imported maps are lossless for the supported grid data", () =>
{
    var a = LegacyResources.ReadJar(Path.Combine(repo, "prototype", "装甲特战队.jar"));
    int original = 0, demo = 0;
    foreach (string file in Directory.GetFiles(Path.Combine(project, "content", "maps"), "*.json"))
    {
        var m = MapDocument.Load(file);
        if (m.Atlas == "original")
        {
            string key = Path.GetFileNameWithoutExtension(file)["original-".Length..]; var raw = a[key].Data;
            Assert(m.Width == raw[1] && m.Height == raw[2]);
            for (int l = 0; l < raw[0]; l++) for (int i = 0; i < m.Width * m.Height; i++)
                Assert(m.Layers[l][i] == (raw[3 + l * m.Width * m.Height + i] == 255 ? -1 : raw[3 + l * m.Width * m.Height + i]));
            Assert(m.OriginalTrailer.SequenceEqual(raw[(3 + raw[0] * m.Width * m.Height)..])); original++;
        }
        else
        {
            var source = MapDocument.ReadLegacy(Path.Combine(repo, m.Source));
            for (int l = 0; l < 4; l++) Assert(m.Layers[l].SequenceEqual(source.Layers[l])); demo++;
        }
        string save = Path.Combine(scratch, "map.json"); m.Save(save); var roundTrip = MapDocument.Load(save);
        Assert(roundTrip.Layers.SelectMany(l => l).SequenceEqual(m.Layers.SelectMany(l => l)));
        Assert(roundTrip.OriginalTrailer.SequenceEqual(m.OriginalTrailer));
    }
    Assert(original == 16 && demo == 0);
});
Check("Primary wins conflicts; fallback and alternatives are traced", () =>
{
    using var report = JsonDocument.Parse(File.ReadAllText(Path.Combine(project, "content", "import-report.json")));
    Assert(report.RootElement.GetProperty("originalTiles").GetInt32() == 205);
    var entries = report.RootElement.GetProperty("resources").EnumerateArray().ToArray();
    foreach (var e in entries)
    {
        var bytes = File.ReadAllBytes(Path.Combine(project, "content", "legacy", e.GetProperty("name").GetString()!));
        string hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();
        Assert(hash == e.GetProperty("sha256").GetString());
        if (e.GetProperty("conflict").GetBoolean()) Assert(File.Exists(Path.Combine(project, "content", "alternatives", e.GetProperty("name").GetString()!)));
    }
    Assert(report.RootElement.GetProperty("primary").GetProperty("name").GetString() == "装甲特战队.jar");
    Assert(entries.Count(e => e.GetProperty("fallback").GetBoolean()) == 1);
    Assert(entries.Count(e => e.GetProperty("conflict").GetBoolean()) == 23);
});
Check("Malformed resources and path traversal are rejected", () =>
{
    Reject(() => LegacyResources.ReadPak([0, 1, 0, 1, 97, 0, 5, 1]));
    Reject(() => LegacyResources.ValidateName("../outside"));
    Reject(() => LegacyResources.ValidateName("C:/outside"));
    Reject(() => LegacyResources.ValidateName("/absolute"));
    Reject(() => LegacyResources.ReadTilePack([0, 1, 0, 2, 0, 0]));
    Reject(() => MapDocument.ReadOriginal("bad", [2, 10, 10]));
    var map = MapDocument.Create(4, 4); map.Layers[0][0] = 256; Reject(map.Validate);
    var nullMap = JsonSerializer.Deserialize<MapDocument>("{\"Width\":4,\"Height\":4,\"Layers\":null}")!; Reject(nullMap.Validate);
    var nullBattle = JsonSerializer.Deserialize<Battle>("{\"Map\":null,\"Units\":null}")!; Reject(nullBattle.Validate);
});
Check("Flood fill respects boundaries; undo/redo includes blocking", () =>
{
    var m = MapDocument.Create(6, 4); var h = new MapHistory();
    for (int y = 0; y < 4; y++) m.Layers[0][m.Index(3, y)] = 10;
    h.Capture(m); MapHistory.Flood(m, 0, 0, 0, 7); m.Blocked[0] = true;
    Assert(m.Layers[0].Count(v => v == 7) == 12 && m.Layers[0].Count(v => v == 4) == 8);
    m = h.Undo(m); Assert(!m.Blocked[0] && m.Layers[0][0] == 4);
    m = h.Redo(m); Assert(m.Blocked[0] && m.Layers[0][0] == 7);
    h.Capture(m); m.Layers[0][0] = 9; m = h.Undo(m); h.Capture(m); Assert(!h.CanRedo);
});
Battle TestBattle()
{
    var b = new Battle { Map = MapDocument.Create(6, 5), Units = [new Unit { Id = "a", Team = 0, X = 0, Y = 0, Move = 4 }, new Unit { Id = "b", Team = 1, X = 3, Y = 0 }] }; b.Validate(); return b;
}
Check("BFS respects occupancy, obstacles, range and turn ownership", () =>
{
    var b = TestBattle(); var u = b.Units[0]; b.Map.Blocked[b.Map.Index(1, 0)] = true;
    var r = b.Reachable(u); Assert(!r.ContainsKey(b.Map.Index(1, 0))); Assert(!r.ContainsKey(b.Map.Index(3, 0)));
    Assert(r[b.Map.Index(2, 0)] == 4); Assert(b.Reachable(b.Units[1]).Count == 0);
    b.MoveTo(u, -1, 0); Assert(!u.Moved); b.MoveTo(u, 2, 0); Assert(u.Moved && u.X == 2);
    b.MoveTo(u, 2, 1); Assert(u.Y == 0); b.EndTurn(); b.EndTurn(); Assert(!u.Moved && b.Round == 2);
});
Check("Damage, attack limits, victory and save validation", () =>
{
    var b = TestBattle(); var a = b.Units[0]; var enemy = b.Units[1];
    b.Fire(a, enemy); Assert(enemy.Hp == 70 && a.Attacked); b.Fire(a, enemy); Assert(enemy.Hp == 70);
    b.EndTurn(); b.Fire(a, enemy); Assert(enemy.Hp == 70); b.EndTurn();
    enemy.Hp = 1; b.Fire(a, enemy); Assert(enemy.Hp == 0 && b.Winner == 0);
    int round = b.Round; b.EndTurn(); Assert(b.Round == round && b.Team == 0);
    string file = Path.Combine(scratch, "battle.json"); b.Save(file); var restored = Battle.Load(file);
    Assert(restored.Units[1].Hp == 0 && restored.Winner == 0);
    restored.Units[0].Hp = -1; Reject(restored.Validate);
    restored.Units[0].Hp = 100; restored.Units[1].Id = "a"; Reject(restored.Validate);
});
Check("Small maps spawn distinct units and reject insufficient walkable area", () =>
{
    var m = MapDocument.Create(2, 1); var b = Battle.Create(m); b.Validate(); Assert(b.Units.Count == 2);
    m.Blocked[0] = true; Reject(() => Battle.Create(m));
});
Check("Main FE tables and all original sprite/deployment records parse", () =>
{
    var jar = LegacyResources.ReadJar(Path.Combine(repo, "prototype", "装甲特战队.jar"));
    var catalog = LegacyCatalog.Read(jar["fe"].Data);
    Assert(catalog.Machines.Count == 31 && catalog.Skills.Count == 47 && catalog.Weapons.Count == 73 && catalog.Tiles.Count == 205 && catalog.Characters.Count == 128 && catalog.Terrains.Count == 13);
    Assert(catalog.Machines[0].Name == "突击者" && catalog.Weapons[0].Damage == 96);
    int regions = LegacySprite.ReadRegions(jar["all.fr"].Data).Count; Assert(regions == 368);
    int sprites = 0;
    foreach (var entry in jar.Values.Where(e => e.Name.EndsWith(".spr")))
    {
        var s = LegacySprite.Read(entry.Data, entry.Name.StartsWith("mov") ? 24 : regions, entry.Name.StartsWith("mov"));
        Assert(s.Actions.Count > 0 && s.Frames.Count > 0); sprites++;
    }
    Assert(sprites == 41); Assert(LegacyDeployment.Read(jar["p0"].Data).Count == 10);
    var player = new AnimationPlayer(new SpriteAction(0, 0, [new(2, 2), new(5, 3)]));
    player.Tick(); Assert(player.Frame == 2); player.Tick(); Assert(player.Frame == 5);
    player.Tick(false); player.Tick(false); player.Tick(false); Assert(player.Completed && player.Frame == 5);
});
ContentRegistry? loadedRegistry = null;
Check("Content registry validates package references and independent scenarios", () => loadedRegistry = ContentRegistry.Load(Path.Combine(project, "content")));
if (loadedRegistry == null) return 1;
var registry = loadedRegistry;
Check("Terrain water/flight restrictions, overlay precedence and weighted movement", () =>
{
    var cat = LegacyCatalog.Read(File.ReadAllBytes(Path.Combine(project, "content", "legacy", "fe")));
    var map = MapDocument.Create(6, 4, "original"); map.Terrain = TerrainRules.From(cat);
    map.Layers[0][map.Index(1, 0)] = 16; // Actual FE maps tile 16 to terrain 1: water.
    Assert(map.Terrain.Cost(map, 1, 0, 1) == 99 && map.Terrain.Cost(map, 1, 0, 4) == 1);
    map.Layers[1][map.Index(0, 0)] = 20; Assert(map.Terrain.At(map, 0, 0)!.Id == 1);
    map.Layers[1][map.Index(0, 0)] = -1;
    var b = new Battle { Map = map, Units = [new Unit { Id = "a", Team = 0, X = 0, Y = 0, Move = 4 }, new Unit { Id = "b", Team = 1, X = 5, Y = 3 }] };
    var r = b.Reachable(b.Units[0]); Assert(!r.ContainsKey(map.Index(1, 0)) && r[map.Index(2, 0)] == 4);
    b.Units[0].MovementType = 4; Assert(b.Reachable(b.Units[0])[map.Index(2, 0)] == 2);
    var old = MapDocument.ReadLegacy(Path.Combine(repo, "demo/jijiaGame/jijiaGame/bin/Debug/map/map1.xml"));
    Assert(old.Terrain.Cost(old, 0, 0, 1) >= 99); old.Terrain.Types = cat.Terrains; old.Terrain.Overrides[0] = 0; Assert(old.Terrain.Cost(old, 0, 0, 1) == 1);
});
Check("Original combat math preserves integer ordering and limits", () =>
{
    Assert(OriginalCombatMath.Damage(96, 7, 3, 1, false) == 93);
    Assert(OriginalCombatMath.Damage(96, 7, 3, 1, true) == 139);
    Assert(OriginalCombatMath.Damage(1, 0, 99, 1, true) == 1);
    Assert(OriginalCombatMath.Damage(999, 99, 0, 0, true) > 700);
    Assert(OriginalCombatMath.Accuracy(93, 10, 7, 4, 6, 15) == 76);
    Assert(OriginalCombatMath.Critical(3, 7) == 4);
});
Check("Every generated scenario creates valid units and weighted routes", () =>
{
    Assert(registry.Scenarios.Count == 16);
    foreach (string id in registry.Scenarios.Where(p => p.Value.Ready).Select(p => p.Key))
    {
        var b = TacticalBattle.Create(registry, id); b.Validate();
        foreach (var u in b.State.Units.Where(u => u.Team == b.State.Team))
            foreach (var route in b.Reachable(u)) Assert(route.Value.Cost <= b.Blueprint(u).Stats[2] && route.Value.Steps <= u.Ap);
    }
});
Check("Commands reject stale, wrong-team and impossible moves without mutation", () =>
{
    var b = TacticalBattle.Create(registry, "original:m0", 123); string digest = b.State.Digest();
    var u = b.State.Units[0];
    Assert(!b.Apply(b.Command("move", u.Id, -1, -1)).Accepted && b.State.Digest() == digest);
    Assert(!b.Apply(new("bad", 0, 1, "end-turn")).Accepted && b.State.Digest() == digest);
    var c = b.Command("end-turn"); Assert(b.Apply(c).Accepted); string next = b.State.Digest();
    Assert(!b.Apply(c).Accepted && b.State.Digest() == next);
});
Check("AI difficulties use legal commands; deterministic journal and save replay", () =>
{
    foreach (var difficulty in Enum.GetValues<AiDifficulty>())
    {
        var b = TacticalBattle.Create(registry, "original:m0", 1234); var ai = new TacticalAi(difficulty);
        for (int i = 0; i < 80 && b.State.Winner == null; i++) { var cmd = ai.Plan(b); Assert(b.Apply(cmd).Accepted, difficulty + " illegal AI command " + cmd.Kind); b.Validate(); }
        var replay = TacticalBattle.Create(registry, "original:m0", 1234);
        foreach (var command in b.State.Journal) Assert(replay.Apply(command).Accepted);
        Assert(replay.State.Digest() == b.State.Digest());
        string path = Path.Combine(scratch, "tactical.json"); b.Save(path); Assert(TacticalBattle.Load(registry, path).State.Digest() == b.State.Digest());
    }
});
Check("Loopback multiplayer assigns seats and rejects incompatible content/actor/revision", () =>
{
    async Task Network()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var b = TacticalBattle.Create(registry, "original:m0", 99);
        await using var room = new TacticalRoom(b, System.Net.IPAddress.Loopback);
        await using (var bad = new TacticalClient())
        { bool rejected = false; try { await bad.Connect("127.0.0.1", room.Port, "wrong-content", timeout.Token); } catch (InvalidDataException) { rejected = true; } Assert(rejected); }
        await using var client = new TacticalClient(); var join = await client.Connect("127.0.0.1", room.Port, registry.Fingerprint, timeout.Token); Assert(join.AssignedTeam == 1);
        var forged = await client.Request(new("command", Command: new("forged", 0, 0, "end-turn")), timeout.Token); Assert(!forged.Accepted && room.Local().State!.Revision == 0);
        Assert(room.Local(b.Command("end-turn")).Accepted);
        var snapshot = await client.Request(new("sync"), timeout.Token); var replica = new TacticalBattle(registry, snapshot.State!);
        var cmd = replica.Command("end-turn"); var reply = await client.Request(new("command", Command: cmd), timeout.Token);
        Assert(reply.Accepted && reply.State!.Digest() == room.Local().State!.Digest());
        Assert(!(await client.Request(new("command", Command: cmd), timeout.Token)).Accepted);
    }
    Network().GetAwaiter().GetResult();
});
Check("Volley AP/ammo, counterattack, reload and terrain defense are applied", () =>
{
    var b = TacticalBattle.Create(registry, "original:m0", 1); var u = b.State.Units[1]; var enemy = b.State.Units[3];
    b.State.Map = MapDocument.Create(16, 16, "original"); b.State.Map.Terrain = TerrainRules.From(LegacyCatalog.Read(File.ReadAllBytes(Path.Combine(project, "content/legacy/fe"))));
    u.X = 0; u.Y = 0; enemy.X = 1; enemy.Y = 0;
    var p = b.Preview(u, enemy, 0)!; Assert(p != null && p.Hits == 3 && p.CanCounter);
    int ap = u.Ap, defenderAp = enemy.Ap, ammo = u.Weapons[0].Ammo;
    var attack = b.Apply(b.Command("attack", u.Id, target: enemy.Id, weapon: 0));
    Assert(attack.Accepted && u.Ap == ap - 3 && u.Weapons[0].Ammo == ammo - 1 && enemy.Ap == defenderAp - 2);
    Assert(attack.Events.Count >= 4 && u.Acted);
    string digest = b.State.Digest(); Assert(!b.Apply(b.Command("attack", u.Id, target: enemy.Id)).Accepted && b.State.Digest() == digest);
    var fresh = TacticalBattle.Create(registry, "original:m0"); var gunner = fresh.State.Units[1]; gunner.Weapons[0].Ammo = 0;
    int before = gunner.Ap; Assert(fresh.Apply(fresh.Command("reload", gunner.Id, weapon: 0)).Accepted);
    Assert(gunner.Ap == before - 2 && gunner.Weapons[0].Ammo == 3); fresh.Validate();
});
Check("Extension pack adds maps, characters, three teams and explicit asset versions", () =>
{
    var ext = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    Assert(ext.Scenarios.Count == 20 && ext.Units.ContainsKey("terrainlab:unit:2") && ext.AssetBases.ContainsKey("terrainlab:cyan"));
    var b = TacticalBattle.Create(ext, "terrainlab:bridge"); Assert(b.State.TurnOrder.SequenceEqual(new[] { 0, 1, 2 }));
    var ground = b.State.Units[0]; var flying = b.State.Units[2];
    Assert(b.TerrainCost(ground, 5, 2) == 99 && b.TerrainCost(flying, 5, 2) == 1);
    Assert(ext.ResolveAsset("terrainlab:cyan", "100.spr") == ext.ResolveAsset("primary", "100.spr"));
    Assert(ext.Fingerprint != registry.Fingerprint);
    var duplicateRoot = Path.Combine(scratch, "duplicate-pack"); Directory.CreateDirectory(duplicateRoot);
    File.WriteAllText(Path.Combine(duplicateRoot, "pack.json"), "{\"Id\":\"original\",\"Version\":\"bad\"}");
    Reject(() => ContentRegistry.Load(Path.Combine(project, "content"), duplicateRoot));
});
Check("Three-team room synchronizes two clients and authority through a full round", () =>
{
    async Task ThreeWay()
    {
        var ext = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
        var b = TacticalBattle.Create(ext, "terrainlab:bridge", 7);
        await using var room = new TacticalRoom(b, System.Net.IPAddress.Loopback);
        await using var one = new TacticalClient(); await using var two = new TacticalClient();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        Assert((await one.Connect("127.0.0.1", room.Port, ext.Fingerprint, timeout.Token)).AssignedTeam == 1);
        Assert((await two.Connect("127.0.0.1", room.Port, ext.Fingerprint, timeout.Token)).AssignedTeam == 2);
        Assert(room.Local(b.Command("end-turn")).Accepted);
        var first = new TacticalBattle(ext, (await one.Request(new("sync"), timeout.Token)).State!);
        Assert((await one.Request(new("command", Command: first.Command("end-turn")), timeout.Token)).Accepted);
        var second = new TacticalBattle(ext, (await two.Request(new("sync"), timeout.Token)).State!);
        var final = await two.Request(new("command", Command: second.Command("end-turn")), timeout.Token);
        Assert(final.Accepted && final.State!.Round == 2 && final.State.Team == 0);
        Assert((await one.Request(new("sync"), timeout.Token)).State!.Digest() == final.State!.Digest());
        var replay = TacticalBattle.Create(ext, "terrainlab:bridge", 7);
        foreach (var command in final.State!.Journal) Assert(replay.Apply(command).Accepted);
        Assert(replay.State.Digest() == final.State.Digest());
    }
    ThreeWay().GetAwaiter().GetResult();
});
Check("RNG matches the installed Java runtime oracle and save replay retains the seed", () =>
{
    var vectors = new Dictionary<uint, int[]> {
        [1] = [25,76,95,26,8,8,69,83,39,0,38,46],
        [1234] = [40,66,30,40,75,86,58,97,95,75,21,77],
        [99] = [22,16,59,73,96,25,48,83,56,98,37,18]
    };
    foreach (var pair in vectors)
    {
        ulong state = JavaRandom48.Seed(pair.Key);
        foreach (int expected in pair.Value) Assert(JavaRandom48.Bounded(ref state, 100) == expected);
    }
    var b = TacticalBattle.Create(registry, "original:m0", 1234);
    for (int i = 0; i < 12; i++) Assert(b.Apply(new TacticalAi(AiDifficulty.Normal).Plan(b)).Accepted);
    Assert(TacticalBattle.Replay(registry, b.State).State.Digest() == b.State.Digest());
});
Check("Co-op alliances preserve ownership, prevent friendly attacks and share victory", () =>
{
    var ext = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(ext, "terrainlab:coop"); var one = b.State.Units[0]; var two = b.State.Units[1]; var enemy = b.State.Units[2];
    Assert(!b.Hostile(one, two) && b.Hostile(one, enemy));
    Assert(b.Preview(one, two, 0) == null && !b.Apply(b.Command("attack", one.Id, target: two.Id)).Accepted);
    enemy.Hp = 0; Assert(b.State.Winner == 0);
});
Check("Asset versions stay pinned when an on-disk override changes during a match", () =>
{
    string folder = Path.Combine(scratch, "pinned-pack"); Directory.CreateDirectory(folder);
    var pack = JsonSerializer.Deserialize<ContentPack>(File.ReadAllText(Path.Combine(project, "examples/terrain-lab/pack.json")))!;
    pack.Assets["terrainlab:cyan:100.spr"] = "sprite.spr";
    File.Copy(Path.Combine(project, "examples/terrain-lab/map.json"), Path.Combine(folder, "map.json"), true);
    File.Copy(Path.Combine(project, "content/legacy/100.spr"), Path.Combine(folder, "sprite.spr"), true);
    File.WriteAllText(Path.Combine(folder, "pack.json"), JsonSerializer.Serialize(pack));
    var pinned = ContentRegistry.Load(Path.Combine(project, "content"), folder);
    Assert(pinned.ResolveAsset("terrainlab:cyan", "100.spr") == Path.Combine(folder, "sprite.spr"));
    using (var f = new FileStream(Path.Combine(folder, "sprite.spr"), FileMode.Append)) f.WriteByte(0);
    Reject(() => pinned.ResolveAsset("terrainlab:cyan", "100.spr"));
});
Check("Expression DSL is bounded, deterministic and rejects host code", () =>
{
    var ctx = new Dictionary<string, int> { ["target.hp"] = 233, ["actor.level"] = 12 };
    Assert(RuleExpression.Evaluate("max(0, target.hp - 1)", ctx) == 232);
    Assert(RuleExpression.Evaluate("if(actor.level >= 10 && target.hp > 1, clamp(target.hp * 2, 0, 300), 0)", ctx) == 300);
    Assert(RuleExpression.Evaluate("2 + 3 * 4 == 14 || 0", ctx) == 1);
    Assert(RuleExpression.Evaluate("1000000 * 1000000", ctx) == 1000000);
    Reject(() => RuleExpression.Validate("System.IO.File.Delete(1)"));
    Reject(() => RuleExpression.Validate(new string('(', 100) + "1" + new string(')', 100)));
    Reject(() => RuleExpression.Validate("actor.missing + 1"));
});
Check("Skill cast preserves movement, AP cost and atomic move/action replay", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(c, "terrainlab:bridge"); var u = b.State.Units[0]; int ap = u.Ap, movement = b.MovementAllowance(u);
    Assert(b.Apply(b.Command("skill", u.Id, skill: "original:skill:39")).Accepted);
    Assert(!u.Acted && !u.Moved && u.Ap == ap - 2 && b.MovementAllowance(u) == movement + 1);
    string digest = b.State.Digest(); Assert(!b.Apply(b.Command("skill", u.Id, skill: "original:skill:39")).Accepted && b.State.Digest() == digest);
    var route = b.Reachable(u).First(r => r.Value.Steps > 0);
    var result = b.Apply(b.Command("wait", u.Id) with { IncludesMove = true, MoveX = route.Key % b.State.Map.Width, MoveY = route.Key / b.State.Map.Width });
    Assert(result.Accepted && b.State.Revision == 2 && b.State.Journal.Count == 2);
    Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest()); b.Validate();
    b = TacticalBattle.Create(c, "terrainlab:bridge"); u = b.State.Units[0]; digest = b.State.Digest();
    Assert(!b.Apply(b.Command("attack", u.Id, target: "invalid") with { IncludesMove = true, MoveX = 2, MoveY = 2 }).Accepted && b.State.Digest() == digest);
    Assert(b.Apply(b.Command("skill", u.Id, skill: "original:skill:39") with { IncludesMove = true, MoveX = 2, MoveY = 2 }).Accepted);
    u = b.State.Units[0];
    Assert(u is { X: 2, Y: 2, Moved: true } && b.CanCancelSkillMove(u));
    b = new TacticalBattle(c, b.State);
    Assert(b.Apply(b.Command("cancel-skill-move", u.Id, x: 99, y: 99)).Accepted);
    u = b.State.Units[0];
    Assert(u is { X: 1, Y: 2, Moved: false, Acted: false } && u.Ap == ap - 2 && b.MovementAllowance(u) == movement + 1);
    Assert(!b.Apply(b.Command("cancel-skill-move", u.Id)).Accepted && TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
});
Check("Learning upgrades learned ranks normally, preserves both with cheats, and ignores levels only after learning", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var blueprint = c.Units["terrainlab:unit:0"];
    blueprint.SkillPool.AddRange(["original:skill:39", "original:skill:40", "original:skill:41"]);
    var progress = new CharacterProgress { Level = 1, Points = 30, Skills = ["original:skill:42", "original:skill:39"] };
    Assert(progress.LearnFailure(c, blueprint, "original:skill:40") == "等级不足");
    Assert(progress.Learn(c, blueprint, "original:skill:40", free: true));
    Assert(progress.Skills.SequenceEqual(new[] { "original:skill:39", "original:skill:40", "original:skill:42" }));
    var b = TacticalBattle.Create(c, "terrainlab:bridge");
    var actor = b.State.Units[0];
    blueprint.Skills.Clear();
    blueprint.Skills.AddRange(progress.Skills);
    var cast = b.Apply(b.Command("skill", actor.Id, skill: "original:skill:40"));
    Assert(cast.Accepted && cast.Events.Single(e => e.Kind == "skill").AbilityTargets!.SequenceEqual(new[] { actor.Id }));
    Assert(b.Apply(b.Command("skill", actor.Id, skill: "original:skill:41")).Message == "尚未掌握此技能");
    progress.Level = 17;
    Assert(progress.Learn(c, blueprint, "original:skill:41"));
    Assert(progress.Skills.SequenceEqual(new[] { "original:skill:41", "original:skill:42" }));
    Assert(progress.LearnFailure(c, blueprint, "original:skill:39") == "已习得更高阶技能");
    Assert(progress.Learn(c, blueprint, "original:skill:39", free: true));
    Assert(progress.Skills.SequenceEqual(new[] { "original:skill:39", "original:skill:41", "original:skill:42" }));
});
Check("Interference targets enemies, ends activation and expires on owner turns", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples")); var b = TacticalBattle.Create(c, "terrainlab:bridge");
    var u = b.State.Units[0]; var ally = u; var target = b.State.Units[2]; string digest = b.State.Digest();
    Assert(!b.Apply(b.Command("skill", u.Id, target: ally.Id, skill: "original:skill:42")).Accepted && b.State.Digest() == digest);
    var cast = b.Apply(b.Command("skill", u.Id, target: target.Id, skill: "original:skill:42"));
    Assert(cast.Accepted && cast.Events.Single(e => e.Kind == "skill").AbilityTargets!.SequenceEqual(new[] { target.Id }));
    Assert(u.Acted && target.ActiveEffects.Count == 1 && b.MovementAllowance(target) == 0);
    for (int i = 0; i < 5; i++) Assert(b.Apply(b.Command("end-turn")).Accepted);
    target = b.State.Units[2]; Assert(target.ActiveEffects.Count == 0 && b.MovementAllowance(target) > 0); b.Validate();
});
Check("Default exploration ranks unlock for both pilots and disable enemies within ten cells for their next turn", () =>
{
    const string first = "original:skill:45", second = "original:skill:46";
    foreach (string pilot in new[] { "original:m0:unit:1", "original:m1:unit:4" })
    {
        var unit = registry.Units[pilot];
        var growth = CharacterProgress.From(unit);
        growth.Level = 30; growth.Points = 8;
        Assert(growth.Learn(registry, unit, first) && !growth.Learn(registry, unit, second));
        growth.Level = 42;
        Assert(growth.Learn(registry, unit, second) && !growth.Skills!.Contains(first) && growth.Points == 0);
    }
    foreach (string id in new[] { first, second })
    {
        var b = TacticalBattle.Create(registry, "original:m0", mode: BattleMode.Campaign);
        var actor = b.State.Units.First(u => u.Team == 0);
        var foes = b.State.Units.Where(u => u.Team != 0 && u.Alive).Take(2).ToArray();
        actor.X = 0; actor.Y = 0; actor.Progress!.Skills = [id]; actor.Ap = b.MaxAp(actor);
        foes[0].X = 6; foes[0].Y = 4; foes[1].X = 6; foes[1].Y = 5;
        int ap = actor.Ap;
        Assert(b.Apply(b.Command("skill", actor.Id, skill: id)).Accepted && actor.Ap == ap - (id == first ? 4 : 5) && !actor.Acted);
        Assert(b.Modifier(foes[0], "disarm") == 1 && b.Modifier(foes[1], "disarm") == 0 && b.Modifier(actor, "disarm") == 0);
        Assert(b.Modifier(foes[0], "root") == (id == second ? 1 : 0));
        Assert(b.AttackFailure(foes[0], 0, counter: true) == "攻击受到干扰");
        Assert(b.Apply(b.Command("end-turn")).Accepted && b.AttackFailure(foes[0], 0) == "攻击受到干扰");
        for (int i = 0; i < b.State.TurnOrder.Count; i++) Assert(b.Apply(b.Command("end-turn")).Accepted);
        Assert(b.Modifier(foes[0], "disarm") == 0 && b.Modifier(foes[0], "root") == 0);
    }
});
Check("Autopilot uses movement skill to reach a finishing attack", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    const string skill = "test:advance";
    c.Skills.Add(skill, new SkillDefinition(999, 0, "Advance", "", new int[12], 0, [])
        { Rule = new AbilityRule { Cost = "1", Effects = [new("movement.add", "3")] } });
    var unit = c.Units["terrainlab:unit:0"];
    unit.Skills = [skill]; unit.Weapons = ["original:weapon:0"]; unit.Stats[2] = 0;
    unit.Stats[9] = 30; unit.WeaponMask = 1023;
    c.Units["terrainlab:unit:1"].Weapons.Clear();
    var scene = c.Scenarios["terrainlab:bridge"];
    scene.Spawns = [new(unit.Id, 0, 1, 2), new("terrainlab:unit:1", 1, 4, 2)];
    var b = TacticalBattle.Create(c, scene.Id);
    var actor = b.State.Units[0]; var target = b.State.Units[1];
    target.Hp = 1; actor.Weapons[0].AccuracyUpgrade = 100;
    Assert(b.Reachable(actor).Count == 1 && b.Preview(actor, target, 0) == null);
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    var cast = ai.Plan(b);
    Assert(cast.Skill == skill && b.Apply(cast).Accepted, cast.ToString());
    var move = ai.Plan(b);
    Assert(move.Kind == "move" && b.Apply(move).Accepted, move.ToString());
    var attack = ai.Plan(b);
    Assert(attack.Kind == "attack" && b.Apply(attack).Accepted && target.Hp == 0, attack.ToString());
});
Check("Autopilot forecasts an original or custom area disarm before the enemy can attack", () =>
{
    foreach (string id in new[] { "original:skill:45", "terrainlab:skill:disruption" })
    {
        var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
        if (!c.Skills.ContainsKey(id)) c.Skills.Add(id, c.Skills["original:skill:45"] with { Name = "测试力场" });
        var caster = c.Units["terrainlab:unit:0"];
        caster.Level = 42; caster.Skills = [id]; caster.Weapons.Clear(); caster.Stats[2] = 0;
        var enemy = c.Units["terrainlab:unit:1"];
        enemy.Weapons = ["original:weapon:0"]; enemy.WeaponMask = 1023; enemy.Skills.Clear();
        var scene = c.Scenarios["terrainlab:bridge"];
        scene.Spawns = [new(caster.Id, 0, 1, 2), new(enemy.Id, 1, 2, 2)];
        var b = TacticalBattle.Create(c, scene.Id);
        b.State.Units[0].Hp = 1;
        string before = b.State.Digest();
        var plan = new TacticalAi(AiDifficulty.Hard, trainParty: true).Plan(b);
        Assert(before == b.State.Digest() && plan.Skill == id && b.Apply(plan).Accepted, plan.ToString());
    }
});
Check("Both satellite items execute expressions with correct targets and consumable flags", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples")); var b = TacticalBattle.Create(c, "terrainlab:bridge");
    var u = b.State.Units[0]; var target = b.State.Units[2]; var distant = b.State.Units[1]; int hp = distant.Hp, own = u.Hp, count = u.Weapons[3].Ammo;
    Assert(b.Apply(b.Command("item", u.Id, target.X, target.Y, weapon: 3)).Accepted);
    Assert(target.Hp == 0 && distant.Hp == hp && u.Hp == own && u.Acted && u.Weapons[3].Ammo == count - 1);
    b = TacticalBattle.Create(c, "terrainlab:bridge"); u = b.State.Units[0]; count = u.Weapons[4].Ammo;
    var events = b.Apply(b.Command("item", u.Id, weapon: 4)); Assert(events.Accepted);
    Assert(b.State.Units.Where(t => t.Team != u.Team).All(t => t.Hp == 1) && u.Hp == own && u.Acted && u.Weapons[4].Ammo == count - 1);
    Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
});
Check("New skill and reusable non-final item need configuration only", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var blueprint = c.Units["terrainlab:unit:0"];
    c.Skills.Add("test:custom", new SkillDefinition(999, 0, "Custom", "", new int[12], 0, []) { Rule = new AbilityRule { Cost = "1", Duration = "1", Effects = [new("movement.add", "min(3, actor.level + 1)")] } }); blueprint.Skills.Add("test:custom");
    c.Weapons.Add("test:item", c.Weapons["original:weapon:55"] with { Rule = new AbilityRule { Consumable = false, EndsAction = false, Duration = "1", Cost = "1", Effects = [new("hp.add", "actor.level * 7"), new("movement.add", "2")] } }); blueprint.Weapons.Add("test:item");
    c.Validate(); var b = TacticalBattle.Create(c, "terrainlab:bridge"); var u = b.State.Units[0]; u.Hp -= 50; int count = u.Weapons[^1].Ammo, ap = u.Ap;
    Assert(b.Apply(b.Command("skill", u.Id, skill: "test:custom")).Accepted && b.MovementAllowance(u) == 7 && !u.Acted);
    Assert(b.Apply(b.Command("item", u.Id, weapon: u.Weapons.Count - 1)).Accepted && !u.Acted && u.Weapons[^1].Ammo == count && u.Ap == ap - 2 && u.Hp == blueprint.Hp - 43);
    Assert(b.MovementAllowance(u) == 9 && u.ActiveEffects.Any(e => e.Item));
    for (int i = 0; i < 3; i++) Assert(b.Apply(b.Command("end-turn")).Accepted);
    Assert(u.ActiveEffects.Count == 0 && b.MovementAllowance(u) == 5); b.Validate();
});
Check("Weapon overlays and legal attack previews share range and obstruction checks", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples")); var b = TacticalBattle.Create(c, "terrainlab:bridge"); var u = b.State.Units[0]; var target = b.State.Units[2];
    Assert(b.WeaponRange(u, 1).Contains(b.State.Map.Index(target.X, target.Y)) == (b.Preview(u, target, 1) != null));
    Assert(!b.WeaponRange(u, 0).Contains(b.State.Map.Index(u.X, u.Y)));
    u.Weapons[1].Ammo = 0; Assert(b.WeaponRange(u, 1, true).Count == 0 && b.Preview(u, target, 1) == null);
});
Check("Original double volley and repair resolve through declarative hooks", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples")); var blueprint = c.Units["terrainlab:unit:0"]; blueprint.Level = 3; blueprint.Skills.Add("original:skill:1");
    var b = TacticalBattle.Create(c, "terrainlab:bridge"); var u = b.State.Units[0]; var enemy = b.State.Units[2]; foreach (var w in enemy.Weapons) w.Ammo = 0;
    Assert(b.Apply(b.Command("skill", u.Id, skill: "original:skill:1")).Accepted);
    int ap = u.Ap, ammo = u.Weapons[1].Ammo; var result = b.Apply(b.Command("attack", u.Id, target: enemy.Id, weapon: 1));
    Assert(result.Accepted && result.Events.Count(e => e.Kind == "volley" && e.Unit == u.Id) == 2);
    Assert(u.Ap == ap - 2 * c.Weapons[u.Weapons[1].Definition].ApCost && u.Weapons[1].Ammo == ammo - 2 && u.Acted); b.Validate();
    b = TacticalBattle.Create(c, "terrainlab:bridge"); u = b.State.Units[0]; u.Hp -= 300; ap = u.Ap;
    Assert(b.Apply(b.Command("skill", u.Id, target: u.Id, skill: "original:skill:36")).Accepted && u.Hp == blueprint.Hp - 50 && u.Ap == ap - 5 && u.Acted); b.Validate();
});
Check("Skill/item effects and action flags survive authoritative room synchronization", () =>
{
    async Task Verify()
    {
        var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples")); var b = TacticalBattle.Create(c, "terrainlab:bridge");
        await using var room = new TacticalRoom(b, System.Net.IPAddress.Loopback); await using var peer = new TacticalClient();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15)); await peer.Connect("127.0.0.1", room.Port, c.Fingerprint, timeout.Token);
        string id = b.State.Units[0].Id; Assert(room.Local(b.Command("skill", id, skill: "original:skill:39")).Accepted);
        var synced = new TacticalBattle(c, (await peer.Request(new("sync"), timeout.Token)).State!);
        Assert(synced.State.Units[0].ActiveEffects.Count == 1 && !synced.State.Units[0].Acted);
        var result = room.Local(synced.Command("item", id, weapon: 4)); Assert(result.Accepted);
        var final = (await peer.Request(new("sync"), timeout.Token)).State!; Assert(final.Digest() == result.State!.Digest() && final.Units[0].Acted && final.Units.Skip(1).All(u => u.Hp == 1));
        Assert(TacticalBattle.Replay(c, final).State.Digest() == final.Digest());
    }
    Verify().GetAwaiter().GetResult();
});
Check("Area attack accepts an empty aim, resolves shared footprint and spends one shot", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    var actor = b.State.Units[0]; var enemy = b.State.Units[2];
    int slot = actor.Weapons.FindIndex(w => w.Definition == "terrainlab:weapon:grenade");
    int x = enemy.X - 1, y = enemy.Y;
    Assert(b.At(x, y) == null && b.CanAimAt(actor, slot, x, y));
    Assert(b.ImpactCells(actor, slot, x, y).Contains(b.State.Map.Index(enemy.X, enemy.Y)));
    string before = b.State.Digest();
    Assert(!b.Apply(b.Command("attack", actor.Id, -1, y, weapon: slot)).Accepted && b.State.Digest() == before);
    int ap = actor.Ap, ammo = actor.Weapons[slot].Ammo;
    var result = b.Apply(b.Command("attack", actor.Id, x, y, weapon: slot));
    Assert(result.Accepted && actor.Ap == ap - 3 && actor.Weapons[slot].Ammo == ammo - 1 && actor.Acted);
    Assert(result.Events.Count(e => e.Kind == "volley") == 1 && result.Events.Any(e => e.Kind == "hit" && e.Target == enemy.Id));
    Assert(b.State.Digest() == TacticalBattle.Replay(c, b.State).State.Digest());
});
Check("Primary Z83 grenade mode fires 4–6 cells and splashes a five-cell cross", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var catalog = LegacyCatalog.Read(File.ReadAllBytes(content.ResolveAsset("primary", "fe")));
    var original = catalog.Weapons.Single(weapon => weapon.Id == 64);
    Assert(original.Combat is [_, _, _, _, 4, 6, _, _, _, _, 3, _] && !original.HasFlag(3));
    var battle = TacticalBattle.Create(content, "terrainlab:bridge", 1);
    var actor = battle.State.Units[0];
    actor.X = 2; actor.Y = 4;
    actor.FreeWeapons = true;
    actor.Weapons[0] = new() { Definition = "original:weapon:63", Ammo = 5 };
    var map = battle.State.Map;
    map.Blocked[map.Index(4, 4)] = true;
    var range = battle.WeaponRange(actor, 0, alternateMode: true).ToHashSet();
    Assert(range.SetEquals(Enumerable.Range(0, map.Width * map.Height).Where(cell =>
        Math.Abs(cell % map.Width - actor.X) + Math.Abs(cell / map.Width - actor.Y) is >= 4 and <= 6)));
    Assert(battle.ImpactCells(actor, 0, 7, 4, alternateMode: true).ToHashSet().SetEquals(
        new[] { map.Index(7, 4), map.Index(6, 4), map.Index(8, 4), map.Index(7, 3), map.Index(7, 5) }));
});
Check("Directional area rotates and aim blockage samples the adjacent cell", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    var actor = b.State.Units[0];
    int flame = actor.Weapons.FindIndex(w => w.Definition == "terrainlab:weapon:flame");
    int grenade = actor.Weapons.FindIndex(w => w.Definition == "terrainlab:weapon:grenade");
    int x = actor.X + 2, y = actor.Y;
    Assert(b.ImpactCells(actor, flame, x, y).Contains(b.State.Map.Index(x + 1, y)));
    b.State.Map.Blocked[b.State.Map.Index(x - 1, y)] = true;
    Assert(!b.CanAimAt(actor, flame, x, y) && b.CanAimAt(actor, grenade, x, y));
});
Check("Original area shot can detonate on the first obstruction but not beyond it", () =>
{
    var b = TacticalBattle.Create(registry, "original:m0");
    var actor = b.State.Units.First(u => u.Team == 0);
    var friend = b.State.Units.First(u => u.Team == 0 && u != actor);
    var foe = b.State.Units.First(u => u.Team != 0);
    foreach (var u in b.State.Units.Where(u => u != actor && u != friend && u != foe)) u.Dormant = true;
    actor.X = 1; actor.Y = 3; friend.X = 2; friend.Y = 4; foe.X = 5; foe.Y = 3;
    actor.FreeWeapons = true;
    actor.Weapons = [new() { Definition = "original:weapon:36", Ammo = 2 }, new() { Definition = "original:weapon:35", Ammo = 2 }];
    actor.Ap = b.MaxAp(actor);
    var map = b.State.Map;
    for (int x = 2; x <= 6; x++) map.Terrain.Overrides[map.Index(x, 3)] = 0;
    int obstacle = b.Weapon(actor, 0).Combat![11];
    map.Terrain.Overrides[map.Index(4, 3)] = obstacle;
    Assert(b.WeaponRange(actor, 0).Contains(map.Index(4, 3)) && b.CanAimAt(actor, 0, 4, 3));
    Assert(!b.CanAimAt(actor, 0, 5, 3) && !b.WeaponRange(actor, 1).Contains(map.Index(4, 3)));
    friend.X = 3; friend.Y = 3;
    Assert(b.CanAimAt(actor, 0, 3, 3) && !b.CanAimAt(actor, 0, 4, 3));
    friend.Y = 4;
    Assert(b.ImpactCells(actor, 0, 4, 3).Contains(map.Index(foe.X, foe.Y)));
    var fired = b.Apply(b.Command("attack", actor.Id, x: 4, y: 3, weapon: 0));
    Assert(fired.Accepted && fired.Events.Any(e => e.Target == foe.Id && e.Kind is "hit" or "miss"), fired.Message);
});
Check("Alternate weapon bypasses range and chained AP costs floor at zero", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var blueprint = c.Units["terrainlab:unit:0"];
    blueprint.Level = 4;
    blueprint.Skills.Add("original:skill:10");
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    var actor = b.State.Units[0]; var target = b.State.Units[2];
    int cost = c.Weapons[actor.Weapons[1].Definition].ApCost;
    Assert(b.Apply(b.Command("skill", actor.Id, skill: "original:skill:10")).Accepted);
    actor.Weapons[0] = new() { Definition = "original:weapon:15", Ammo = 0 };
    actor.Ap = cost - 1;
    Assert(!b.Apply(b.Command("attack", actor.Id, target: target.Id, weapon: 1)).Accepted);
    actor.Ap = cost;
    Assert(b.Preview(actor, target, 0) == null);
    var result = b.Apply(b.Command("attack", actor.Id, target: target.Id, weapon: 1));
    Assert(result.Accepted && actor.Ap == 0);
    Assert(result.Events.Where(e => e.Kind == "volley" && e.Unit == actor.Id).Select(e => e.Weapon).SequenceEqual(new[] { 1, 0 }));
    Assert(actor.Weapons[0].Ammo == 0);
    b.Validate();
});
Check("Defender can choose a shield or decline counterattacking", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    c.Units["terrainlab:unit:2"].Weapons.Add("original:weapon:51");
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    var actor = b.State.Units[0]; var target = b.State.Units[2];
    int shield = b.CounterOptions(target, actor).Single(option => option.Weapon.Id == 51).Slot;
    int ap = target.Ap;
    var attack = b.Command("attack", actor.Id, target: target.Id, weapon: 1);
    string digest = b.State.Digest();
    Assert(!b.Apply(attack with { ReactionSlot = 99 }).Accepted && b.State.Digest() == digest);
    var guarded = b.Apply(attack with { ReactionSlot = shield });
    Assert(guarded.Accepted && guarded.Events.Any(e => e.Target == target.Id && e.Guarded) &&
        !guarded.Events.Any(e => e.Kind == "volley" && e.Unit == target.Id) && target.Ap == ap - 1 && target.GuardSlot == -1);
    Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
    b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    actor = b.State.Units[0]; target = b.State.Units[2];
    var declined = b.Apply(b.Command("attack", actor.Id, target: target.Id, weapon: 1) with { ReactionSlot = -1 });
    Assert(declined.Accepted && declined.Events.All(e => !e.Guarded && !(e.Kind == "volley" && e.Unit == target.Id)));
});
Check("LAN attack waits for the defending seat and applies only its choice", () =>
{
    async Task Verify()
    {
        var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
        c.Units["terrainlab:unit:2"].Weapons.Add("original:weapon:51");
        var battle = TacticalBattle.Create(c, "terrainlab:bridge", 1);
        await using var room = new TacticalRoom(battle, System.Net.IPAddress.Loopback);
        await using var first = new TacticalClient();
        await using var defender = new TacticalClient();
        await first.Connect("127.0.0.1", room.Port, c.Fingerprint);
        await defender.Connect("127.0.0.1", room.Port, c.Fingerprint);
        var actor = battle.State.Units[0];
        var target = battle.State.Units[2];
        var attack = battle.Command("attack", actor.Id, target: target.Id, weapon: 1);
        var pending = room.Local(attack);
        Assert(pending.Accepted && pending.Defense?.Team == defender.Team && battle.State.Revision == 0);
        var shield = pending.Defense!.Options.Single(option => option.Weapon.Id == 51);
        var choice = new RoomReaction(attack.Id, shield.Slot);
        Assert(!room.Local(battle.Command("end-turn")).Accepted && !room.Local(reaction: choice).Accepted);
        Assert(!(await first.Request(new("reaction", Reaction: choice))).Accepted);
        Assert((await defender.Request(new("sync"))).Defense?.AttackId == attack.Id);
        var result = await defender.Request(new("reaction", Reaction: choice));
        Assert(result.Accepted && result.Defense == null && result.State?.Revision == 1 && result.Events!.Any(e => e.Guarded));
        Assert(!(await defender.Request(new("reaction", Reaction: choice))).Accepted && room.Local().State!.Revision == 1);
        Assert(TacticalBattle.Replay(c, battle.State).State.Digest() == battle.State.Digest());
    }
    Verify().GetAwaiter().GetResult();
});
Check("Scenario victory expressions trigger after the configured round and replay", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    c.Scenarios["terrainlab:bridge"].Victory.Add(new(0, "round >= 2 && allies.alive > 0"));
    c.Validate();
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    for (int i = 0; i < 3; i++) { Assert(b.State.Winner == null); Assert(b.Apply(b.Command("end-turn")).Accepted); }
    Assert(b.State.Winner == 0 && b.State.Units.All(u => u.Hp > 0));
    Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
});
Check("Area primary can repeat at zero AP; alternate area weapon is single target", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var blueprint = c.Units["terrainlab:unit:0"];
    blueprint.Level = 4;
    blueprint.Skills.AddRange(["original:skill:1", "original:skill:10", "original:skill:7"]);
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    var actor = b.State.Units[0]; var target = b.State.Units[2]; var splash = b.State.Units[1];
    splash.X = target.X; splash.Y = target.Y + 1;
    int area = actor.Weapons.FindIndex(w => w.Definition == "terrainlab:weapon:grenade");
    foreach (var slot in target.Weapons) slot.Ammo = 0;
    Assert(b.Apply(b.Command("skill", actor.Id, skill: "original:skill:1")).Accepted);
    Assert(b.Apply(b.Command("skill", actor.Id, skill: "original:skill:7")).Accepted);
    actor.Ap = 3;
    var result = b.Apply(b.Command("attack", actor.Id, target: target.Id, weapon: area));
    Assert(result.Accepted && actor.Ap == 0 && result.Events.Count(e => e.Kind == "volley") == 2);
    Assert(result.Events.Count(e => (e.Kind is "hit" or "miss") && e.Target == splash.Id) == 4);
    b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    actor = b.State.Units[0]; target = b.State.Units[2]; splash = b.State.Units[1];
    splash.X = target.X; splash.Y = target.Y + 1;
    Assert(b.Apply(b.Command("reorder-weapon", actor.Id, x: 0, weapon: area)).Accepted);
    int main = actor.Weapons.FindIndex(w => w.Definition == "original:weapon:5");
    foreach (var slot in target.Weapons) slot.Ammo = 0;
    Assert(b.Apply(b.Command("skill", actor.Id, skill: "original:skill:10")).Accepted);
    actor.Ap = c.Weapons[actor.Weapons[main].Definition].ApCost;
    result = b.Apply(b.Command("attack", actor.Id, target: target.Id, weapon: main));
    Assert(result.Accepted && actor.Ap == 0 && result.Events.Any(e => e.Kind == "volley" && e.Weapon == 0));
    Assert(result.Events.All(e => e.Target != splash.Id) && splash.Hp == b.Blueprint(splash).Hp);
});
Check("Reordering after acting and outside owner turn preserves weapon state and replay", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    var actor = b.State.Units[0];
    var weapon = actor.Weapons[0]; int ap = actor.Ap;
    Assert(b.Apply(b.Command("wait", actor.Id)).Accepted && actor.Acted && b.Apply(b.Command("end-turn")).Accepted);
    string before = b.State.Digest();
    Assert(!b.Apply(b.Command("reorder-weapon", actor.Id, x: 1, weapon: 0)).Accepted && before == b.State.Digest());
    Assert(b.Apply(b.Command("reorder-weapon", actor.Id, x: 1, weapon: 0) with { Team = actor.Team }).Accepted);
    Assert(ReferenceEquals(weapon, actor.Weapons[1]) && actor.Ap == ap && !actor.Acted && b.State.Team != actor.Team);
    Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
});
Check("Audit completeness of the existing catalog, maps and deployment imports", () =>
{
    var raw = LegacyResources.ReadJar(Path.Combine(repo, "prototype", "\u88c5\u7532\u7279\u6218\u961f.jar"));
    var source = LegacyCatalog.Read(raw["fe"].Data);
    string folder = Path.Combine(project, "content");
    var stored = JsonSerializer.Deserialize<LegacyCatalog>(File.ReadAllText(Path.Combine(folder, "catalog.json")))!;
    stored.Source = source.Source;
    Assert(JsonSerializer.Serialize(stored) == JsonSerializer.Serialize(source), "Catalog import differs from the parsed source tables");
    var maps = raw.Keys.Where(key => key.Length > 1 && key[0] == 'm' && key[1..].All(char.IsAsciiDigit)).ToArray();
    foreach (string id in maps) Assert(File.Exists(Path.Combine(folder, "maps", "original-" + id + ".json")), "Missing map " + id);
    var deployments = raw.Keys.Where(key => key.Length > 1 && key[0] == 'p' && key[1..].All(char.IsAsciiDigit)).ToArray();
    int deployed = 0;
    foreach (string id in deployments)
    {
        var fromSource = LegacyDeployment.Read(raw[id].Data);
        var imported = JsonSerializer.Deserialize<List<Deployment>>(File.ReadAllText(Path.Combine(folder, "deployments", id + ".json")))!;
        Assert(JsonSerializer.Serialize(fromSource) == JsonSerializer.Serialize(imported), "Deployment changed: " + id);
        deployed += imported.Count;
    }
    Assert(registry.Skills.Count == source.Skills.Count + 3 && source.Skills.All(s => registry.Skills["original:skill:" + s.Id].Name == s.Name));
    foreach (var weapon in source.Weapons)
    {
        string id = "original:weapon:" + weapon.Id;
        Assert(registry.Weapons[id].Name == weapon.Name, $"Weapon display name differs from primary FE for {id}: {weapon.Name}");
        if (weapon.Combat != null && weapon.HasFlag(1))
            Assert(registry.AlternateWeapon(id) == $"original:weapon:{weapon.Id + 1}", "Wrong alternate mode for " + weapon.Name);
    }
    Console.WriteLine($"AUDIT: {source.Characters.Count} characters, {source.Machines.Count} machines, {source.Skills.Count} skills, {source.Weapons.Count(w => w.Item == null)} weapons/shields, {source.Weapons.Count(w => w.Item != null)} items, {maps.Length} maps, {deployed} deployment records, {source.UnreadTrailer.Length} unknown FE bytes");
});
Check("Zero movement displays only the origin even on free terrain", () =>
{
    var zeroCost = new TerrainDefinition(90, [0, 0, 0, 0, 0, 0, 0, 0, 0]);
    void MakeFree(MapDocument map)
    {
        map.Terrain.Types.Add(zeroCost);
        for (int i = 0; i < map.Width * map.Height; i++) map.Terrain.Overrides[i] = zeroCost.Id;
    }
    var sandbox = Battle.Create(MapDocument.Create(5, 5));
    MakeFree(sandbox.Map);
    var unit = sandbox.Units[0];
    Assert(sandbox.Reachable(unit).ContainsKey(sandbox.Map.Index(unit.X, unit.Y + 1)));
    unit.Move = 0;
    Assert(sandbox.Reachable(unit).Keys.SequenceEqual([sandbox.Map.Index(unit.X, unit.Y)]));
    sandbox.MoveTo(unit, unit.X, unit.Y + 1);
    Assert(!unit.Moved && unit.Y == 0);

    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(c, "terrainlab:bridge");
    MakeFree(b.State.Map);
    var actor = b.State.Units[0];
    Assert(b.Reachable(actor).ContainsKey(b.State.Map.Index(actor.X + 1, actor.Y)));
    b.Blueprint(actor).Stats[2] = 0;
    Assert(b.Reachable(actor).Keys.SequenceEqual([b.State.Map.Index(actor.X, actor.Y)]));
    Assert(!b.Apply(b.Command("move", actor.Id, actor.X + 1, actor.Y)).Accepted);
});
Check("Legacy feedback offsets bounce and hold using integer frame updates", () =>
{
    var frames = LegacyFloatMotion.Build(-4, 1);
    int[] reference = [0, -4, -7, -9, -10, -10, -9, -7, -4];
    Assert(frames.Take(reference.Length).Select(frame => frame.Y).SequenceEqual(reference));
    Assert(frames.Count == reference.Length + 7 && frames[8] == new FloatFrame(8, -4));
    Assert(frames.Skip(8).All(frame => frame == frames[8]) && LegacyFloatMotion.TickMilliseconds == 65);
    var bounce = LegacyFloatMotion.Build(-3, 0);
    Assert(bounce.Take(11).Select(frame => frame.Y).SequenceEqual([0, -3, -5, -6, -6, -5, -3, 0, -1, -1, 0]));
    Assert(bounce.Count == 18 && bounce.Skip(10).All(frame => frame == new FloatFrame(0, 0)));
});
Check("Attack menu counts only reachable hostile targets, including splash", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    var actor = b.State.Units[0]; var enemy = b.State.Units[2];
    Assert(b.AttackMenuFailure(actor, 0) != null && b.AttackMenuFailure(actor, 1) == null);
    var grenade = actor.Weapons.FindIndex(slot => slot.Definition == "terrainlab:weapon:grenade");
    enemy.X = 8;
    Assert(!b.CanAimAt(actor, grenade, enemy.X, enemy.Y));
    Assert(b.AttackMenuFailure(actor, grenade) == null, "A target reachable only by splash was not counted");
    enemy.Hp = 0;
    Assert(b.AttackMenuFailure(actor, grenade) == null);
    var empty = b.WeaponRange(actor, grenade).Select(cell => (X: cell % b.State.Map.Width, Y: cell / b.State.Map.Width))
        .First(p => b.ImpactCells(actor, grenade, p.X, p.Y).All(cell => b.At(cell % b.State.Map.Width, cell / b.State.Map.Width) == null));
    var simulation = new TacticalBattle(c, b.State);
    var fired = simulation.Apply(simulation.Command("attack", actor.Id, empty.X, empty.Y, weapon: grenade));
    Assert(fired.Accepted && fired.Events.Any(e => e.Kind == "volley") && simulation.State.Units[0].Acted);
    actor.Weapons[grenade].Ammo = 0;
    Assert(b.AttackMenuFailure(actor, grenade) == "弹药用尽");
});
Check("Host auto advance checks readiness and revision for another team", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    var room = new TacticalRoom(b, System.Net.IPAddress.Loopback);
    try
    {
        Assert(room.AdvanceCompletedTurn(0) == null);
        Assert(room.Local(b.Command("end-turn")).Accepted && b.State.Team == 1);
        var enemy = b.State.Units.First(u => u.Team == 1);
        Assert(b.Apply(b.Command("wait", enemy.Id)).Accepted && b.CanAutoAdvance);
        Assert(room.AdvanceCompletedTurn(b.State.Revision - 1) == null);
        var reply = room.AdvanceCompletedTurn(b.State.Revision);
        Assert(reply is { Accepted: true } && reply.State!.Team == 2);
        Assert(room.AdvanceCompletedTurn(b.State.Revision) == null);
        Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
    }
    finally { room.DisposeAsync().AsTask().GetAwaiter().GetResult(); }
});
Check("Original campaign scripts decode completely and dialogue runs stay scoped", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    string directory = Path.Combine(project, "content", "events");
    var scripts = Directory.GetFiles(directory, "*.json").Select(file => JsonSerializer.Deserialize<LegacySceneScript>(File.ReadAllText(file))!).ToList();
    Assert(scripts.Count == 17 && scripts.Sum(script => script.Groups.SelectMany(group => group).Sum(thread => thread.Count)) == 1053);
    var campaign = c.Campaigns["original:campaign"];
    Assert(campaign.Opening.Count >= 4 && campaign.Stages.Count == 10 && campaign.Ending.Count == 2);
    Assert(!TacticalBattle.Create(c, campaign.Stages[0]).OpeningMessages().Any());
    var save = CampaignSave.Create(c, campaign);
    var game = TacticalBattle.Create(c, campaign.Stages[0], 1, BattleMode.Campaign, save.Roster);
    Assert(game.OpeningMessages().Count() > 2 && game.State.FiredSceneEvents.Contains("opening-dialogue"));
    Assert(game.OpeningPresentation.Any(e => e.Kind == "scene-strike") &&
        game.OpeningPresentation.Any(e => e.Kind == "scene-motion") && game.OpeningPresentation.Any(e => e.Kind == "scene-effect"));
    Assert(TacticalBattle.Replay(c, game.State).State.Digest() == game.State.Digest());
});
Check("Campaign snapshot owns points, optional units and consumable amounts", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var campaign = c.Campaigns["original:campaign"];
    var save = CampaignSave.Create(c, campaign);
    var actor = c.Units[c.Scenarios[campaign.Stages[0]].Spawns.First(spawn => spawn.Team == 0).Blueprint];
    var progress = save.Roster[CampaignSave.CharacterKey(actor)];
    Assert(!progress.Allocate(actor, 6));
    Assert(progress.GainExperience(100) && progress.Level == 2 && progress.Points == 5);
    Assert(!progress.Allocate(actor, 2) && progress.Allocate(actor, 6) && progress.Points == 4);
    progress.Equipment = ["original:weapon:55"]; progress.ConsumableCounts = [1];
    save.StoryHistory.AddRange(campaign.OpeningDialogue!.Take(2));
    save.Roster.Remove(save.Roster.Keys.First(key => key != CampaignSave.CharacterKey(actor)));
    string path = Path.Combine(scratch, "campaign.json"); save.Save(c, path);
    var loaded = CampaignSave.Load(c, path);
    Assert(loaded.StoryHistory.SequenceEqual(save.StoryHistory));
    var game = TacticalBattle.Create(c, campaign.Stages[0], 7, BattleMode.Campaign, loaded.Roster);
    var deployed = game.State.Units.First(u => u.Blueprint == actor.Id);
    Assert(game.Stat(deployed, 6) == actor.Stats[6] + 1 && game.UnitLevel(deployed) == 2 && deployed.Weapons[0].Ammo == 1);
    Assert(game.State.Units.Count(u => u.Team == 0 && !u.Temporary) == loaded.Roster.Count &&
        game.State.Units.Count(u => u.Temporary) == 2 && actor.Weapons[0] != deployed.Weapons[0].Definition);
    Assert(TacticalBattle.Replay(c, game.State).State.Digest() == game.State.Digest());
});
Check("Shared, free and campaign scene triggers fire once and replay atomically", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var scenario = c.Scenarios["terrainlab:bridge"];
    scenario.Events.Add(new() { Id = "shared-gate", Trigger = "move", Condition = "event.team == 0 && event.x == 2 && event.y == 2", Effects = [new("set-blocked", X: 3, Y: 2, Blocked: true)] });
    scenario.Events.Add(new() { Id = "free-only", Scope = "free", Effects = [new("message", "free")] });
    scenario.Events.Add(new() { Id = "campaign-only", Scope = "campaign", Effects = [new("message", "campaign")] });
    c.Validate();
    foreach (var mode in new[] { BattleMode.Free, BattleMode.Campaign })
    {
        var b = TacticalBattle.Create(c, scenario.Id, 1, mode);
        Assert(b.OpeningMessages().SequenceEqual([mode == BattleMode.Free ? "free" : "campaign"]));
        var actor = b.State.Units[0];
        string before = b.State.Digest();
        Assert(!b.Apply(b.Command("attack", actor.Id, target: "bad") with { IncludesMove = true, MoveX = 2, MoveY = 2 }).Accepted && b.State.Digest() == before);
        Assert(b.Apply(b.Command("wait", actor.Id) with { IncludesMove = true, MoveX = 2, MoveY = 2 }).Accepted);
        Assert(b.State.Map.Blocked[b.State.Map.Index(3, 2)] && b.State.FiredSceneEvents.Count(id => id == "shared-gate") == 1);
        Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
    }
});
Check("Original HP and AP supplies reject a full relevant resource", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    var actor = b.State.Units[0]; actor.Ap--;
    Assert(b.ActionFailure(actor, "item", 2) != null && !b.Apply(b.Command("item", actor.Id, weapon: 2)).Accepted);
    actor.Hp -= 100;
    Assert(b.Apply(b.Command("item", actor.Id, weapon: 2)).Accepted && actor.Hp == b.Blueprint(actor).Hp);
    b = TacticalBattle.Create(c, "terrainlab:bridge", 1); actor = b.State.Units[0]; actor.Hp--;
    actor.Weapons.Add(new WeaponState { Definition = "original:weapon:58", Ammo = 5 });
    int supply = actor.Weapons.Count - 1;
    Assert(!b.Apply(b.Command("item", actor.Id, weapon: supply)).Accepted);
    actor.Ap -= 4;
    Assert(b.Apply(b.Command("item", actor.Id, weapon: supply)).Accepted && actor.Ap == b.MaxAp(actor));
});
Check("Campaign weapon hits award a level and points through replay", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var s = c.Scenarios["terrainlab:bridge"];
    var key = CampaignSave.CharacterKey(c.Units[s.Spawns[0].Blueprint]);
    var roster = new Dictionary<string, CharacterProgress> { [key] = new() { Experience = 99 } };
    var battle = TacticalBattle.Create(c, s.Id, 1, BattleMode.Campaign, roster);
    var actor = battle.State.Units[0]; var enemy = battle.At(5, 2)!;
    var result = battle.Apply(battle.Command("attack", actor.Id, target: enemy.Id, weapon: 1));
    Assert(result.Accepted && actor.Progress is { Level: 2, Points: 5 } && result.Events.Any(e => e.Kind == "level"));
    Assert(battle.Apply(battle.Command("allocate", actor.Id) with { Allocation = [0, 5, 0, 0] }).Accepted);
    Assert(actor.Progress is { Points: 0 } && actor.Progress.Allocated[1] == 5);
    Assert(roster[key].Level == 1 && TacticalBattle.Replay(c, battle.State).State.Digest() == battle.State.Digest());
});
Check("Fourth repair selects an ally within three and heals only allies within two of that target", () =>
{
    var b = TacticalBattle.Create(registry, "original:m0", mode: BattleMode.Campaign);
    var friends = b.State.Units.Where(u => u.Team == 0).ToArray();
    var medic = friends.Single(u => b.Blueprint(u).Sprite == "101");
    var others = friends.Where(u => u != medic).ToArray();
    var enemy = b.State.Units.First(u => u.Team != 0);
    medic.X = 3; medic.Y = 4; others[0].X = 6; others[0].Y = 4;
    others[1].X = 7; others[1].Y = 5; enemy.X = 6; enemy.Y = 5;
    foreach (var unit in friends) { unit.Progress!.HpOverride = 3000; unit.Hp = 400; }
    enemy.Hp = 100;
    medic.Progress!.Skills = ["original:skill:48"];
    int ap = medic.Ap;
    CommandResult Cast(TacticalUnit center) => b.Apply(b.Command("skill", medic.Id, target: center.Id, skill: "original:skill:48"));
    Assert(!Cast(others[1]).Accepted && !Cast(enemy).Accepted && medic.Ap == ap);
    var cast = Cast(others[0]);
    Assert(cast.Accepted && !medic.Acted && medic.Ap == ap - 5 && medic.Hp == 400 && others[0].Hp == 2000);
    Assert(others[1].Hp == 2000 && enemy.Hp == 100 && cast.Events.Count(e => e.Kind == "heal") == 2);
    others[0].Hp = b.MaxHp(others[0]);
    var full = Cast(others[0]);
    Assert(full.Accepted && full.Events.Any(e => e.Kind == "heal" && e.Target == others[0].Id && e.Value == 0) &&
        full.Events.Any(e => e.Kind == "experience" && e.Unit == others[0].Id && e.Value == 1));
    Assert(Cast(medic).Accepted && medic.Hp == 2000);
    Assert(Enumerable.Range(36, 3).All(n => registry.Skills[$"original:skill:{n}"].Rule!.EndsAction));
});
Check("Autopilot brings two wounded pilots into the same repair before attacking", () =>
{
    var b = TacticalBattle.Create(registry, "original:m0", mode: BattleMode.Campaign);
    var friends = b.State.Units.Where(u => u.Team == 0).ToArray();
    var medic = friends.Single(u => b.Blueprint(u).Sprite == "101");
    var patients = friends.Where(u => u != medic && !u.Temporary).Take(2).ToArray();
    foreach (var other in friends.Where(u => u != medic && !patients.Contains(u))) other.Dormant = true;
    medic.X = 4; medic.Y = 4; medic.Progress!.Skills = ["original:skill:48"];
    patients[0].X = 8; patients[0].Y = 4; patients[1].X = 9; patients[1].Y = 4;
    foreach (var ally in patients) { ally.Hp = b.MaxHp(ally) * 2 / 5; ally.Acted = true; }
    foreach (var enemy in b.State.Units.Where(u => b.Hostile(medic, u))) enemy.Weapons.Clear();
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    var move = ai.Plan(b);
    Assert(move.Kind == "move" && move.Unit == medic.Id && b.Apply(move).Accepted, $"Expected rescue move: {move}");
    var repair = ai.Plan(b);
    var result = b.Apply(repair);
    Assert(repair.Skill == "original:skill:48" && result.Accepted && patients.All(u => u.Hp == b.MaxHp(u)),
        $"After {move.X},{move.Y}: {repair} / {result.Message} / {string.Join(",", patients.Select(u => u.Hp + "/" + b.MaxHp(u)))}");
});
Check("Autopilot moves a patient before a stationary medic casts group repair", () =>
{
    var b = TacticalBattle.Create(registry, "original:m0", mode: BattleMode.Campaign);
    var party = b.State.Units.Where(u => u.Team == 0 && !u.Temporary).ToArray();
    var medic = party.Single(u => b.Blueprint(u).Sprite == "101");
    var patients = party.Where(u => u != medic).Take(2).ToArray();
    foreach (var other in b.State.Units.Where(u => !party.Contains(u)))
        if (other.Team == 0) other.Dormant = true; else other.Weapons.Clear();
    medic.X = 4; medic.Y = 4; medic.Moved = true; medic.Progress!.Skills = ["original:skill:48"];
    patients[0].X = 4; patients[0].Y = 5; patients[0].Acted = true;
    patients[1].X = 8; patients[1].Y = 4;
    foreach (var p in patients) { p.Hp = b.MaxHp(p) / 2; p.Progress!.Skills = []; }
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    var move = ai.Plan(b);
    Assert(move.Kind == "move" && move.Unit == patients[1].Id && b.Apply(move).Accepted, move.ToString());
    var cast = ai.Plan(b);
    Assert(cast.Skill == "original:skill:48" && b.Apply(cast).Accepted && patients.All(p => p.Hp == b.MaxHp(p)), cast.ToString());
});
Check("Autopilot vacates an occupied firing position then takes the shot", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(c, "original:m0", mode: BattleMode.Campaign);
    var shooter = b.State.Units.First(u => u.Team == 0 && !u.Temporary && u.Weapons.Any(w => c.Weapons[w.Definition].Type < 9));
    var blocker = b.State.Units.First(u => u.Team == 0 && u != shooter && !u.Temporary);
    var enemy = b.State.Units.First(u => b.Hostile(shooter, u));
    foreach (var other in b.State.Units.Where(u => u != shooter && u != blocker && u != enemy)) other.Dormant = true;
    shooter.X = 4; shooter.Y = 4;
    var firingCell = b.Reachable(shooter).First(p => p.Value.Steps == 1 && p.Key % b.State.Map.Width < b.State.Map.Width - 2);
    int firingX = firingCell.Key % b.State.Map.Width, firingY = firingCell.Key / b.State.Map.Width;
    blocker.X = firingX; blocker.Y = firingY; enemy.X = firingX + 2; enemy.Y = firingY;
    shooter.Progress!.Skills = []; blocker.Progress!.Skills = []; enemy.Weapons.Clear(); blocker.Weapons.Clear();
    var gun = shooter.Weapons.First(w => c.Weapons[w.Definition].Type < 9);
    shooter.Weapons = [gun]; shooter.FreeFireAfterMove = true; enemy.Hp = 1;
    c.Weapons[gun.Definition] = c.Weapons[gun.Definition] with { Pattern = new WeaponPattern { Range = [new(2, 0)] } };
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    var yield = ai.Plan(b);
    Assert(yield.Kind == "move" && yield.Unit == blocker.Id && b.Apply(yield).Accepted, yield.ToString());
    var occupy = ai.Plan(b);
    Assert(occupy.Kind == "move" && occupy.Unit == shooter.Id && occupy.X == firingX && occupy.Y == firingY && b.Apply(occupy).Accepted, occupy.ToString());
    var fire = ai.Plan(b);
    Assert(fire.Kind == "attack" && fire.Unit == shooter.Id && fire.Target == enemy.Id && b.Apply(fire).Accepted, fire.ToString());
});
Check("At exactly seventy percent HP an available repair precedes a finishing shot", () =>
{
    var b = TacticalBattle.Create(registry, "original:m0", mode: BattleMode.Campaign);
    var medic = b.State.Units.Single(u => b.Blueprint(u).Sprite == "101");
    var patient = b.State.Units.First(u => u.Team == 0 && u != medic);
    var foe = b.State.Units.First(u => b.Hostile(medic, u));
    foreach (var u in b.State.Units.Where(u => u != medic && u != patient && u != foe)) u.Dormant = true;
    patient.Hp = b.MaxHp(patient) * 7 / 10; patient.X = medic.X + 1; patient.Y = medic.Y;
    foe.Hp = 1; foe.X = medic.X; foe.Y = medic.Y + 1; foe.Weapons.Clear();
    medic.Progress!.Skills = ["original:skill:36"]; patient.Acted = true;
    var action = new TacticalAi(AiDifficulty.Hard, trainParty: true).Plan(b);
    Assert(action.Kind == "skill" && action.Target == patient.Id && b.Apply(action).Accepted);
});
Check("Autopilot travels across turns to restore the last HP before skill training", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var roster = CampaignSave.Create(content, content.Campaigns["original:campaign"]).Roster;
    var b = TacticalBattle.Create(content, "practice8:training-range", mode: BattleMode.Practice, roster: roster);
    var medic = b.State.Units.Single(u => b.Blueprint(u).Sprite == "101");
    var patient = b.State.Units.First(u => u.Team == 0 && u != medic);
    foreach (var unit in b.State.Units.Where(u => u != medic && u != patient)) unit.Dormant = true;
    medic.X = 1; medic.Y = 2; patient.X = 8; patient.Y = 2;
    medic.Progress!.Skills = ["original:skill:39", "original:skill:48"];
    medic.Progress.StatOverrides = new int?[11]; medic.Progress.StatOverrides[2] = 2;
    patient.Progress!.StatOverrides = new int?[11]; patient.Progress.StatOverrides[2] = 0;
    patient.Weapons.Clear(); medic.Weapons.Clear(); patient.Progress.Skills = [];
    patient.Hp = b.MaxHp(patient) - 1;
    b.State.ObjectiveWinner = b.State.Alliances[medic.Team]; b.State.CollectingAfterVictory = true;
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    int moves = 0;
    for (int i = 0; patient.Hp < b.MaxHp(patient) && i < 40; i++)
    {
        var cmd = ai.Plan(b);
        Assert(cmd.Kind != "skill" || cmd.Skill == "original:skill:48", "Repair must precede XP-only skills.");
        Assert(b.Apply(cmd).Accepted);
        if (cmd.Kind == "move") moves++;
    }
    Assert(patient.Hp == b.MaxHp(patient) && moves >= 2, $"Expected multi-turn repair, moves {moves}, HP {patient.Hp}, actions {string.Join(",", b.State.Journal.Select(c => c.Kind + c.Skill))}");
});
Check("Idle autopilot trains several skills before spending its action", () =>
{
    var b = TacticalBattle.Create(registry, "original:m0", mode: BattleMode.Campaign);
    var medic = b.State.Units.Single(u => b.Blueprint(u).Sprite == "101");
    foreach (var unit in b.State.Units.Where(u => u != medic))
        if (b.Hostile(medic, unit)) unit.Hp = 0; else unit.Acted = true;
    b.State.ObjectiveWinner = b.State.Alliances[medic.Team];
    b.State.CollectingAfterVictory = true;
    b.State.CollectedPickups.AddRange(b.State.FieldPickups.Select(p => p.Id));
    medic.Progress!.Skills = ["original:skill:36", "original:skill:48", "original:skill:39"];
    medic.Progress.StatOverrides = new int?[11];
    medic.Progress.StatOverrides[9] = 60;
    medic.Ap = 60;
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    var used = new HashSet<string>();
    for (int cast = 0; cast < 3; cast++)
    {
        var command = ai.Plan(b);
        Assert(command.Kind == "skill" && command.Unit == medic.Id && used.Add(command.Skill));
        Assert(b.Apply(command).Accepted && medic.Acted == (cast == 2));
    }
    Assert(b.State.Journal.Last().Skill == "original:skill:36");
});
Check("Autopilot weighs finishing a target against repair action cost and next-turn AP", () =>
{
    var b = TacticalBattle.Create(registry, "original:m0", mode: BattleMode.Campaign);
    var medic = b.State.Units.Single(u => b.Blueprint(u).Sprite == "101");
    foreach (var u in b.State.Units.Where(u => u.Team == 0 && u != medic)) u.Acted = true;
    var enemy = b.State.Units.First(u => u.Team != 0);
    foreach (var u in b.State.Units.Where(u => u.Team != 0)) { u.Weapons.Clear(); u.Dormant = u != enemy; }
    enemy.X = medic.X + 1; enemy.Y = medic.Y; enemy.Hp = 1;
    medic.Hp--;
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    Assert(ai.Plan(b).Kind == "attack", "End-action repair should not sacrifice a finishing shot for a scratch.");
    medic.Progress!.Skills = ["original:skill:48"];
    Assert(ai.Plan(b).Skill == "original:skill:48", "Free-action repair should allow the finishing shot as well.");
    int firingCost = b.Weapon(medic, 0).ApCost;
    medic.Ap = firingCost;
    Assert(ai.Plan(b).Kind == "attack", "Keep enough AP to finish the target.");
    enemy.Hp = b.MaxHp(enemy); medic.Progress.Skills = ["original:skill:36"];
    medic.Weapons.Clear(); medic.Ap = 5;
    medic.Progress.StatOverrides = new int?[11]; medic.Progress.StatOverrides[10] = 0;
    Assert(ai.Plan(b).Kind != "skill", "Keep next-turn repair AP when a scratch can wait.");
    medic.Progress.StatOverrides[10] = 8;
    Assert(ai.Plan(b).Kind == "skill", "Spend AP on training when next turn replenishes it.");
});
Check("Autopilot recognizes combined enemy fire, including an enemy that must move first", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var roster = CampaignSave.Create(c, c.Campaigns["original:campaign"]).Roster;
    var b = TacticalBattle.Create(c, "practice8:training-range", mode: BattleMode.Practice, roster: roster);
    var medic = b.State.Units.Single(u => b.Blueprint(u).Sprite == "101");
    var ally = b.State.Units.First(u => u.Team == 0 && u != medic);
    foreach (var u in b.State.Units.Where(u => u.Team == 0 && u != medic))
    {
        u.Acted = true;
        if (u != ally) { u.X = 1; u.Y = 0; }
    }
    medic.X = 2; medic.Y = 5; ally.X = 4; ally.Y = 5; ally.Weapons.Clear();
    var foes = b.State.Units.Where(u => u.Team != 0).Take(2).ToArray();
    foreach (var u in foes)
    {
        u.FreeWeapons = true; u.Weapons.Add(new() { Definition = "original:weapon:0", Ammo = -1, DamageUpgrade = 20, AccuracyUpgrade = 20 });
    }
    foes[0].X = 4; foes[0].Y = 4;
    foes[1].X = 6; foes[1].Y = 5; c.Units[foes[1].Blueprint].Stats[2] = 1;
    var dummy = b.State.Units.Where(u => u.Team != 0).Skip(2).First();
    dummy.X = 2; dummy.Y = 4; dummy.Hp = 1;
    var hit = b.Preview(foes[0], ally, 0)!;
    int damage = (int)(hit.Damage * (hit.Accuracy / 100.0) * (1 + hit.Critical / 200.0));
    ally.Hp = Math.Max(2, damage * 3 / 2);
    ally.Progress!.HpOverride = ally.Hp + 250;
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    foes[1].Weapons[0].Ammo = 0;
    Assert(ai.Plan(b).Skill == "original:skill:36", "Prepare a repair when even one attacker can take the ally below 70%.");
    foes[1].Weapons[0].Ammo = -1;
    string digest = b.State.Digest();
    var response = ai.Plan(b);
    Assert(response is { Kind: "skill", Skill: "original:skill:36" } && response.Target == ally.Id,
        $"Two enemies can concentrate lethal fire after moving; repair the ally (HP {ally.Hp}, predicted response {response}).");
    Assert(b.State.Digest() == digest, "A forecast must not advance the real RNG or modify the battle.");
    int AfterEnemyTurn(TacticalCommand? action)
    {
        var copy = new TacticalBattle(c, b.State);
        if (action != null) Assert(copy.Apply(action).Accepted);
        Assert(copy.Apply(copy.Command("end-turn")).Accepted);
        var opponent = new TacticalAi(AiDifficulty.Normal);
        while (copy.State.Team != 0 && copy.State.Winner == null) Assert(copy.Apply(opponent.Plan(copy)).Accepted);
        return copy.State.Units.Single(u => u.Id == ally.Id).Hp;
    }
    Assert(AfterEnemyTurn(null) == 0 && AfterEnemyTurn(response) > 0, "Repair must actually prevent the projected loss.");
    medic.Progress!.Skills = ["original:skill:48"];
    medic.Ap = b.MaxAp(medic);
    var repair = ai.Plan(b);
    Assert(repair.Skill == "original:skill:48" && b.Apply(repair).Accepted && !medic.Acted && ally.Hp == b.MaxHp(ally));
    Assert(medic.Weapons.Select((w, i) => b.Preview(medic, dummy, i)).Any(p => p != null), "A finishing shot must still be available.");
    var followup = ai.Plan(b);
    Assert(followup.Kind == "attack" && followup.Unit == medic.Id && b.Apply(followup).Accepted,
        $"Repair IV must leave the medic free to attack even while a full-health ally is threatened: {followup}");

});
Check("Untimed autopilot moves a unit without counterfire behind a battle-ready teammate", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var roster = CampaignSave.Create(content, content.Campaigns["original:campaign"]).Roster;
    var b = TacticalBattle.Create(content, "practice8:training-range", mode: BattleMode.Practice, roster: roster);
    var allies = b.State.Units.Where(u => u.Team == 0).ToArray();
    var guard = allies.Single(u => b.Blueprint(u).Sprite == "100");
    var support = allies.Single(u => b.Blueprint(u).Sprite == "101");
    foreach (var ally in allies) { ally.Acted = ally != support; ally.X = 1; ally.Y = 0; }
    guard.X = 3; guard.Y = 5;
    support.X = 4; support.Y = 5; support.Weapons.Clear();
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    string before = b.State.Digest();
    var move = ai.Plan(b);
    Assert(b.State.Digest() == before && move.Kind == "move" && move.Unit == support.Id && b.Apply(move).Accepted);
    int Distance(TacticalUnit unit) => b.State.Units.Where(e => b.Hostile(unit, e)).Min(e => Math.Abs(e.X - unit.X) + Math.Abs(e.Y - unit.Y));
    Assert(Distance(support) > Distance(guard), $"Support at ({support.X}, {support.Y}) must stay behind the guard.");
});
Check("Easy and normal AI use repair but do not activate offensive skills", () =>
{
    foreach (var difficulty in new[] { AiDifficulty.Easy, AiDifficulty.Normal })
    {
        var b = TacticalBattle.Create(registry, "original:m0", mode: BattleMode.Campaign);
        var medic = b.State.Units.Single(u => b.Blueprint(u).Sprite == "101");
        foreach (var ally in b.State.Units.Where(u => u.Team == medic.Team && u != medic)) ally.Acted = true;
        medic.Progress!.Skills = ["original:skill:36", "original:skill:3"];
        var enemy = b.State.Units.First(u => u.Team != medic.Team);
        enemy.X = medic.X + 1; enemy.Y = medic.Y;
        var ai = new TacticalAi(difficulty);
        Assert(ai.Plan(b).Kind == "attack");
        medic.Hp--;
        Assert(ai.Plan(b).Kind == "item", "The original AI can use its own recovery item.");
        medic.Weapons.RemoveAll(w => b.Content.Weapons[w.Definition].Item != null);
        Assert(ai.Plan(b).Kind == "attack", "An isolated wounded medic must not cast repair on itself.");
        var friend = b.State.Units.First(u => u != medic && u.Team == medic.Team);
        friend.X = medic.X; friend.Y = medic.Y + 1; friend.Hp--;
        Assert(ai.Plan(b) is { Skill: "original:skill:36" } repair && repair.Target == friend.Id);
        medic.Progress.Skills = ["original:skill:48"];
        friend.Hp = b.MaxHp(friend);
        Assert(ai.Plan(b).Kind == "attack");
        friend.Hp--;
        var group = ai.Plan(b);
        Assert(group.Skill == "original:skill:48" && b.Apply(group).Accepted && medic.Hp == b.MaxHp(medic) && friend.Hp == b.MaxHp(friend));
    }
});
Check("Hard AI repairs allies and itself before attacking, and reloads before moving", () =>
{
    var b = TacticalBattle.Create(registry, "original:m0");
    var ai = new TacticalAi(AiDifficulty.Hard);
    var medic = b.State.Units.Single(u => b.Blueprint(u).Sprite == "101");
    var ally = b.State.Units.First(u => u.Team == medic.Team && u != medic);
    ally.X = medic.X + 1; ally.Y = medic.Y; ally.Hp -= 280;
    var heal = ai.Plan(b);
    Assert(heal.Kind == "skill" && heal.Skill == "original:skill:36" && heal.Target == ally.Id && b.Apply(heal).Accepted, $"Unexpected repair plan {heal}");
    Assert(medic.Acted);
    medic.Acted = false; medic.Hp = 1; medic.Ap = b.MaxAp(medic);
    heal = ai.Plan(b);
    Assert(heal.Kind == "skill" && heal.Target == medic.Id && b.Apply(heal).Accepted);
    foreach (var unit in b.State.Units.Where(u => u.Team == medic.Team)) { unit.Hp = b.MaxHp(unit); unit.Acted = unit != ally; }
    ally.Ap = b.MaxAp(ally);
    foreach (var slot in ally.Weapons)
        if (b.Content.Weapons[slot.Definition].Combat is { } combat && combat[6] > 0) slot.Ammo = 0;
    var reload = ai.Plan(b);
    Assert(reload.Kind == "reload" && reload.Unit == ally.Id && b.Apply(reload).Accepted && ally.Weapons[reload.Weapon].Ammo > 0);
});
Check("Hard AI activates a combat skill, attacks afterwards and can disrupt an enemy", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(content, "terrainlab:bridge", mode: BattleMode.Campaign);
    var actor = b.State.Units[0];
    var target = b.State.Units.First(u => b.Hostile(actor, u));
    foreach (var unit in b.State.Units.Where(u => u.Team == actor.Team && u != actor)) unit.Acted = true;
    actor.Progress!.Skills = ["original:skill:3"];
    target.X = actor.X + 1; target.Y = actor.Y;
    var ai = new TacticalAi(AiDifficulty.Hard);
    var plan = ai.Plan(b);
    Assert(plan.Kind == "skill" && plan.Skill == "original:skill:3" && b.Apply(plan).Accepted, $"Unexpected buff plan {plan}");
    plan = ai.Plan(b);
    Assert(plan.Kind == "attack" && b.Apply(plan).Accepted);
    actor.Acted = false; actor.Ap = b.MaxAp(actor); actor.Weapons.Clear();
    actor.Progress.Skills = ["original:skill:42"];
    target.Hp = b.MaxHp(target);
    plan = ai.Plan(b);
    Assert(plan.Kind == "skill" && plan.Skill == "original:skill:42" && b.Apply(plan).Accepted);
});
Check("Practice autopilot trains the lowest-level permanent pilot before veterans", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var roster = CampaignSave.Create(content, content.Campaigns["original:campaign"]).Roster;
    var battle = TacticalBattle.Create(content, "practice8:training-range", mode: BattleMode.Practice, roster: roster);
    var pilots = battle.State.Units.Where(u => u.Team == 0).ToArray();
    foreach (var pilot in pilots) pilot.Progress!.Level = 20;
    var trainee = pilots.Last();
    trainee.Progress!.Level = 2;
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    var plan = ai.Plan(battle);
    Assert(plan.Unit == trainee.Id && battle.Apply(plan).Accepted);
    trainee.Acted = true;
    plan = ai.Plan(battle);
    Assert(pilots.Any(p => p.Id == plan.Unit && p != trainee) && battle.Apply(plan).Accepted);
});
Check("Original active skill grants 15 experience in campaign through replay", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(c, "terrainlab:bridge", mode: BattleMode.Campaign);
    var actor = b.State.Units[0];
    long before = actor.Progress!.Experience;
    var skill = b.Apply(b.Command("skill", actor.Id, skill: "original:skill:39"));
    Assert(skill.Accepted && actor.Progress.Experience == before + 15 && skill.Events.Any(e => e.Kind == "experience" && e.Value == 15));
    Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
});
Check("Campaign growth exceeds the former level, points and attribute caps", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var progress = new CharacterProgress();
    progress.GainExperience(1_000_000);
    Assert(progress.Level > 100 && progress.Points > 500);
    var unit = c.Units.Values.First();
    for (int i = 0; i < 150; i++) Assert(progress.Allocate(unit, 5));
    progress.Validate(c);
    Assert(progress.Allocated[0] == 150 && progress.Experience >= CharacterProgress.LevelThreshold(progress.Level - 1));
});
Check("Campaign stock, independent upgrades and loadout deploy from the campaign save", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var campaign = c.Campaigns["original:campaign"];
    var save = CampaignSave.Create(c, campaign);
    var stock = CampaignSave.ShopStock(c);
    Assert(stock.Count > 20 && save.Money == 5000);
    var unit = c.Scenarios[campaign.Stages[0]].Spawns.Where(spawn => spawn.Team == 0).Select(spawn => c.Units[spawn.Blueprint])
        .First(u => u.Weapons.Any(id => c.Weapons[id] is { Type: < 9, Combat: not null }));
    string id = stock.First(id => c.Weapons[id] is { Item: not null, Price: <= 2500 } offer && offer.Level <= unit.Level);
    int slot = unit.Weapons.FindIndex(id => c.Weapons[id] is { Type: < 9, Combat: not null });
    int cost = CampaignSave.UpgradePrice(save.Roster[CampaignSave.CharacterKey(unit)], unit, slot, accuracy: false);
    Assert(save.Buy(c, unit, stock, id) && save.Upgrade(c, unit, slot, accuracy: false));
    Assert(save.Money == 5000 - cost - c.Weapons[id].Price);
    var b = TacticalBattle.Create(c, campaign.Stages[0], mode: BattleMode.Campaign, roster: save.Roster);
    var actor = b.State.Units.First(u => u.Blueprint == unit.Id);
    Assert(actor.Weapons[slot].DamageUpgrade == unit.Upgrade + 1 && actor.Weapons[slot].AccuracyUpgrade == unit.Upgrade);
    Assert(actor.Weapons[^1].Definition == id && actor.Weapons[^1].Ammo == c.Weapons[id].Count);
    save.Validate(c);
});
Check("Weapon batches price five consecutive levels and unrestricted warehouse equip preserves stored stats", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var save = CampaignSave.Create(c, c.Campaigns["original:campaign"]);
    var unit = c.Units["original:m0:unit:0"];
    var profile = save.Roster[CampaignSave.CharacterKey(unit)];
    const int cost = 60000;
    Assert(CampaignSave.UpgradePrice(profile, unit, 0, accuracy: false, steps: 5) == cost);
    save.Money = cost - 1;
    Assert(!save.Upgrade(c, unit, 0, accuracy: false, steps: 5) && save.Money == cost - 1);
    Assert((profile.Upgrades?[0].Damage ?? unit.Upgrade) == 0);
    save.Money = cost;
    Assert(save.Upgrade(c, unit, 0, accuracy: false, steps: 5) && save.Money == 0);
    Assert(save.Upgrade(c, unit, 0, accuracy: true, free: true, steps: 5));
    Assert(profile.Upgrades![0] == new WeaponUpgrade(5, 5) && save.Money == 0);

    var sniper = new StoredEquipment("original:weapon:63", Upgrade: new(3, 4));
    var highLevelItem = new StoredEquipment("original:weapon:57", Count: 1);
    save.Warehouse.AddRange([sniper, highLevelItem]);
    Assert(!save.Withdraw(c, unit, 0) && !save.Withdraw(c, unit, 1) && save.Warehouse.Count == 2);
    Assert(save.Withdraw(c, unit, 0, unrestricted: true) && profile.Upgrades[^1] == sniper.Upgrade);
    Assert(save.Withdraw(c, unit, 0, unrestricted: true) && profile.ConsumableCounts![^1] == 1);
    Assert(save.Warehouse.Count == 0);
    save.Validate(c);
});
Check("Local cheats restore resources, lift post-move fire restrictions and replay", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(c, "terrainlab:bridge"); var actor = b.State.Units[0];
    var fixture = b.State.Units[0].Weapons[1];
    actor.Hp -= 5; actor.Ap = 0; fixture.Ammo = 0; actor.Acted = true; actor.Moved = true;
    foreach (string cheat in new[] { "ap", "hp", "reload", "actions" })
        Assert(b.Apply(b.Command("cheat", target: cheat)).Accepted);
    Assert(actor.Ap == b.MaxAp(actor) && actor.Hp == b.Blueprint(actor).Hp && fixture.Ammo == c.Weapons[fixture.Definition].Combat![6]);
    Assert(!actor.Acted && !actor.Moved && actor.FreeFireAfterMove);
    b = TacticalBattle.Create(c, "terrainlab:bridge"); actor = b.State.Units[0];
    var hits = b.Apply(b.Command("cheat", target: "satellite"));
    Assert(hits.Accepted && hits.Events.Count(e => e.Kind == "satellite-impact") == 2 && hits.Events.Count(e => e.Kind == "hit") == 2);
    Assert(actor.Hp == b.Blueprint(actor).Hp && b.State.Units.Where(u => u.Team != 0).All(u => u.Hp == 1));
    Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
    var clean = TacticalBattle.Create(c, "terrainlab:bridge");
    var room = new TacticalRoom(clean, System.Net.IPAddress.Loopback);
    try { Assert(!room.Local(clean.Command("cheat", target: "satellite")).Accepted && clean.State.Revision == 0); }
    finally { room.DisposeAsync().AsTask().GetAwaiter().GetResult(); }
});
Check("HP cheat revives at a legal cell and awards only actual friendly recovery", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var battle = TacticalBattle.Create(c, "terrainlab:bridge", mode: BattleMode.Campaign);
    var allies = battle.State.Units.Where(u => u.Team == 0 && u.Alive).ToArray();
    var revived = allies[0];
    var occupied = battle.State.Units.First(u => u.Team != 0 && u.Alive);
    var origin = new GridOffset(occupied.X, occupied.Y);
    revived.X = origin.X; revived.Y = origin.Y; revived.Hp = 0;
    long before = revived.Progress!.Experience;
    var result = battle.Apply(battle.Command("cheat", target: "hp"));
    Assert(result.Accepted && revived.Alive && revived.Hp == battle.MaxHp(revived));
    Assert(new GridOffset(revived.X, revived.Y) != origin && battle.At(revived.X, revived.Y) == revived);
    Assert(result.Events.Single(e => e.Kind == "revive").Aim == origin);
    Assert(result.Events.Single(e => e.Kind == "experience").Unit == revived.Id && revived.Progress.Experience == before + 1);
    var repeat = battle.Apply(battle.Command("cheat", target: "hp"));
    Assert(repeat.Accepted && !repeat.Events.Any(e => e.Kind is "experience" or "revive" or "heal"));
});
Check("Enemy wipe can defer completion, advance friendly rounds and pick up equipment", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var scene = c.Scenarios["terrainlab:bridge"];
    scene.Spawns.RemoveAll(spawn => spawn.Team == 1);
    scene.Pickups.Add(new("test-supply", "original:weapon:58", 2, 2));
    c.Validate();
    var b = TacticalBattle.Create(c, scene.Id); var actor = b.State.Units[0]; var target = b.State.Units[1];
    Assert(b.Apply(b.Command("cheat", target: "satellite")).Accepted);
    Assert(b.Apply(b.Command("item", actor.Id, target.X, target.Y, weapon: 3)).Accepted);
    Assert(b.State.Winner == 0 && b.CanChooseCollection(0));
    Assert(!b.Apply(b.Command("collect-victory") with { Team = target.Team }).Accepted);
    Assert(b.Apply(b.Command("collect-victory")).Accepted && b.State.Winner == null);
    Assert(b.Apply(b.Command("end-turn")).Accepted && b.State.Team == 0 && b.State.Round == 2 && !actor.Acted);
    var pickup = b.Apply(b.Command("move", actor.Id, 2, 2));
    Assert(pickup.Accepted && pickup.Events.Any(e => e.Kind == "pickup") && b.State.CollectedPickups.Contains("test-supply") && actor.Weapons[^1].Definition == "original:weapon:58");
    Assert(b.Apply(b.Command("finish-victory")).Accepted && b.State.Winner == 0 && b.State.VictoryConfirmed);
    Assert(!b.Apply(b.Command("end-turn")).Accepted && TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
});
Check("Practice 3 chooses and reloads the stronger original rocket against an isolated target", () =>
{
    var roster = CampaignSave.Create(registry, registry.Campaigns["original:campaign"]).Roster;
    var b = TacticalBattle.Create(registry, "original:m52", mode: BattleMode.Practice, roster: roster);
    var actor = b.State.Units.First(u => u.Team == 0 && b.Blueprint(u).Sprite == "102");
    var enemy = b.State.Units.First(e => b.Hostile(actor, e));
    foreach (var u in b.State.Units.Where(u => u != actor && u != enemy)) u.Dormant = true;
    actor.X = 2; actor.Y = 2; enemy.X = 8; enemy.Y = 2;
    actor.FreeWeapons = true;
    actor.Progress!.Skills = [];
    actor.Weapons = [new() { Definition = "original:weapon:46", Ammo = 0 }, new() { Definition = "original:weapon:41", Ammo = 0 }];
    enemy.Weapons.Clear();
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    var reload = ai.Plan(b);
    Assert(reload.Kind == "reload" && reload.Weapon == 1 && b.Apply(reload).Accepted, $"Wrong reload: {reload}");
    actor.Acted = false; actor.Weapons[0].Ammo = 3;
    var shot = ai.Plan(b);
    Assert(shot.Kind == "attack" && shot.Weapon == 1 && shot.Target == enemy.Id, $"Wrong shot: {shot}");
    var neighbor = b.State.Units.First(u => u != enemy && b.Hostile(actor, u));
    neighbor.Dormant = false; neighbor.X = enemy.X; neighbor.Y = enemy.Y + 1;
    neighbor.Weapons.Clear();
    var areaShot = ai.Plan(b);
    Assert(areaShot.Kind == "attack" && areaShot.Weapon == 0, $"Expected missile against the pair: {areaShot}");
    neighbor.Dormant = true;
    actor.Moved = true;
    actor.Progress.Skills = ["original:skill:19", "original:skill:15"];
    var mobility = ai.Plan(b);
    Assert(mobility.Skill == "original:skill:15" && b.Apply(mobility).Accepted, $"Expected move-fire skill: {mobility}");
    Assert(ai.Plan(b).Kind == "attack");

});
Check("Autopilot protects a friend and uses an empty aim cell for a splash-only shot", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var unit = c.Units["terrainlab:unit:0"];
    unit.Level = 4;
    unit.Skills = ["original:skill:0"];
    unit.Weapons = ["terrainlab:weapon:grenade"];
    var b = TacticalBattle.Create(c, "terrainlab:coop", 1);
    var actor = b.State.Units[0]; var ally = b.State.Units[1]; var enemy = b.State.Units[2];
    var weapon = b.Weapon(actor, 0);
    var pattern = weapon.Pattern!;
    pattern.UseOriginalRange = false;
    pattern.Range = [new(enemy.X - actor.X, enemy.Y - actor.Y - 1)];
    pattern.RotateArea = false;
    pattern.Area = [new(0, 1), new(0, 2)];
    ally.X = enemy.X; ally.Y = enemy.Y + 1;
    ally.Acted = true;
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    var protect = ai.Plan(b);
    Assert(protect.Skill == "original:skill:0" && b.Apply(protect).Accepted);
    var attack = ai.Plan(b);
    Assert(attack.Kind == "attack" && attack.Target == "" && attack.X == enemy.X && attack.Y == enemy.Y - 1);
    var result = b.Apply(attack);
    Assert(result.Accepted && result.Events.Any(e => e.Target == enemy.Id) &&
        !result.Events.Any(e => e.Target == ally.Id && e.Kind is "hit" or "miss"));
});
Check("Autopilot sets up a safe boosted attack and a piercing shot at the middle of three enemies", () =>
{
    foreach (bool piercing in new[] { false, true })
    {
        var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
        var unit = c.Units["terrainlab:unit:0"];
        string skill = piercing ? "original:skill:18" : "original:skill:26";
        unit.Weapons = [piercing ? "original:weapon:36" : "original:weapon:63"];
        unit.Skills = [skill];
        unit.Level = 30; unit.WeaponMask = 1023;
        unit.Stats[9] = 30;
        var scene = c.Scenarios["terrainlab:bridge"];
        scene.Spawns = [new(unit.Id, 0, 1, 2), new("terrainlab:unit:1", 1, 5, 2)];
        if (piercing) scene.Spawns.AddRange([new("terrainlab:unit:1", 1, 6, 2), new("terrainlab:unit:1", 1, 7, 2)]);
        var enemy = c.Units["terrainlab:unit:1"];
        enemy.Weapons = ["original:weapon:0"]; enemy.Skills.Clear(); enemy.Hp = 10000; enemy.Stats[2] = 0;
        var b = TacticalBattle.Create(c, scene.Id, 1);
        var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
        if (piercing) Assert(!b.CanAimAt(b.State.Units[0], 0, 6, 2), "The front enemy must block the middle before piercing.");
        var setup = ai.Plan(b);
        Assert(setup.Skill == skill && b.Apply(setup).Accepted, $"Expected {skill}: {setup}");
        var attack = ai.Plan(b);
        Assert(attack.Kind == "attack", attack.ToString());
        if (piercing) Assert(attack.X == 6 && attack.Y == 2, attack.ToString());
        var result = b.Apply(attack);
        Assert(result.Accepted && result.Events.Count(e => e.Kind is "hit" or "miss") == (piercing ? 3 : 1));
    }
});
Check("Autopilot uses shield penetration against an automatic shield reaction", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var pilot = c.Units["terrainlab:unit:0"];
    pilot.Weapons = ["original:weapon:63"]; pilot.Skills = ["original:skill:22"];
    pilot.Level = 30; pilot.WeaponMask = 1023; pilot.Stats[9] = pilot.Stats[10] = 30;
    var rival = c.Units["terrainlab:unit:1"];
    rival.Weapons = ["original:weapon:54"]; rival.Skills.Clear(); rival.WeaponMask = 1023;
    rival.Level = 30; rival.Hp = 10000; rival.Stats[0] = 0; rival.Stats[9] = 30;
    var scene = c.Scenarios["terrainlab:bridge"];
    scene.Spawns = [new(pilot.Id, 0, 1, 2), new(rival.Id, 1, 5, 2)];
    var b = TacticalBattle.Create(c, scene.Id, 1);
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    var attacker = b.State.Units[0]; var defender = b.State.Units[1];
    attacker.Weapons[0].AccuracyUpgrade = 100;
    defender.Ap = b.MaxAp(defender);
    Assert(b.CounterOptions(defender, attacker).Any(o => o.Weapon.Type == 9));
    ulong random = b.State.RandomState;
    var setup = ai.Plan(b);
    Assert(defender.GuardSlot == -1 && b.State.RandomState == random && setup.Skill == "original:skill:22", setup.ToString());
    Assert(b.Apply(setup).Accepted);
    var attack = ai.Plan(b);
    Assert(attack.Kind == "attack" && b.Apply(attack).Events.Any(e => e.Kind == "hit" && e.Guarded));
});
Check("Autopilot steps into direct range instead of firing a weak empty-cell splash", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    c.Units["terrainlab:unit:0"].Weapons = ["terrainlab:weapon:grenade"];
    c.Units["terrainlab:unit:0"].Skills.Clear();
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    var actor = b.State.Units[0];
    var enemy = b.State.Units[2];
    foreach (var other in b.State.Units.Where(u => u != actor && u != enemy)) other.Dormant = true;
    enemy.Weapons.Clear();
    var pattern = b.Weapon(actor, 0).Pattern!;
    pattern.UseOriginalRange = false;
    pattern.CanFireAfterMove = true;
    pattern.Range = [new(enemy.X - actor.X - 1, enemy.Y - actor.Y)];
    pattern.Area = [new(0, 0), new(1, 0)];
    pattern.RotateArea = false;
    pattern.SplashDamage = "splash.primary * damage + 1";
    var ai = new TacticalAi(AiDifficulty.Hard, trainParty: true);
    var move = ai.Plan(b);
    Assert(move.Kind == "move" && move.X == actor.X + 1 && move.Y == actor.Y && b.Apply(move).Accepted, $"Expected one-step direct attack: {move}");
    var attack = ai.Plan(b);
    Assert(attack.Kind == "attack" && attack.Target == enemy.Id && b.Apply(attack).Accepted);
});
Check("Friendly-fire protection works with available area patterns", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b0 = c.Units["terrainlab:unit:0"]; b0.Level = 4; b0.Skills.Add("original:skill:0");
    var battle = TacticalBattle.Create(c, "terrainlab:coop", 1);
    var actor = battle.State.Units[0]; var ally = battle.State.Units[1]; var enemy = battle.State.Units[2];
    ally.X = enemy.X; ally.Y = enemy.Y + 1;
    int weapon = actor.Weapons.FindIndex(w => w.Definition == "terrainlab:weapon:grenade");
    Assert(battle.Apply(battle.Command("skill", actor.Id, skill: "original:skill:0")).Accepted);
    var attack = battle.Apply(battle.Command("attack", actor.Id, target: enemy.Id, weapon: weapon));
    Assert(attack.Accepted && attack.Events.All(e => e.Target != ally.Id) && ally.Hp == battle.Blueprint(ally).Hp);
});
Check("Area hits award friendly-fire experience without giving the enemy XP", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var spawns = c.Scenarios["terrainlab:coop"].Spawns;
    spawns[1] = spawns[1] with { Team = 0 };
    var battle = TacticalBattle.Create(c, "terrainlab:coop", 1, BattleMode.Campaign);
    var actor = battle.State.Units[0]; var ally = battle.State.Units[1]; var enemy = battle.State.Units[2];
    ally.X = enemy.X; ally.Y = enemy.Y + 1; enemy.Hp = 1;
    long startingExperience = ally.Progress!.Experience;
    int weapon = actor.Weapons.FindIndex(w => w.Definition == "terrainlab:weapon:grenade");
    actor.Weapons[weapon].AccuracyUpgrade = 100;
    int allyHpBefore = ally.Hp;
    var attack = battle.Apply(battle.Command("attack", actor.Id, target: enemy.Id, weapon: weapon));
    Assert(attack.Accepted && enemy.Hp == 0 && ally.Hp < battle.MaxHp(ally));
    Assert(attack.Events.Single(e => e.Kind == "experience" && e.Unit == actor.Id).Value ==
        Math.Max(1, battle.MaxHp(enemy) / 8) + Math.Max(1, (allyHpBefore - ally.Hp) / 10));
    Assert(ally.Progress.Experience == startingExperience + 1 && enemy.BattleExperience == 0);
    Assert(attack.Events.Single(e => e.Kind == "experience" && e.Unit == ally.Id).Value == 1);
    Assert(!attack.Events.Any(e => e.Kind == "experience" && e.Unit == enemy.Id));
});
Check("Practice 9 deploys twenty different stationary unarmed targets in both modes", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var roster = CampaignSave.Create(content, content.Campaigns["original:campaign"]).Roster;
    foreach (var mode in new[] { BattleMode.Free, BattleMode.Practice })
    {
        var battle = TacticalBattle.Create(content, "practice8:training-range", mode: mode, roster: mode == BattleMode.Free ? null : roster);
        var targets = battle.State.Units.Where(u => u.Team == 1 && u.Alive).ToArray();
        Assert(targets.Length == 20 && targets.Select(u => battle.Blueprint(u).MachineId).Distinct().Count() == 20);
        Assert(targets.All(u => u.Hp == 10000 && battle.MaxHp(u) == 10000 && battle.MovementAllowance(u) == 0 &&
            u.Weapons.Count == 0 && battle.LearnedSkills(u).Count == 0 &&
            battle.State.Map.Terrain.Cost(battle.State.Map, u.X, u.Y, battle.Blueprint(u).MovementType) < 99));
        Assert(battle.State.Units.Where(u => u.Alive).DistinctBy(u => (u.X, u.Y)).Count() == battle.State.Units.Count);
    }
});
Check("Practice 8 supports default and saved deployment, turns up reserves, and requires the escort", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    const string id = "practice8:broken-bridge";
    var defaults = TacticalBattle.Create(content, id);
    defaults.Validate();
    var save = CampaignSave.Create(content, content.Campaigns["original:campaign"]);
    var imported = TacticalBattle.Create(content, id, roster: save.Roster);
    imported.Validate();
    Assert(imported.State.Units.Count(unit => unit.Progress != null) == save.Roster.Count);
    var vehicle = imported.State.Units.Single(unit => unit.Temporary);
    Assert(imported.MovementAllowance(vehicle) > 0 && vehicle.Ap > 0);
    vehicle.X = 8;
    vehicle.Y = 11;
    var cross = imported.Apply(imported.Command("move", vehicle.Id, 9, 11));
    Assert(cross.Accepted && cross.Events.Count(e => e.Kind == "scene-motion") == 2);
    Assert(imported.State.Units.Where(unit => unit.Blueprint == "practice8:reserves").All(unit => unit.Alive));
    foreach (var enemy in imported.State.Units.Where(unit => unit.Team == 1)) enemy.Hp = 0;
    Assert(imported.State.Winner == null);
    vehicle.X = 18;
    vehicle.Y = 4;
    Assert(imported.Apply(imported.Command("end-turn")).Accepted);
    Assert(imported.Apply(imported.Command("move", vehicle.Id, 19, 4)).Accepted);
    Assert(imported.State.Winner == 0);
});
Check("Campaign completion advances exactly one stage on authoritative victory", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var definition = c.Campaigns["original:campaign"];
    var scene = c.Scenarios[definition.Stages[0]];
    scene.Victory.Add(new(0, "round >= 2"));
    var save = CampaignSave.Create(c, definition);
    string reward = "original:weapon:55";
    save.Warehouse.AddRange(Enumerable.Repeat(new StoredEquipment(reward, 1), 20));
    var owner = c.Units[scene.CampaignSpawns!.First(spawn => spawn.Team == 0 && save.Roster.ContainsKey(CampaignSave.CharacterKey(c.Units[spawn.Blueprint]))).Blueprint];
    Assert(save.Deposit(owner, 0) && save.Warehouse.Count == 21);
    scene.VictoryItems.Add(reward);
    var b = TacticalBattle.Create(c, scene.Id, 1, BattleMode.Campaign, save.Roster, save.Warehouse.Count);
    save.FinishStage(b); Assert(save.Stage == 0);
    Assert(b.Apply(b.Command("end-turn")).Accepted && b.Apply(b.Command("end-turn")).Accepted);
    Assert(b.State.Winner == 0);
    save.FinishStage(b);
    Assert(save.Stage == 0 && b.Apply(b.Command("finish-victory")).Accepted);
    save.FinishStage(b); save.FinishStage(b);
    Assert(save.Stage == 1 && save.Money == 15000 && save.Warehouse.Count >= 22 && TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
    save.Validate(c);
});
Check("Primary prologue portraits, missiles and every map's treasure and practice reward load", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var campaign = c.Campaigns["original:campaign"];
    Assert(campaign.OpeningDialogue![0].Portrait == 10 && campaign.OpeningDialogue[1].Portrait == 1);
    var battle = TacticalBattle.Create(c, "original:m0", mode: BattleMode.Campaign);
    Assert(battle.OpeningDialogue().First().Portrait == 2 && c.Scenarios[battle.State.Scenario].Pickups.Single().Item == "original:weapon:55");
    var art = LegacySprite.ReadRegions(File.ReadAllBytes(c.ResolveAsset("primary", "all.fr")));
    foreach (string machine in new[] { "102", "223" })
    {
        var sprite = LegacySprite.Read(File.ReadAllBytes(c.ResolveAsset("primary", machine + ".spr")), art.Count);
        Assert(sprite.Actions.Any(action => action.Code == LegacySprite.WeaponAction(7)) && LegacySprite.WeaponAction(7) == 7 &&
            sprite.Actions.Any(action => action.Code == LegacySprite.WeaponAction(8)) && LegacySprite.WeaponAction(8) == 6);
        Assert(sprite.AttackFor(6, 384, mismatched: true, area: false) == 6 && sprite.AttackFor(4, 384, mismatched: true, area: true) == 7);
    }
    Assert(Enumerable.Range(0, 10).Select(LegacySprite.WeaponAction).SequenceEqual([2, 3, 3, 5, 9, 10, 4, 7, 6, 11]));
    foreach (var group in c.Units.Values.GroupBy(u => u.Sprite))
    {
        var actions = LegacySprite.Read(File.ReadAllBytes(c.ResolveAsset("primary", group.Key + ".spr")), art.Count).Actions.Select(a => a.Code).ToHashSet();
        foreach (int type in group.SelectMany(u => u.Weapons).Select(id => c.Weapons[id].Type).Where(type => type < 9).Distinct())
            Assert(actions.Contains(LegacySprite.WeaponAction(type)), $"Primary sprite {group.Key} lacks attack type {type}");
    }
    Assert(c.Scenarios.Values.Sum(scene => scene.Pickups.Count) == 15);
    var mine = TacticalBattle.Create(c, "original:m8", mode: BattleMode.Campaign);
    var hidden = mine.State.FieldPickups.Single(pickup => pickup.Item == null);
    Assert(hidden is { Legacy: true, X: 6, Y: 5, MinimumMoney: 2500 } &&
        mine.DestructibleKind(hidden.X, hidden.Y) == 0, "Chapter nine's hidden money was not loaded as a plain tile pickup");
    var walker = mine.State.Units.First(unit => unit.Team == 0 && unit.Alive);
    if (mine.At(hidden.X, hidden.Y) is { } guard) guard.Hp = 0;
    var step = new[] { (hidden.X - 1, hidden.Y), (hidden.X + 1, hidden.Y), (hidden.X, hidden.Y - 1), (hidden.X, hidden.Y + 1) }
        .First(cell => mine.At(cell.Item1, cell.Item2) == null && mine.TerrainCost(walker, cell.Item1, cell.Item2) < 99);
    (walker.X, walker.Y) = step;
    Assert(mine.Apply(mine.Command("move", walker.Id, hidden.X, hidden.Y)).Accepted &&
        mine.State.FoundMoney == 2500 && mine.State.CollectedPickups.Contains(hidden.Id), "Moving onto hidden money did not collect it");
    Assert(c.Weapons["original:weapon:46"].Pattern is { Area.Count: 5, FriendlyFire: true, CanFireAfterMove: false } &&
        c.Weapons["original:weapon:47"].Pattern is { Area.Count: 9 });
    var save = CampaignSave.Create(c, campaign);
    for (int i = 0; i < 6; i++)
    {
        string id = $"original:m{50 + i}";
        var practice = TacticalBattle.Create(c, id, 79, BattleMode.Practice, save.Roster);
        Assert(c.Scenarios[id].VictoryMoney == 2000 + 1000 * i && practice.State.Units.Count(u => u.Team == 0) == save.Roster.Count);
        Assert(TacticalBattle.Replay(c, practice.State).State.Digest() == practice.State.Digest());
    }
    var completed = TacticalBattle.Create(c, "original:m50", 79, BattleMode.Practice, save.Roster);
    foreach (var enemy in completed.State.Units.Where(u => u.Team != 0)) enemy.Hp = 0;
    Assert(completed.Apply(completed.Command("end-turn")).Accepted && completed.State.Winner == 0);
    Assert(completed.Apply(completed.Command("finish-victory")).Accepted);
    Assert(save.FinishPractice(completed) && !save.FinishPractice(completed) && save.Money == 7000 && save.Stage == 0);
});
Check("Free growth, uncapped upgrades and warehouse preserve save state and funds", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var save = CampaignSave.Create(c, c.Campaigns["original:campaign"]);
    var actor = c.Units["original:m0:unit:0"];
    var profile = save.Roster[CampaignSave.CharacterKey(actor)];
    for (int i = 0; i < 8; i++) Assert(save.UpgradeMachine(actor, 0, free: true) && save.Upgrade(c, actor, 0, accuracy: true, free: true));
    Assert(save.UpgradeMachine(actor, 1, free: true, steps: 5) && profile.Machine.Armor == 5);
    profile.Palette = 4;
    Assert(profile.Machine.Hp == 8 && profile.Upgrades![0].Accuracy == 8 && save.Money == 5000);
    Assert(save.Deposit(actor, 0) && save.Warehouse.Single().Upgrade?.Accuracy == 8 && save.Withdraw(c, actor, 0));
    var stock = CampaignSave.ShopStock(c);
    string item = "original:weapon:55";
    Assert(save.Buy(c, actor, stock, item, free: true) && save.Money == 5000);
    Assert(save.Deposit(actor, profile.Equipment!.Count - 1) && save.Sell(c, actor, 0, warehouse: true));
    Assert(save.Money == 5000 + c.Weapons[item].Price);
    var b = TacticalBattle.Create(c, "original:m0", mode: BattleMode.Campaign, roster: save.Roster);
    var deployed = b.State.Units.First(u => u.Blueprint == actor.Id);
    Assert(b.MaxHp(deployed) > actor.Hp && deployed.Hp == b.MaxHp(deployed) && deployed.Progress!.Palette == 4);
    Assert(b.Apply(b.Command("allocate", deployed.Id) with { FreeGrowth = true, Allocation = [100, 0, 0, 0] }).Accepted);
    Assert(deployed.Progress!.Points == 0 && b.Stat(deployed, 5) == actor.Stats[5] + 100);
    Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
});
Check("Cheat can edit any attribute and learn off-frame skills while temporary actors remain temporary", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var campaign = c.Campaigns["original:campaign"];
    var save = CampaignSave.Create(c, campaign);
    var battle = TacticalBattle.Create(c, campaign.Stages[6], mode: BattleMode.Campaign, roster: save.Roster);
    var unit = battle.State.Units.First(u => u.Temporary && u.Alive);
    string foreignSkill = c.Skills.Keys.First(id => !battle.Blueprint(unit).SkillPool.Contains(id) &&
        !battle.LearnedSkills(unit).Contains(id) && !c.Skills[id].Rule!.Passive);
    var points = unit.Progress!.Points;
    int?[] overrides = new int?[11]; overrides[2] = 8; overrides[9] = 39;
    var edit = battle.Command("allocate", unit.Id) with { Allocation = [0, 0, 0, 0], Learn = [foreignSkill], StatOverrides = overrides, HpOverride = 1200 };
    Assert(!battle.Apply(edit).Accepted, "Temporary units must require free growth");
    var edited = battle.Apply(edit with { FreeGrowth = true });
    Assert(edited.Accepted, edited.Message);
    Assert(battle.MaxHp(unit) == 1200 && battle.Stat(unit, 9) == 39 && battle.Stat(unit, 2) == 8 &&
        battle.LearnedSkills(unit).Contains(foreignSkill) && unit.Progress!.Points == points, "Temporary edit lost growth values");
    Assert(TacticalBattle.Replay(c, battle.State).State.Digest() == battle.State.Digest(), "Temporary edit replay differs");
});
Check("Primary m0 supply crate is a weapon target and moves its exact drop to the warehouse", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var scene = c.Scenarios["original:m0"];
    var pickup = scene.Pickups.Single();
    scene.Spawns.RemoveAll(spawn => spawn.Team == 0);
    var map = c.Maps[scene.Map];
    var unit = c.Units["original:m0:unit:1"];
    var cells = new[] { new GridOffset(pickup.X - 1, pickup.Y), new(pickup.X, pickup.Y - 1) };
    var start = cells.First(cell => map.Terrain.Cost(map, cell.X, cell.Y, unit.MovementType) < 99 &&
        !scene.Spawns.Any(spawn => spawn.X == cell.X && spawn.Y == cell.Y));
    scene.Spawns.Insert(0, new(unit.Id, 0, start.X, start.Y));
    var battle = TacticalBattle.Create(c, scene.Id, warehouseCount: 25);
    var actor = battle.State.Units[0];
    int slot = actor.Weapons.FindIndex(w => c.Weapons[w.Definition].Type == 0);
    Assert(battle.DestructibleKind(pickup.X, pickup.Y) == 1 && battle.CanAimAt(actor, slot, pickup.X, pickup.Y));
    var shot = battle.Apply(battle.Command("attack", actor.Id, pickup.X, pickup.Y, weapon: slot));
    Assert(shot.Accepted && shot.Events.Any(e => e.Kind == "tile-break") && battle.DestructibleKind(pickup.X, pickup.Y) != 1);
    Assert(battle.Apply(battle.Command("cheat", target: "actions")).Accepted);
    Assert(battle.Apply(battle.Command("move", actor.Id, pickup.X, pickup.Y)).Accepted);
    Assert(battle.State.FoundEquipment.Single().Item == pickup.Item && battle.State.CollectedPickups.Contains(pickup.Id));
    Assert(TacticalBattle.Replay(c, battle.State).State.Digest() == battle.State.Digest());
});
Check("Primary oil barrel breaks and damages both teams only on the four neighboring tiles", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var scene = c.Scenarios["original:m50"];
    var map = c.Maps[scene.Map];
    var friendly = c.Units["original:m0:unit:1"];
    var enemy = scene.Spawns[0].Blueprint;
    var barrel = new GridOffset(2, 3);
    Assert(map.Layers[1][map.Index(barrel.X, barrel.Y)] == 34);
    scene.Ready = true;
    scene.Spawns = [new(friendly.Id, 0, 2, 4), new(enemy, 1, 3, 3, 2), new(enemy, 1, 3, 4, 2)];
    var b = TacticalBattle.Create(c, scene.Id);
    var actor = b.State.Units[0];
    int slot = actor.Weapons.FindIndex(w => c.Weapons[w.Definition].Type == 0);
    Assert(b.CanAimAt(actor, slot, barrel.X, barrel.Y));
    var shot = b.Apply(b.Command("attack", actor.Id, barrel.X, barrel.Y, weapon: slot));
    Assert(shot.Accepted && b.DestructibleKind(barrel.X, barrel.Y) == 0);
    Assert(shot.Events.Where(e => e.Kind == "hit").Select(e => e.Target).ToHashSet().SetEquals([actor.Id, b.State.Units[1].Id]));
    Assert(actor.Hp == Math.Max(0, friendly.Hp - 200) && b.State.Units[2].Hp == c.Units[enemy].Hp);
    Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
});
Check("All ten story battles inherit the roster and settle in chapter order", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var campaign = c.Campaigns["original:campaign"];
    var save = CampaignSave.Create(c, campaign);
    var added = c.Units.Values.First(u => u.CharacterId == 7 && u.Kind == 0);
    save.Roster.Add(CampaignSave.CharacterKey(added), CharacterProgress.From(added));
    for (int stage = 0; stage < campaign.Stages.Count; stage++)
    {
        var b = TacticalBattle.Create(c, campaign.Stages[stage], 12, BattleMode.Campaign, save.Roster);
        Assert(b.State.Units.Any(u => u.Team == 0 && b.Blueprint(u).CharacterId == 7 && !u.Temporary), campaign.Stages[stage]);
        Assert(b.OpeningDialogue().Any() && TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest(), campaign.Stages[stage]);
        if (stage == 9) Assert(b.State.Units.Any(u => b.Blueprint(u).CharacterId == 88 && u.Alive), "Final boss must be a legal battle target");
        if (stage == 1)
        {
            CommandResult? scene = null;
            while (b.State.Round < 3 && b.State.Winner == null)
            {
                var next = b.Apply(b.Command("end-turn"));
                if (next.Events.Any(e => e.Kind == "scene-strike")) scene = next;
            }
            Assert(scene != null, "Chapter two round three cutscene did not fire");
            var sequence = scene!.Events.Where(e => e.Kind.StartsWith("scene-", StringComparison.Ordinal)).ToList();
            var strikes = sequence.Where(e => e.Kind == "scene-strike").ToArray();
            Assert(strikes.Length == 2 && strikes[0].Impact == ImpactKind.None && strikes[1].Value == 228 &&
                strikes[1].Story is { Before.Hp: > 0, After.Hp: 0 } &&
                b.Blueprint(b.State.Units.Single(u => u.Id == strikes[1].Unit)).CharacterId == 3 &&
                b.State.Units.Single(u => u.Id == strikes[1].Target).Hp == 0, "Gale's scripted attack did not destroy the enemy");
            Assert(sequence.Skip(sequence.IndexOf(strikes[0]) + 1).TakeWhile(e => e != strikes[1]).Any(e => e.Kind == "scene-motion") &&
                sequence.Skip(sequence.IndexOf(strikes[1]) + 1).First().Dialogue!.Text.StartsWith("好厉害", StringComparison.Ordinal));
            Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
        }
        if (stage == 3) Assert(b.OpeningPresentation.Any(e => e.Kind == "scene-pose") && b.OpeningPresentation.Any(e => e.Kind == "scene-effect"));
        if (stage == 4) Assert(b.OpeningPresentation.Any(e => e.Kind == "scene-strike" && e.Value == 51));
        if (stage == 5) Assert(b.OpeningPresentation.Any(e => e.Kind == "scene-motion") && b.OpeningPresentation.Any(e => e.Kind == "scene-effect"));
        Assert(campaign.PostMissionDialogue[campaign.Stages[stage]].Count > 0, "Missing post-mission dialogue: " + campaign.Stages[stage]);
        if (stage == 6)
        {
            var escort = b.State.Units.Single(unit => b.Blueprint(unit).CharacterId == 8);
            escort.X = escort.Y = 2;
            var evacuation = b.Apply(b.Command("wait", escort.Id));
            Assert(evacuation.Accepted && b.State.SourceFlags.GetValueOrDefault(0) == 1, "The escort must leave before the final wave counts.");
            Assert(b.State.Winner == null);
        }
        foreach (var enemy in b.State.Units.Where(u => u.Team == 1)) enemy.Hp = 0;
        var processed = b.Apply(b.Command("end-turn"));
        Assert(processed.Accepted && b.State.VictoryAlliance == 0, campaign.Stages[stage]);
        if (stage is 2 or 3 or 9) Assert(processed.Events.Any(e => e.Dialogue != null), campaign.Stages[stage]);
        if (b.CanChooseCollection(0)) Assert(b.Apply(b.Command("finish-victory")).Accepted);
        save.FinishStage(b);
        Assert(save.Stage == stage + 1 && !save.Roster.ContainsKey("original:character:10") && !save.Roster.ContainsKey("original:character:11"));
    }
    var practice = TacticalBattle.Create(c, "original:m50", mode: BattleMode.Practice, roster: save.Roster);
    Assert(practice.State.Units.Count(u => u.Team == 0) == save.Roster.Count && practice.State.Units.All(u => !u.Temporary));
    Assert(c.Scenarios.Values.Where(scene => scene.PracticeOrigin != null).All(scene => scene.Pickups.Count == 0),
        "Original training maps have no map-trailer pickups");
});
Check("Cleared campaign stages can be replayed without recruiting new characters", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"));
    var campaign = content.Campaigns["original:campaign"];
    var save = CampaignSave.Create(content, campaign);
    save.Stage = campaign.Stages.Count;
    string[] roster = save.Roster.Keys.ToArray();
    foreach (string stage in campaign.Stages)
    {
        var replay = TacticalBattle.Create(content, stage, 79, BattleMode.Campaign, save.Roster, fixedCampaignRoster: true);
        Assert(replay.State.Winner == null, $"{stage} must start as an unfinished battle");
        Assert(replay.State.FixedCampaignRoster && replay.State.Units.Where(unit => unit.Team == 0 && !unit.Temporary)
            .All(unit => roster.Contains(CampaignSave.CharacterKey(replay.Blueprint(unit)))));
        Assert(TacticalBattle.Replay(content, replay.State).State.Digest() == replay.State.Digest());
    }
    var match = TacticalBattle.Create(content, campaign.Stages[1], 80, BattleMode.Campaign, save.Roster, fixedCampaignRoster: true);
    Assert(match.State.Units.Single(unit => match.Blueprint(unit).CharacterId == 3).Temporary, "Scripted guest must stay temporary");
    var reserve = match.State.Units.Single(unit => match.Blueprint(unit).CharacterId == 105);
    Assert(reserve.Dormant);
    foreach (var enemy in match.State.Units.Where(unit => unit.Team != 0 && unit.Alive)) enemy.Hp = 0;
    Assert(match.Apply(match.Command("end-turn")).Accepted && match.State.Round == 2 && match.CanChooseCollection(0));
    Assert(match.Apply(match.Command("collect-victory")).Accepted && match.State.Winner == null);
    var arrival = match.Apply(match.Command("end-turn"));
    Assert(arrival.Accepted && match.State.Round == 3 && arrival.Events.Any(item => item.Kind == "scene-message"));
    Assert(arrival.Events.Any(item => item.Kind == "scene-motion" && item.Unit == reserve.Id && item.Story?.Before.Dormant == true));
    Assert(arrival.Events.Any(item => item.Kind == "scene-strike" && item.Target == reserve.Id) && reserve.Hp == 0);
    Assert(match.CanFinishVictory(0) && match.Apply(match.Command("finish-victory")).Accepted);
    long money = save.Money;
    Assert(save.FinishReplay(match) && save.Money > money && save.Stage == campaign.Stages.Count && save.Roster.Keys.SequenceEqual(roster));
    Assert(!save.FinishReplay(match), "Replay rewards must be settled once");
});
Check("Final chapter replay keeps dormant reinforcements and their scheduled dialogue", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var campaign = c.Campaigns["original:campaign"];
    var save = CampaignSave.Create(c, campaign);
    var battle = TacticalBattle.Create(c, campaign.Stages[^1], 79, BattleMode.Campaign, save.Roster, fixedCampaignRoster: true);
    var reserves = battle.State.Units.Where(unit => battle.Blueprint(unit).CharacterId is 113 or 114 or 115).ToArray();
    Assert(reserves.Length == 3 && reserves.All(unit => unit.Dormant) && battle.State.Winner == null);
    var events = new List<BattleEvent>();
    while (battle.State.Round < 2)
    {
        var turn = battle.Apply(battle.Command("end-turn"));
        Assert(turn.Accepted);
        events.AddRange(turn.Events);
    }
    Assert(reserves.All(unit => unit.Alive) && events.Any(e => e.Kind == "scene-message"));
    Assert(reserves.All(unit => events.Count(e => e.Kind == "scene-motion" && e.Unit == unit.Id) == 1));
    Assert(TacticalBattle.Replay(c, battle.State).State.Digest() == battle.State.Digest());
});
Check("Paired modes share one store item, ammunition and upgrade in practice", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var save = CampaignSave.Create(c, c.Campaigns["original:campaign"]);
    var unit = c.Units.Values.First(u => u.Id == "original:m0:unit:1");
    var profile = save.Roster[CampaignSave.CharacterKey(unit)];
    const string shotgun = "original:weapon:15";
    const string spread = "original:weapon:16";
    var stock = CampaignSave.ShopStock(c, all: true);
    Assert(c.CanonicalWeapon(spread) == shotgun && stock.Contains(shotgun) && !stock.Contains(spread) && stock.Contains("original:weapon:68"));
    Assert(save.Buy(c, unit, stock, "original:weapon:68", free: true));
    int index = (profile.Equipment ?? unit.Weapons).IndexOf(shotgun);
    Assert(save.Upgrade(c, unit, index, accuracy: false, free: true));
    var b = TacticalBattle.Create(c, "original:m50", mode: BattleMode.Practice, roster: save.Roster);
    var actor = b.State.Units.First(u => b.Blueprint(u).Id == unit.Id);
    int ammo = actor.Weapons[index].Ammo;
    Assert(!b.EquipmentVisible(actor, c.Weapons["original:weapon:68"]));
    Assert(b.Apply(b.Command("cheat", target: "weapons")).Accepted && b.EquipmentVisible(actor, c.Weapons["original:weapon:68"]));
    int unpaired = actor.Weapons.FindIndex(w => c.Weapons[w.Definition] is { Combat: not null, Type: < 9 } && c.AlternateWeapon(w.Definition) == null);
    if (unpaired >= 0)
    {
        string before = b.State.Digest();
        Assert(!b.Apply(b.Command("attack", actor.Id, weapon: unpaired) with { AlternateMode = true }).Accepted && b.State.Digest() == before);
    }
    var range = b.WeaponRange(actor, index, alternateMode: true);
    int cell = range.First(i => b.ImpactCells(actor, index, i % b.State.Map.Width, i / b.State.Map.Width, true).Count > 1);
    int ap = actor.Ap;
    var result = b.Apply(b.Command("attack", actor.Id, cell % b.State.Map.Width, cell / b.State.Map.Width, weapon: index) with { AlternateMode = true });
    Assert(result.Accepted && result.Events.Any(e => e.Kind == "volley" && e.AlternateMode == true && e.Aim != null));
    Assert(actor.Ap == ap - c.Weapons[spread].ApCost && actor.Weapons[index].Ammo == ammo - 1 &&
        actor.Weapons[index].DamageUpgrade == 1 && b.Weapon(actor, index).Id == 15 && b.Weapon(actor, index, true).Id == 16);
    Assert(TacticalBattle.Replay(c, b.State).State.Digest() == b.State.Digest());
});
Check("Game defaults can be edited in a validated, separately fingerprinted overlay", () =>
{
    string path = Path.Combine(project, "content");
    string probePacks = Path.Combine(scratch, "resource-editor", "packs");
    string overlay = ContentRegistry.OriginalOverridesPath(probePacks);
    var baseline = ContentRegistry.Load(path);
    const string weapon = "original:weapon:5", actor = "original:m0:unit:1";
    var edits = new ContentPack { Id = "original" };
    edits.Weapons[weapon] = baseline.Weapons[weapon] with { Name = "武器工作台验证" };
    var unit = ContentRegistry.ReadOriginalPack(path).Units.First(unit => unit.Id == actor);
    unit.Name = "角色工作台验证";
    edits.Units.Add(unit);
    var serialized = JsonSerializer.SerializeToUtf8Bytes(edits);
    var updated = ContentRegistry.Load(path, probePacks, overlay, serialized);
    Assert(updated.Weapons[weapon].Name == edits.Weapons[weapon].Name && updated.Units[actor].Name == unit.Name);
    Assert(updated.Fingerprint != baseline.Fingerprint && updated.CampaignFingerprint == baseline.CampaignFingerprint);
    Assert(baseline.Weapons[weapon].Name != edits.Weapons[weapon].Name);
    edits.Weapons["original:weapon:unimported"] = edits.Weapons[weapon];
    Reject(() => ContentRegistry.Load(path, probePacks, overlay, JsonSerializer.SerializeToUtf8Bytes(edits)));
    string mapDir = ContentRegistry.MapOverridesDirectory(probePacks);
    Directory.CreateDirectory(mapDir);
    string mapKey = baseline.Scenarios["original:m0"].Map;
    var map = baseline.Maps[mapKey].Clone();
    map.Blocked[0] = !map.Blocked[0];
    map.Save(Path.Combine(mapDir, "original-m0.json"));
    var loaded = ContentRegistry.Load(path, probePacks);
    Assert(loaded.Maps[mapKey].Blocked[0] == map.Blocked[0] &&
        loaded.Fingerprint != baseline.Fingerprint && loaded.CampaignFingerprint == baseline.CampaignFingerprint);
});
Check("Interaction 4 and Combo 3 fire all four weapon slots twice in order", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var blueprint = c.Units["terrainlab:unit:0"];
    blueprint.Level = 33;
    blueprint.Skills.AddRange(["original:skill:3", "original:skill:47"]);
    blueprint.Weapons = ["original:weapon:0", "original:weapon:5", "terrainlab:weapon:grenade", "terrainlab:weapon:missile"];
    c.Units["terrainlab:unit:2"].Hp = 9999;
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    var actor = b.State.Units[0];
    var target = b.State.Units[2];
    Assert(actor.Weapons.Count == 4);
    Assert(b.Apply(b.Command("skill", actor.Id, skill: "original:skill:3")).Accepted);
    Assert(b.Apply(b.Command("skill", actor.Id, skill: "original:skill:47")).Accepted);
    actor.Ap = c.Weapons[actor.Weapons[1].Definition].ApCost;
    actor.Weapons[0].Ammo = 0;
    var result = b.Apply(b.Command("attack", actor.Id, target: target.Id, weapon: 1) with { ReactionSlot = -1 });
    Assert(result.Accepted && actor.Ap == 0);
    Assert(result.Events.Where(e => e.Kind == "volley" && e.Unit == actor.Id).Select(e => e.Weapon)
        .SequenceEqual(new[] { 1, 0, 2, 3, 1, 0, 2, 3 }));
});
Check("Emperor strike cannon fires Interaction 4 through repeated war spirit until the target dies", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var attacker = content.Units["terrainlab:unit:0"];
    attacker.Skills.Add("original:skill:47");
    attacker.Weapons = ["original:weapon:69", "original:weapon:5", "original:weapon:0", "terrainlab:weapon:missile"];
    content.Units["terrainlab:unit:2"].Skills.Add("original:skill:29");
    var battle = TacticalBattle.Create(content, "terrainlab:bridge", 1);
    var actor = battle.State.Units[0];
    var target = battle.State.Units[2];
    foreach (var slot in actor.Weapons) slot.AccuracyUpgrade = 100;
    var start = battle.Apply(battle.Command("cheat", target: "weapons"));
    Assert(start.Accepted);
    Assert(battle.Apply(battle.Command("skill", actor.Id, skill: "original:skill:47")).Accepted);
    actor.Ap = 4;
    target.Hp = 1;
    target.Ap = 20;
    actor.Weapons[1].Ammo = 0;
    target.X = actor.X + 3;
    target.Y = actor.Y;
    int x = target.X - 1, y = target.Y;
    Assert(battle.At(x, y) == null && battle.CanAimAt(actor, 0, x, y));
    var result = battle.Apply(battle.Command("attack", actor.Id, x, y, weapon: 0));
    Assert(result.Accepted && actor.Ap == 0 && target.Ap == 0 && target.Hp == 0, result.Message);
    Assert(result.Events.Count(e => e.Kind == "survival" && e.Unit == target.Id) == 2);
    Assert(result.Events.Count(e => e.Kind == "hit" && e.Target == target.Id && e.Value == 0 && e.ShowMiss) == 2);
    Assert(result.Events.Any(e => e.Kind == "hit" && e.Target == target.Id && e.Value == 1 && !e.ShowMiss));
    Assert(result.Events.Where(e => e.Kind == "volley" && e.Unit == actor.Id)
        .Select(e => e.Weapon).SequenceEqual(new[] { 0, 1 }));
});
Check("Battle saves isolate campaign and weapon state and route both loading modes", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var campaign = CampaignSave.Create(c, c.Campaigns["original:campaign"]);
    var story = TacticalBattle.Create(c, "original:m0", mode: BattleMode.Campaign, roster: campaign.Roster);
    var unit = story.State.Units.First(u => u.Alive && u.Team == 0 &&
        u.Weapons.Any(w => c.Weapons[w.Definition].Combat?[6] > 0 && c.Weapons[w.Definition].Type < 9));
    int slot = unit.Weapons.FindIndex(w => c.Weapons[w.Definition].Combat?[6] > 0 && c.Weapons[w.Definition].Type < 9);
    var weapon = unit.Weapons[slot];
    int capacity = c.Weapons[weapon.Definition].Combat![6];
    weapon.Ammo = 0;
    weapon.UnlimitedMagazine = true;
    unit.Acted = true;
    unit.Hp--; unit.Ap--;
    string permanent = JsonSerializer.Serialize(campaign);
    var path = Path.Combine(scratch, "checkpoint.battle.json");
    new BattleCheckpoint { Battle = story.State, Campaign = campaign, History = [new("战斗记录")] }.Save(path);
    var file = BattleCheckpoint.Load(path);
    var restored = file.Restore(c, true);
    Assert(restored.State.Digest() == story.State.Digest() && file.History.Single().Text == "战斗记录");
    var detached = file.Restore(c, false);
    var copy = detached.State.Units.Single(u => u.Id == unit.Id);
    Assert(detached.State.Mode == BattleMode.Free && copy.Weapons[slot].AvailableAmmo == -1 && copy.Weapons[slot].Ammo == 0);
    copy.Weapons[slot].UnlimitedMagazine = false;
    Assert(file.Battle.Units.Single(u => u.Id == unit.Id).Weapons[slot].AvailableAmmo == -1);
    Assert(permanent == JsonSerializer.Serialize(file.Campaign) && c.Weapons[weapon.Definition].Combat![6] == capacity);
    restored.State.ObjectiveWinner = restored.State.Alliances[0];
    Assert(restored.Apply(restored.Command("finish-victory")).Accepted);
    file.Campaign!.FinishStage(restored);
    Assert(file.Campaign.Stage == 1);
    var profile = file.Campaign.Roster[CampaignSave.CharacterKey(restored.Blueprint(unit))];
    Assert(profile.ConsumableCounts![slot] == null && profile.Equipment![slot] == weapon.Definition);
    var practice = TacticalBattle.Create(c, "original:m50", mode: BattleMode.Practice, roster: campaign.Roster);
    Assert(new BattleCheckpoint { Battle = practice.State, Campaign = campaign }.Restore(c, true).State.Mode == BattleMode.Practice);
    var raw = TacticalBattle.Create(c, "original:m0", mode: BattleMode.Free);
    raw.Save(path);
    foreach (bool storyEntry in new[] { false, true })
        Assert(BattleCheckpoint.Load(path).Restore(c, storyEntry).State.Digest() == raw.State.Digest());
    var fresh = TacticalBattle.Create(c, "original:m0", mode: BattleMode.Campaign, roster: campaign.Roster);
    var converted = new BattleCheckpoint { Battle = fresh.State, Campaign = campaign }.Restore(c, false);
    Assert(converted.Apply(converted.Command("end-turn")).Accepted);
    Assert(TacticalBattle.Replay(c, converted.State).State.Digest() == converted.State.Digest());
});
Check("Universal auto-feed unlocks at level 23 for four points and snapshots at turn start", () =>
{
    const string id = "original:skill:49";
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var b = TacticalBattle.Create(c, "terrainlab:bridge", 1);
    var actor = b.State.Units[0];
    var progress = actor.Progress ??= new CharacterProgress();
    var unit = b.Blueprint(actor);
    progress.Level = 22;
    progress.Points = 4;
    Assert(!progress.AvailableSkills(c, unit).Contains(id));
    progress.Level = 23;
    Assert(progress.UnlockedSkillOnPromotion(c, unit, 22));
    progress.Points = 3;
    Assert(!progress.Learn(c, unit, id));
    progress.Points = 4;
    Assert(progress.Learn(c, unit, id) && progress.Points == 0);
    int slot = actor.Weapons.FindIndex(s => c.Weapons[s.Definition].Type < 9 && c.Weapons[s.Definition].Combat?[6] > 0);
    Assert(slot >= 0);
    actor.Weapons[slot].Ammo = 0;
    Assert(actor.Weapons[slot].AvailableAmmo == 0);
    foreach (var team in b.State.TurnOrder) Assert(b.Apply(b.Command("end-turn")).Accepted);
    Assert(actor.Weapons[slot].AvailableAmmo == -1 && b.ActionFailure(actor, "reload", slot) != null);
    Assert(actor.Weapons.Where(s => c.Weapons[s.Definition].Type >= 9).All(s => !s.UnlimitedMagazine));
    progress.Skills!.Remove(id);
    Assert(actor.Weapons[slot].AvailableAmmo == -1);
    foreach (var team in b.State.TurnOrder) Assert(b.Apply(b.Command("end-turn")).Accepted);
    Assert(actor.Weapons[slot].AvailableAmmo == 0);
});
Check("Base airfield evacuation waits for the transport to finish its action", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    foreach (bool combined in new[] { false, true })
    {
        var b = TacticalBattle.Create(c, "original:m6", mode: BattleMode.Campaign);
        TacticalUnit Character(int id) => b.State.Units.First(u => b.Blueprint(u).CharacterId == id);
        var truck = Character(8);
        var plane = Character(14);
        var enemy = Character(86);
        truck.X = 4; truck.Y = 3;
        Assert(truck.Alive && plane.Alive && enemy.Dormant);
        var cell = b.Reachable(truck).Keys.Select(i => (X: i % b.State.Map.Width, Y: i / b.State.Map.Width))
            .First(p => p.X is >= 1 and <= 3 && p.Y is >= 1 and <= 3 && b.At(p.X, p.Y) == null);
        var wait = b.Command("wait", truck.Id);
        if (combined) wait = wait with { IncludesMove = true, MoveX = cell.X, MoveY = cell.Y };
        else
        {
            var move = b.Apply(b.Command("move", truck.Id, cell.X, cell.Y));
            Assert(move.Accepted && move.Events.Any(e => e.Kind == "move"));
            Assert(truck.Alive && plane.Alive && enemy.Dormant && !truck.Acted);
            wait = b.Command("wait", truck.Id);
        }
        var result = b.Apply(wait);
        Assert(result.Accepted);
        int action = result.Events.FindIndex(e => e.Kind == "wait");
        int departure = result.Events.FindIndex(e => e.Kind == "scene-motion" && e.Unit == truck.Id);
        int arrival = result.Events.FindIndex(e => e.Kind == "scene-motion" && e.Unit == enemy.Id);
        Assert(action >= 0 && departure > action && arrival > departure);
        Assert(Character(8).Dormant && Character(14).Dormant && Character(86).Alive);
    }
});
Check("A depleted consumable is removed and cannot be reloaded", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var battle = TacticalBattle.Create(content, "terrainlab:bridge", 1);
    var actor = battle.State.Units[0];
    int slot = actor.Weapons.FindIndex(item => item.Definition == "original:weapon:60");
    Assert(slot >= 0);
    actor.Weapons[slot].Ammo = 1;
    var previous = battle.State.Digest();
    Assert(!battle.Apply(battle.Command("reload", actor.Id, weapon: slot)).Accepted && battle.State.Digest() == previous);
    Assert(battle.Apply(battle.Command("item", actor.Id, weapon: slot)).Accepted);
    Assert(actor.Weapons.All(item => item.Definition != "original:weapon:60"));
});
Check("Normal skill list unlocks by promotion and keeps the upgrade prerequisite", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"));
    var blueprint = c.Units.Values.First(unit => unit.SkillPool.Contains("original:skill:47"));
    var progress = new CharacterProgress { Skills = ["original:skill:12"], Level = 32, Points = 0 };
    Assert(!progress.AvailableSkills(c, blueprint).Contains("original:skill:47"));
    progress.Level = 33;
    Assert(progress.UnlockedSkillOnPromotion(c, blueprint, 32) && progress.AvailableSkills(c, blueprint).Contains("original:skill:47"));
    Assert(progress.LearnFailure(c, blueprint, "original:skill:47") == "剩余点数不足");
    progress.Points = 10;
    Assert(progress.Learn(c, blueprint, "original:skill:47") && !progress.Skills.Contains("original:skill:12") &&
        progress.CoveredByHigherSkill(c, blueprint, "original:skill:12"));
});
Check("Recruitable mech names and templates support original overrides and DLC drafts", () =>
{
    string path = Path.Combine(project, "content"), packs = Path.Combine(project, "examples");
    var c = ContentRegistry.Load(path, packs);
    var original = c.Mechs.First(entry => entry.Value.Name == "M56-银轰");
    var edits = new ContentPack { Id = "original" };
    edits.Mechs[original.Key] = original.Value with { Name = "试验银轰" };
    var changed = ContentRegistry.Load(path, packs, ContentRegistry.OriginalOverridesPath(packs), JsonSerializer.SerializeToUtf8Bytes(edits));
    Assert(changed.Mechs[original.Key].Name == "试验银轰");
    string file = Path.Combine(packs, "terrain-lab", "pack.json");
    var dlc = JsonSerializer.Deserialize<ContentPack>(File.ReadAllBytes(file))!;
    var fortress = c.Mechs.Single(entry => entry.Value.Blueprint == "terrainlab:unit:2");
    Assert(fortress.Value.Name == "浮空试验机" && fortress.Value.Career == "突击者");
    dlc.Mechs["terrainlab:fortress-mk2"] = fortress.Value with { Name = "堡垒改", Career = "试验部队" };
    changed = ContentRegistry.Load(path, packs, file, JsonSerializer.SerializeToUtf8Bytes(dlc));
    var model = changed.Mechs["terrainlab:fortress-mk2"];
    var campaign = changed.Campaigns["original:campaign"];
    var save = CampaignSave.Create(changed, campaign);
    save.Stage = campaign.Stages.Count;
    string member = save.RecruitMember(changed, model.Blueprint, "驾驶员", 1, model.Career, model.Name);
    Assert(save.Roster[member].HomeBlueprint == fortress.Value.Blueprint && save.Roster[member].Recruit?.Model == "堡垒改");
    dlc.Mechs["terrainlab:fortress-mk2"] = model with { Blueprint = "terrainlab:missing" };
    Reject(() => ContentRegistry.Load(path, packs, file, JsonSerializer.SerializeToUtf8Bytes(dlc)));
});
Check("Free recruits from an enemy template persist in clear replays and practice", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"));
    var campaign = content.Campaigns["original:campaign"];
    var save = CampaignSave.Create(content, campaign);
    save.Stage = campaign.Stages.Count;
    long money = save.Money;
    var enemy = content.Scenarios[campaign.Stages[0]].Spawns.First(spawn => spawn.Team == 1).Blueprint;
    string a = save.RecruitMember(content, enemy, "新队员甲", 13, "突击者", "试验机");
    string b = save.RecruitMember(content, enemy, "新队员乙", 14, "突击者", "试验机");
    Assert(a != b && save.Money == money);
    string path = Path.Combine(scratch, "recruits.campaign.json");
    save.Save(content, path);
    save = CampaignSave.Load(content, path);
    var replay = TacticalBattle.Create(content, campaign.Stages[0], 79, BattleMode.Campaign, save.Roster, fixedCampaignRoster: true);
    var practice = TacticalBattle.Create(content, "original:m50", 79, BattleMode.Practice, save.Roster);
    foreach (var battle in new[] { replay, practice })
    {
        Assert(battle.State.Units.Single(unit => unit.Progress?.Recruit?.Id == a) is { Team: 0 } recruit &&
            battle.Blueprint(recruit).Portrait == 13 && battle.Blueprint(recruit).Name.StartsWith("新队员甲"));
        Assert(battle.State.Units.Any(unit => unit.Progress?.Recruit?.Id == b));
        Assert(TacticalBattle.Replay(content, battle.State).State.Digest() == battle.State.Digest());
    }
});
Check("Objective victory remains finishable while continuing with enemies still present", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"));
    var battle = TacticalBattle.Create(content, "original:m0", mode: BattleMode.Campaign);
    battle.State.ObjectiveWinner = 0;
    Assert(battle.State.Units.Any(unit => unit.Team != 0 && unit.Alive));
    Assert(battle.CanFinishVictory(0) && battle.CanChooseCollection(0));
    Assert(battle.Apply(battle.Command("collect-victory")).Accepted && battle.State.Winner == null);
    Assert(battle.Apply(battle.Command("end-turn")).Accepted && battle.State.Winner == null);
    Assert(battle.CanFinishVictory(0) && !battle.CanChooseCollection(0));
    Assert(battle.Apply(battle.Command("finish-victory") with { Team = 0 }).Accepted && battle.State.VictoryConfirmed);
    Assert(battle.State.Winner == 0);
});
Check("A dormant story unit slides off an occupied entry cell on reveal", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"));
    var scene = content.Scenarios["original:m0"];
    var deployment = scene.CampaignSpawns!;
    int arriving = deployment.FindIndex(spawn => spawn.Dormant && content.Units[spawn.Blueprint].CharacterId == 0);
    var baseline = TacticalBattle.Create(content, scene.Id, mode: BattleMode.Campaign);
    var occupied = baseline.State.Units.First(unit => unit.Team == 1 && unit.Alive);
    deployment[arriving] = deployment[arriving] with { X = occupied.X, Y = occupied.Y };
    var battle = TacticalBattle.Create(content, scene.Id, mode: BattleMode.Campaign);
    var unit = battle.State.Units.Single(unit => battle.Blueprint(unit).CharacterId == 0);
    var arrival = battle.OpeningPresentation.First(entry => entry.Kind == "scene-motion" && entry.Unit == unit.Id).Story!;
    Assert(arrival.Before.Dormant && arrival.Before.X == occupied.X && arrival.Before.Y == occupied.Y,
        "Arrival must animate from the script's occupied entry position.");
    Assert(!arrival.After.Dormant && (arrival.After.X, arrival.After.Y) != (occupied.X, occupied.Y),
        "Arrival must finish on a free cell.");
    Assert(battle.State.Units.Where(unit => unit.Alive).Select(unit => (unit.X, unit.Y)).Distinct().Count() ==
        battle.State.Units.Count(unit => unit.Alive));
});
Check("Campaign load can adopt edited definitions after an explicit decision", () =>
{
    var content = ContentRegistry.Load(Path.Combine(project, "content"));
    var save = CampaignSave.Create(content, content.Campaigns["original:campaign"]);
    const string item = "original:weapon:55";
    save.Warehouse.Add(new(item, 3));
    save.ContentHash = "previous-content";
    var path = Path.Combine(scratch, "edited-content.campaign.json");
    var serialized = JsonSerializer.Serialize(save);
    AtomicFile.Write(path, serialized);
    content.Weapons[item] = content.Weapons[item] with { Count = 1 };
    Reject(() => CampaignSave.Load(content, path));
    try
    {
        CampaignSave.Load(content, path, () => false);
        throw new InvalidOperationException("A declined content change was applied.");
    }
    catch (OperationCanceledException) { }
    var restored = CampaignSave.Load(content, path, () => true);
    Assert(restored.ContentHash == content.CampaignFingerprint && restored.Warehouse.Single().Count == 1);
    Assert(File.ReadAllText(path) == serialized, "Loading must leave the source file intact.");
});
Check("Weapon range and impact masks save and reload every cell of the editor", () =>
{
    const int radius = WeaponPattern.MaskRadius;
    const int width = 2 * radius + 1;
    var cells = Enumerable.Range(0, width * width)
        .Select(index => new GridOffset(index % width - radius, index / width - radius)).ToList();
    const string id = "original:weapon:16";
    var contentPath = Path.Combine(project, "content");
    var packsPath = Path.Combine(scratch, "full-weapon-mask", "packs");
    var overridePath = ContentRegistry.OriginalOverridesPath(packsPath);
    var pattern = new WeaponPattern { Range = cells, Area = [.. cells] };
    var edited = new ContentPack { Id = "original" };
    edited.Weapons[id] = registry.Weapons[id] with { Pattern = pattern };
    byte[] data = JsonSerializer.SerializeToUtf8Bytes(edited, MapDocument.JsonOptions);
    var draft = ContentRegistry.Load(contentPath, packsPath, overridePath, data);
    Assert(draft.Weapons[id].Pattern!.Area.Count == 4225);
    AtomicFile.Write(overridePath, System.Text.Encoding.UTF8.GetString(data));
    var loaded = ContentRegistry.Load(contentPath, packsPath).Weapons[id].Pattern!;
    Assert(loaded.Range.SequenceEqual(cells) && loaded.Area.SequenceEqual(cells));
    loaded.Area.Add(new(radius, radius));
    Reject(loaded.Validate);
    loaded.Area[^1] = new(radius + 1, radius);
    Reject(loaded.Validate);
});
Check("Editable scene triggers cross a region, update objectives and replay deterministically", () =>
{
    var c = ContentRegistry.Load(Path.Combine(project, "content"), Path.Combine(project, "examples"));
    var scene = c.Scenarios["terrainlab:bridge"];
    scene.Spawns[0] = scene.Spawns[0] with { ScriptId = "hero" };
    scene.Spawns[1] = scene.Spawns[1] with { ScriptId = "opponent" };
    scene.Spawns[2] = scene.Spawns[2] with { ScriptId = "reserve", Dormant = true };
    scene.Variables["visited"] = 0;
    scene.ObjectiveSets = [
        new() { Id = "reach", Text = "抵达中继区", Rules = [
            new() { Name = "已抵达", Clauses = [new("expression", "scene.visited == 1")] }] },
        new() { Id = "destroy", Initial = false, Text = "击毁增援", Rules = [
            new() { Name = "击毁增援", Clauses = [new("destroy", Unit: "reserve")] }] }
    ];
    scene.Events.Add(new() { Id = "cross", Trigger = "move", Scope = "free", Team = 0, Unit = "hero",
        Region = new(2, 2, 2, 2), Condition = "event.x == 2 && scene.visited == 0", Effects = [
            new("set-variable", "visited", Value: 1), new("set-objective", "destroy"),
            new("deploy", Unit: "reserve", Parallel: 1), new("move-unit", X: 4, Y: 3, Unit: "hero", Parallel: 1)] });
    scene.Events.Add(new() { Id = "pulse", Trigger = "turn-start", Team = 0, MaxRuns = 2, Effects = [
        new("message", "回合提示")] });
    scene.Events.Add(new() { Id = "loss", Trigger = "unit-destroyed", Unit = "reserve", Effects = [
        new("message", "增援已击毁")] });
    scene.Events.Add(new() { Id = "result", Trigger = "objective-achieved", Effects = [
        new("message", "完成任务")] });
    scene.Events.Add(new() { Id = "finish-reserve", Trigger = "turn-start", Team = 0, Condition = "round >= 2", Effects = [
        new("strike", Unit: "hero", Target: "reserve", Blocked: true)] });
    c.Validate();
    var battle = TacticalBattle.Create(c, scene.Id, 41);
    var actor = battle.State.Units.First(unit => unit.ScriptId == "hero");
    var move = battle.Apply(battle.Command("move", actor.Id, 4, 2));
    Assert(move.Accepted && move.Events.Any(e => e.Kind == "scene-parallel" && e.Value == 2), move.Message);
    Assert(battle.SceneObjectiveText == "击毁增援" && battle.State.SceneVariables["visited"] == 1 &&
        battle.State.DeployedSceneUnits.Contains("reserve") && battle.State.Winner == null);
    Assert(battle.State.Units.Single(unit => unit.ScriptId == "hero").Y == 3);
    var followup = new List<BattleEvent>();
    while (battle.State.Round < 2)
    {
        var turn = battle.Apply(battle.Command("end-turn")); Assert(turn.Accepted, turn.Message);
        followup.AddRange(turn.Events);
    }
    Assert(followup.Any(e => e.Kind == "scene-strike") && followup.Any(e => e.Target == "增援已击毁") &&
        followup.Any(e => e.Target == "完成任务") && battle.State.Winner == 0);
    Assert(battle.Apply(battle.Command("collect-victory")).Accepted);
    while (battle.State.Round < 4) Assert(battle.Apply(battle.Command("end-turn")).Accepted);
    Assert(battle.State.SceneRuns["pulse"] == 2 && battle.CanFinishVictory(0) &&
        battle.SceneDiagnostics().Any(row => row.Name == "pulse" && row.Detail.Contains("2/2")));
    Assert(TacticalBattle.Replay(c, battle.State).State.Digest() == battle.State.Digest());
    var campaign = TacticalBattle.Create(c, scene.Id, 41, BattleMode.Campaign);
    Assert(campaign.Apply(campaign.Command("move", campaign.State.Units[0].Id, 4, 2)).Accepted &&
        campaign.SceneObjectiveText == "抵达中继区" && campaign.State.SceneVariables["visited"] == 0);
});

Check("Original scene override keeps the harbor script and edits its trigger in a validated draft", () =>
{
    var contentPath = Path.Combine(project, "content");
    const string id = "original:m1";
    var original = ContentRegistry.Load(contentPath);
    var pending = ContentRegistry.ReadOriginalPack(contentPath).Scenarios.Single(scene => scene.Id == id);
    var imported = original.Scenarios[id].ImportedScript!;
    var overlay = JsonSerializer.Deserialize<LegacySceneOverlay>(JsonSerializer.Serialize(imported))!;
    int row = overlay.Threads.FindIndex(thread => thread.Head.Opcode == 35);
    var round = overlay.Threads[row];
    round.Head.Operands[4] = 2;
    overlay.Debrief = [new("测试战后对白", 4)];
    pending.LegacyScript = overlay;
    pending.UseSceneScripts = false;
    pending.Conversations.Clear();
    var edits = new ContentPack { Id = "original", Scenarios = [pending] };
    var packs = Path.Combine(scratch, "legacy-story-draft", "packs");
    var overridePath = ContentRegistry.OriginalOverridesPath(packs);
    var c = ContentRegistry.Load(contentPath, packs, overridePath, JsonSerializer.SerializeToUtf8Bytes(edits));
    var campaign = c.Campaigns["original:campaign"];
    var save = CampaignSave.Create(c, campaign);
    Assert(campaign.PostMissionDialogue[id].Single().Text == "测试战后对白");
    Assert(c.Scenarios[id].ImportedScript!.Threads[row].Head.Operands[4] == 3);
    var battle = TacticalBattle.Create(c, id, 65, BattleMode.Campaign, save.Roster, fixedCampaignRoster: true);
    var events = new List<BattleEvent>();
    while (battle.State.Round < 2)
    {
        var turn = battle.Apply(battle.Command("end-turn")); Assert(turn.Accepted, turn.Message);
        events.AddRange(turn.Events);
    }
    Assert(events.Any(e => e.Kind == "scene-strike") && events.Any(e => e.Kind == "scene-message"));
    Assert(TacticalBattle.Replay(c, battle.State).State.Digest() == battle.State.Digest());
    Assert(!File.Exists(overridePath));
});

Check("Default pack contains all primary scene sources and the unified timelines", () =>
{
    string path = Path.Combine(project, "content");
    var raw = ContentRegistry.ReadOriginalPack(path);
    var resources = LegacyResources.ReadJar(Path.Combine(repo, "prototype", "装甲特战队.jar"));
    var ids = new[] { 0,1,2,3,4,5,6,7,8,50,51,52,53,54,55,80 };
    Assert(raw.StorySources.Count == 17);
    foreach (string name in ids.Select(id => $"ev{id}").Append("world.e"))
        Assert(JsonSerializer.Serialize(raw.StorySources[name]) == JsonSerializer.Serialize(LegacySceneScript.Read(resources[name].Data)), name);
    foreach (int id in ids)
    {
        var scene = raw.Scenarios.Single(scene => scene.Id == $"original:m{id}");
        Assert(scene.UseSceneScripts && scene.Events.Any(rule => rule.Trigger == "start") &&
            scene.Events.Any(rule => rule.Trigger == "source-check" && rule.ResultAlliance == 0));
        Assert(scene.Events.SelectMany(rule => rule.Effects).Any(effect => effect.Kind == "mission-briefing"));
    }
    var harbor = raw.Scenarios.Single(scene => scene.Id == "original:m1");
    Assert(harbor.Conversations.Any(block => block.Phase == "before-sortie") &&
        harbor.Conversations.Any(block => block.Phase == "success"));
});
Console.WriteLine($"{passed} passed, {failed} failed");
return failed == 0 ? 0 : 1;
