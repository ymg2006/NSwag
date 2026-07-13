using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NSwag.CodeGeneration.TypeScript;
using NSwag.Models;

namespace NSwag.Helpers;

/// <summary>
/// Selects serializer-specific Liquid template overrides. Unchanged templates
/// continue to fall back to the templates embedded in NSwag/NJsonSchema.
/// </summary>
internal static class SerializerTemplateHelper
{
    public static void Configure(
        TypeScriptClientGeneratorSettings settings,
        SerializerKind serializer)
    {
        if (serializer == SerializerKind.MessagePack &&
            settings.Template != TypeScriptTemplate.Angular)
        {
            throw new NotSupportedException(
                "The MessagePack serializer currently supports only the Angular TypeScript template.");
        }

        var templateRoot = ResolveTemplateRoot();
        var selectedDirectory = Path.Combine(
            templateRoot,
            serializer == SerializerKind.MessagePack ? "MessagePack" : "Json");

        if (!Directory.Exists(selectedDirectory))
        {
            throw new DirectoryNotFoundException(
                $"Serializer Liquid template directory was not found: '{selectedDirectory}'.");
        }

        var managedDirectories = new HashSet<string>(
            new[]
            {
                Path.GetFullPath(Path.Combine(templateRoot, "Json")),
                Path.GetFullPath(Path.Combine(templateRoot, "MessagePack"))
            },
            StringComparer.OrdinalIgnoreCase);

        var codeGeneratorSettings = settings.CodeGeneratorSettings;
        var configuredDirectories = (codeGeneratorSettings.TemplateDirectory ?? string.Empty)
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(path => !managedDirectories.Contains(Path.GetFullPath(path)))
            .ToList();

        configuredDirectories.Insert(0, selectedDirectory);
        codeGeneratorSettings.TemplateDirectory = string.Join(";", configuredDirectories);
    }

    private static string ResolveTemplateRoot()
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Templates"),
            Path.Combine(Directory.GetCurrentDirectory(), "Templates"),
            Path.Combine(Directory.GetCurrentDirectory(), "src", "NSwag", "Templates")
        };

        return candidates.FirstOrDefault(Directory.Exists)
               ?? Path.Combine(AppContext.BaseDirectory, "Templates");
    }
}
