using System;
using System.Collections.Generic;
using System.IO;
using FixMySims.Core.Interfaces;
using FixMySims.Core.Models;

namespace FixMySims.Core.Services;

public class DepthValidator : IDepthValidator
{
    // Sims 4 Rules:
    // Script mods (.ts4script): Max 1 subfolder deep.
    // Packages: Usually max 5 deep.
    private const int MaxScriptDepth = 1;
    private const int MaxPackageDepth = 5;

    public IEnumerable<ModFile> FindDepthIssues(IEnumerable<ModFile> files, string rootPath)
    {
        var issues = new List<ModFile>();
        
        // Normalize root path to end with separator for easier replacement
        string normalizedRoot = rootPath.EndsWith(Path.DirectorySeparatorChar.ToString()) 
            ? rootPath 
            : rootPath + Path.DirectorySeparatorChar;

        foreach (var file in files)
        {
            // Calculate depth
            string? dir = Path.GetDirectoryName(file.Path);
            if (string.IsNullOrEmpty(dir) || !dir.StartsWith(rootPath, StringComparison.OrdinalIgnoreCase))
            {
                // File not in root path?? Should not happen if scanned from there.
                continue; 
            }

            string relativePath = dir.Substring(rootPath.Length);
            if (relativePath.StartsWith(Path.DirectorySeparatorChar.ToString()))
            {
                relativePath = relativePath.Substring(1);
            }

            if (string.IsNullOrEmpty(relativePath))
            {
                // Root folder, depth 0. Always OK.
                continue;
            }

            // Count separators
            int depth = relativePath.Split(Path.DirectorySeparatorChar).Length;

            bool isIssue = false;
            if (file.Type == ModFileType.Script && depth > MaxScriptDepth)
            {
                isIssue = true;
            }
            else if (file.Type == ModFileType.Package && depth > MaxPackageDepth)
            {
                isIssue = true;
            }

            if (isIssue)
            {
                file.IsInAllowedDepth = false;
                issues.Add(file);
            }
        }

        return issues;
    }
}

