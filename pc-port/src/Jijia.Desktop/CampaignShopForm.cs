using Jijia.Core;
using EquipmentRow = Jijia.Desktop.LegacyPanelStyle.EquipmentRow;

namespace Jijia.Desktop;

internal sealed class CampaignShopForm : GameWindow
{
    public bool Changed { get; private set; }

    public CampaignShopForm(ContentRegistry content, CampaignSave save, UnitBlueprint unit, bool temporary = false)
    {
        DoubleBuffered = true;
        Text = "机甲库 · " + unit.Name;
        Font = new Font("Microsoft YaHei UI", 10);
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(890, 650);
        MinimumSize = new Size(480, 375);
        var menuArt = new LegacyMenuArt(content);
        var profile = temporary ? save.TemporaryProfiles[unit.Id] : save.Roster[CampaignSave.CharacterKey(unit)];
        var stock = CampaignSave.ShopStock(content);
        var allWeapons = CampaignSave.ShopStock(content, all: true);
        var wallet = new Label { Dock = DockStyle.Top, Height = 52, Padding = new Padding(10, 6, 10, 6),
            TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent };
        var status = new Label { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(10, 6, 10, 6),
            TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent };
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var buyTab = new TabPage("购买");
        var upgradeTab = new TabPage("武器升级");
        var warehouseTab = new TabPage("仓库与出售");
        var machineTab = new TabPage("机体改造与涂装");
        tabs.TabPages.AddRange([buyTab, upgradeTab, warehouseTab, machineTab]);
        LegacyPanelStyle.Apply(this, tabs, menuArt);
        var details = new LegacyDialogueText { Dock = DockStyle.Bottom, Height = Font.Height * 5, AccessibleName = "装备参数",
            BackColor = Color.FromArgb(0x9a, 0xb6, 0x75), ForeColor = Color.Black, TabStop = false };
        Controls.Add(tabs); Controls.Add(details); Controls.Add(wallet); Controls.Add(status);
        var offers = new ListBox { Dock = DockStyle.Fill };
        var freeBuy = new CheckBox { Text = "作弊 · 免费购买", Dock = DockStyle.Top, Height = 35 };
        var buy = new LegacyMenuButton(menuArt) { Text = "购买并装备", Dock = DockStyle.Bottom, Height = 44, Enabled = false };
        buyTab.Controls.Add(offers); buyTab.Controls.Add(buy); buyTab.Controls.Add(freeBuy);
        var equipment = new ListBox { Dock = DockStyle.Fill };
        var upgrades = new TableLayoutPanel { Dock = DockStyle.Bottom, ColumnCount = 2, RowCount = 3,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        upgrades.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        upgrades.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var freeWeapon = new CheckBox { Text = "作弊 · 无限改造", AutoSize = true, Margin = new Padding(8, 8, 0, 0) };
        var weaponButtons = new List<(LegacyMenuButton Button, string Attribute, bool Accuracy, int Steps)>();
        for (int row = 0; row < 2; row++)
        {
            bool hit = row == 1;
            string attribute = hit ? "命中" : "威力";
            for (int column = 0; column < 2; column++)
            {
                int steps = column == 0 ? 1 : 5;
                var button = new LegacyMenuButton(menuArt) { Dock = DockStyle.Fill, Height = 38 };
                weaponButtons.Add((button, attribute, hit, steps));
                upgrades.Controls.Add(button, column, row);
            }
        }
        upgrades.Controls.Add(freeWeapon, 0, 2);
        upgrades.SetColumnSpan(freeWeapon, 2);
        upgradeTab.Controls.Add(equipment); upgradeTab.Controls.Add(upgrades);
        var gearInUse = new ListBox { Dock = DockStyle.Fill };
        var stored = new ListBox { Dock = DockStyle.Fill };
        LegacyPanelStyle.ApplyEquipment(this, content, offers, equipment, gearInUse, stored);
        var warehouseActions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        var warehouseColumns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        warehouseColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        warehouseColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        warehouseColumns.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        warehouseColumns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        warehouseColumns.Controls.Add(new Label { Text = "已装备", AutoSize = true }, 0, 0);
        warehouseColumns.Controls.Add(new Label { Text = "共享仓库", AutoSize = true }, 1, 0);
        warehouseColumns.Controls.Add(gearInUse, 0, 1);
        warehouseColumns.Controls.Add(stored, 1, 1);
        var freeWarehouse = new CheckBox { Text = "作弊 · 解除装备限制", Dock = DockStyle.Top, Height = 35 };
        warehouseTab.Controls.Add(warehouseColumns); warehouseTab.Controls.Add(warehouseActions); warehouseTab.Controls.Add(freeWarehouse);

        var machineHeader = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40 };
        var freeMachine = new CheckBox { Text = "作弊 · 无限改造", AutoSize = true };
        machineHeader.Controls.Add(freeMachine);
        var machineControls = new TableLayoutPanel { Dock = DockStyle.Top, Height = 208, ColumnCount = 3, RowCount = 4 };
        machineControls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        machineControls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        machineControls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        var machineLabels = new Label[4];
        var machineButtons = new Button[4, 2];
        for (int i = 0; i < 4; i++)
        {
            int stat = i;
            machineLabels[i] = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            machineControls.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            machineControls.Controls.Add(machineLabels[i], 0, i);
            for (int column = 0; column < 2; column++)
            {
                int steps = column == 0 ? 1 : 5;
                var button = new LegacyMenuButton(menuArt) { Dock = DockStyle.Fill };
                machineButtons[i, column] = button;
                machineControls.Controls.Add(button, column + 1, i);
                button.Click += (_, _) => Transact(save.UpgradeMachine(unit, stat, freeMachine.Checked, steps), "机体已改造。");
            }
        }
        var palette = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
        palette.Items.AddRange(["默认", "空军之蓝", "海军之白", "沙漠之狼", "森林迷彩"]);
        palette.SelectedIndex = profile.Palette ?? unit.Palette;
        palette.Enabled = !temporary;
        var colours = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(29, 42, 54) };
        var renderer = new SpriteRenderer(content);
        Disposed += (_, _) => renderer.Dispose();
        colours.Paint += (_, e) => renderer.Draw(e.Graphics, unit.Sprite, 0, 0, colours.Width / 2f, colours.Height / 2f + 35,
            3, bank: unit.Kind == 1 ? 1 : 0, palette: palette.SelectedIndex, profile: unit.AssetVersion, loop: false);
        palette.SelectedIndexChanged += (_, _) =>
        {
            profile.Palette = palette.SelectedIndex;
            colours.Invalidate();
            Changed = true;
        };
        machineTab.Controls.Add(colours); machineTab.Controls.Add(palette); machineTab.Controls.Add(machineControls); machineTab.Controls.Add(machineHeader);

