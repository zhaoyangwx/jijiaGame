namespace Jijia.Core;

internal static class LegacyScenarioData
{
    public static void Attach(ContentRegistry content)
    {
        var catalog = LegacyCatalog.Read(File.ReadAllBytes(content.ResolveAsset("primary", "fe")));
        foreach (var weapon in catalog.Weapons.Where(w => w.Combat != null && w.HasFlag(1)))
        {
            string main = "original:weapon:" + weapon.Id, alternate = "original:weapon:" + (weapon.Id + 1);
            if (!content.Weapons.ContainsKey(main) || !content.Weapons.ContainsKey(alternate)) continue;
            content.AlternateModes.Add(main, alternate); content.PrimaryModes.Add(alternate, main);
        }
        foreach (var entry in content.Weapons.Where(entry => entry.Key.StartsWith("original:weapon:", StringComparison.Ordinal) && entry.Value.Combat is not null))
        {
            var weapon = entry.Value;
            int shape = weapon.Combat![10];
            if (weapon.Pattern != null || shape is < 1 or > 6) continue;
            List<GridOffset> area = shape switch
            {
                1 => [new(0, 0), new(-1, -1), new(0, -1), new(1, -1)],
                2 => [new(0, 0), new(0, -1), new(0, -2)],
                _ => BlastMask(shape is 3 or 4 ? 1 : 2, shape is 3 or 5)
            };
            weapon.Pattern = new() { Area = area, RotateArea = shape is 1 or 2, HorizontalFirst = true, UseOriginalRange = true,
                CanFireAfterMove = weapon.Combat[9] != 1, FriendlyFire = true,
                SplashDamage = weapon.Type switch { 3 => "if(splash.primary, damage, damage / 2)", 4 => "if(splash.primary, damage, damage / 3)", _ => "damage" } };
        }
        LegacySceneScript ReadScript(string id) => content.StorySources.TryGetValue(id, out var script) ? script
            : LegacySceneScript.Read(File.ReadAllBytes(content.ResolveAsset("primary", id)));
        if (content.Campaigns.TryGetValue("original:campaign", out var campaign))
            campaign.OpeningDialogue = ReadScript("world.e").FirstDialogueInstructions().Select(op => LegacySceneScript.Dialogue(op, catalog, null, content)).ToList();

        foreach (var scene in content.Scenarios.Values.Where(s => s.Id.StartsWith("original:m", StringComparison.Ordinal)))
        {
            string mapId = scene.Id["original:".Length..];
            var script = ReadScript("ev" + mapId[1..]);
            var map = content.Maps[scene.Map];
            var trailer = new JavaData(map.OriginalTrailer);
            int count = trailer.U8();
            for (int i = 0; i < count; i++)
            {
                int kind = trailer.U8(), x = trailer.U8(), y = trailer.U8();
                string id = $"legacy-map-{i}";
                FieldPickup pickup = kind switch
                {
                    1 => new(id, ItemId(trailer.I8()), x, y, Legacy: true),
                    2 => new(id, null, x, y, trailer.I32(), Legacy: true),
                    3 => new(id, null, x, y, Legacy: true, Choices: Enumerable.Range(0, trailer.U8())
                        .Select(_ => new WeightedLoot(ItemId(trailer.I8()), trailer.U8())).ToArray()),
                    4 => new(id, null, x, y, trailer.I32(), trailer.I32(), Legacy: true),
                    _ => throw new InvalidDataException("未知原版地图掉落类型。")
                };
                if (!scene.UseCustomPickups) scene.Pickups.Add(pickup);
            }
            int startX = trailer.I8(), startY = trailer.I8();
            if (int.TryParse(mapId.AsSpan(1), out int number) && number is >= 50 and <= 55)
                scene.PracticeOrigin = new(startX, startY);

            var briefing = script.FirstDialogueInstructions().Select(op => LegacySceneScript.Dialogue(op, catalog, scene, content)).ToArray();
            if (!scene.UseSceneScripts && scene.Events.FirstOrDefault(e => e.Id == "opening-dialogue") is { } opening)
                opening.Effects = briefing.Select(line => new SceneEffect("message", line.Text, Dialogue: line)).ToList();
            else if (!scene.UseSceneScripts && briefing.Length > 0)
                scene.Events.Add(new() { Id = "opening-dialogue", Scope = "campaign",
                    Effects = briefing.Select(line => new SceneEffect("message", line.Text, Dialogue: line)).ToList() });

            // The victory thread ends with opcode 47; other grant instructions have their own triggers.
            foreach (var op in script.Groups.Skip(1).SelectMany(g => g).Where(t => t.Any(op => op.Opcode == 47)).SelectMany(t => t))
            {
                var args = new JavaData(op.Operands);
                if (op.Opcode == 24)
                {
                    foreach (int item in args.Signed(3))
                        if (ItemId(item) is string id) scene.VictoryItems.Add(id);
                    scene.VictoryMoney += args.I16();
                }
                else if (op.Opcode == 39 && args.U8() == 0 && args.U8() == 6) scene.VictoryMoney += args.I16();
            }
            foreach (var thread in script.Groups.Skip(1).SelectMany(g => g).Where(t => t is [{ Opcode: 51 }, { Opcode: 24 }, ..]))
            {
                int character = thread[0].Operands[2];
                var items = new JavaData(thread[1].Operands).Signed(3).Select(ItemId).OfType<string>().ToList();
                if (items.Count > 0) scene.DeathRewards.Add(character, items);
            }

            var placements = LegacyDeployment.Read(File.ReadAllBytes(content.ResolveAsset("primary", "p" + mapId[1..])))
                .Where(d => d.RecordKind == 0 && d.Hp > 0).ToArray();
            for (int i = 0; i < placements.Length; i++)
                if (placements[i].Team == 2 && ItemId(placements[i].SpecialWeapon) is string id)
                    content.Units[$"{scene.Id}:unit:{i}"].CarriedReward ??= id;
        }
        LegacyCampaignFlow.Attach(content, catalog, ReadScript, id =>
            LegacyDeployment.Read(File.ReadAllBytes(content.ResolveAsset("primary", "p" + id))));
        foreach (var scene in content.Scenarios.Values.Where(s => s.PracticeOrigin != null && s.Id.StartsWith("original:", StringComparison.Ordinal)))
            LegacyCampaignFlow.AttachPractice(content, catalog, scene, ReadScript("ev" + scene.Id["original:m".Length..]));
    }

    private static string? ItemId(int value) => value < 0 ? null : "original:weapon:" + value;

    private static List<GridOffset> BlastMask(int radius, bool diamond) =>
        Enumerable.Range(-radius, 2 * radius + 1).SelectMany(y => Enumerable.Range(-radius, 2 * radius + 1)
            .Where(x => !diamond || Math.Abs(x) + Math.Abs(y) <= radius).Select(x => new GridOffset(x, y))).ToList();
}
