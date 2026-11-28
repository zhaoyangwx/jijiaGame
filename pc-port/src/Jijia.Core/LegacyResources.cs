using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace Jijia.Core;

public sealed record ResourceBlob(string Name, byte[] Data, string Archive, string Container)
{
    public string Sha256 => Convert.ToHexString(SHA256.HashData(Data)).ToLowerInvariant();
}

public static class LegacyResources
{
    public static short ReadShort(Stream stream)
    {
        Span<byte> b = stackalloc byte[2]; stream.ReadExactly(b);
        return BinaryPrimitives.ReadInt16BigEndian(b);
    }
    public static IReadOnlyList<(string Name, byte[] Data)> ReadPak(byte[] bytes)
    {
        using var s = new MemoryStream(bytes);
        int count = ReadShort(s);
        if (count is < 0 or > 4096) throw new InvalidDataException("PAK 索引数量错误。");
        var entries = new List<(string name, int size)>();
        for (int i = 0; i < count; i++)
        {
            int len = unchecked((ushort)ReadShort(s));
            var nameBytes = new byte[len]; s.ReadExactly(nameBytes);
            // All resource names in both supplied games are ASCII, a subset of Java modified UTF-8.
            if (nameBytes.Any(v => v == 0 || v > 127)) throw new InvalidDataException("PAK 文件名不是已支持的 ASCII 子集。");
            string name = Encoding.ASCII.GetString(nameBytes);
            ValidateName(name);
            int size = ReadShort(s);
            if (size < 0 || entries.Any(e => e.name == name)) throw new InvalidDataException("PAK 长度或重复索引错误。");
            entries.Add((name, size));
        }
        var result = new List<(string, byte[])>();
        foreach (var e in entries) { var b = new byte[e.size]; s.ReadExactly(b); result.Add((e.name, b)); }
        if (s.Position != s.Length) throw new InvalidDataException("PAK 包尾有未解析数据。");
        return result;
    }
    public static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Contains('\\') || name.Contains(':') || name.StartsWith('/') ||
            name.Split('/').Any(p => p is ".." or "." or "")) throw new InvalidDataException("不安全的资源路径：" + name);
    }
    public static Dictionary<string, ResourceBlob> ReadJar(string path)
    {
        var result = new Dictionary<string, ResourceBlob>(StringComparer.Ordinal);
        using var z = ZipFile.OpenRead(path);
        foreach (var e in z.Entries.Where(e => !e.FullName.EndsWith('/')))
        {
            ValidateName(e.FullName);
            if (e.Length > 16 * 1024 * 1024) throw new InvalidDataException("单个资源过大。");
            using var s = e.Open(); using var m = new MemoryStream(); s.CopyTo(m);
            if (!result.TryAdd(e.FullName, new(e.FullName, m.ToArray(), Path.GetFileName(path), "JAR")))
                throw new InvalidDataException("JAR 内重名资源。");
        }
        // Match the game's resource search: loaded PAK entries take precedence over loose files.
        foreach (var pak in result.Values.Where(e => e.Name.EndsWith(".pak", StringComparison.Ordinal)).OrderBy(e => e.Name).ToArray())
            foreach (var e in ReadPak(pak.Data)) result[e.Name] = new(e.Name, e.Data, pak.Archive, pak.Name);
        return result;
    }
    public static List<byte[]> ReadTilePack(byte[] bytes)
    {
        using var s = new MemoryStream(bytes);
        int n = ReadShort(s);
        if (n is < 1 or > 255) throw new InvalidDataException("原版图块数量错误。");
        int[] lengths = Enumerable.Range(0, n).Select(_ => (int)ReadShort(s)).ToArray();
        var result = new List<byte[]>();
        foreach (int length in lengths)
        {
            if (length < 8) throw new InvalidDataException("原版图块长度错误。");
            var b = new byte[length]; s.ReadExactly(b);
            if (!b.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) throw new InvalidDataException("原版图块不是 PNG。");
            result.Add(b);
        }
        if (s.Position != s.Length) throw new InvalidDataException("原版图块包有尾随数据。");
        return result;
    }
}
