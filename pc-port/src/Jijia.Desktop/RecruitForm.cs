using Jijia.Core;

namespace Jijia.Desktop;

internal sealed class RecruitForm : GameWindow
{
    private sealed record Model(UnitBlueprint Blueprint, string Career, string Name, string Label)
    {
        public override string ToString() => Label;
    }

    public RecruitForm(ContentRegistry content, CampaignSave save, LegacyMenuArt art)
    {
        Text = "免费购买新机体";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new(660, 395);
        MinimumSize = new(520, 330);
        Font = new Font("Microsoft YaHei UI", 10);
        BackColor = Color.FromArgb(35, 58, 56);
        ForeColor = Color.FromArgb(242, 245, 224);
        Paint += (_, e) => art.DrawGround(e.Graphics, ClientRectangle, Math.Max(1, DeviceDpi / 96));
        var catalog = LegacyCatalog.Read(File.ReadAllBytes(content.ResolveAsset("primary", "fe")));
        var models = content.Mechs.GroupBy(entry => (entry.Value.Career, entry.Value.Name))
            .SelectMany(group => group.Select(entry =>
            {
                var model = entry.Value;
                string label = group.Count() == 1 ? model.Name : $"{model.Name} · {entry.Key}";
                return new Model(content.Units[model.Blueprint], model.Career, model.Name, label);
            }))
            .OrderBy(model => model.Blueprint.MachineId).ThenBy(model => model.Label, StringComparer.Ordinal).ToArray();

        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, Padding = new Padding(12), AutoScroll = true };
        fields.ColumnStyles.Add(new(SizeType.AutoSize));
        fields.ColumnStyles.Add(new(SizeType.Percent, 100));
        fields.ColumnStyles.Add(new(SizeType.Absolute, 140));
        ComboBox Choice(bool editable = false) => new() { Dock = DockStyle.Fill,
            DropDownStyle = editable ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList };
        var name = Choice(editable: true);
        name.Items.AddRange(catalog.Characters.Select(character => character.Name).Distinct().Cast<object>().ToArray());
        name.Text = "新队员";
        var portrait = Choice();
        int[] portraits = Enumerable.Range(1, 15).ToArray();
        foreach (int id in portraits)
        {
            string label = string.Join("／", catalog.Characters.Where(character => character.Portrait == id)
                .Select(character => character.Name).Distinct().Take(2));
            portrait.Items.Add(label.Length > 0 ? $"头像 {id:00} · {label}" : $"头像 {id:00}");
        }
        var careerChoice = Choice();
        careerChoice.Items.AddRange(models.Select(model => model.Career).Distinct().Cast<object>().ToArray());
        var modelChoice = Choice();
        void Add(int row, string label, Control control)
        {
            fields.RowStyles.Add(new(SizeType.AutoSize));
            fields.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 7, 12, 8) }, 0, row);
            fields.Controls.Add(control, 1, row);
        }
        Add(0, "人物名", name);
        Add(1, "头像", portrait);
        Add(2, "职业", careerChoice);
        Add(3, "机甲型号", modelChoice);
        var appearance = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Margin = new Padding(12) };
        fields.Controls.Add(appearance, 2, 0);
        fields.SetRowSpan(appearance, 4);
        void UpdatePortrait()
        {
            var old = appearance.Image;
            appearance.Image = portrait.SelectedIndex < 0 ? null :
                new Bitmap(content.ResolveAsset("primary", $"portraits_{portraits[portrait.SelectedIndex]:00}.png"));
            old?.Dispose();
        }
        portrait.SelectedIndexChanged += (_, _) => UpdatePortrait();
        name.SelectedIndexChanged += (_, _) =>
        {
            int id = catalog.Characters.FirstOrDefault(character => character.Name == name.Text && character.Portrait > 0)?.Portrait ?? -1;
            if (Array.IndexOf(portraits, id) is int index && index >= 0) portrait.SelectedIndex = index;
        };
        careerChoice.SelectedIndexChanged += (_, _) =>
        {
            modelChoice.Items.Clear();
            modelChoice.Items.AddRange(models.Where(model => model.Career == careerChoice.Text).Cast<object>().ToArray());
            if (modelChoice.Items.Count > 0) modelChoice.SelectedIndex = 0;
        };
        portrait.SelectedIndex = 0;
        careerChoice.SelectedIndex = 0;
        var confirm = new LegacyMenuButton(art) { Text = "免费购买并加入队伍", Dock = DockStyle.Bottom, Height = 42 };
        confirm.Click += (_, _) =>
        {
            if (modelChoice.SelectedItem is not Model model || portrait.SelectedIndex < 0) return;
            try
            {
                save.RecruitMember(content, model.Blueprint.Id, name.Text, portraits[portrait.SelectedIndex], model.Career, model.Name);
                DialogResult = DialogResult.OK;
            }
            catch (Exception error) { MessageBox.Show(this, error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        };
        Controls.Add(fields);
        Controls.Add(confirm);
        AcceptButton = confirm;
        Disposed += (_, _) => appearance.Image?.Dispose();
    }
}
