using System;
using System.Collections.Generic;
using Godot;

/// <summary>
/// AI 生成占位图资源验证。
/// 递归加载 generated/ 下的 PNG，确保 Godot 能把它们作为 Texture2D 读取。
/// </summary>
public partial class GeneratedArtResourceValidation : Node
{
    private const string GeneratedArtRoot = "res://assets/ui/placeholders/generated";
    private const string RemovedGeneratedCardArtRoot = "res://assets/ui/placeholders/generated/cards";
    private static readonly string[] RemovedIllustrationRoots =
    [
        "res://assets/ui/placeholders/generated/backgrounds",
        "res://assets/ui/placeholders/generated/characters",
        "res://assets/ui/placeholders/generated/endings",
        "res://assets/ui/placeholders/generated/enemies",
        "res://assets/ui/placeholders/generated/events",
        "res://assets/ui/placeholders/generated/icons",
        "res://assets/ui/placeholders/generated/overlays",
    ];
    private const string ResultFileName = "generated_art_resource_validation_result.txt";

    public override void _Ready()
    {
        try
        {
            RunValidation();
            WriteResult("PASSED");
            GD.Print("[GeneratedArtResourceValidation] Passed.");
            GetTree().Quit();
        }
        catch (Exception exception)
        {
            WriteResult($"FAILED\n{exception}");
            GD.PushError($"[GeneratedArtResourceValidation] {exception.Message}");
            GetTree().Quit(1);
        }
    }

    private static void RunValidation()
    {
        var paths = new List<string>();
        CollectPngPaths(GeneratedArtRoot, paths);
        Assert(paths.Count >= 45, $"Expected at least 45 retained generated PNG assets, found {paths.Count}.");
        Assert(
            !DirAccess.DirExistsAbsolute(RemovedGeneratedCardArtRoot),
            "Generated card artwork directory should stay removed while card faces use code placeholders."
        );
        foreach (var removedRoot in RemovedIllustrationRoots)
        {
            Assert(!DirAccess.DirExistsAbsolute(removedRoot), $"Illustration directory should stay removed: {removedRoot}");
        }

        foreach (var path in paths)
        {
            var texture = ResourceLoader.Load<Texture2D>(path);
            Assert(texture is not null, $"Could not load generated art texture: {path}");
            Assert(texture.GetWidth() > 0 && texture.GetHeight() > 0, $"Generated art texture has invalid dimensions: {path}");
        }
    }

    private static void CollectPngPaths(string directoryPath, List<string> paths)
    {
        using var directory = DirAccess.Open(directoryPath);
        Assert(directory is not null, $"Could not open generated art directory: {directoryPath}");

        directory.ListDirBegin();
        while (true)
        {
            var entry = directory.GetNext();
            if (string.IsNullOrEmpty(entry))
            {
                break;
            }

            if (entry is "." or "..")
            {
                continue;
            }

            var path = $"{directoryPath}/{entry}";
            if (directory.CurrentIsDir())
            {
                CollectPngPaths(path, paths);
            }
            else if (entry.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            {
                paths.Add(path);
            }
        }

        directory.ListDirEnd();
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void WriteResult(string text)
    {
        var outputDirectory = ProjectSettings.GlobalizePath("res://screenshots");
        DirAccess.MakeDirRecursiveAbsolute(outputDirectory);

        using var file = FileAccess.Open($"{outputDirectory}/{ResultFileName}", FileAccess.ModeFlags.Write);
        file?.StoreString(text);
    }
}
