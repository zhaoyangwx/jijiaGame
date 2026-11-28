namespace Jijia.Core;

public sealed record DialogueLine(string Text, int? Portrait = null, bool PortraitRight = false, string? Speaker = null);
public sealed record LegacySceneInstruction(int Opcode, byte[] Operands, string? Text = null);
public sealed record LegacySceneScript(int VariableCount, List<List<List<LegacySceneInstruction>>> Groups)
{
    private static readonly Dictionary<int, int> FixedOperands = new()
    {
        [0]=2,[1]=3,[2]=2,[3]=6,[4]=1,[5]=2,[9]=2,[10]=1,[12]=4,[14]=7,[15]=7,[16]=5,[17]=4,[18]=6,[19]=7,[20]=4,
        [22]=1,[23]=2,[24]=5,[25]=2,[31]=2,[32]=2,[33]=7,[34]=6,[35]=5,[36]=3,[37]=6,[38]=5,[39]=4,[40]=3,[41]=1,
        [42]=0,[43]=0,[44]=0,[45]=2,[46]=5,[47]=0,[48]=3,[49]=3,[50]=2,[51]=3,[52]=3,[53]=2,[54]=1,[55]=0,[56]=4,
        [57]=3,[58]=1,[59]=5,[60]=1,[61]=2,[62]=2,[63]=4
    };

    public static LegacySceneScript Read(byte[] bytes)
    {
        var stream = new JavaData(bytes);
        int variables = stream.U8(), groupCount = stream.U8();
        var groups = new List<List<List<LegacySceneInstruction>>>();
        for (int gi = 0; gi < groupCount; gi++)
        {
            var payload = stream.Bytes(stream.I16());
            var group = new JavaData(payload);
            int threads = group.U8();
            var parsed = new List<List<LegacySceneInstruction>>();
            for (int j = 0; j < threads; j++)
            {
                int count = group.I16();
                if (count < 0 || count > group.Remaining) throw new InvalidDataException("原版场景事件的指令数量无效。");
                var instructions = new List<LegacySceneInstruction>();
                for (int k = 0; k < count; k++)
                {
                    int opcode = group.U8(), start = group.Position;
                    string? text = null;
                    switch (opcode)
                    {
                        case 6: case 7: case 11: case 64:
                            group.Bytes(opcode == 6 ? 2 : opcode == 7 ? 1 : 0); text = group.Utf(); break;
                        case 8:
                            int options = group.U8(); for (int i = 0; i < options; i++) { group.I16(); group.Utf(); } break;
                        case 13:
                            int form = group.U8(); group.U8(); group.Bytes(form == 0 ? 1 : 5); break;
                        case 21:
                            group.Bytes(group.U8() == 0 ? 1 : 5); break;
                        case 30:
                            group.I16(); group.Bytes(group.U8()); group.Bytes(group.U8()); break;
                        default:
                            if (!FixedOperands.TryGetValue(opcode, out int size)) throw new InvalidDataException($"未知原版事件指令 {opcode}（组 {gi}，线程 {j}）。");
                            group.Bytes(size); break;
                    }
                    instructions.Add(new(opcode, payload[start..group.Position], text));
                }
                parsed.Add(instructions);
            }
            if (group.Remaining != 0) throw new InvalidDataException($"原版事件组 {gi} 存在未解释字节。");
            groups.Add(parsed);
        }
        if (stream.Remaining != 0) throw new InvalidDataException("原版事件文件存在未解释字节。");
        return new(variables, groups);
    }

