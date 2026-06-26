using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using Godot;

/// <summary>
/// 表现层资源 manifest 校验器。
/// 只检查资源映射结构和 Godot 资源路径是否存在，不影响玩法规则。
/// </summary>
public static class PresentationManifestValidator
{
    public static PresentationManifestValidationResult ValidateDefaultManifests()
    {
        var issues = new List<PresentationManifestIssue>();
        ValidateManifest(
            AudioManager.AudioManifestPath,
            new[] { "bgm", "sfx", "ui" },
            issues
        );
        ValidateManifest(
            BattleHud.CombatArtManifestPath,
            new[] { "backgrounds", "enemies", "cards", "pKeyIcons", "overlays", "ui" },
            issues
        );
        return new PresentationManifestValidationResult(issues);
    }

    private static void ValidateManifest(
        string manifestPath,
        IReadOnlyList<string> requiredCategories,
        List<PresentationManifestIssue> issues
    )
    {
        if (!FileAccess.FileExists(manifestPath))
        {
            issues.Add(new PresentationManifestIssue(manifestPath, "Manifest file does not exist."));
            return;
        }

        using var file = FileAccess.Open(manifestPath, FileAccess.ModeFlags.Read);
        if (file is null)
        {
            issues.Add(new PresentationManifestIssue(manifestPath, "Manifest file could not be opened."));
            return;
        }

        try
        {
            using var document = JsonDocument.Parse(file.GetAsText());
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                issues.Add(new PresentationManifestIssue(manifestPath, "Manifest root must be an object."));
                return;
            }

            foreach (var categoryName in requiredCategories)
            {
                ValidateCategory(manifestPath, document.RootElement, categoryName, issues);
            }
        }
        catch (JsonException exception)
        {
            issues.Add(new PresentationManifestIssue(manifestPath, $"Invalid JSON: {exception.Message}"));
        }
    }

    private static void ValidateCategory(
        string manifestPath,
        JsonElement root,
        string categoryName,
        List<PresentationManifestIssue> issues
    )
    {
        if (!root.TryGetProperty(categoryName, out var category) || category.ValueKind != JsonValueKind.Object)
        {
            issues.Add(new PresentationManifestIssue(manifestPath, $"{categoryName} must be a resource map object."));
            return;
        }

        var count = 0;
        foreach (var item in category.EnumerateObject())
        {
            count++;
            ValidateResourceEntry(manifestPath, categoryName, item, issues);
        }

        if (count == 0)
        {
            issues.Add(new PresentationManifestIssue(manifestPath, $"{categoryName} must contain at least one resource entry."));
        }
    }

    private static void ValidateResourceEntry(
        string manifestPath,
        string categoryName,
        JsonProperty item,
        List<PresentationManifestIssue> issues
    )
    {
        if (string.IsNullOrWhiteSpace(item.Name))
        {
            issues.Add(new PresentationManifestIssue(manifestPath, $"{categoryName} contains an empty resource id."));
            return;
        }

        if (item.Value.ValueKind == JsonValueKind.String)
        {
            ValidateResourcePath(manifestPath, categoryName, item.Name, item.Value.GetString() ?? string.Empty, issues);
            return;
        }

        if (string.Equals(manifestPath, AudioManager.AudioManifestPath, StringComparison.Ordinal)
            && item.Value.ValueKind == JsonValueKind.Object)
        {
            ValidateAudioResourceEntry(manifestPath, categoryName, item, issues);
            return;
        }

        if (string.Equals(manifestPath, AudioManager.AudioManifestPath, StringComparison.Ordinal))
        {
            issues.Add(new PresentationManifestIssue(manifestPath, $"{categoryName}.{item.Name} must be a resource path string or audio resource object."));
            return;
        }

        issues.Add(new PresentationManifestIssue(manifestPath, $"{categoryName}.{item.Name} must be a resource path string."));
    }

    private static void ValidateAudioResourceEntry(
        string manifestPath,
        string categoryName,
        JsonProperty item,
        List<PresentationManifestIssue> issues
    )
    {
        if (!item.Value.TryGetProperty("path", out var pathElement) || pathElement.ValueKind != JsonValueKind.String)
        {
            issues.Add(new PresentationManifestIssue(manifestPath, $"{categoryName}.{item.Name}.path must be a resource path string."));
            return;
        }

        ValidateResourcePath(manifestPath, categoryName, item.Name, pathElement.GetString() ?? string.Empty, issues);

        if (item.Value.TryGetProperty("gain_db", out var gainElement) && gainElement.ValueKind != JsonValueKind.Number)
        {
            issues.Add(new PresentationManifestIssue(manifestPath, $"{categoryName}.{item.Name}.gain_db must be a number when present."));
        }
    }

    private static void ValidateResourcePath(
        string manifestPath,
        string categoryName,
        string resourceId,
        string resourcePath,
        List<PresentationManifestIssue> issues
    )
    {
        if (string.IsNullOrWhiteSpace(resourcePath))
        {
            issues.Add(new PresentationManifestIssue(manifestPath, $"{categoryName}.{resourceId} must not use an empty resource path."));
            return;
        }

        if (!resourcePath.StartsWith("res://", StringComparison.Ordinal))
        {
            issues.Add(new PresentationManifestIssue(manifestPath, $"{categoryName}.{resourceId} must use a res:// resource path: {resourcePath}"));
            return;
        }

        if (!ResourceLoader.Exists(resourcePath))
        {
            issues.Add(new PresentationManifestIssue(manifestPath, $"{categoryName}.{resourceId} resource is missing: {resourcePath}"));
        }
    }
}

public sealed record PresentationManifestIssue(string Source, string Message);

public sealed class PresentationManifestValidationResult
{
    private readonly ReadOnlyCollection<PresentationManifestIssue> _issues;

    public PresentationManifestValidationResult(IEnumerable<PresentationManifestIssue> issues)
    {
        _issues = issues.ToList().AsReadOnly();
    }

    public bool IsValid => _issues.Count == 0;

    public IReadOnlyList<PresentationManifestIssue> Issues => _issues;
}