        void RefreshMachine()
        {
            string[] labels = ["耐力", "装甲", "速度", "负重"];
            int[] values = [profile.ValueHp(unit), profile.ValueStat(unit, 0), profile.ValueStat(unit, 1), profile.ValueStat(unit, 3)];
            for (int i = 0; i < values.Length; i++)
            {
                machineLabels[i].Text = $"{labels[i]}　{values[i]}　改造 {profile.Machine.At(i)}";
                for (int column = 0; column < 2; column++)
                {
                    int steps = column == 0 ? 1 : 5;
                    int price = CampaignSave.MachineUpgradePrice(profile, i, steps);
                    machineButtons[i, column].Text = $"+{steps} · " + (freeMachine.Checked ? "免费" : $"{price:N0} 金");
                    machineButtons[i, column].Enabled = price >= 0 && (freeMachine.Checked || !temporary && price <= save.Money);
                }
            }
        }

        bool refreshingLists = false;
        void RefreshOffers()
        {
            string? selection = (offers.SelectedItem as EquipmentRow)?.Id;
            bool outerRefresh = refreshingLists;
            refreshingLists = true;
            offers.BeginUpdate();
            try
            {
                offers.Items.Clear();
                foreach (string id in freeBuy.Checked ? allWeapons : stock.Where(id => CampaignSave.EquipmentTypeMatches(unit, content.Weapons[id])))
                {
                    var w = content.Weapons[id];
                    Color? foreground = !freeBuy.Checked && save.BuyFailure(content, unit, stock, id) != null ? Color.Red : null;
                    int index = offers.Items.Add(new EquipmentRow(id, $"{w.Name}　{(freeBuy.Checked ? "免费" : $"{w.Price:N0} 金")}　等级 {w.Level}", foreground));
                    if (id == selection) offers.SelectedIndex = index;
                }
            }
            finally { offers.EndUpdate(); refreshingLists = outerRefresh; }
            if (!outerRefresh) ShowDetails();
            buy.Enabled = offers.SelectedItem is EquipmentRow;
        }

