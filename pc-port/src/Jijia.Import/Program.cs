using Jijia.Core;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

try
{
    string root = Path.GetFullPath(args.Length > 0 ? args[0] : "..");
    string project = Path.Combine(root, "pc-port");
    string destination = Path.Combine(project, "content");
    if (args is [_, "--compile-scene-scripts"])
    {
        OriginalPackBuilder.CompileSceneScripts(destination);
        Console.WriteLine("Compiled default scene timelines and dialogue.");
        return 0;
    }
    string stageId = Guid.NewGuid().ToString("N");
    string content = Path.Combine(project, ".local", "import-stage-" + stageId);
    // Check resolved paths before directory moves; imports never move anything outside this project.
    string InsideProject(string p)
    {
        string full = Path.GetFullPath(p);
        if (!full.StartsWith(Path.GetFullPath(project) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("导入目录超出项目范围。");
        return full;
    }
    InsideProject(content); InsideProject(destination);
    string primary = Path.Combine(root, "prototype", args.Length > 1 ? args[1] : "装甲特战队.jar");
    string fallback = Path.Combine(root, "prototype", args.Length > 2 ? args[2] : "装甲前线2.jar");
    var a = LegacyResources.ReadJar(primary); var b = LegacyResources.ReadJar(fallback);
    var media = a.Concat(b.Where(e => !a.ContainsKey(e.Key))).ToDictionary(e => e.Key, e => e.Value);
    var provenance = new List<object>();
    int conflicts = 0, recovered = 0;
    foreach (var e in media.Values.OrderBy(e => e.Name))
    {
        if (e.Name.EndsWith(".class") || e.Name.EndsWith(".pak") || e.Name.StartsWith("META-INF/")) continue;
        bool fromFallback = !a.ContainsKey(e.Name);
        bool conflict = a.TryGetValue(e.Name, out var ea) && b.TryGetValue(e.Name, out var eb) && ea.Sha256 != eb.Sha256;
        if (conflict) conflicts++;
        if (fromFallback) recovered++;
        string target = Path.Combine(content, "legacy", e.Name);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!); File.WriteAllBytes(target, e.Data);
        if (conflict)
        {
            string alternative = Path.Combine(content, "alternatives", e.Name);
            Directory.CreateDirectory(Path.GetDirectoryName(alternative)!); File.WriteAllBytes(alternative, b[e.Name].Data);
        }
        provenance.Add(new { name = e.Name, archive = e.Archive, container = e.Container, sha256 = e.Sha256,
            fallback = fromFallback, conflict, alternativeSha256 = conflict ? b[e.Name].Sha256 : null });
    }
    string maps = Path.Combine(content, "maps"); Directory.CreateDirectory(maps);
    var catalog = LegacyCatalog.Read(a["fe"].Data);
    catalog.Source = Path.GetFileName(primary) + ":fe";
    AtomicFile.Write(Path.Combine(content, "catalog.json"), JsonSerializer.Serialize(catalog, MapDocument.JsonOptions));
    var regions = LegacySprite.ReadRegions(a["all.fr"].Data);
    string animationDir = Path.Combine(content, "animations"); Directory.CreateDirectory(animationDir);
    AtomicFile.Write(Path.Combine(animationDir, "regions.json"), JsonSerializer.Serialize(regions, MapDocument.JsonOptions));
    foreach (var sprite in a.Values.Where(e => e.Name.EndsWith(".spr")))
    {
        bool wide = sprite.Name.StartsWith("mov", StringComparison.Ordinal);
        int regionCount = wide ? LegacySprite.ReadRegions(a["mov.fr"].Data).Count : regions.Count;
        LegacySprite parsed;
        try { parsed = LegacySprite.Read(sprite.Data, regionCount, wide); }
        catch (Exception ex) { throw new InvalidDataException(sprite.Name + ": " + ex.Message, ex); }
        AtomicFile.Write(Path.Combine(animationDir, sprite.Name + ".json"), JsonSerializer.Serialize(parsed, MapDocument.JsonOptions));
    }
    string deployments = Path.Combine(content, "deployments"); Directory.CreateDirectory(deployments);
    foreach (var e in a.Values.Where(e => Regex.IsMatch(e.Name, @"^p\d+$")))
        AtomicFile.Write(Path.Combine(deployments, e.Name + ".json"), JsonSerializer.Serialize(LegacyDeployment.Read(e.Data), MapDocument.JsonOptions));
    int originals = 0;
    var originalMaps = new Dictionary<string, MapDocument>();
    foreach (var e in a.Values.Where(e => Regex.IsMatch(e.Name, @"^m\d+$")).OrderBy(e => int.Parse(e.Name[1..])))
    {
        var m = MapDocument.ReadOriginal(e.Name, e.Data); m.Source = e.Archive + ":" + e.Container + ":" + e.Name;
        m.Terrain = TerrainRules.From(catalog);
        originalMaps.Add(e.Name, m);
        m.Save(Path.Combine(maps, "original-" + e.Name + ".json")); originals++;
    }
    Directory.CreateDirectory(Path.Combine(content, "skills"));
    foreach (string file in new[] { "feed.png", "feed.sp" })
        File.Copy(Path.Combine(project, "src", "Jijia.Import", "Assets", file), Path.Combine(content, "skills", file));
    var originalPack = OriginalPackBuilder.Build(catalog, a, originalMaps, LegacyCatalog.Read(b["fe"].Data));
    string eventsDir = Path.Combine(content, "events");
    Directory.CreateDirectory(eventsDir);
    foreach (var resource in a.Values.Where(resource => resource.Name == "world.e" || Regex.IsMatch(resource.Name, @"^ev\d+$")))
    {
        var script = LegacySceneScript.Read(resource.Data);
        AtomicFile.Write(Path.Combine(eventsDir, resource.Name + ".json"), JsonSerializer.Serialize(script, MapDocument.JsonOptions));
    }
    originalPack.AssetBases.Add("original:aux", "primary");
    foreach (var e in a.Values.Where(e => b.TryGetValue(e.Name, out var other) && e.Sha256 != other.Sha256 &&
        (e.Name.EndsWith(".png") || e.Name.EndsWith(".pl") || e.Name.EndsWith(".fr") || e.Name.EndsWith(".spr") || e.Name == "m.p")))
        originalPack.Assets.Add("original:aux:" + e.Name, "alternatives/" + e.Name);
    AtomicFile.Write(Path.Combine(content, "original.pack.json"), JsonSerializer.Serialize(originalPack, MapDocument.JsonOptions));
    var tiles = LegacyResources.ReadTilePack(a["m.p"].Data);
    string tileDir = Path.Combine(content, "tiles"); Directory.CreateDirectory(tileDir);
    for (int i = 0; i < tiles.Count; i++) File.WriteAllBytes(Path.Combine(tileDir, i + ".png"), tiles[i]);
    string demo = Path.Combine(root, "demo", "jijiaGame", "jijiaGame", "bin", "Debug");
    string art = Path.Combine(content, "demo"); Directory.CreateDirectory(art);
    File.Copy(Path.Combine(demo, "map", "element.png"), Path.Combine(art, "element.png"), true);
    foreach (string name in new[] { "element_gt.png", "Cursor1.png", "Cursor2.png" })
        File.Copy(Path.Combine(root, "demo", "jijiaGame", "flashgame", name), Path.Combine(art, name), true);
    string weapons = Path.Combine(content, "weapons"); Directory.CreateDirectory(weapons);
    foreach (string f in Directory.GetFiles(Path.Combine(demo, "weapon"), "*.xml")) File.Copy(f, Path.Combine(weapons, Path.GetFileName(f)), true);
    string Hash(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();
    var report = new { schemaVersion = 1, primary = new { name = Path.GetFileName(primary), sha256 = Hash(primary) },
        fallback = new { name = Path.GetFileName(fallback), sha256 = Hash(fallback) },
        policy = "primary wins; fallback only for absent logical names; conflicts retained in alternatives; binary compatibility unverified",
        originalMaps = originals, demoMaps = 0, originalTiles = tiles.Count,
        fallbackResources = recovered, conflictingResources = conflicts, resources = provenance };
    AtomicFile.Write(Path.Combine(content, "import-report.json"), JsonSerializer.Serialize(report, MapDocument.JsonOptions));
    OriginalPackBuilder.CompileSceneScripts(content);
    string backup = InsideProject(Path.Combine(project, ".local", "import-history", stageId));
    Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
    bool hadContent = Directory.Exists(destination);
    if (hadContent) Directory.Move(InsideProject(destination), backup);
    try { Directory.Move(InsideProject(content), InsideProject(destination)); }
    catch { if (hadContent) Directory.Move(backup, InsideProject(destination)); throw; }
    Console.WriteLine($"Imported {originals} J2ME maps, {tiles.Count} PNG tiles; {recovered} fallback resources, {conflicts} conflicts retained.");
}
catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 1; }
return 0;
