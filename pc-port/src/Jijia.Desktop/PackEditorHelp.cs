using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class PackEditor
{
    private string CurrentHelpTopic() => category switch
    {
        "场景编辑器" => tabs.SelectedTab?.Text switch
        {
            "剧情对话" => "dialogue",
            "任务目标" or "旧版胜利表达式" => "objectives",
            "事件脚本" => "events",
            _ => "scene"
        },
        "武器编辑器" => "weapon",
        "技能编辑器" => "skill",
        "物品编辑器" => "item",
        _ => "expression"
    };

    private void ShowEditorHelp(string? topic = null) => ShowEditorHelp(Form.ActiveForm ?? this, topic ?? CurrentHelpTopic());

    private (string Title, string[] Body) ReadEditorHelp(string topic)
    {
        string path = Path.Combine(project, "help", "editor-help.md");
        if (!File.Exists(path)) throw new FileNotFoundException("找不到编辑器帮助资源。", path);
        string prefix = $"## [{topic}] ";
        var lines = File.ReadAllLines(path);
        int start = Array.FindIndex(lines, line => line.StartsWith(prefix, StringComparison.Ordinal));
        if (start < 0) throw new InvalidDataException($"帮助资源缺少「{topic}」章节。");
        return (lines[start][prefix.Length..], lines.Skip(start + 1).TakeWhile(line => !line.StartsWith("## [", StringComparison.Ordinal)).ToArray());
    }

    internal void VerifyEditorHelp()
    {
        var (title, body) = ReadEditorHelp(CurrentHelpTopic());
        if (title != "事件脚本" || !body.Any(line => line.Contains("after-command", StringComparison.Ordinal)) ||
            body.Any(line => line.Contains("溅射表达式", StringComparison.Ordinal)))
            throw new InvalidOperationException("编辑器帮助未根据当前页面筛选内容。");
        foreach (var topic in new[] { "scene", "dialogue", "objectives", "weapon", "skill", "item", "expression", "effects" })
            if (ReadEditorHelp(topic).Body.Length == 0) throw new InvalidOperationException("帮助章节没有内容：" + topic);
        RequireTerms("events", Triggers.Select(row => row.Id).Concat(EffectKinds.Select(row => row.Id)).Append("source-check"));
        RequireTerms("objectives", ObjectiveKinds.Select(row => row.Id));
        RequireTerms("effects", AbilityRule.Hooks);
        RequireTerms("expression", RuleExpression.Variables);

        void RequireTerms(string topic, IEnumerable<string> terms)
        {
            string documentation = string.Join('\n', ReadEditorHelp(topic).Body);
            var missing = terms.Where(term => !documentation.Contains(term, StringComparison.Ordinal)).ToArray();
            if (missing.Length > 0) throw new InvalidOperationException($"请补充「{topic}」帮助：{string.Join("、", missing)}");
        }
    }

    private void ShowEditorHelp(Form owner, string topic)
    {
        var (title, rows) = ReadEditorHelp(topic);
        using var dialog = new GameWindow { Text = title + " · 编辑器帮助", Font = Font, StartPosition = FormStartPosition.CenterParent,
            ClientSize = new(790, 610), MinimumSize = new(480, 320), ShowInTaskbar = false };
        var content = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, DetectUrls = false,
            BackColor = SystemColors.Window, ForeColor = SystemColors.WindowText, BorderStyle = BorderStyle.None,
            Margin = new Padding(0), ScrollBars = RichTextBoxScrollBars.Vertical };
        using var heading = new Font(dialog.Font, FontStyle.Bold);
        foreach (string row in rows)
        {
            bool isHeading = row.StartsWith("### ", StringComparison.Ordinal);
            content.SelectionFont = isHeading ? heading : dialog.Font;
            content.AppendText((isHeading ? row[4..] : row.TrimStart().StartsWith("- ", StringComparison.Ordinal) ? "• " + row.TrimStart()[2..] : row)
                + Environment.NewLine);
        }
        content.Select(0, 0);
        var close = new Button { Text = "关闭", DialogResult = DialogResult.Cancel, Dock = DockStyle.Bottom, Height = 36 };
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        body.Controls.Add(content);
        dialog.Controls.Add(body);
        dialog.Controls.Add(close);
        dialog.CancelButton = close;
        dialog.ShowDialog(owner);
    }
}
