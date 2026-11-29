using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class PackEditor
{
    private void BuildFields(JsonObject document, List<TabPage>? nextPages = null)
    {
        TableLayoutPanel Page(string name)
        {
            var page = new TabPage(name) { Padding = new Padding(10) };
            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            var table = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2 };
            table.ColumnStyles.Add(new(SizeType.AutoSize));
            table.ColumnStyles.Add(new(SizeType.Percent, 100));
            scroll.Controls.Add(table);
            page.Controls.Add(scroll);
            if (nextPages == null) tabs.TabPages.Add(page); else nextPages.Add(page);
            return table;
        }

        JsonNode? Get(JsonObject root, string key)
        {
            var parts = key.Split('.');
            return parts.Length == 1 ? root[parts[0]] : root[parts[0]]?[parts[1]];
        }
        void Put(JsonObject root, string key, JsonNode? value)
        {
            var parts = key.Split('.');
            if (parts.Length == 1) { root[key] = value; return; }
            if (root[parts[0]] is not JsonObject parent) root[parts[0]] = parent = new();
            parent[parts[1]] = value;
        }
        void Row(TableLayoutPanel parent, string label, Control editor)
        {
            int row = parent.RowCount++;
            parent.RowStyles.Add(new(SizeType.AutoSize));
            parent.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 7, 8, 5) }, 0, row);
            editor.Dock = DockStyle.Top;
            parent.Controls.Add(editor, 1, row);
        }
        TextBox TextField(TableLayoutPanel parent, string key, string label, int lines = 1)
        {
            var edit = new TextBox { Text = Get(document, key)?.GetValue<string>() ?? "", Multiline = lines > 1,
                Height = lines * (Font.Height + 4) + 8, ScrollBars = lines > 1 ? ScrollBars.Vertical : ScrollBars.None };
            edit.TextChanged += (_, _) => Changed();
            Row(parent, label, edit);
            writers.Add(draft => Put(draft, key, key == "CarriedReward" && edit.Text.Length == 0 ? null : JsonValue.Create(edit.Text)));
            return edit;
        }
        NumericUpDown Number(TableLayoutPanel parent, string key, string label, int minimum, int maximum, int? element = null)
        {
            var value = Get(document, key);
            int? initial = element is int index ? value?[index]?.GetValue<int>() : value?.GetValue<int>();
            var edit = new NumericUpDown { Minimum = minimum, Maximum = maximum, Value = Math.Clamp(initial ?? minimum, minimum, maximum) };
            bool edited = false;
            edit.ValueChanged += (_, _) => { if (!changing) edited = true; Changed(); };
            Row(parent, label, edit);
            writers.Add(draft =>
            {
                if (!edited) return;
                if (element is int i && Get(draft, key) is JsonArray array) array[i] = (int)edit.Value;
                else if (initial.HasValue || edit.Value != minimum) Put(draft, key, JsonValue.Create((int)edit.Value));
            });
            return edit;
        }
        void Toggle(TableLayoutPanel parent, string key, string label)
        {
            var original = Get(document, key);
            var edit = new CheckBox { Checked = original?.GetValue<bool>() ?? key == "Pattern.CanFireAfterMove", AutoSize = true };
            edit.CheckedChanged += (_, _) => Changed();
            Row(parent, label, edit);
            writers.Add(draft =>
            {
                bool defaultValue = key == "Pattern.CanFireAfterMove";
                if (original != null || edit.Checked != defaultValue) Put(draft, key, JsonValue.Create(edit.Checked));
            });
        }
        ComboBox Choice(TableLayoutPanel parent, string key, string label, (string Value, string Name)[] values, bool allowText = false, bool numeric = false)
        {
            var edit = new ComboBox { DropDownStyle = allowText ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList };
            edit.Items.AddRange(values.Select(value => (object)value.Name).ToArray());
            string current = Get(document, key)?.ToString() ?? "";
            edit.SelectedIndex = Array.FindIndex(values, value => value.Value == current);
            if (edit.SelectedIndex < 0 && allowText) edit.Text = current;
            edit.TextChanged += (_, _) => Changed();
            edit.SelectedIndexChanged += (_, _) => Changed();
            Row(parent, label, edit);
            writers.Add(draft =>
            {
                if (edit.SelectedIndex >= 0)
                {
                    string value = values[edit.SelectedIndex].Value;
                    Put(draft, key, numeric ? JsonValue.Create(int.Parse(value, CultureInfo.InvariantCulture)) : JsonValue.Create(value));
                }
                else if (allowText) Put(draft, key, JsonValue.Create(edit.Text.Trim()));
            });
            return edit;
        }
        void IdList(TableLayoutPanel parent, string key, string label, IEnumerable<(string Id, string Name)> choices)
        {
            var items = choices.ToDictionary(entry => entry.Id, entry => entry.Name, StringComparer.Ordinal);
            var list = new ListBox { Dock = DockStyle.Fill, DisplayMember = nameof(Entry.Name) };
            if (document[key] is JsonArray array)
                foreach (var entry in array)
                {
                    string id = entry!.GetValue<string>();
                    list.Items.Add(new Entry(id, items.GetValueOrDefault(id, id) + " · " + id));
                }
            var picker = new ComboBox { Dock = DockStyle.Top, AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems, DisplayMember = nameof(Entry.Name) };
            picker.Items.AddRange(items.Select(item => new Entry(item.Key, item.Value + " · " + item.Key)).Cast<object>().ToArray());
            var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = Font.Height + 14 };
            void Action(string text, Action command)
            {
                var button = new Button { AutoSize = true, Text = text };
                button.Click += (_, _) => command();
                actions.Controls.Add(button);
            }
            Action("添加", () =>
            {
                if (picker.SelectedItem is Entry entry) { list.SelectedIndex = list.Items.Add(entry); Changed(); }
            });
            Action("移除", () =>
            {
                int index = list.SelectedIndex;
                if (index < 0) return;
                list.Items.RemoveAt(index);
                list.SelectedIndex = Math.Min(index, list.Items.Count - 1);
                Changed();
            });
            void Move(int delta)
            {
                int index = list.SelectedIndex;
                if (index < 0 || index + delta < 0 || index + delta >= list.Items.Count) return;
                var entry = list.Items[index]!;
                list.Items.RemoveAt(index);
                list.Items.Insert(index + delta, entry);
                list.SelectedIndex = index + delta;
                Changed();
            }
            Action("上移", () => Move(-1));
            Action("下移", () => Move(1));
            var panel = new Panel { Height = Font.Height * 8 + 36 };
            panel.Controls.Add(list); panel.Controls.Add(picker); panel.Controls.Add(actions);
            Row(parent, label, panel);
            writers.Add(draft => draft[key] = new JsonArray(list.Items.Cast<Entry>().Select(entry => (JsonNode?)JsonValue.Create(entry.Id)).ToArray()));
        }

        var general = Page("基本");
        var iconSize = Math.Max(28, Font.Height + 4);
        PictureBox? skillPreview = null;
        if (category == "技能编辑器")
        {
            skillPreview = new PictureBox { Height = iconSize, SizeMode = PictureBoxSizeMode.Normal };
            Row(general, "技能图标", skillPreview);
        }
        Panel? unitPreview = null;
        if (category == "角色编辑器")
        {
            unitPreview = new Panel { Height = Math.Max(120, Font.Height * 6), BackColor = Color.FromArgb(33, 53, 49) };
            Row(general, "战斗外观", unitPreview);
        }
        TextField(general, "Name", "名称");
        if (category is "武器编辑器" or "技能编辑器" or "物品编辑器") TextField(general, "Description", "说明", 3);
        if (category == "机甲编辑器")
        {
            TextField(general, "Career", "职业");
            var appearance = Page("机体模板");
            var options = registry.Units.Values.OrderBy(unit => !unit.Id.StartsWith(pack.Id + ":", StringComparison.Ordinal))
                .ThenBy(unit => unit.Id, StringComparer.Ordinal).ToArray();
            var choice = Choice(appearance, "Blueprint", "角色模板", options.Select(u => (u.Id, u.Name + " · " + u.Id)).ToArray());
            var preview = new Panel { Height = 144, BackColor = Color.FromArgb(33, 53, 49) };
            Row(appearance, "机体外观", preview);
            sprites ??= new SpriteRenderer(registry);
            preview.Paint += (_, e) =>
            {
                if (choice.SelectedIndex < 0) return;
                var unit = options[choice.SelectedIndex];
                sprites.Draw(e.Graphics, unit.Sprite, unit.Actions.GetValueOrDefault("idle"), 0, preview.Width / 2f,
                    preview.Height * .77f, 3, palette: unit.Palette, profile: unit.AssetVersion);
            };
            choice.SelectedIndexChanged += (_, _) => preview.Invalidate();
            return;
        }
        if (category == "角色编辑器")
        {
            Number(general, "Hp", "生命上限", 1, UnitBlueprint.MaxBaseHp);
            Number(general, "Level", "初始等级", 1, 99);
            Number(general, "CharacterId", "原版角色号", -1, 255);
            Number(general, "Portrait", "头像号", -1, 255);
            Number(general, "MachineId", "机体号", 0, 255);
            var kind = Number(general, "Kind", "单位类别", 0, 255);
            Number(general, "MovementType", "移动类型", 0, 5);
            Number(general, "WeaponMask", "可用武器类型位掩码", 0, 1023);
            var palette = Number(general, "Palette", "涂装", 0, 4);
            Number(general, "Upgrade", "初始武器改造", 0, 99);
            var sprite = TextField(general, "Sprite", "机体素材");
            var profile = TextField(general, "AssetVersion", "素材版本");
            var preview = unitPreview!;
            var unit = document.Deserialize<UnitBlueprint>()!;
            sprites ??= new SpriteRenderer(registry);
            preview.SizeChanged += (_, _) => preview.Invalidate();
            sprite.TextChanged += (_, _) => preview.Invalidate();
            profile.TextChanged += (_, _) => preview.Invalidate();
            palette.ValueChanged += (_, _) => preview.Invalidate();
            kind.ValueChanged += (_, _) => preview.Invalidate();
            preview.Paint += (_, e) =>
            {
                unit.Sprite = sprite.Text.Trim();
                int labelHeight = preview.Font.Height + 6;
                int width = preview.ClientSize.Width / 2;
                if (width <= 8 || preview.Height <= labelHeight + 8) return;
                try
                {
                    for (int team = 0; team < 2; team++)
                    {
                        var target = new Rectangle(team * width + 4, 4, width - 8, preview.Height - labelHeight - 8);
                        sprites.DrawThumbnail(e.Graphics, unit, target, kind.Value == 1 && team == 0 ? 1 : 0,
                            (int)palette.Value, profile.Text.Trim());
                        TextRenderer.DrawText(e.Graphics, team == 0 ? "我方" : "敌方", preview.Font,
                            new Rectangle(team * width, preview.Height - labelHeight, width, labelHeight), Color.White,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                }
                catch (Exception error) when (error is IOException or InvalidDataException or ArgumentException or UnauthorizedAccessException)
                {
                    e.Graphics.Clear(preview.BackColor);
                    TextRenderer.DrawText(e.Graphics, "无法预览，请检查机体素材和素材版本。", preview.Font,
                        preview.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            };
            TextField(general, "CarriedReward", "击落掉落装备 ID");
            var attributes = Page("属性");
            string[] names = ["装甲", "速度", "移动力", "负重", "保留属性", "格斗", "射击", "技术", "反应", "AP 上限", "AP 回复"];
            for (int i = 0; i < names.Length; i++) Number(attributes, "Stats", names[i], 0, 99, i);
            var loadout = Page("装备与技能");
            IdList(loadout, "Weapons", "初始装备", registry.Weapons.Select(pair => (pair.Key, pair.Value.Name)));
            var skills = registry.Skills.Select(pair => (pair.Key, pair.Value.Name)).ToArray();
            IdList(loadout, "Skills", "已习得技能", skills);
            IdList(loadout, "SkillPool", "可习得技能", skills);
            return;
        }

        if (category == "场景编辑器")
        {
            string root = builtIn ? contentPath : Path.GetDirectoryName(savePath)!;
            var maps = Directory.GetFiles(root, "*.json", SearchOption.AllDirectories)
                .Where(path => builtIn ? Path.GetDirectoryName(path) == Path.Combine(root, "maps") : Path.GetFileName(path) != "pack.json")
                .Select(path => Path.GetRelativePath(root, path).Replace('\\', '/')).Order(StringComparer.Ordinal).ToArray();
            Choice(general, "Map", "地图文件", maps.Select(path => (path, path)).ToArray(), allowText: true);
            TextField(general, "Notes", "场景说明", 3);
            Toggle(general, "Ready", "自由模式可用");
            Number(general, "VictoryMoney", "胜利奖励资金", 0, int.MaxValue);
            IdList(general, "VictoryItems", "胜利奖励装备", registry.Weapons.Select(pair => (pair.Key, pair.Value.Name)));
            AddObjectGrid(document, "Spawns", "部署", ("Blueprint", "角色 ID", typeof(string)), ("Team", "队伍", typeof(int)),
                ("X", "X", typeof(int)), ("Y", "Y", typeof(int)), ("OriginalTeam", "原队伍", typeof(int)),
                ("Dormant", "初始隐藏", typeof(bool)), ("Temporary", "临时角色", typeof(bool)), ("ScriptId", "脚本 ID", typeof(string)));
            if (document["CampaignSpawns"] is JsonArray)
                AddObjectGrid(document, "CampaignSpawns", "剧情部署", ("Blueprint", "角色 ID", typeof(string)), ("Team", "队伍", typeof(int)),
                    ("X", "X", typeof(int)), ("Y", "Y", typeof(int)), ("OriginalTeam", "原队伍", typeof(int)),
                    ("Dormant", "初始隐藏", typeof(bool)), ("Temporary", "临时角色", typeof(bool)), ("RosterOnly", "仅名册成员", typeof(bool)), ("ScriptId", "脚本 ID", typeof(string)));
            AddObjectGrid(document, "Pickups", "地图掉落", ("Id", "掉落 ID", typeof(string)), ("Item", "装备 ID", typeof(string)),
                ("X", "X", typeof(int)), ("Y", "Y", typeof(int)), ("MinimumMoney", "最低资金", typeof(int)),
                ("MaximumMoney", "最高资金（可空）", typeof(int)), ("Legacy", "原版隐藏／入仓", typeof(bool)));
            if (document["UseSceneScripts"]?.GetValue<bool>() != true || document["Victory"] is JsonArray { Count: > 0 })
                AddObjectGrid(document, "Victory", "旧版胜利表达式", ("Alliance", "阵营", typeof(int)), ("Condition", "胜利表达式", typeof(string)));
            AddScenePages(document);
            return;
        }

        if (category != "技能编辑器")
        {
            string[] types = ["格斗", "轻机枪", "重机枪", "霰弹枪", "榴弹／火炮", "火焰喷射器", "狙击步枪", "导弹", "火箭", "盾牌", "物品"];
            Choice(general, "Type", "装备类型", types.Select((name, type) => (Type: type, Name: $"{type}-{name}"))
                .Where(entry => category == "物品编辑器" ? entry.Type == 10 : entry.Type < 10)
                .Select(entry => (entry.Type.ToString(CultureInfo.InvariantCulture), entry.Name)).ToArray(), numeric: true);
            Number(general, "Level", "最低装备等级", 0, 99);
            Number(general, "Price", "价格", 0, int.MaxValue);
            Number(general, "ApCost", "AP 消耗", 0, 99);
            Number(general, "Count", "初始数量", -1, 99);
        }
        if (category == "武器编辑器")
        {
            var combat = Page("战斗参数");
            (int Slot, string Label, int Min, int Max)[] parameters =
                [(0, "威力（原始字节）", -128, 255), (1, "命中", -128, 127), (2, "连发数", 0, 99), (3, "重量", 0, 99),
                (4, "最小射程", 0, 32), (5, "最大射程", 0, 32), (6, "弹药量（-1 无限）", -1, 99), (8, "每级威力加成", -128, 127)];
            foreach (var entry in parameters) Number(combat, "Combat", entry.Label, entry.Min, entry.Max, entry.Slot);
            if (document["Type"]?.GetValue<int>() == 9)
            {
                Number(combat, "Attribute", "防御属性", 0, 255);
                Number(combat, "Bonus", "防御加成", -128, 127);
                return;
            }
            AddWeaponMasks(document, Put);
            return;
        }

        if (category == "技能编辑器")
        {
            var predecessor = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown, DrawMode = DrawMode.OwnerDrawFixed };
            string initial = CharacterProgress.PreviousSkill(document.Deserialize<SkillDefinition>()!) ?? "";
            predecessor.Text = initial;
            var names = new Dictionary<string, string>(StringComparer.Ordinal);
            bool refreshing = false;
            predecessor.FontChanged += (_, _) => predecessor.ItemHeight = Math.Max(24, predecessor.Font.Height + 4);
            predecessor.ItemHeight = Math.Max(24, predecessor.Font.Height + 4);
            predecessor.DropDown += (_, _) =>
            {
                string text = predecessor.Text;
                refreshing = true;
                predecessor.BeginUpdate();
                try
                {
                    predecessor.Items.Clear();
                    names.Clear();
                    foreach (var entry in registry.Skills.OrderBy(pair => pair.Value.Id).ThenBy(pair => pair.Key, StringComparer.Ordinal))
                    {
                        if (entry.Key == selected) continue;
                        names.Add(entry.Key, entry.Value.Name);
                        predecessor.Items.Add(entry.Key);
                    }
                    predecessor.Text = text;
                }
                finally { predecessor.EndUpdate(); refreshing = false; }
            };
            predecessor.DrawItem += (_, e) =>
            {
                if (e.Index < 0 || predecessor.Items[e.Index] is not string id) return;
                DrawSkillRow(e, id, names[id]);
            };
            var previousIcon = new PictureBox { Width = iconSize + 4, Dock = DockStyle.Left, SizeMode = PictureBoxSizeMode.CenterImage };
            void UpdatePreviousIcon() => previousIcon.Image = EditorSkillImage(registry.Skills.GetValueOrDefault(predecessor.Text.Trim()));
            predecessor.TextChanged += (_, _) => { if (!refreshing) { UpdatePreviousIcon(); Changed(); } };
            UpdatePreviousIcon();
            var previousField = new Panel { Height = Math.Max(predecessor.PreferredHeight, iconSize) };
            predecessor.Dock = DockStyle.Fill;
            previousField.Controls.Add(predecessor);
            previousField.Controls.Add(previousIcon);
            Row(general, "前阶技能", previousField);
            writers.Add(draft =>
            {
                string value = predecessor.Text.Trim();
                if (value == initial) return;
                draft["UpgradeFrom"] = value.Length == 0 ? null : value;
                if (value.Length == 0)
                    draft["Flags"] = (draft["Flags"]?.GetValue<int>() ?? 0) & ~CharacterProgress.SkillUpgradeFlag;
            });
            var index = Number(general, "Icon", "技能图标号", 0, 255);
            var sheet = TextField(general, "IconSheet", "图标图集");
            var version = TextField(general, "IconAssetVersion", "图标素材版本");
            var skill = document.Deserialize<SkillDefinition>()!;
            void PreviewIcon()
            {
                previewSkill = skill with { Icon = (int)index.Value, IconSheet = sheet.Text, IconAssetVersion = version.Text };
                skillPreview!.Image = EditorSkillImage(previewSkill);
                if (entries.SelectedIndex >= 0) entries.Invalidate(entries.GetItemRectangle(entries.SelectedIndex));
            }
            index.ValueChanged += (_, _) => PreviewIcon();
            sheet.TextChanged += (_, _) => PreviewIcon();
            version.TextChanged += (_, _) => PreviewIcon();
            PreviewIcon();
            Toggle(general, "UniversallyLearnable", "所有角色可学习");
            Number(general, "Values", "学习等级", 0, 99, 1);
            Number(general, "Values", "学习点数", 0, 99, 11);
        }
        var rules = Page("效果规则");
        Choice(rules, "Rule.Target", "作用对象", [("self", "自己"), ("ally", "己方单体"), ("all-allies", "己方全体"),
            ("enemy", "敌方单体"), ("all-enemies", "敌方全体"), ("cell", "指定格")]);
        TextField(rules, "Rule.Cost", "AP 消耗表达式");
        TextField(rules, "Rule.RequiredLevel", "使用等级表达式");
        TextField(rules, "Rule.Range", "射程表达式");
        Number(rules, "Rule.TargetRadius", "目标周围半径", 0, 999);
        TextField(rules, "Rule.Duration", "持续时间表达式");
        TextField(rules, "Rule.Condition", "启用条件");
        TextField(rules, "Rule.UnavailableReason", "禁用原因");
        Toggle(rules, "Rule.Passive", "被动技能");
        Toggle(rules, "Rule.EndsAction", "使用后结束行动");
        if (category == "物品编辑器") Toggle(rules, "Rule.Consumable", "消耗品");
        AddObjectGrid(document["Rule"]!.AsObject(), "Effects", "效果表达式",
            ("Hook", "效果钩子", typeof(string)), ("Value", "数值表达式", typeof(string)), ("Condition", "触发条件", typeof(string)));
        AddMask("作用格", Get(document, "Rule.RangeCells"), false, true, result => writers.Add(draft =>
            Put(draft, "Rule.RangeCells", JsonSerializer.SerializeToNode(result()))));
    }

    private void Changed()
    {
        if (!changing) SetDirty(true);
    }

    private void AddObjectGrid(JsonObject document, string key, string title, params (string Key, string Label, Type Type)[] fields)
    {
        var page = new TabPage(title);
        var grid = new BufferedDataGridView { Dock = DockStyle.Fill, RowHeadersVisible = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        foreach (var field in fields)
        {
            DataGridViewColumn column = field.Type == typeof(bool) ? new DataGridViewCheckBoxColumn() : new DataGridViewTextBoxColumn();
            column.HeaderText = field.Label;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid.Columns.Add(column);
        }
        if (document[key] is JsonArray items)
            foreach (var item in items.OfType<JsonObject>())
            {
                int row = grid.Rows.Add(fields.Select(field => field.Type == typeof(bool)
                    ? (object)(item[field.Key]?.GetValue<bool>() ?? false) : item[field.Key]?.ToString() ?? "").ToArray());
                grid.Rows[row].Tag = item;
            }
        grid.CellValueChanged += (_, _) => Changed();
        grid.UserDeletedRow += (_, _) => Changed();
        grid.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (grid.IsCurrentCellDirty && grid.CurrentCell is DataGridViewCheckBoxCell) grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };
        page.Controls.Add(grid);
        tabs.TabPages.Add(page);
        writers.Add(draft =>
        {
            if (!grid.EndEdit()) throw new InvalidDataException("请完成当前表格编辑。");
            var entries = new JsonArray();
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                var value = (row.Tag as JsonObject)?.DeepClone().AsObject() ?? new JsonObject();
                for (int i = 0; i < fields.Length; i++)
                {
                    var field = fields[i];
                    object? cell = row.Cells[i].Value;
                    string? text = cell?.ToString()?.Trim();
                    if (field.Type == typeof(bool)) value[field.Key] = cell is true;
                    else if (field.Type == typeof(string)) value[field.Key] = field.Key is "ScriptId" or "Item" ? EmptyAsNull(text) : text;
                    else if (string.IsNullOrEmpty(text)) value.Remove(field.Key);
                    else if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number)) value[field.Key] = number;
                    else throw new InvalidDataException($"{title}第 {row.Index + 1} 行的{field.Label}需要整数。");
                }
                entries.Add(value);
            }
            (key == "Effects" ? draft["Rule"]!.AsObject() : draft)[key] = entries;
        });
    }
}
