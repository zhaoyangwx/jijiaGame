using System.Text.Json;

namespace Jijia.Core;

public sealed class BattleCheckpoint
{
    public int CheckpointVersion { get; set; } = 1;
    public required TacticalState Battle { get; set; }
    public CampaignSave? Campaign { get; set; }
    public List<DialogueLine> History { get; set; } = [];
    public int Controller { get; set; } = 1;
    public int Difficulty { get; set; } = 1;
    public List<string> PendingAllocations { get; set; } = [];
    public bool Autopilot { get; set; }
    public string? SelectedUnit { get; set; }
    public GridOffset? MovePreview { get; set; }
    public string? Objective { get; set; }

    public static bool IsBattleFile(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        return document.RootElement.TryGetProperty("CheckpointVersion", out _) || document.RootElement.TryGetProperty("Rules", out _);
    }

    public void Save(string path) => AtomicFile.Write(path, JsonSerializer.Serialize(this, MapDocument.JsonOptions));

    public static BattleCheckpoint Load(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        var root = document.RootElement;
        if (root.TryGetProperty("CheckpointVersion", out _))
        {
            var save = root.Deserialize<BattleCheckpoint>();
            if (save is not { CheckpointVersion: 1, Battle: not null, Controller: 0 or 1, Difficulty: >= 0 and <= 2, History: not null, PendingAllocations: not null } ||
                save.History.Any(line => line?.Text == null))
                throw new InvalidDataException("战斗进度格式无效。");
            return save;
        }
        if (root.TryGetProperty("Rules", out _) && root.Deserialize<TacticalState>() is { } legacy)
            return new() { Battle = legacy };
        throw new InvalidDataException("请选择战斗进度存档。");
    }

    public TacticalBattle Restore(ContentRegistry content, bool storyEntry)
    {
        var battle = new TacticalBattle(content, Battle);
        if (storyEntry && Campaign != null && Battle.Mode != BattleMode.Free)
        {
            Campaign.Validate(content);
            var stages = content.Campaigns[Campaign.Campaign].Stages;
            if (Battle.Mode == BattleMode.Campaign && (Battle.FixedCampaignRoster
                ? Campaign.Stage != stages.Count || !stages.Contains(Battle.Scenario)
                : Campaign.Stage >= stages.Count || stages[Campaign.Stage] != Battle.Scenario))
                throw new InvalidDataException("战斗关卡与战役进度不一致。");
        }
        else if (Battle.Mode != BattleMode.Free) battle.ContinueAsFree();
        return battle;
    }
}
