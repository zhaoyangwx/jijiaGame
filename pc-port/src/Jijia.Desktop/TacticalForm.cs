using Jijia.Core;
using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using System.Text.Json;

namespace Jijia.Desktop;

public sealed partial class TacticalForm : GameWindow
{
    private readonly string project;
    private readonly ContentRegistry content;
    private readonly List<DialogueLine> storyHistory;
    private readonly DialogueZoom dialogueZoom;
    private readonly Dictionary<GameKeyAction, Keys[]> keyboard;
    private TacticalBattle battle;
    internal TacticalBattle CompletedBattle => battle;
    private readonly TileLibrary tiles;
    private readonly SpriteRenderer sprites;
    private readonly LegacyBattleArt battleArt;
    private readonly LegacyMenuArt menuArt;
    private readonly MapCanvas canvas;
    private readonly ComboBox scenario = Choice(250), controller = Choice(150);
    private readonly CheckBox autopilot = new() { Text = "AI托管", AutoSize = true, ForeColor = Color.White };
    private CancellationTokenSource? autopilotSearch;
    private bool AutoTeam => autopilot.Checked && battle.State.Team == (client?.Team ?? 0);
    private AiDifficulty difficulty;
    private readonly StatusText info = new() { Dock = DockStyle.Fill, ForeColor = Color.White, Padding = new Padding(10) };
    private readonly TextBox log = new() { Multiline = true, ReadOnly = true, Height = 105, Dock = DockStyle.Bottom,
        ScrollBars = ScrollBars.Vertical, Visible = false };
    private readonly CheckBox logToggle = new() { Text = "战斗日志", AutoSize = true, Dock = DockStyle.Right,
        ForeColor = Color.White, Padding = new Padding(8, 0, 10, 0) };
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 32 };
    private readonly PresentationClock watch = new();
    private sealed class PresentationClock
    {
        private readonly Stopwatch clock = Stopwatch.StartNew();
        private long stoppedTime;
        private long? frozenAt;
        public long ElapsedMilliseconds => (frozenAt ?? clock.ElapsedMilliseconds) - stoppedTime;
        public void Pause() => frozenAt ??= clock.ElapsedMilliseconds;
        public void Resume()
        {
            if (frozenAt is not long at) return;
            stoppedTime += clock.ElapsedMilliseconds - at;
            frozenAt = null;
        }
    }
    private sealed record ActionClip(int Code, long Start, long End, bool Loop = false, bool? Left = null);
    private readonly Dictionary<string, List<ActionClip>> actions = [];
    private readonly Dictionary<string, long> activationEnds = [];
    private readonly Dictionary<string, (List<Point> cells, long start, long end, int stepMs)> motions = [];
    private TacticalRoom? room;
    private TacticalClient? client;
    private RoomDefense? pendingDefense;
    private string? selected;
    private bool busy, closing;
    private long lastSync, lastAi;
    private long animationTail;
    private string? lastRenderError;
    private long renderTime;
    private long lastCanvasTick65 = -1, lastCanvasTick250 = -1;
    private Point? lastInfoHoverCell;
    private string? lastInfoSelected;
    private readonly Dictionary<(float Size, FontStyle Style), Font> cachedFonts = [];
    private readonly SolidBrush healthBarBrush = new(Color.Black);
    private readonly List<(TacticalUnit Unit, StoryUnitPose Pose)> sortedUnits = [];
    private readonly List<(int X, int Y)> expiredBreakingTiles = [];
    private (TacticalBattle? Battle, long Revision, string? UnitId) moveReachableKey;
    private IReadOnlyCollection<int> moveReachableCells = Array.Empty<int>();
    private readonly PointF[] pickupDiamond = new PointF[4];

    private Font CachedFont(float pixelSize, FontStyle style)
    {
        var key = (pixelSize, style);
        if (!cachedFonts.TryGetValue(key, out var font))
            cachedFonts[key] = font = new Font("Microsoft YaHei UI", pixelSize, style, GraphicsUnit.Pixel);
        return font;
    }
    private readonly string[] scenarioIds;
    internal const string BattleFileFilter = "战斗进度|*.battle.json|所有 JSON 存档|*.json";
    private readonly bool smoke;
    private readonly LegacyMusic? music;
    private static ComboBox Choice(int width) => new() { Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
    private static uint NewSeed() => BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4));
    public TacticalForm(string project, bool smoke = false, string? scenarioId = null, int mode = 1, int aiDifficulty = 1, int? initialZoom = null, CampaignSave? campaign = null, bool practice = false, List<DialogueLine>? history = null, bool replay = false,
        ContentRegistry? previewContent = null, TacticalBattle? preparedBattle = null,
        IReadOnlyDictionary<string, CharacterProgress>? freeRoster = null, bool sceneDraft = false, bool resumed = false, BattleCheckpoint? checkpointView = null)
    {
        this.project = project; this.smoke = smoke;
        string settings = Path.Combine(project, "user-data", "settings.json");
        var preferences = !smoke && File.Exists(settings) ? StartMenu.ReadPreferences(settings) : new StartMenu.Preferences();
        keyboard = GameKeyboard.Bindings(preferences.Keys);
        if (!smoke)
        {
            music = new(project);
            LegacyMusic.SetSoundFont(preferences.UseTimGm);
            LegacyMusic.SetEnabled(preferences.Music);
            Shown += (_, _) => { UpdateBattleMusic(); music.Show(); };
            Disposed += (_, _) => music.Dispose();
        }
        difficulty = (AiDifficulty)aiDifficulty;
        if (smoke)
        {
            string path = Path.Combine(project, ".local", $"battle-interface-zoom-smoke-{Guid.NewGuid():N}.txt");
            dialogueZoom = new(path);
            Disposed += (_, _) => File.Delete(path);
        }
        else dialogueZoom = DialogueZoom.ForProject(project);
        storyHistory = history ?? [];
        if (smoke) File.WriteAllText(Path.Combine(project, ".local", "tactical-trace.txt"), "constructor-start\n");
        Text = $"装甲 · 原版核心战斗 {typeof(TacticalForm).Assembly.GetName().Version!.ToString(3)}";
        StartPosition = FormStartPosition.Manual;
        Font = new Font("Microsoft YaHei UI", 9); BackColor = Color.FromArgb(25, 35, 45);
        content = preparedBattle?.Content ?? previewContent ?? ContentRegistry.Load(Path.Combine(project, "content"), smoke ? Path.Combine(project, "examples") : Path.Combine(project, "user-data", "packs"));
        if (smoke) File.AppendAllText(Path.Combine(project, ".local", "tactical-trace.txt"), "content-loaded\n");
        scenarioIds = previewContent != null && scenarioId != null ? [scenarioId] :
            content.Scenarios.Values.Where(scene => content.SupportsFreePlay(scene) || (campaign != null || resumed) && scene.Id == scenarioId)
                .Select(scene => scene.Id).ToArray();
        int startIndex = scenarioId == null ? 0 : Array.IndexOf(scenarioIds, scenarioId);
        if (startIndex < 0) throw new InvalidDataException("Scenario unavailable.");
        campaign?.Validate(content);
        var startingScene = content.Scenarios[scenarioIds[startIndex]];
        bool previewPractice = previewContent != null && startingScene.PracticeOrigin != null;
        var previewRoster = previewPractice ? CampaignSave.Create(content, content.Campaigns["original:campaign"]).Roster : null;
        battle = preparedBattle ?? TacticalBattle.Create(content, scenarioIds[startIndex], smoke ? 1 : NewSeed(),
            practice || previewPractice ? BattleMode.Practice :
                campaign != null || previewContent != null && !startingScene.Ready ? BattleMode.Campaign : BattleMode.Free,
            campaign?.Roster ?? previewRoster ?? freeRoster, campaign?.Warehouse.Count ?? 0,
            practice || replay ? null : campaign?.TemporaryProfiles, fixedCampaignRoster: replay);
        tiles = new TileLibrary(Path.Combine(project, "content"), content); sprites = new SpriteRenderer(content); battleArt = new LegacyBattleArt(content);
        menuArt = new(content);
        if (smoke)
        {
            File.AppendAllText(Path.Combine(project, ".local", "tactical-trace.txt"), "sprite-warmup\n");
            using var probe = new Bitmap(256, 256); using var graphics = Graphics.FromImage(probe);
            foreach (var unit in battle.State.Units)
            {
                var b = battle.Blueprint(unit); File.AppendAllText(Path.Combine(project, ".local", "tactical-trace.txt"), "sprite " + b.Sprite + "\n");
                sprites.Draw(graphics, b.Sprite, 0, 0, 128, 128, 2, false, b.Kind == 1 && unit.Team == 0 ? 1 : 0, b.Palette, b.AssetVersion);
            }
        }
        canvas = new(battle.State.Map, tiles) { DragActions = false, ShowBlocked = false };
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(8) };
        toolbar = top;
        var footer = new Panel { Dock = DockStyle.Bottom };
        footer.Controls.Add(info);
        footer.Controls.Add(logToggle);
        logToggle.CheckedChanged += (_, _) => log.Visible = logToggle.Checked;
        Controls.Add(canvas); Controls.Add(log); Controls.Add(footer); Controls.Add(top);
        Button Add(string name, Func<Task> action)
        {
            var b = new Button { Text = name, AutoSize = true, Padding = new Padding(4), BackColor = Color.FromArgb(54, 73, 88), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            b.GotFocus += (_, _) => b.FlatAppearance.BorderColor = Color.Gold;
            b.LostFocus += (_, _) => b.FlatAppearance.BorderColor = Color.White;
            b.Click += async (_, _) => { if (!dialogue.Visible && !missionResult.Visible && !playingStory) await Run(action); }; top.Controls.Add(b); return b;
        }
        resumeBattle = new LegacyMenuButton(menuArt) { Text = "继续战斗", AutoSize = true, Visible = false };
        resumeBattle.Click += (_, _) => SetBattlePause(false);
        top.Controls.Add(resumeBattle);
        scenario.Items.AddRange(scenarioIds.Select(id => content.Scenarios[id]).Select(scene => (object)(scene.CampaignName ?? scene.Name)).ToArray()); scenario.SelectedIndex = startIndex; top.Controls.Add(scenario);
        Add("新对局", async () => { await Offline(); battle = TacticalBattle.Create(content, scenarioIds[scenario.SelectedIndex], NewSeed(), roster: freeRoster); selected = null; PlaceTacticalCursor(); UpdateState(); canvas.Fit(); QueueOpening(); Write(content.Scenarios[battle.State.Scenario].Notes); });
        controller.Items.AddRange(["本机轮流操作", "对战电脑"]); controller.SelectedIndex = mode == 1 ? 1 : 0; top.Controls.Add(controller);
        Add("结束回合", () => Send(battle.Command("end-turn")));
        top.Controls.Add(autopilot);
        var musicToggle = new CheckBox { Text = "音乐", Checked = preferences.Music, AutoSize = true, ForeColor = Color.White };
        musicToggle.CheckedChanged += (_, _) =>
        {
            if (smoke) return;
            var current = File.Exists(settings) ? StartMenu.ReadPreferences(settings) : new StartMenu.Preferences();
            Directory.CreateDirectory(Path.GetDirectoryName(settings)!);
            AtomicFile.Write(settings, System.Text.Json.JsonSerializer.Serialize(current with { Music = musicToggle.Checked }, MapDocument.JsonOptions));
            LegacyMusic.SetEnabled(musicToggle.Checked);
        };
        top.Controls.Add(musicToggle);
        autopilot.CheckedChanged += (_, _) =>
        {
            autopilotSearch?.Cancel();
            if (AutoTeam) { selected = null; ResetInteraction(); UpdateInfo(); }
        };
        Add("武器排序", ReorderEquipment);
        Add("人物属性", EditBattleProfile);
        Add("剧情回顾", ShowDialogueHistory);
        objectiveButton = Add("任务目标", ShowMissionObjective);
        objectiveButton.Visible = MissionObjective() != null;
        cheatButton = Add("作弊", ShowCheatMenu);
        foreach (var (name, command) in new[] { ("AP回复剂", "ap"), ("血量恢复", "hp"), ("一键装弹", "reload"),
            ("行动力恢复", "actions"), ("解锁／恢复武器适性和等级限制", "weapons"), ("卫星加农炮", "satellite") })
            cheatMenu.Items.Add(name, null, async (_, _) => await Run(async () =>
            {
                if (room != null || client != null) return;
                ResetInteraction();
                await Send(battle.Command("cheat", target: command));
            }));
        finishCollection = Add("结束关卡", () => ChooseVictory("finish-victory"));
        var reveal = new ToolStripMenuItem("显示隐藏物品") { CheckOnClick = true };
        reveal.CheckedChanged += (_, _) => { revealPickups = reveal.Checked; canvas.Invalidate(); };
        cheatMenu.Items.Add(reveal);
        finishCollection.Visible = false;
        Add("保存战斗", () =>
        {
            if (room != null || client != null) throw new InvalidOperationException("请在本机战斗中保存进度。");


            using var file = new SaveFileDialog { Filter = BattleFileFilter, DefaultExt = "battle.json",
                InitialDirectory = Path.Combine(project, "user-data"), FileName = "战斗进度.battle.json", OverwritePrompt = true };
            if (file.ShowDialog(this) == DialogResult.OK)
            {
                battle.Validate();
                new BattleCheckpoint { Battle = battle.State, Campaign = campaign, History = storyHistory,
                    PendingAllocations = [.. pendingAllocations], Autopilot = autopilot.Checked,
                    Controller = controller.SelectedIndex, Difficulty = (int)difficulty, Objective = currentObjective?.Text, SelectedUnit = selected,
                    MovePreview = moveDestination is Point move ? new(move.X, move.Y) : null }.Save(file.FileName);
                Write("战斗进度已保存。");
            }
            return Task.CompletedTask;
        });
        Add("读取战斗", async () =>
        {
            using var file = new OpenFileDialog { Filter = BattleFileFilter, InitialDirectory = Path.Combine(project, "user-data") };
            if (file.ShowDialog(this) != DialogResult.OK) return;
            var checkpoint = BattleCheckpoint.Load(file.FileName);
            var loaded = checkpoint.Restore(content, storyEntry: false);
            await Offline();
            battle = loaded;
            int sceneIndex = Array.IndexOf(scenarioIds, battle.State.Scenario);
            if (sceneIndex >= 0) scenario.SelectedIndex = sceneIndex;
            controller.SelectedIndex = checkpoint.Controller;
            difficulty = (AiDifficulty)checkpoint.Difficulty;
            selected = null; autopilot.Checked = false;
            storyHistory.Clear(); storyHistory.AddRange(checkpoint.History);
            PlaceTacticalCursor(); UpdateState(); canvas.Fit(); RestoreCheckpointView(checkpoint);
        });
        if (sceneDraft)
        {
            var debug = new TextBox { Dock = DockStyle.Bottom, Height = 170, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(35, 50, 62), ForeColor = Color.White, Visible = false };
            Add("脚本调试", () => { debug.Visible = !debug.Visible; RefreshDiagnostics(); return Task.CompletedTask; });
            Controls.Add(debug);
            debug.BringToFront();
            void RefreshDiagnostics()
            {
                if (!debug.Visible) return;
                var text = string.Join(Environment.NewLine, battle.SceneDiagnostics().Select(entry =>
                    $"{(entry.Matches ? "●" : "○")} {entry.Name}  {entry.Detail}"));
                if (debug.Text != text) debug.Text = text;
            }
            var inspect = new System.Windows.Forms.Timer { Interval = 250, Enabled = true };
            inspect.Tick += (_, _) => RefreshDiagnostics();
            Disposed += (_, _) => inspect.Dispose();
        }
        var host = new TextBox { Width = 170, Text = "127.0.0.1" }; top.Controls.Add(host);
        var port = new NumericUpDown { Minimum = 1024, Maximum = 65535, Value = 24518, Width = 105 }; top.Controls.Add(port);
        var lan = new CheckBox { Text = "允许局域网连接", AutoSize = true, ForeColor = Color.White }; top.Controls.Add(lan);
        Add("创建房间", async () => { await Offline(); battle = TacticalBattle.Create(content, scenarioIds[scenario.SelectedIndex], NewSeed(), roster: freeRoster); room = new(battle, lan.Checked ? IPAddress.Any : IPAddress.Loopback, (int)port.Value); battle = new(content, room.Local().State!); selected = null; PlaceTacticalCursor(); UpdateState(); canvas.Fit(); Write("房间已创建，队伍 0；客户端需使用完全相同的内容包。端口 " + room.Port); });
        Add("加入房间", async () =>
        {
            await Offline(); var candidate = new TacticalClient();
            try { var reply = await candidate.Connect(host.Text.Trim(), (int)port.Value, content.Fingerprint); client = candidate; battle = new(content, reply.State!); selected = null; PlaceTacticalCursor(); UpdateState(); canvas.Fit(); Write("加入队伍 " + client.Team); }
            catch { await candidate.DisposeAsync(); throw; }
        });
        Add("离开房间", async () => { await Offline(); Write("已返回本机模式。"); });
        Add("跳过动画", () => { actions.Clear(); motions.Clear(); explosions.Clear(); impactEffects.Clear(); breakingTiles.Clear(); healthChanges.Clear(); banners.Clear(); levelBanners.Clear(); pickupBanners.Clear(); animationTail = 0; for (int i = 0; i < feedback.Count; i++) feedback[i] = feedback[i] with { Start = watch.ElapsedMilliseconds }; menuAfter = menuAfter > 0 ? watch.ElapsedMilliseconds + 1 : 0; canvas.Invalidate(); return Task.CompletedTask; });
        foreach (int scale in new[] { 1, 2, 4 }) Add(scale + "×", () => { canvas.SetScale(scale); return Task.CompletedTask; });
        Add("适应", () => { canvas.Fit(); return Task.CompletedTask; });
        if (campaign != null || previewContent != null)
        {
            var unavailable = new HashSet<string> { "新对局", "读取战斗", "创建房间", "加入房间", "离开房间" };
            if (previewContent != null) unavailable.Add("保存战斗");
            foreach (Control control in top.Controls)
                if (unavailable.Contains(control.Text) || control == scenario || control == controller || control == host || control == port || control == lan) control.Visible = false;
            Add(previewContent == null ? "返回整备" : sceneDraft ? "返回场景编辑" : "返回地图编辑", () => { if (previewContent != null || !dialogue.Visible && !playingStory) Close(); return Task.CompletedTask; });
        }
        canvas.DrawWorldUnits += DrawUnits;
        canvas.DrawAboveForeground += DrawBattleOverlay;
        canvas.DisplayTile = DisplayMapTile;
        canvas.HasDynamicTiles = () => breakingTiles.Count > 0;
        commandMenu.Paint += (_, e) => menuArt.DrawGround(e.Graphics, commandMenu.ClientRectangle, Math.Max(1, commandMenu.DeviceDpi / 96));
        commandMenu.MouseDown += CancelMenuOnRightClick;
        canvas.Controls.Add(commandMenu);
        ConfigureBattleMessages();
        ConfigureCounterPrompt();
        GameKeyboard.Attach(this, HandleBattleKey);
        canvas.CellAction += async (x, y, button) => await Run(() => HandleCell(x, y, button));
        canvas.MouseDown += async (_, e) =>
        {
            var cell = canvas.Cell(e.Location);
            if (e.Button == MouseButtons.Right && !canvas.Map.Contains(cell.X, cell.Y))
                await Run(() => HandleCell(cell.X, cell.Y, e.Button));
        };
        ConfigureBattleInterfaceZoom(top, footer);
        info.Paint += DrawStatusPreview;
        canvas.Hover += (x, y) => { if (!battlePaused) PointAtCell(x, y); };
        timer.Tick += async (_, _) =>
        {
            if (battlePaused)
            {
                if (!busy && !closing && (room != null || client != null) && Environment.TickCount64 - pausedSync > 300)
                {
                    pausedSync = Environment.TickCount64;
                    await Run(async () => AcceptSnapshot(room != null ? room.Local() : await client!.Request(new("sync"))));
                }
                return;
            }
            InteractionTick();
            long tickNow = watch.ElapsedMilliseconds;
            long tick65 = tickNow / LegacyFloatMotion.TickMilliseconds;
            long tick250 = tickNow / 250;
            bool continuous = motions.Count > 0 || healthChanges.Count > 0 || playingStory || storyCameraFollower != null;
            if (continuous || tick65 != lastCanvasTick65 || tick250 != lastCanvasTick250)
            {
                lastCanvasTick65 = tick65;
                lastCanvasTick250 = tick250;
                canvas.Invalidate();
            }
            if ((hoverCell != null || Selected() != null) && (healthChanges.Count > 0 || hoverCell != lastInfoHoverCell || selected != lastInfoSelected))
            {
                lastInfoHoverCell = hoverCell;
                lastInfoSelected = selected;
                info.Invalidate();
            }
            if (missionResult.Visible)
            {
                if (completionDeadline > 0 && watch.ElapsedMilliseconds >= completionDeadline) AdvanceMissionResult();
                return;
            }
            if (busy || closing || smoke) return;
            if (!dialogue.Visible && watch.ElapsedMilliseconds >= animationTail && pendingAllocations.TryDequeue(out string? promoted))
            {
                var unit = battle.State.Units.FirstOrDefault(actor => actor.Id == promoted);
                if (unit is { Alive: true }) await Run(() => EditBattleProfile(unit, automatic: true));
                return;
            }
            RefreshBattleMessages();
            if (pendingDefense is { } defense && defense.Team == (client?.Team ?? 0) && !dialogue.Visible &&
                !playingStory && watch.ElapsedMilliseconds >= animationTail)
            {
                await Run(async () =>
                {
                    bool automatic = autopilot.Checked;
                    var option = automatic ? null : await AskCounter(defense.Defender, defense.Options);
                    var reaction = new RoomReaction(defense.AttackId, option?.Slot ?? -1, option?.Alternate ?? false, automatic);
                    var reply = room != null ? room.Local(reaction: reaction) : await client!.Request(new("reaction", Reaction: reaction));
                    AcceptSnapshot(reply);
                    if (!reply.Accepted) Write(reply.Message);
                });
            }
            else if ((room != null || client != null) && watch.ElapsedMilliseconds - lastSync > 300)
            {
                lastSync = watch.ElapsedMilliseconds;
                await Run(async () => { var reply = room != null ? room.Local() : await client!.Request(new("sync")); AcceptSnapshot(reply); });
            }
            else if (dialogue.Visible || playingStory || victoryPrompt.Visible || pendingDefense != null) return;
            else if (client == null && battle.CanAutoAdvance) await Run(AdvanceCompletedTurn);
            else if ((AutoTeam || room == null && client == null && controller.SelectedIndex == 1 && battle.State.Team != 0) && battle.State.Winner == null && watch.ElapsedMilliseconds >= animationTail && watch.ElapsedMilliseconds - lastAi > 450)
            {
                lastAi = watch.ElapsedMilliseconds;
                await Run(async () =>
                {
                    if (!AutoTeam) { await Send(new TacticalAi(difficulty).Plan(battle), true); return; }
                    var snapshot = new TacticalBattle(content, battle.State);
                    using var search = new CancellationTokenSource();
                    autopilotSearch = search;
                    try
                    {
                        var planner = new TacticalAi(AiDifficulty.Hard, trainParty: true, opposingDifficulty: difficulty, cancellation: search.Token);
                        var command = await Task.Run(() => planner.Plan(snapshot), search.Token);
                        if (!search.IsCancellationRequested && AutoTeam && !closing && !battlePaused && battle.State.Revision == command.Revision)
                        {
                            var actor = battle.State.Units.FirstOrDefault(u => u.Id == command.Unit);
                            if (actor != null)
                            {
                                MoveBattleCursor(new(actor.X, actor.Y));
                                var target = battle.State.Units.FirstOrDefault(u => u.Id == command.Target);
                                if (target != null) MoveBattleCursor(new(target.X, target.Y));
                                else if (command.Kind is "move" or "attack") MoveBattleCursor(new(command.X, command.Y));
                            }
                            await Send(command, true);
                        }
                    }
                    catch (OperationCanceledException) when (search.IsCancellationRequested) { }
                    finally { autopilotSearch = null; }
                });
            }
        };
        Shown += (_, _) => { if (smoke) File.AppendAllText(Path.Combine(project, ".local", "tactical-trace.txt"), "shown\n"); PlaceTacticalCursor(); UpdateState(); canvas.Fit(); if (initialZoom is int scale) canvas.SetScale(scale); timer.Start(); if (smoke) BeginInvoke(() => { try { Smoke(); } catch (Exception e) { File.WriteAllText(Path.Combine(project, "outputs", "tactical-smoke-error.txt"), e.ToString()); Environment.ExitCode = 1; } Close(); }); };
        if (!smoke) Shown += (_, _) =>
        {
            if (resumed)
            {
                RestoreCheckpointView(checkpointView!);
            }
            else QueueOpening();
        };
        FormClosing += async (_, e) =>
        {
            if (closing) return;
            closing = true;
            autopilotSearch?.Cancel();
            CompleteCounterChoice(null, canceled: true);
            if (room == null && client == null) return;
            e.Cancel = true;
            timer.Stop();
            await Offline();
            Close();
        };
        FormClosed += (_, _) => { timer.Stop(); timer.Dispose(); menuTips.Dispose(); cheatMenu.Dispose(); sprites.Dispose(); battleArt.Dispose(); tiles.Dispose(); foreach (var icon in skillIcons.Values) icon.Dispose(); foreach (var f in cachedFonts.Values) f.Dispose(); healthBarBrush.Dispose(); bannerBackdropBrush.Dispose(); cachedTurnBanner?.Dispose(); gaugeBackgroundBrush.Dispose(); gaugeInteriorBrush.Dispose(); gaugeHpBrush.Dispose(); gaugeApBrush.Dispose(); };
        Disposed += (_, _) => menuArt.Dispose();
        Write("原版核心、动态指令菜单、表达式技能/物品已接入。选单位后可先用技能，或预览移动再选择行动；右键 / Esc 返回。剧情模式已接入序章与第一个可出击场景。");
        if (smoke) File.AppendAllText(Path.Combine(project, ".local", "tactical-trace.txt"), "constructor-end\n");
    }

    protected override void OnLoad(EventArgs e)
    {
        var screen = Owner == null ? Screen.FromPoint(Cursor.Position) : Screen.FromControl(Owner);
        Bounds = DefaultBattleBounds(screen.Bounds.Size, screen.WorkingArea);
        base.OnLoad(e);
    }

    private static Rectangle DefaultBattleBounds(Size resolution, Rectangle workArea)
    {
        // Reserve 56 screen pixels at 1080p (112 at 4K), and fit inside the taskbar-free work area.
        int maxHeight = Math.Min(resolution.Height * 128 / 135, workArea.Height);
        int units = Math.Min(maxHeight / 4, workArea.Width / 3);
        int width = units * 3, height = units * 4;
        return new Rectangle(workArea.Left + (workArea.Width - width) / 2, workArea.Top, width, height);
    }
    private TacticalUnit? Selected() => View.State.Units.FirstOrDefault(u => u.Id == selected);
    private void RestoreCheckpointView(BattleCheckpoint checkpoint)
    {
        autopilot.Checked = checkpoint.Autopilot;
        foreach (string promoted in checkpoint.PendingAllocations) pendingAllocations.Enqueue(promoted);
        if (checkpoint.Objective != null && checkpoint.Battle.Mode == battle.State.Mode)
            currentObjective = (battle.State.Scenario, checkpoint.Objective);
        if (battle.State.Units.FirstOrDefault(u => u.Id == checkpoint.SelectedUnit && u.Alive && !u.Acted && u.Team == battle.State.Team) is { } unit)
        {
            selected = unit.Id;
            if (checkpoint.MovePreview is { } move)
            {
                var preview = new TacticalBattle(content, battle.State);
                if (preview.Apply(preview.Command("move", unit.Id, move.X, move.Y)).Accepted)
                {
                    movePreview = preview;
                    moveDestination = new(move.X, move.Y);
                    menuAfter = watch.ElapsedMilliseconds + 1;
                }
            }
            var focus = moveDestination ?? new Point(unit.X, unit.Y);
            MoveBattleCursor(focus);
        }
        UpdateState();
        RefreshBattleMessages();
    }

    private bool CanControl() => !AutoTeam && pendingDefense == null && (room != null ? battle.State.Team == 0 :
        client != null ? battle.State.Team == client.Team : controller.SelectedIndex == 0 || battle.State.Team == 0);
    private async Task Run(Func<Task> action)
    {
        if (busy || closing) return; busy = true;
        try { await action(); }
        catch (OperationCanceledException) when (closing) { }
        catch (Exception e) { Write("操作失败：" + e.Message); if (client != null) await Offline(); }
        finally { busy = false; }
    }
    private void Write(string message) => log.AppendText(LegacyDialogueText.Plain(message) + Environment.NewLine);
    private async Task Offline()
    {
        if (client != null) { await client.DisposeAsync(); client = null; }
        if (room != null) { battle = new(content, room.Local().State!); await room.DisposeAsync(); room = null; }
        pendingDefense = null;
        missionResult.Hide(); completionDeadline = 0;
        storyCues.Clear(); storyPoses.Clear(); storyCameraFollower = null; pendingAllocations.Clear(); playingStory = initialStory = storyBlackout = false; dialogue.Reset(); victoryPrompt.Hide();
        currentObjective = null; reviewingObjective = false;
        actions.Clear(); activationEnds.Clear(); motions.Clear(); feedback.Clear(); explosions.Clear(); impactEffects.Clear(); breakingTiles.Clear(); healthChanges.Clear(); banners.Clear(); levelBanners.Clear(); pickupBanners.Clear(); animationTail = 0; ResetInteraction(); UpdateInfo();
    }
    private async Task<bool> Send(TacticalCommand command, bool fromAi = false)
    {
        bool reorder = command.Kind == "reorder-weapon";
        bool choice = command.Kind is "collect-victory" or "finish-victory";
        if (pendingDefense != null) { Write("正在等待受击方选择反击。"); return false; }
        if (dialogue.Visible || (playingStory || victoryPrompt.Visible && !choice) && command.Kind != "allocate") return false;
        if (!(reorder || choice || command.Kind == "allocate") && !fromAi && !CanControl()) { Write("当前轮到电脑或其他队伍。"); return false; }
        if (!reorder && command.Kind is not ("cancel-skill-move" or "allocate") && watch.ElapsedMilliseconds < animationTail) { Write("正在播放动作；可以点击“跳过动画”继续。"); return false; }
        if ((room != null && command.Team != 0) || (client != null && command.Team != client.Team)) { Write("当前轮到其他队伍。"); return false; }
        if (room != null || client != null)
        {
            var reply = room != null ? room.Local(command) : await client!.Request(new("command", Command: command));
            AcceptSnapshot(reply);
            if (!reply.Accepted || reply.Defense != null) Write(reply.Message);
            return reply.Accepted;
        }
        else
        {
            command = await SelectCounter(command);
            var result = ApplyAnimated(battle, command); Write(result.Message); UpdateState(); RefreshBattleMessages(); return result.Accepted;
        }
    }
    private CommandResult ApplyAnimated(TacticalBattle simulation, TacticalCommand command)
    {
        var before = simulation.State.Units.FirstOrDefault(u => u.Id == command.Unit);
        List<Point>? path = null;
        int moveX = command.MoveX < 0 ? command.X : command.MoveX, moveY = command.MoveY < 0 ? command.Y : command.MoveY;
        bool ownPreview = command.IncludesMove && movePreview != null && selected == command.Unit;
        if ((command.Kind == "move" || command.IncludesMove && !ownPreview) && before != null && simulation.State.Map.Contains(moveX, moveY) && simulation.Reachable(before).TryGetValue(simulation.State.Map.Index(moveX, moveY), out var route))
            path = new[] { new Point(before.X, before.Y) }.Concat(route.Cells.Select(i => new Point(i % simulation.State.Map.Width, i / simulation.State.Map.Width))).ToList();
        bool previouslyActed = before?.Acted == true;
        var remainingHp = simulation.State.Units.ToDictionary(unit => unit.Id, unit => unit.Hp);
        var result = simulation.Apply(command); if (!result.Accepted) return result;
        long now = Math.Max(watch.ElapsedMilliseconds, animationTail);
        if (path != null)
        {
            long end = now + (path.Count - 1) * 130; motions[command.Unit] = (path, now, end, 130);
            AddClip(command.Unit, new(simulation.Blueprint(before!).Actions.GetValueOrDefault("move", 1), now, end, true)); animationTail = end; now = end;
        }
        string? volleyActor = null; long volleyStart = now, volleyEnd = now, volleyImpact = now, lastHitImpact = now; var reacted = new HashSet<string>();
        long Queue(TacticalUnit unit, string key, int fallback, long start, bool attack = false, bool? left = null)
        {
            var b = simulation.Blueprint(unit); int code = b.Actions.GetValueOrDefault(key, fallback);
            string profile = b.AssetVersion;
            var sprite = sprites.Sprite(b.Sprite, profile);
            var action = sprite.Actions.FirstOrDefault(a => a.Code == code);
            if (action == null) { if (attack) volleyImpact = start; return start; }
            int total = action.Keys.Sum(k => k.Ticks);
            long end = start + total * (long)LegacyFloatMotion.TickMilliseconds;
            if (attack)
            {
                int impactTick = action.Metadata >= 0 && action.Metadata < action.Keys.Count
                    ? action.Keys.Take(action.Metadata).Sum(k => k.Ticks) : total;
                volleyImpact = start + (impactTick + 1L) * LegacyFloatMotion.TickMilliseconds;
            }
            AddClip(unit.Id, new(code, start, end, Left: left));
            return end;
        }
        var feedbackPerUnit = new Dictionary<string, int>();
        bool turnChanged = result.Events.Any(e => e.Kind == "turn");
        long recoveryStart = now;
        long skillImpact = now;
        if (turnChanged)
        {
            if (!ReferenceEquals(simulation, movePreview)) selected = null;
            int perspective = client?.Team ?? 0;
            bool friendly = simulation.State.Alliances.GetValueOrDefault(perspective, perspective) == simulation.State.Alliances[simulation.State.Team];
            recoveryStart += TurnBannerLength;
            banners.Add(new(friendly, simulation.State.Round, now, recoveryStart));
            volleyEnd = Math.Max(volleyEnd, recoveryStart);
        }
        foreach (var e in result.Events)
        {
            if (e.Kind == "revive" && e.Aim is { } origin)
            {
                var revived = simulation.State.Units.First(unit => unit.Id == e.Unit);
                explosions.Remove(revived.Id);
                recoveryStart = Math.Max(recoveryStart, QueueSlide(revived, origin, now));
            }
            if (e.Kind is "pickup" or "money" && !ReferenceEquals(simulation, movePreview))
                volleyEnd = QueuePickup(e, volleyEnd);
            if (e.Kind == "reload" && before != null && !ReferenceEquals(simulation, movePreview) &&
                simulation.State.Alliances[before.Team] == simulation.State.Alliances[client?.Team ?? 0])
            {
                string name = simulation.Weapon(before, command.Weapon).Name;
                pickupBanners.Add(new("装弹完毕", -1, volleyEnd, volleyEnd + 1200, name));
                volleyEnd += 1200;
            }
            if (e.Kind == "skill")
            {
                (skillImpact, volleyEnd) = QueueSkill(simulation, e, volleyEnd);
                continue;
            }
            if (e.Kind is "experience" or "level")
            {
                var promoted = simulation.State.Units.First(u => u.Id == e.Unit);
                if (e.Kind == "experience") QueueFeedback(e, promoted, volleyEnd, 0);
                else
                {
                    levelBanners.Add(new(simulation.Blueprint(promoted).Name, promoted.X, promoted.Y, e.Previous, e.Value, volleyEnd, volleyEnd + 1500, e.NewSkillAvailable));
                    if (room == null && client == null && promoted is { Team: 0, Temporary: false, Progress: not null })
                        pendingAllocations.Enqueue(promoted.Id);
                    volleyEnd += 1500;
                }
            }
            if (e.Kind == "survival")
            {
                var protectedUnit = simulation.State.Units.First(unit => unit.Id == e.Unit);
                volleyEnd = Math.Max(volleyEnd, QueueImpact(protectedUnit.X, protectedUnit.Y, lastHitImpact, SkillEffectAction));
            }
            if (e.Kind == "tile-break" && e.Aim is { } tile)
            {
                long effectEnd = QueueImpact(tile.X, tile.Y, volleyActor == e.Unit ? volleyImpact : now, ExplosionAction);
                if (e.PreviousTiles is { Length: 3 } previousTiles)
                    breakingTiles[(tile.X, tile.Y)] = new(previousTiles, effectEnd);
                volleyEnd = Math.Max(volleyEnd, effectEnd);
            }
            if (e.Kind == "satellite-impact")
            {
                var target = simulation.State.Units.First(u => u.Id == e.Unit);
                QueueExplosion(target, now, action: 15);
                volleyEnd = Math.Max(volleyEnd, explosions[target.Id].End);
            }
            if (e.Kind == "volley" || (e.Kind is "hit" or "miss" && e.Impact != ImpactKind.Ability))
            {
                var actor = simulation.State.Units.First(u => u.Id == e.Unit);
                if (e.Kind == "volley" || volleyActor != e.Unit)
                {
                    volleyStart = volleyEnd; volleyActor = e.Unit; reacted.Clear(); feedbackPerUnit.Clear();
                    var w = e.Weapon >= 0 ? simulation.Weapon(actor, e.Weapon, e.AlternateMode) : null;
                    int type = w?.Type ?? -1;
                    int? targetX = e.Aim?.X ?? simulation.State.Units.FirstOrDefault(unit => unit.Id == e.Target)?.X;
                    var blueprint = simulation.Blueprint(actor);
                    int fallback = w == null ? -1 : sprites.Sprite(blueprint.Sprite, blueprint.AssetVersion)
                        .AttackFor(type, blueprint.WeaponMask, actor.FreeWeapons && (blueprint.WeaponMask & (1 << type)) == 0, w.Pattern is { Area.Count: > 0 });
                    volleyEnd = Queue(actor, $"weapon:{type}", fallback, volleyStart, attack: true,
                        left: targetX is int column && column != actor.X ? column < actor.X : null);
                    volleyEnd = Math.Max(volleyEnd, volleyImpact);
                }

            }
            if (e.Kind is "hit" or "miss" or "heal")
            {
                string id = e.Target.Length > 0 ? e.Target : e.Unit;
                var unit = simulation.State.Units.FirstOrDefault(u => u.Id == id);
                if (unit != null)
                {
                    long impactStart = e.Skill.Length > 0 ? skillImpact : e.Impact == ImpactKind.Recovery ? recoveryStart :
                        e.Impact == ImpactKind.Ability && e.Aim == null ? now : volleyImpact;
                    int index = feedbackPerUnit.GetValueOrDefault(unit.Id);
                    var source = simulation.State.Units.FirstOrDefault(candidate => candidate.Id == e.Unit);
                    int weaponType = source != null && e.Weapon >= 0 && e.Weapon < source.Weapons.Count
                        ? simulation.Weapon(source, e.Weapon, e.AlternateMode).Type : -1;
                    if (e.Impact == ImpactKind.Ranged && weaponType is 1 or 2)
                        impactStart += index * 2L * LegacyFloatMotion.TickMilliseconds;
                    volleyEnd = Math.Max(volleyEnd, impactStart);
                    int previous = remainingHp[unit.Id];
                    if (e.Kind == "heal") remainingHp[unit.Id] += e.Value;
                    if (e.Kind == "miss" && e.Guarded && reacted.Add(unit.Id))
                        volleyEnd = Math.Max(volleyEnd, Queue(unit, "guard-hit", 11, impactStart,
                            left: source != null && source.X != unit.X ? source.X < unit.X : null));
                    if (e.Kind == "hit")
                    {
                        lastHitImpact = impactStart;
                        long reactionEnd = impactStart;
                        if (reacted.Add(unit.Id)) reactionEnd = Queue(unit, e.Guarded ? "guard-hit" :
                            simulation.Blueprint(unit).Id.StartsWith("original:", StringComparison.Ordinal) ? "hurt" : "hit",
                            e.Guarded ? 11 : 12, impactStart, left: source != null && source.X != unit.X ? source.X < unit.X : null);
                        else if (actions.TryGetValue(unit.Id, out var clips)) reactionEnd = Math.Max(reactionEnd, clips.Max(clip => clip.End));
                        volleyEnd = Math.Max(volleyEnd, reactionEnd);
                        remainingHp[unit.Id] = Math.Max(0, previous - e.Value);
                        int effect = weaponType switch { 1 or 2 => 19, 0 or 3 or 4 or 6 => 20, 5 => 22, 7 => 15, 8 => 21, _ => -1 };
                        if (effect >= 0 && (index == 0 || weaponType is 1 or 2))
                            volleyEnd = Math.Max(volleyEnd, QueueImpact(unit.X, unit.Y, impactStart, effect));
                        if (previous > 0 && remainingHp[unit.Id] == 0)
                        {
                            QueueDestruction(unit, simulation.Blueprint(unit), reactionEnd);
                            volleyEnd = Math.Max(volleyEnd, explosions[unit.Id].End);
                        }
                    }
                    if (remainingHp[unit.Id] != previous && !ReferenceEquals(simulation, movePreview))
                    {
                        AnimateHealth(unit.Id, previous, remainingHp[unit.Id], impactStart);
                        volleyEnd = Math.Max(volleyEnd, impactStart + HealthTransition);
                    }
                    long feedbackEnd = QueueFeedback(e, unit, impactStart, index, weaponType);
                    if (e.Skill.Length > 0) volleyEnd = Math.Max(volleyEnd, feedbackEnd);
                    feedbackPerUnit[unit.Id] = index + 1;
                }
            }
        }
        animationTail = Math.Max(animationTail, volleyEnd);
        if (!previouslyActed && before != null && simulation.State.Units.First(unit => unit.Id == before.Id).Acted)
            activationEnds[before.Id] = animationTail;
        if (!ReferenceEquals(simulation, movePreview)) QueueStory(result.Events);
        return result;
    }
    private void AddClip(string unit, ActionClip clip)
    {
        if (!actions.TryGetValue(unit, out var list)) actions[unit] = list = [];
        list.RemoveAll(a => a.End < watch.ElapsedMilliseconds); list.Add(clip);
    }
    private void AcceptSnapshot(RoomReply reply)
    {
        if (reply.State == null) throw new InvalidDataException("房间未返回状态。");
        if (reply.State.Revision > battle.State.Revision)
        {
            var replay = new TacticalBattle(content, battle.State);
            foreach (var command in reply.State.Journal.Skip(battle.State.Journal.Count))
            {
                var result = ApplyAnimated(replay, command); if (!result.Accepted) throw new InvalidDataException("房间指令回放失败。");
            }
            if (replay.State.Digest() != reply.State.Digest()) throw new InvalidDataException("房间回放与快照不一致。");
        }
        bool changed = battle.State.Revision != reply.State.Revision;
        bool defenseChanged = pendingDefense?.AttackId != reply.Defense?.AttackId;
        pendingDefense = reply.Defense;
        battle = new(content, reply.State);
        if (changed || defenseChanged) ResetInteraction();
        UpdateState();
    }
    private void UpdateBattleMusic(bool result = false)
    {
        if (music == null) return;
        var state = battle.State;
        int friendly = state.Alliances[client?.Team ?? state.TurnOrder[0]];
        if ((result || state.VictoryConfirmed || watch.ElapsedMilliseconds >= animationTail) && state.Winner is int winner)
            music.Select(winner == friendly ? "win" : "over");
        else music.Select(state.Alliances[state.Team] == friendly ? "p" : "e");
    }
    private void UpdateState() { if (selected == null) ResetInteraction(); canvas.Map = View.State.Map; canvas.InvalidateTerrainCache(); UpdateBattleMusic(); UpdateInfo(); canvas.Invalidate(); }
    private void UpdateInfo()
    {
        if (battlePaused)
        {
            info.Text = "战斗已暂停\n方向键选择上方按钮，再按暂停键可恢复。";
            return;
        }
        string network = room != null ? "房主 · 队伍0" : client != null ? "客户端 · 队伍" + client.Team : "本机";
        var u = Selected(); info.Text = $"{network} · 第 {battle.State.Round} 轮 · 队伍 {battle.State.Team}\n" +
            (pendingDefense is { } defense ? $"等待队伍 {defense.Team} 选择反击" :
            battle.State.CollectingAfterVictory ? "任务已达成 · 可继续行动，随时结束关卡" : battle.State.Winner is int winner ? $"阵营 {winner} 获胜" : u == null ? "点击本方单位选择移动；点击自身或移动后打开指令菜单。右键 / Esc 返回。" : $"{battle.Blueprint(u).Name} · HP {u.Hp}/{View.MaxHp(u)} · AP {u.Ap}/{View.MaxAp(u)} · 移动型 {battle.Blueprint(u).MovementType}");
    }
    private void DrawUnits(Graphics g)
    {
        try { DrawUnitsCore(g); }
        catch (Exception ex)
        {
            if (lastRenderError != ex.ToString()) { lastRenderError = ex.ToString(); File.WriteAllText(Path.Combine(project, "outputs", "tactical-render-error.txt"), lastRenderError); }
            if (smoke) Environment.Exit(1);
            g.DrawString("动画资源错误：" + ex.Message, Font, Brushes.OrangeRed, 20, 20);
        }
    }
    private void DrawUnitsCore(Graphics g)
    {
        float size = canvas.Map.TileSize * canvas.Zoom; long now = renderTime = watch.ElapsedMilliseconds; var selectedUnit = Selected();
        if (!playingStory && selectedUnit is { Acted: false, Hp: > 0 } && CanControl() && selectedUnit.Team == View.State.Team)
        {
            if (targetMode.Length > 0) DrawRange(g, selectedUnit, size);
            else
            {
                var key = (View, View.State.Revision, selectedUnit.Id);
                if (moveReachableKey != key)
                {
                    moveReachableKey = key;
                    moveReachableCells = View.Reachable(selectedUnit).Keys;
                }
                foreach (int cell in moveReachableCells)
                {
                    int x = cell % canvas.Map.Width, y = cell / canvas.Map.Width;
                    DrawRangeTile(g, x, y, size, false);
                }
            }
        }
        foreach (var pickup in RemainingPickups())
        {
            float x = canvas.Pan.X + (pickup.X + .5f) * size;
            float y = canvas.Pan.Y + (pickup.Y + .5f) * size;
            if (pickup.Legacy)
            {
                var marker = battleArt.PickupMarker;
                int w = Math.Max(1, (int)Math.Round(marker.Width * size / 24));
                int h = Math.Max(1, (int)Math.Round(marker.Height * size / 24));
                LegacyBattleArt.Draw(g, marker, new((int)x - w / 2, (int)y - h / 2, w, h));
                continue;
            }
            float radius = size / 6;
            pickupDiamond[0] = new PointF(x, y - radius);
            pickupDiamond[1] = new PointF(x + radius, y);
            pickupDiamond[2] = new PointF(x, y + radius);
            pickupDiamond[3] = new PointF(x - radius, y);
            g.FillPolygon(Brushes.Gold, pickupDiamond);
        }
        sortedUnits.Clear();
        foreach (var unit in View.State.Units)
            sortedUnits.Add((unit, StoryPose(unit)));
        sortedUnits.Sort(static (a, b) =>
        {
            int cmp = a.Pose.Y.CompareTo(b.Pose.Y);
            return cmp != 0 ? cmp : a.Pose.X.CompareTo(b.Pose.X);
        });
        foreach (var (u, pose) in sortedUnits)
        {
            if (pose.Dormant) continue;
            var clips = actions.GetValueOrDefault(u.Id);
            ActionClip? a = null;
            bool hasActiveClip = false;
            if (clips != null)
            {
                for (int ci = 0; ci < clips.Count; ci++)
                {
                    var c = clips[ci];
                    if (c.End > now)
                    {
                        hasActiveClip = true;
                        if (c.Start <= now) a = c;
                    }
                }
            }
            bool playing = a != null;
            if (pose.Hp <= 0 && !hasActiveClip && (!explosions.TryGetValue(u.Id, out var destruction) || now >= destruction.End)) continue;
            float x = pose.X, y = pose.Y;
            if (motions.TryGetValue(u.Id, out var motion) && motion.end > now)
            {
                var point = MotionPosition(motion.cells, (double)(now - motion.start) / motion.stepMs);
                x = point.X; y = point.Y;
            }
            var b = View.Blueprint(u); string profile = b.AssetVersion;
            int code = a?.Code ?? b.Actions.GetValueOrDefault("idle", 0);
            bool exhausted = u.Acted && !playing && now >= activationEnds.GetValueOrDefault(u.Id) && !playingStory;
            long frameTime = a != null ? now - a.Start : exhausted ? 0 : now;
            long ticks = frameTime / LegacyFloatMotion.TickMilliseconds;
            sprites.Draw(g, b.Sprite, code, ticks, canvas.Pan.X + (x + .5f) * size, canvas.Pan.Y + (y + 1) * size, size / 24,
                a?.Left ?? pose.FacingLeft, b.Kind == 1 && u.Team == 0 ? 1 : 0, u.Progress?.Palette ?? b.Palette, profile, !playing || a!.Loop);
            float visibleHp = DisplayHealth(u, now);
            if (visibleHp > 0)
            {
                float px = canvas.Pan.X + x * size, py = canvas.Pan.Y + y * size;
                g.FillRectangle(Brushes.Black, px, py + size - 4, size, 4); float ratio = Math.Clamp(visibleHp / View.MaxHp(u), 0, 1);
                healthBarBrush.Color = Color.FromArgb((int)(255 * (1 - ratio)), (int)(200 * ratio), 30);
                g.FillRectangle(healthBarBrush, px, py + size - 4, size * ratio, 4);
                if (exhausted) DrawExhaustedBadge(g, px, py, size);
            }
        }
    }
    private static PointF MotionPosition(List<Point> cells, double progress)
    {
        progress = Math.Clamp(progress, 0, cells.Count - 1);
        int index = Math.Min(cells.Count - 2, (int)progress);
        float fraction = (float)(progress - index);
        Point from = cells[index], to = cells[index + 1];
        return new(from.X + (to.X - from.X) * fraction, from.Y + (to.Y - from.Y) * fraction);
    }

    private long QueueSlide(TacticalUnit unit, GridOffset start, long at, GridOffset? destination = null, int stepMs = 130)
    {
        var endCell = destination ?? new(unit.X, unit.Y);
        int distance = Math.Abs(start.X - endCell.X) + Math.Abs(start.Y - endCell.Y);
        if (distance == 0) return at;
        long end = at + distance * stepMs;
        var path = new List<Point> { new(start.X, start.Y) };
        for (int x = start.X; x != endCell.X;) { x += Math.Sign(endCell.X - x); path.Add(new(x, start.Y)); }
        for (int y = start.Y; y != endCell.Y;) { y += Math.Sign(endCell.Y - y); path.Add(new(endCell.X, y)); }
        motions[unit.Id] = (path, at, end, stepMs);
        AddClip(unit.Id, new(battle.Blueprint(unit).Actions.GetValueOrDefault("move", 1), at, end, true));
        return end;
    }
    private void DrawBattleOverlay(Graphics g)
    {
        if (storyBlackout) { g.Clear(Color.Black); return; }
        if (breakingTiles.Count > 0)
        {
            expiredBreakingTiles.Clear();
            foreach (var entry in breakingTiles)
                if (entry.Value.End <= renderTime) expiredBreakingTiles.Add(entry.Key);
            if (expiredBreakingTiles.Count > 0)
            {
                foreach (var tile in expiredBreakingTiles) breakingTiles.Remove(tile);
                if (breakingTiles.Count == 0) canvas.InvalidateTerrainCache();
            }
        }
        if (content.Scenarios[battle.State.Scenario].Escort is { } escort)
        {
            var point = canvas.CellCenter(escort.Destination.X, escort.Destination.Y);
            int tile = Math.Max(5, (int)(canvas.Map.TileSize * canvas.Zoom));
            using var outline = new Pen(Color.Gold, Math.Max(1, canvas.Zoom));
            g.DrawRectangle(outline, point.X - tile / 2 + 2, point.Y - tile / 2 + 2, tile - 4, tile - 4);
        }
        if (!playingStory && hoverCell is Point cell && canvas.Map.Contains(cell.X, cell.Y))
        {
            var center = canvas.CellCenter(cell.X, cell.Y);
            int size = Math.Max(1, (int)Math.Round(canvas.Map.TileSize * canvas.Zoom));
            int index = (targetMode.Length > 0 ? 2 : 0) + (int)(renderTime / 250 % 2);
            LegacyBattleArt.Draw(g, battleArt.Cursor[index], new(center.X - size / 2, center.Y - size / 2, size, size));
        }
        DrawExplosions(g, renderTime);
        DrawFeedback(g, renderTime);
        DrawTurnBanner(g, renderTime);
        DrawLevelBanner(g, renderTime);
        DrawPickupBanner(g, renderTime);
    }

    private void PlaceTacticalCursor()
    {
        int team = client?.Team ?? 0;
        var units = battle.State.Units.Where(unit => unit.Team == team && unit.Alive).ToArray();
        var leader = units.FirstOrDefault(unit => battle.Blueprint(unit).CharacterId == 1) ?? units.FirstOrDefault();
        hoverCell = leader != null ? new Point(leader.X, leader.Y) : new Point(0, 0);
    }
    private void Smoke()
    {
        string output = Path.Combine(project, "outputs"); Directory.CreateDirectory(output);
        if (canvas.DisplaysGrid) throw new InvalidOperationException("正式战场不应显示网格。");
        var screen = Screen.FromControl(this);
        if (Bounds != DefaultBattleBounds(screen.Bounds.Size, screen.WorkingArea) ||
            DefaultBattleBounds(new(3840, 2160), new(0, 0, 3840, 2160)).Size != new Size(1536, 2048) ||
            DefaultBattleBounds(new(1920, 1080), new(0, 0, 1920, 1080)).Size != new Size(768, 1024))
            throw new InvalidOperationException("战斗窗口未按显示器分辨率以竖向尺寸贴顶打开。");
        int defaultCanvasHeight = canvas.Height;
        if (log.Visible) throw new InvalidOperationException("战斗日志应默认隐藏。");
        logToggle.Checked = true;
        if (!log.Visible || log.TextLength == 0 || canvas.Height >= defaultCanvasHeight)
            throw new InvalidOperationException("打开日志应显示已有文本，并腾出画布下方的空间。");
        logToggle.Checked = false;
        if (log.Visible || canvas.Height != defaultCanvasHeight)
            throw new InvalidOperationException("收起日志后应恢复画布高度。");
        File.AppendAllText(Path.Combine(project, ".local", "tactical-trace.txt"), "smoke-start\n");
        controller.SelectedIndex = 0;
        BattleKeyboardSmoke(output);
        CounterPromptSmoke(output);
        ShieldGuardSmoke(output);
        foreach (string id in scenarioIds)
        {
            File.AppendAllText(Path.Combine(project, ".local", "tactical-trace.txt"), "scenario " + id + " begin\n");
            battle = TacticalBattle.Create(content, id); UpdateState(); canvas.Fit();
            File.AppendAllText(Path.Combine(project, ".local", "tactical-trace.txt"), "scenario " + id + " drawing\n");
            using var image = new Bitmap(canvas.Width, canvas.Height); canvas.DrawToBitmap(image, canvas.ClientRectangle);
            if (id is "practice8:broken-bridge" or "practice8:training-range")
            {
                var first = canvas.CellCenter(0, 0);
                var last = canvas.CellCenter(canvas.Map.Width - 1, canvas.Map.Height - 1);
                int half = (int)(canvas.Map.TileSize * canvas.Zoom) / 2;
                var clip = Rectangle.Intersect(Rectangle.FromLTRB(first.X - half, first.Y - half, last.X + half, last.Y + half), canvas.ClientRectangle);
                using var field = image.Clone(clip, image.PixelFormat);
                field.Save(Path.Combine(output, id == "practice8:training-range" ? "practice-9.png" : "practice-8.png"));
            }
            File.AppendAllText(Path.Combine(project, ".local", "tactical-trace.txt"), "scenario " + id + " done\n");
        }
        battle = TacticalBattle.Create(content, "original:m0"); selected = battle.State.Units[0].Id; UpdateState(); canvas.Fit(); canvas.SetScale(4);
        using (var image = new Bitmap(Width, Height)) { DrawToBitmap(image, new Rectangle(0, 0, Width, Height)); image.Save(Path.Combine(output, "original-battle.png")); }
        using (var image = new Bitmap(340, info.Height))
        {
            using var graphics = Graphics.FromImage(image);
            graphics.Clear(BackColor);
            DrawStatusPreview(info, new PaintEventArgs(graphics, new Rectangle(Point.Empty, image.Size)));
            image.Save(Path.Combine(output, "battle-status.png"));
        }
        OcclusionSmoke(output);
        InteractionSmoke(output);
        BattleMessagesSmoke(output);
        StorySmoke(output);
        // Exercise every original action in both directions and all palette tables at 2x/4x.
        int count = 0;
        foreach (string file in Directory.GetFiles(Path.Combine(project, "content", "legacy"), "*.spr"))
        {
            string name = Path.GetFileNameWithoutExtension(file); var sprite = sprites.Sprite(name);
            foreach (var action in sprite.Actions)
            {
                long tick = 0;
                foreach (var key in action.Keys)
                {
                    foreach (bool left in name.StartsWith("mov") ? new[] { false } : new[] { false, true })
                    { using var image = new Bitmap(512, 512); using var g = Graphics.FromImage(image); sprites.Draw(g, name, action.Code, tick, 256, 256, 2, left); count++; }
                    tick += key.Ticks;
                }
            }
        }
        for (int p = 1; p <= 4; p++) { using var image = new Bitmap(256, 256); using var g = Graphics.FromImage(image); sprites.Draw(g, "100", 0, 0, 128, 128, 4, palette: p); }
        File.WriteAllText(Path.Combine(output, "tactical-smoke.txt"), $"PASS: {scenarioIds.Length} scenarios rendered; {count} animation keyframes/directions; keyboard cursor, zoom, targeting and pause; shield reaction, hover weapon details, object retained through explosion, mission rewards and completion, dialogue, pickups and HP transition.");
    }
}
