using System.Collections.Generic;
using System.Linq;
using FixMySims.Core.Interfaces;
using FixMySims.Core.Models;

namespace FixMySims.Core.Services;

public class DuplicateDetector : IDuplicateDetector
{
    public IDictionary<string, List<ModFile>> FindDuplicates(IEnumerable<ModFile> files)
    {
        return files
            .Where(f => !string.IsNullOrEmpty(f.Hash))
            .GroupBy(f => f.Hash)
            .Where(g => g.Count() > 1)
            .ToDictionary(g => g.Key, g => g.ToList());
    }
}

