using System.Globalization;
using System.Xml.Linq;

namespace Jijia.Desktop;

public sealed class WeaponEditor : GameWindow
{
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
    private XDocument? document;
    private readonly string project;
    public WeaponEditor(string project)
    {
        this.project = project; Text = "旧 demo 武器数据 · XML 保留导入（不用于演练伤害）"; Width = 700; Height = 650; StartPosition = FormStartPosition.CenterParent;
        grid.Columns.Add("Field", "字段"); grid.Columns.Add("Value", "数值"); grid.Columns[0].ReadOnly = true;
        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40 };
        var open = new Button { Text = "打开 XML", AutoSize = true }; var save = new Button { Text = "另存为 XML", AutoSize = true };
        panel.Controls.AddRange([open, save]); Controls.Add(grid); Controls.Add(panel);
        open.Click += (_, _) => Run(() =>
        {
            using var d = new OpenFileDialog { Filter = "旧武器 XML|*.xml", InitialDirectory = Path.Combine(project, "content", "weapons") };
            if (d.ShowDialog(this) != DialogResult.OK) return;
            document = XDocument.Load(d.FileName);
            if (document.Root?.Name != "Weapon" || document.Root.Element("General") == null || document.Root.Element("Setting") == null) throw new InvalidDataException("缺少武器节点。");
            grid.Rows.Clear(); foreach (var e in document.Root.Element("General")!.Elements()) grid.Rows.Add(e.Name.LocalName, e.Value);
        });
        save.Click += (_, _) => Run(() =>
        {
            if (document == null) return; grid.EndEdit(); var copy = new XDocument(document);
            foreach (DataGridViewRow row in grid.Rows)
            {
                string name = row.Cells[0].Value?.ToString() ?? throw new InvalidDataException("字段名为空。"), value = row.Cells[1].Value?.ToString() ?? "";
                if (name != "Name")
                {
                    if (name is "HP" or "EP" or "Defence") { if (!bool.TryParse(value, out _)) throw new InvalidDataException(name + " 必须为 True / False。"); }
                    else if (name.EndsWith("Inv")) { if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out _)) throw new InvalidDataException(name + " 必须为小数。"); }
                    else if (!int.TryParse(value, out _)) throw new InvalidDataException(name + " 必须为整数。");
                }
                copy.Root!.Element("General")!.Element(name)!.Value = value;
            }
            using var d = new SaveFileDialog { Filter = "旧武器 XML|*.xml", InitialDirectory = Path.Combine(project, "user-data"), FileName = "weapon.xml" };
            if (d.ShowDialog(this) != DialogResult.OK) return;
            if (Path.GetFullPath(d.FileName).StartsWith(Path.GetFullPath(Path.Combine(project, "content")) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("请保存到 user-data。");
            Jijia.Core.AtomicFile.Write(d.FileName, copy.ToString()); document = copy;
            MessageBox.Show(this, "已保存；射程及效果稀疏矩阵保持原值。", "保存成功");
        });
    }
    private void Run(Action action) { try { action(); } catch (Exception e) { MessageBox.Show(this, e.Message, "武器数据错误"); } }
}
