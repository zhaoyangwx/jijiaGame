using Jijia.Core;

namespace Jijia.Desktop;

public sealed class CharacterPanel : GameWindow
{
    private static readonly string[] StatNames = ["装甲", "速度", "移动力", "负重", "保留属性", "格斗", "射击", "技术", "反应", "AP 上限", "AP 回复", "HP 上限"];
    private sealed record SkillChoice(string Id, string Display, bool Learned) { public override string ToString() => Display; }
    public CharacterProgress Draft { get; }
    internal List<string> LearnedDuringEdit { get; } = [];
    internal bool SkillsDeleted { get; private set; }
    internal IReadOnlyList<int> EquipmentOrder { get; }
    private readonly CheckBox freeGrowth = new() { Text = "作弊 · 无限加点", AutoSize = true, Margin = new Padding(12, 6, 3, 3) };
    internal bool FreeGrowth => freeGrowth.Checked;

    public CharacterPanel(ContentRegistry content, UnitBlueprint unit, CharacterProgress progress, bool editable, TacticalUnit? deployed = null,
        bool temporary = false, bool? allowSorting = null, bool keepLearnedOnClose = false)
    {
        DoubleBuffered = true;
        Draft = progress.Copy();
        temporary |= deployed?.Temporary == true;
        Text = "人物属性 · " + unit.Name;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new(730, 710);
        MinimumSize = new(450, 350);
        Font = new Font("Microsoft YaHei UI", 10);
        var menuArt = new LegacyMenuArt(content);
        var header = new Label { Dock = DockStyle.Top, Font = Font, Height = Math.Max(65, Font.Height * 2 + 24), Padding = new Padding(10),
            BackColor = Color.Transparent };
        if (unit.Portrait is int portraitId)
        {
            string asset = $"portraits_{portraitId:00}.png";
            if (File.Exists(Path.Combine(content.ContentDirectory, "legacy", asset)))
            {
                var portrait = new Bitmap(content.ResolveAsset("primary", asset));
                header.Padding = new Padding(68, 10, 10, 10);
                header.Paint += (_, e) => LegacyBattleArt.Draw(e.Graphics, portrait, new Rectangle(7, (header.Height - 50) / 2, 50, 50));
                FormClosed += (_, _) => portrait.Dispose();
            }
        }
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48 };
        var grid = new BufferedDataGridView { Dock = DockStyle.Fill, RowHeadersVisible = false, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        grid.Columns.Add("attribute", "属性"); grid.Columns.Add("value", "数值");
        grid.Columns[0].ReadOnly = true;
        if (editable)
        {
            grid.Columns.Add(new DataGridViewButtonColumn { Name = "minus", HeaderText = "撤回" });
            grid.Columns.Add(new DataGridViewButtonColumn { Name = "plus", HeaderText = "加点" });
        }
        var inventory = new ListBox { Dock = DockStyle.Fill };
        var sortControls = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = Font.Height + 27 };
        var up = new LegacyMenuButton(menuArt) { AutoSize = true, Text = "上移" };
        var down = new LegacyMenuButton(menuArt) { AutoSize = true, Text = "下移" };
        sortControls.Controls.AddRange([up, down]);
        bool canSort = allowSorting ?? editable;
        var skills = new ListBox { Dock = DockStyle.Fill, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = Math.Max(Font.Height + 8, 30) };
        LegacyPanelStyle.ApplyEquipment(this, content, inventory);
        LegacyPanelStyle.Apply(skills);
        LegacyPanelStyle.Apply(grid, menuArt);
        var skillIcons = new Dictionary<string, Bitmap?>(StringComparer.Ordinal);
        skills.DrawItem += (_, e) =>
        {
            if (e.Index < 0 || skills.Items[e.Index] is not SkillChoice item) return;
            if (!skillIcons.TryGetValue(item.Id, out var icon)) skillIcons[item.Id] = icon = SkillIconArt.Load(content, content.Skills[item.Id]);
            int size = Math.Min(e.Bounds.Height - 4, 26 * Math.Max(1, skills.DeviceDpi / 96));
            var text = Rectangle.FromLTRB(e.Bounds.Left + size + 9, e.Bounds.Top, e.Bounds.Right, e.Bounds.Bottom);
            LegacyPanelStyle.DrawRow(e, item.Display, text, Font, item.Learned ? null : Color.Blue);
            if (icon != null) LegacyBattleArt.Draw(e.Graphics, icon, new(e.Bounds.Left + 3, e.Bounds.Top + (e.Bounds.Height - size) / 2, size, size));
            e.DrawFocusRectangle();
        };
        Disposed += (_, _) => { foreach (var icon in skillIcons.Values) icon?.Dispose(); };
        var learn = new LegacyMenuButton(menuArt) { Text = "习得所选技能", Dock = DockStyle.Bottom, Enabled = false, Height = 37 };
        var forget = new LegacyMenuButton(menuArt) { Text = "删除所选技能", Dock = DockStyle.Bottom, Height = 37, Visible = false };
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var attributes = new TabPage("属性"); attributes.Controls.Add(grid);
        var equipment = new TabPage("武器／物品"); equipment.Controls.Add(inventory);
        if (canSort) equipment.Controls.Add(sortControls);
        var equipmentDetails = new LegacyDialogueText
        {
            Dock = DockStyle.Bottom, AccessibleName = "装备说明", TabStop = false,
            BackColor = Color.FromArgb(0x9a, 0xb6, 0x75), ForeColor = Color.Black, BorderStyle = BorderStyle.FixedSingle
        };
        equipment.Controls.Add(equipmentDetails);
        void SizeEquipmentDetails() => equipmentDetails.Height = Math.Max(1,
            Math.Min(equipmentDetails.Font.Height * 6 + 8, equipment.ClientSize.Height / 2));
        equipment.ClientSizeChanged += (_, _) => SizeEquipmentDetails();
        equipmentDetails.DpiChangedAfterParent += (_, _) => SizeEquipmentDetails();
        SizeEquipmentDetails();
        var abilityTab = new TabPage("技能"); abilityTab.Controls.Add(skills); if (editable) { abilityTab.Controls.Add(learn); abilityTab.Controls.Add(forget); }
        tabs.TabPages.AddRange([attributes, abilityTab, equipment]);
        LegacyPanelStyle.Apply(this, tabs, menuArt);
        Controls.Add(tabs); Controls.Add(header); Controls.Add(buttons);
        var save = new LegacyMenuButton(menuArt) { AutoSize = true, Height = 38,
            Text = editable ? "确认分配" : canSort ? "确认顺序" : "关闭", DialogResult = DialogResult.OK };
        buttons.Controls.Add(save); AcceptButton = save;
        if (editable || canSort)
        {
            var cancel = new LegacyMenuButton(menuArt) { Text = "取消", AutoSize = true, Height = 38, DialogResult = DialogResult.Cancel };
            buttons.Controls.Add(cancel); CancelButton = cancel;
            bool canceled = false;
            cancel.Click += (_, _) => canceled = true;
            FormClosing += (_, _) =>
            {
                if (keepLearnedOnClose && !canceled && (LearnedDuringEdit.Count > 0 || SkillsDeleted)) DialogResult = DialogResult.OK;
            };
            if (editable) buttons.Controls.Add(freeGrowth);
        }

