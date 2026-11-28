using System.Globalization;

namespace Jijia.Core;

// A bounded integer expression language. No reflection, scripting host, I/O or random source.
public static class RuleExpression
{
    public static readonly HashSet<string> Variables = ["actor.hp", "actor.maxHp", "actor.ap", "actor.maxAp", "actor.level", "actor.moved", "target.hp", "target.maxHp", "target.ap", "target.maxAp", "weapon.type", "distance", "damage", "splash.distance", "splash.primary", "round", "turn.team", "event.team", "event.x", "event.y", "objective.winner", "allies.alive", "enemies.alive"];
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Func<IReadOnlyDictionary<string, int>, int>> Cache = new(StringComparer.Ordinal);
    public static int Evaluate(string expression, IReadOnlyDictionary<string, int> values)
    {
        if (!Cache.TryGetValue(expression, out var compiled)) { compiled = new Parser(expression, static name => name.StartsWith("scene.", StringComparison.Ordinal)).Parse(); if (Cache.Count < 1024) Cache.TryAdd(expression, compiled); }
        return compiled(values);
    }
    public static void Validate(string expression) => new Parser(expression).Parse();
    internal static void ValidateScene(string expression, IReadOnlyDictionary<string, int> variables) =>
        new Parser(expression, name => name.StartsWith("scene.", StringComparison.Ordinal) && variables.ContainsKey(name[6..])).Parse();
    private sealed class Parser
    {
        private readonly string source; private int position, nodes, depth;
        private delegate int Node(IReadOnlyDictionary<string, int> values);
        public Parser(string source, Func<string, bool>? extraVariable = null) { VariableAllowed = extraVariable; this.source = source; if (source == null || source.Length is 0 or > 1024) throw new InvalidDataException("表达式长度无效。"); }
        private Func<string, bool>? VariableAllowed { get; }
        private bool Take(string token) { while (position < source.Length && char.IsWhiteSpace(source[position])) position++; if (!source.AsSpan(position).StartsWith(token)) return false; position += token.Length; return true; }
        public Func<IReadOnlyDictionary<string, int>, int> Parse() { var n = Binary(0); if (!Take("") || position != source.Length) throw new InvalidDataException("表达式存在多余字符。"); return v => n(v); }
        private static readonly string[][] Operators = [["||"], ["&&"], ["==", "!="], ["<=", ">=", "<", ">"], ["+", "-"], ["*", "/", "%"]];
        private Node Binary(int level)
        {
            if (++depth > 64 || ++nodes > 256) throw new InvalidDataException("表达式过于复杂。");
            Node left = level == Operators.Length ? Atom() : Binary(level + 1);
            if (level < Operators.Length) while (true)
            {
                string? op = Operators[level].FirstOrDefault(Take); if (op == null) break;
                Node a = left, b = Binary(level + 1);
                left = v => op switch { "||" => a(v) != 0 || b(v) != 0 ? 1 : 0, "&&" => a(v) != 0 && b(v) != 0 ? 1 : 0,
                    "==" => a(v) == b(v) ? 1 : 0, "!=" => a(v) != b(v) ? 1 : 0, "<" => a(v) < b(v) ? 1 : 0, ">" => a(v) > b(v) ? 1 : 0, "<=" => a(v) <= b(v) ? 1 : 0, ">=" => a(v) >= b(v) ? 1 : 0,
                    "+" => Bound((long)a(v) + b(v)), "-" => Bound((long)a(v) - b(v)), "*" => Bound((long)a(v) * b(v)), "/" => b(v) == 0 ? 0 : a(v) / b(v), "%" => b(v) == 0 ? 0 : a(v) % b(v), _ => 0 };
            }
            depth--; return left;
        }
        private static int Bound(long v) => (int)Math.Clamp(v, -1000000, 1000000);
        private Node Atom()
        {
            if (Take("!")) { var a = Binary(Operators.Length); return v => a(v) == 0 ? 1 : 0; }
            if (Take("-")) { var a = Binary(Operators.Length); return v => -a(v); }
            if (Take("(")) { var a = Binary(0); if (!Take(")")) throw new InvalidDataException("表达式括号不匹配。"); return a; }
            Take(""); int start = position;
            while (position < source.Length && (char.IsAsciiLetterOrDigit(source[position]) || source[position] is '.' or '_')) position++;
            string name = source[start..position];
            if (int.TryParse(name, NumberStyles.None, CultureInfo.InvariantCulture, out int number) && number <= 1000000) return _ => number;
            if (name is "min" or "max" or "clamp" or "if")
            {
                if (!Take("(")) throw new InvalidDataException("函数缺少括号。"); var args = new List<Node> { Binary(0) };
                while (Take(",")) { if (args.Count >= 3) throw new InvalidDataException("函数参数过多。"); args.Add(Binary(0)); }
                if (!Take(")") || args.Count != (name is "min" or "max" ? 2 : 3)) throw new InvalidDataException("函数参数无效。");
                return v => name switch { "min" => Math.Min(args[0](v), args[1](v)), "max" => Math.Max(args[0](v), args[1](v)), "if" => args[0](v) != 0 ? args[1](v) : args[2](v), _ => Math.Clamp(args[0](v), Math.Min(args[1](v), args[2](v)), Math.Max(args[1](v), args[2](v))) };
            }
            if (!Variables.Contains(name) && VariableAllowed?.Invoke(name) != true) throw new InvalidDataException("未知表达式变量：" + name);
            return v => v.GetValueOrDefault(name);
        }
    }
}