        void UpdatePrices()
        {
            int slot = equipment.SelectedIndex;
            bool weapon = slot >= 0 && content.Weapons[(profile.Equipment ?? unit.Weapons)[slot]] is { Type: < 9, Combat: not null };
            foreach (var (button, attribute, hit, steps) in weaponButtons)
            {
                string label = $"{attribute} +{steps}";
                int price = weapon ? CampaignSave.UpgradePrice(profile, unit, slot, hit, steps) : -1;
                button.Text = price >= 0 ? $"{label} · {(freeWeapon.Checked ? "免费" : $"{price:N0} 金")}" : label;
                button.Enabled = price >= 0 && (freeWeapon.Checked || !temporary && price <= save.Money);
            }
        }

        void RefreshEquipment()
        {
            int slot = equipment.SelectedIndex;
            refreshingLists = true;
            equipment.BeginUpdate();
            gearInUse.BeginUpdate();
            stored.BeginUpdate();
            try
            {
                equipment.Items.Clear();
                gearInUse.Items.Clear();
                stored.Items.Clear();
                var loadout = profile.Equipment ?? unit.Weapons;
                for (int i = 0; i < loadout.Count; i++)
                {
                    var w = content.Weapons[loadout[i]];
                    var level = profile.Upgrades?[i] ?? new WeaponUpgrade(profile.Equipment == null ? unit.Upgrade : 0, profile.Equipment == null ? unit.Upgrade : 0);
                    equipment.Items.Add(new EquipmentRow(loadout[i],
                        w.Combat == null || w.Type >= 9 ? w.Name : $"{w.Name}　威力改造 {level.Damage}　命中改造 {level.Accuracy}"));
                    gearInUse.Items.Add(new EquipmentRow(loadout[i], $"{w.Name}　{w.Price:N0} 金"));
                }
                foreach (var item in save.Warehouse)
                    stored.Items.Add(new EquipmentRow(item.Item, $"{content.Weapons[item.Item].Name}　{content.Weapons[item.Item].Price:N0} 金",
                        save.CanWithdraw(content, unit, stored.Items.Count, freeWarehouse.Checked) ? null : Color.Red));
                if (equipment.Items.Count > 0) equipment.SelectedIndex = Math.Clamp(slot, 0, equipment.Items.Count - 1);
                RefreshOffers();
            }
            finally
            {
                stored.EndUpdate();
                gearInUse.EndUpdate();
                equipment.EndUpdate();
                refreshingLists = false;
            }
            wallet.Text = $"资金 {save.Money:N0} 金　仓库 {save.Warehouse.Count} 件　装备对象 {unit.Name}";
            UpdatePrices(); RefreshMachine(); ShowDetails();
        }

        void Transact(bool ok, string message)
        {
            Changed |= ok;
            status.ForeColor = ForeColor;
            status.Text = ok ? message : "当前无法完成操作，请检查资金、负重、等级、装备种类或装备栏位。";
            if (ok) RefreshEquipment();
        }

