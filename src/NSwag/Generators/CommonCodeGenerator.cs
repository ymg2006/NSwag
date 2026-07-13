using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSwag.Generators;

public class CommonCodeGenerator
{
    public static string AppendDisabledLint(string sourceCode)
    {
        var stringBuilder = new StringBuilder();
        stringBuilder.AppendLine("/* eslint-disable */");
        stringBuilder.AppendLine("/* tslint:disable */");
        stringBuilder.Append(sourceCode);
        stringBuilder.AppendLine();
        return stringBuilder.ToString();
    }

    public static string AppendImport(string sourceCode, string importCode)
    {
        var sourceCodeLines = sourceCode.Split("\n");
        var stringBuilder = new StringBuilder();
        var flag = false;
        var hasImport = false;

        foreach (var str in sourceCodeLines)
        {
            if (str.StartsWith("import", StringComparison.Ordinal))
            {
                hasImport = true;
                flag = true;
            }
            else if (flag)
            {
                stringBuilder.Append(importCode);
                flag = false;
            }

            stringBuilder.AppendLine(str);
        }

        if (!hasImport)
        {
            stringBuilder.Insert(0, importCode);
        }

        return stringBuilder.ToString();
    }

    public static async Task<string> GetCommonImportFromUtilitiesAsync(
        string outputDirectory,
        string utilitiesModuleName,
        IEnumerable<string>? excludedModules = null)
    {
        var utilitiesPath = Path.Combine(
            outputDirectory,
            utilitiesModuleName + ".ts");

        if (!File.Exists(utilitiesPath))
        {
            return string.Empty;
        }

        var exclusions = new HashSet<string>(
            excludedModules ?? Enumerable.Empty<string>(),
            StringComparer.OrdinalIgnoreCase);

        var lines = await File.ReadAllLinesAsync(utilitiesPath, Encoding.UTF8);
        var builder = new StringBuilder();

        foreach (var line in lines)
        {
            var trimmedLine = line.TrimStart();

            if (!trimmedLine.StartsWith("import ", StringComparison.Ordinal))
            {
                continue;
            }

            if (exclusions.Any(moduleName =>
                    IsImportFromModule(trimmedLine, moduleName)))
            {
                continue;
            }

            builder.AppendLine(line);
        }

        return builder.ToString();
    }

    private static bool IsImportFromModule(
        string importLine,
        string moduleName)
    {
        return importLine.IndexOf(
                   $"from '{moduleName}'",
                   StringComparison.OrdinalIgnoreCase) >= 0 ||
               importLine.IndexOf(
                   $"from \"{moduleName}\"",
                   StringComparison.OrdinalIgnoreCase) >= 0 ||
               importLine.IndexOf(
                   $"import '{moduleName}'",
                   StringComparison.OrdinalIgnoreCase) >= 0 ||
               importLine.IndexOf(
                   $"import \"{moduleName}\"",
                   StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