    public static string Describe(LegacySceneInstruction op)
    {
        var b = op.Operands;
        if (op.Opcode == 35 && b.Length == 5) return $"回合比较 {Comparison(b[2])} {Short(3)}";
        if (op.Opcode == 37 && b.Length == 6) return $"存活数（阵营标记 {b[2]}）{Comparison(b[3])} {Short(4)}";
        if (op.Opcode == 33 && b.Length == 7) return $"角色 {b[2]} HP {Comparison(b[4])} {Short(5)}";
        if (op.Opcode == 15 && b.Length == 7) return $"角色 {b[2]} 到达 ({b[3]},{b[4]})–({b[5]},{b[6]})";
        if (op.Opcode == 49 && b.Length == 3) return $"角色 {b[2]} 参与攻击";
        if (op.Opcode == 51 && b.Length == 3) return $"角色 {b[2]} 被击毁";
        if (op.Opcode is 14 or 18 or 19 or 48 && b.Length >= 3)
        {
            string action = op.Opcode == 19 ? "登场" : op.Opcode == 18 ? "移动" : "调整部署";
            string position = b[1] == 255 && b[2] == 255 ? "沿用部署位置" : $"({b[1]},{b[2]})";
            return $"{action} · 角色 {b[0]} · {position}";
        }
        if (op.Opcode == 3 && b.Length == 6) return $"剧情攻击 · 角色 {b[0]} → {b[1]}";
        if (op.Opcode == 21 && b is [0, var leaving]) return $"退场 · 角色 {leaving}";
        return op.Opcode switch
        {
            1 => "镜头定位", 2 => "播放姿势", 3 => "剧情攻击", 6 or 7 or 64 => "剧情对话", 10 => "等待",
            11 => "任务目标文字", 14 => "调整部署", 18 or 46 => "移动", 19 => "登场", 21 => "退场",
            0 => "结束时间线", 5 => "过场停顿", 9 => "写入剧情标记", 24 or 39 => "结算奖励",
            25 => "并行开始", 30 => "检查剧情标记", 41 => "演出输入控制", 42 or 43 => "结束剧情段",
            44 => "任务失败", 47 or 55 => "任务成功", 48 => "调整位置", 52 => "转向", 53 => "进度标记",
            54 => "选择章节", 56 => "检查章节进度", 57 => "检查章节选择", 58 => "镜头跟随",
            59 => "播放特效", 60 => "淡出场景", _ => $"原版指令 {op.Opcode}"
        };
        int Short(int i) => unchecked((short)(b[i] * 256 + b[i + 1]));
        static string Comparison(int code) => code switch { 0 => "等于", 2 => "至少", 5 => "少于", _ => code.ToString() };
    }

    public static bool CanEditOperands(int opcode) => opcode is 1 or 2 or 3 or 10 or 14 or 15 or 18 or 19 or 21 or 33 or 35 or 37 or 46 or 48 or 49 or 51 or 52 or 59;
    internal static bool ValidOperands(LegacySceneInstruction op)
    {
        if (op.Operands == null) return false;
        if (FixedOperands.TryGetValue(op.Opcode, out int size)) return op.Operands.Length == size;
        return op.Opcode switch
        {
            6 or 7 or 8 or 11 or 64 => op.Operands.Length >= 2, 13 => op.Operands.Length is 3 or 7,
            21 => op.Operands is [0, _] || op.Operands.Length == 6 && op.Operands[0] != 0,
            30 => op.Operands.Length >= 4, _ => false
        };
    }

    public IEnumerable<LegacySceneInstruction> FirstDialogueInstructions() => Groups.FirstOrDefault()?.FirstOrDefault()?
        .SkipWhile(op => op.Opcode != 6).TakeWhile(op => op.Opcode == 6) ?? [];
    public List<string> FirstDialogueRun() => FirstDialogueInstructions().Select(op => op.Text!).ToList();

    public static DialogueLine Dialogue(LegacySceneInstruction instruction, LegacyCatalog catalog, ScenarioDefinition? scene, ContentRegistry content)
    {
        int id = unchecked((sbyte)instruction.Operands[0]);
        var character = catalog.Characters.FirstOrDefault(c => c.Id == id);
        var spawn = scene?.Spawns.FirstOrDefault(s => content.Units[s.Blueprint].CharacterId == id);
        bool enemy = spawn == null ? character?.Kind == 5 : spawn.OriginalTeam == 2;
        return new(instruction.Text!, character is { Portrait: > 0 } ? character.Portrait : null, enemy, character?.Name);
    }
}
