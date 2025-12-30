using System.Collections.Generic;
using FixMySims.Core.Models;

namespace FixMySims.Core.Interfaces;

public interface IDuplicateDetector
{
    IDictionary<string, List<ModFile>> FindDuplicates(IEnumerable<ModFile> files);
}