        offers.SelectedIndexChanged += (_, _) => { if (!refreshingLists) buy.Enabled = offers.SelectedItem is EquipmentRow; };
        equipment.SelectedIndexChanged += (_, _) => { if (!refreshingLists) UpdatePrices(); };
        freeBuy.CheckedChanged += (_, _) => RefreshOffers();
        freeWeapon.CheckedChanged += (_, _) => UpdatePrices();
        freeMachine.CheckedChanged += (_, _) => { palette.Enabled = !temporary || freeMachine.Checked; RefreshMachine(); };
        buy.Click += (_, _) =>
        {
            if (offers.SelectedItem is not EquipmentRow offer) return;
            var currentStock = freeBuy.Checked ? allWeapons : stock;
            if (save.BuyFailure(content, unit, currentStock, offer.Id, freeBuy.Checked) is { } reason)
            {
                status.ForeColor = Color.LightCoral;
                status.Text = reason;
                return;
            }
            Transact(save.Buy(content, unit, currentStock, offer.Id, freeBuy.Checked), "已购买并装备。");
        };
        void WarehouseButton(string label, Func<bool> action)
        {
            var button = new LegacyMenuButton(menuArt) { Text = label, AutoSize = true, Height = 44, Padding = new Padding(12, 0, 12, 0) };
            button.Click += (_, _) => Transact(action(), "仓库和装备已更新。");
            warehouseActions.Controls.Add(button);
        }
        WarehouseButton("存入选中装备", () => save.Deposit(unit, gearInUse.SelectedIndex, freeWarehouse.Checked));
        WarehouseButton("取出选中物品", () => save.Withdraw(content, unit, stored.SelectedIndex, freeWarehouse.Checked));
        stored.SelectedIndexChanged += (_, _) => { if (stored.SelectedIndex >= 0) gearInUse.ClearSelected(); };
        gearInUse.SelectedIndexChanged += (_, _) => { if (gearInUse.SelectedIndex >= 0) stored.ClearSelected(); };
        WarehouseButton("出售装备", () => stored.SelectedIndex >= 0
            ? save.Sell(content, unit, stored.SelectedIndex, warehouse: true)
            : save.Sell(content, unit, gearInUse.SelectedIndex, warehouse: false, unrestricted: freeWarehouse.Checked));
        foreach (var (button, attribute, hit, steps) in weaponButtons)
            button.Click += (_, _) => Transact(
                save.Upgrade(content, unit, equipment.SelectedIndex, accuracy: hit, free: freeWeapon.Checked, steps: steps),
                $"武器{attribute}已改造 {steps} 次。");
        void ShowDetails()
        {
            if (refreshingLists) return;
            details.Visible = tabs.SelectedTab != machineTab;
            var list = tabs.SelectedTab == buyTab ? offers : tabs.SelectedTab == upgradeTab ? equipment :
                stored.SelectedIndex >= 0 ? stored : gearInUse;
            if (list.SelectedItem is not EquipmentRow row) { details.Present(""); return; }
            var weapon = content.Weapons[row.Id];
            int i = list.SelectedIndex;
            if (list == stored && i >= save.Warehouse.Count || (list == equipment || list == gearInUse) && i >= (profile.Equipment ?? unit.Weapons).Count)
            { details.Present(""); return; }
            var item = list == stored ? save.Warehouse[i] : null;
            bool equipped = list == equipment || list == gearInUse;
            int defaultUpgrade = equipped && profile.Equipment == null ? unit.Upgrade : 0;
            var upgrade = item?.Upgrade ?? (equipped ? profile.Upgrades?[i] : null) ?? new WeaponUpgrade(defaultUpgrade, defaultUpgrade);
            int count = item?.Count ?? (equipped ? profile.ConsumableCounts?[i] : null) ?? weapon.Combat?[6] ?? weapon.Count;
            details.Present(CharacterPanel.DescribeEquipment(weapon, count, upgrade));
        }
        foreach (var list in new[] { offers, equipment, gearInUse, stored })
            list.SelectedIndexChanged += (_, _) => ShowDetails();
        tabs.SelectedIndexChanged += (_, _) => ShowDetails();
        freeWarehouse.CheckedChanged += (_, _) =>
        {
            int selectedStored = stored.SelectedIndex, selectedGear = gearInUse.SelectedIndex;
            RefreshEquipment();
            if (selectedStored >= 0) stored.SelectedIndex = selectedStored;
            if (selectedGear >= 0) gearInUse.SelectedIndex = selectedGear;
        };
        RefreshEquipment();
    }
}
