#nullable enable

using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace EarthcoreEchoes.Core.Config;

/// <summary>
/// 默认玩法数据读取器。
/// 编辑器优先读取仓库中的 JSON；导出包找不到松散文件时回退到程序集内嵌资源。
/// </summary>
public static class GameplayDataFile
{
    private const string EmbeddedResourcePrefix = "EarthcoreEchoes.GameplayData.";

    public static string ReadAllText(string relativePath)
    {
        var looseFilePath = ResolveLooseFilePath(relativePath);
        if (looseFilePath is not null)
        {
            return File.ReadAllText(looseFilePath, Encoding.UTF8);
        }

        var resourceName = ToEmbeddedResourceName(relativePath);
        var assembly = typeof(GameplayDataFile).GetTypeInfo().Assembly;
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream is null)
        {
            throw new FileNotFoundException(
                $"Required gameplay data file is missing: {relativePath}",
                relativePath
            );
        }

        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return reader.ReadToEnd();
    }

    private static string? ResolveLooseFilePath(string relativePath)
    {
        var candidates = new[]
        {
            relativePath,
            Path.Combine(AppContext.BaseDirectory, relativePath),
            Path.Combine(Environment.CurrentDirectory, relativePath),
        };

        foreach (var candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    private static string ToEmbeddedResourceName(string relativePath)
    {
        var normalized = relativePath
            .Replace('\\', '/')
            .TrimStart('/');
        return EmbeddedResourcePrefix + normalized.Replace("/", ".");
    }
}