        foreach (DataGridViewColumn column in grid.Columns) column.SortMode = DataGridViewColumnSortMode.NotSortable;
        grid.RowCount = StatNames.Length;
        for (int i = 0; i < StatNames.Length; i++) grid.Rows[i].Cells[0].Value = StatNames[i];
        bool updatingSkills = false;
        void Refresh()
        {
            bool canSpend = editable && (!temporary || FreeGrowth);
            save.Enabled = !editable || !temporary || FreeGrowth;
            int maxHp = Draft.ValueHp(unit);
            header.Text = $"{unit.Name}　等级 {Draft.Level}　HP {deployed?.Hp ?? maxHp}/{maxHp}\n"
                + (editable ? $"剩余 {(FreeGrowth ? "∞" : Draft.Points.ToString())} 点　经验 {Draft.Experience}/{CharacterProgress.LevelThreshold(Draft.Level)}" : $"移动类型 {unit.MovementType}　当前 AP {deployed?.Ap ?? unit.Stats[9]}");
            void SetCell(int row, int column, object value)
            {
                var cell = grid.Rows[row].Cells[column];
                if (!Equals(cell.Value, value)) cell.Value = value;
            }
            for (int i = 0; i < StatNames.Length; i++)
            {
                int bonus = i is >= 5 and <= 8 ? Draft.Allocated[i - 5] : 0;
                int value = i == 11 ? maxHp : Draft.ValueStat(unit, i);
                SetCell(i, 1, value);
                if (editable)
                {
                    SetCell(i, 2, canSpend && i is >= 5 and <= 8 && bonus > progress.Allocated[i - 5] ? "−" : "");
                    SetCell(i, 3, canSpend && (FreeGrowth || i is >= 5 and <= 8) ? "+" : "");
                }
            }
            var learned = Draft.Skills ?? unit.Skills;
            var visible = FreeGrowth ? content.Skills.Keys.AsEnumerable() : Draft.AvailableSkills(content, unit);
            var choices = learned.Concat(canSpend ? visible : []).Distinct()
                .OrderByDescending(learned.Contains).ThenBy(id => content.Skills[id].Id).ThenBy(id => id, StringComparer.Ordinal)
                .Select(id =>
                {
                    var skill = content.Skills[id];
                    string status = learned.Contains(id) ? "已习得" : Draft.LearnFailure(content, unit, id, FreeGrowth) ?? (FreeGrowth ? "免费习得" : $"消耗 {skill.Values[11]} 点");
                    return new SkillChoice(id, $"{skill.Name} · {status} · {skill.Description}", learned.Contains(id));
                }).ToArray();
            if (!skills.Items.Cast<SkillChoice>().SequenceEqual(choices))
            {
                var selection = (skills.SelectedItem as SkillChoice)?.Id;
                int top = skills.TopIndex;
                skills.BeginUpdate();
                updatingSkills = true;
                try
                {
                    skills.Items.Clear();
                    skills.Items.AddRange(choices);
                    skills.SelectedIndex = Array.FindIndex(choices, item => item.Id == selection);
                    if (choices.Length > 0) skills.TopIndex = Math.Clamp(top, 0, choices.Length - 1);
                }
                finally { updatingSkills = false; skills.EndUpdate(); }
            }
            learn.Enabled = canSpend && skills.SelectedItem is SkillChoice selected && Draft.LearnFailure(content, unit, selected.Id, FreeGrowth) == null;
            forget.Visible = canSpend && FreeGrowth;
            forget.Enabled = skills.SelectedItem is SkillChoice { Learned: true };
            UpdateSortButtons();
        }
        var loadout = deployed == null
            ? (Draft.Equipment ?? unit.Weapons).Select((id, i) => (Id: id, Count: Draft.ConsumableCounts?[i])).ToArray()
            : deployed.Weapons.Select(slot => (Id: slot.Definition, Count: (int?)slot.AvailableAmmo)).ToArray();
        var order = Enumerable.Range(0, loadout.Length).ToList();
        EquipmentOrder = order;
        WeaponUpgrade SavedUpgrade(int index) => progress.Upgrades?[index] ??
            new WeaponUpgrade(progress.Equipment == null ? unit.Upgrade : 0, progress.Equipment == null ? unit.Upgrade : 0);
        void PopulateEquipment(int selection)
        {
            inventory.BeginUpdate();
            inventory.Items.Clear();
            foreach (int index in order)
            {
                var entry = loadout[index];
                inventory.Items.Add(new LegacyPanelStyle.EquipmentRow(entry.Id,
                    content.Weapons[entry.Id].Name + (entry.Count is int value && value >= 0 ? $" · {value}" : "")));
            }
            inventory.SelectedIndex = selection;
            inventory.EndUpdate();
        }
        void UpdateSortButtons()
        {
            bool enabled = canSort && (!temporary || FreeGrowth);
            int index = inventory.SelectedIndex;
            up.Enabled = enabled && index > 0;
            down.Enabled = enabled && index >= 0 && index < inventory.Items.Count - 1;
        }
        void UpdateEquipmentDetails()
        {
            if (inventory.SelectedIndex < 0)
            {
                equipmentDetails.Present("");
                return;
            }
            int index = order[inventory.SelectedIndex];
            var entry = loadout[index];
            var weapon = content.Weapons[entry.Id];
            var upgrade = deployed == null ? SavedUpgrade(index) :
                new WeaponUpgrade(deployed.Weapons[index].DamageUpgrade, deployed.Weapons[index].AccuracyUpgrade);
            int count = entry.Count ?? weapon.Combat?[6] ?? weapon.Count;
            equipmentDetails.Present(DescribeEquipment(weapon, count, upgrade, deployed != null));
        }
        void SortEquipment(int delta)
        {
            int from = inventory.SelectedIndex;
            int to = from + delta;
            if (!canSort || temporary && !FreeGrowth || from < 0 || to < 0 || to >= order.Count) return;
            (order[from], order[to]) = (order[to], order[from]);
            if (deployed == null)
            {
                Draft.Equipment = order.Select(index => loadout[index].Id).ToList();
                Draft.ConsumableCounts = progress.ConsumableCounts == null ? null :
                    order.Select(index => progress.ConsumableCounts[index]).ToList();
                Draft.Upgrades = order.Select(SavedUpgrade).ToList();
            }
            PopulateEquipment(to);
        }
        inventory.SelectedIndexChanged += (_, _) => { UpdateSortButtons(); UpdateEquipmentDetails(); };
        up.Click += (_, _) => SortEquipment(-1);
        down.Click += (_, _) => SortEquipment(1);
        PopulateEquipment(order.Count > 0 ? 0 : -1);
        grid.CellContentClick += (_, e) =>
        {
            if (!editable || e.RowIndex < 0 || e.ColumnIndex < 2 || temporary && !FreeGrowth) return;
            if (FreeGrowth && e.ColumnIndex == 3)
            {
                int value = e.RowIndex == 11 ? Draft.ValueHp(unit) : Draft.ValueStat(unit, e.RowIndex);
                if (value < int.MaxValue) SetValue(e.RowIndex, value + 1);
                Refresh(); return;
            }
            if (e.RowIndex is < 5 or > 8) return;
            int offset = e.RowIndex - 5;
            if (e.ColumnIndex == 2 && Draft.Allocated[offset] > progress.Allocated[offset])
            {
                Draft.Allocated[offset]--; if (!FreeGrowth) Draft.Points++;
                if (Draft.StatOverrides?[e.RowIndex] is int edited) Draft.StatOverrides[e.RowIndex] = Math.Max(0, edited - 1);
            }
            if (e.ColumnIndex == 3 && Draft.Allocate(unit, e.RowIndex, FreeGrowth)) freeGrowth.Enabled = false;
            if (LearnedDuringEdit.Count == 0 && Draft.Allocated.SequenceEqual(progress.Allocated)) freeGrowth.Enabled = true;
            Refresh();
        };
        void SetValue(int row, int value)
        {
            if (row == 11) Draft.HpOverride = Math.Max(1, value);
            else { Draft.StatOverrides ??= new int?[11]; Draft.StatOverrides[row] = value; }
            freeGrowth.Enabled = false;
        }
        grid.CellBeginEdit += (_, e) => e.Cancel = !editable || !FreeGrowth || e.ColumnIndex != 1;
        grid.CellValidating += (_, e) =>
        {
            if (!editable || !FreeGrowth || e.ColumnIndex != 1 || !grid.IsCurrentCellInEditMode) return;
            e.Cancel = !int.TryParse(e.FormattedValue?.ToString(), out int value) || value < 0 || e.RowIndex == 11 && value == 0;
            if (!e.Cancel) SetValue(e.RowIndex, value);
        };
        freeGrowth.CheckedChanged += (_, _) => Refresh();
        skills.SelectedIndexChanged += (_, _) =>
        {
            if (updatingSkills) return;
            learn.Enabled = editable && (!temporary || FreeGrowth) && skills.SelectedItem is SkillChoice selected && Draft.LearnFailure(content, unit, selected.Id, FreeGrowth) == null;
            forget.Enabled = skills.SelectedItem is SkillChoice { Learned: true };
        };
        forget.Click += (_, _) =>
        {
            if (!FreeGrowth || skills.SelectedItem is not SkillChoice { Learned: true } selected) return;
            Draft.Skills ??= [.. unit.Skills];
            Draft.Skills.Remove(selected.Id);
            LearnedDuringEdit.Remove(selected.Id);
            SkillsDeleted = true;
            freeGrowth.Enabled = false;
            Refresh();
        };
        learn.Click += (_, _) => { if (skills.SelectedItem is SkillChoice selected && Draft.Learn(content, unit, selected.Id, FreeGrowth)) { LearnedDuringEdit.Add(selected.Id); freeGrowth.Enabled = false; Refresh(); } };
        Refresh();
    }

    // Equipment help uses the labels, field order and value color from ab.a(false) in the primary game.
    internal static string BattleAmmoText(int available) => available < 0 ? "∞" : available.ToString();

    internal static string DescribeEquipment(WeaponDefinition weapon, int count, WeaponUpgrade upgrade, bool inBattle = false)
    {
        static string Value(object value) => $"/c6816541/i{value}/c";
        string details;
        if (weapon.Combat is not int[] combat)
        {
            details = $"数量 {Value(count < 0 ? "不限" : count.ToString())}　AP消耗 {Value(weapon.ApCost)}";
        }
        else if (weapon.Type == 9)
        {
            string attribute = weapon.Attribute switch
            {
                4 => "视野", 9 => "AP上限", 10 => "AP回复",
                >= 0 and < 9 => StatNames[weapon.Attribute], _ => "属性"
            };
            string bonus = weapon.Bonus > 0 ? Value($"+{weapon.Bonus}") : weapon.Bonus.ToString();
            details = $"{attribute}{bonus}\nAP消耗 {Value(weapon.ApCost)}　重 {Value(combat[3])}";
        }
        else
        {
            long power = weapon.Damage + (long)combat[8] * upgrade.Damage;
            long accuracy = combat[1] + 5L * upgrade.Accuracy;
            string range = weapon.Pattern is { UseOriginalRange: false } pattern
                ? $"自定义 {pattern.Range.Count} 格" : $"{combat[4]}-{combat[5]}";
            details = $"攻 {Value($"{power}x{combat[2]}")}　命 {Value(accuracy)}　射 {Value(range)}\n" +
                $"AP消耗 {Value(weapon.ApCost)}　重 {Value(combat[3])}　装填 {Value(inBattle ? BattleAmmoText(count) : combat[6] < 0 ? "--" : count.ToString())}";
        }
        return string.IsNullOrWhiteSpace(weapon.Description) ? details : details + "\n" + weapon.Description;
    }
}
