using Jijia.Core;

namespace Jijia.Desktop;

public sealed partial class PackEditor
{
    private LegacySceneInstruction? EditLegacyOperands(LegacySceneInstruction instruction, bool enabled)
    {
        using var form = new SceneFields("原版指令 · " + LegacySceneScript.Describe(instruction), Font);
        bool editable = enabled && LegacySceneScript.CanEditOperands(instruction.Opcode);
        form.Row("原指令", new Label { AutoSize = true, Text = LegacySceneScript.Describe(instruction) });
        string[] names = instruction.Opcode switch
        {
            35 => ["流程参数 1", "流程参数 2", "比较方式（0 等于，2 至少，5 少于）", "回合高字节", "回合低字节"],
            37 => ["流程参数 1", "流程参数 2", "阵营标记", "比较方式", "数量高字节", "数量低字节"],
            33 => ["流程参数 1", "流程参数 2", "角色编号", "属性编号", "比较方式", "阈值高字节", "阈值低字节"],
            15 => ["流程参数 1", "流程参数 2", "角色编号", "左", "上", "右", "下"],
            49 or 51 => ["流程参数 1", "流程参数 2", "角色编号"],
            18 or 19 => ["角色编号", "横坐标（255 沿用）", "纵坐标（255 沿用）", "朝向", "镜头跟随", "移动速度", "是否显示"],
            3 => ["攻击者", "目标", "暴击方式", "结果（0 命中，1 MISS，2 击毁，3 随机）", "伤害高字节", "伤害低字节"],
            _ => []
        };
        var values = new List<NumericUpDown>();
        if (instruction.Operands.Length <= 16)
        {
            for (int i = 0; i < instruction.Operands.Length; i++)
            {
                var number = form.Number(i < names.Length ? names[i] : $"参数 {i + 1}", instruction.Operands[i], 0, 255);
                number.Enabled = editable;
                values.Add(number);
            }
        }
        else
        {
            var bytes = form.TextBox("保留的原版参数", Convert.ToHexString(instruction.Operands), multiline: true);
            bytes.ReadOnly = true;
        }
        form.Row("", new Label { AutoSize = true, Text = editable ? "按原版参数格式保存。扩展动作可在事件脚本页添加。" : "此指令按原版内容保留。" });
        var result = form.ShowDialog(Form.ActiveForm ?? this);
        return editable && result == DialogResult.OK
            ? instruction with { Operands = values.Select(number => (byte)number.Value).ToArray() } : null;
    }
}
