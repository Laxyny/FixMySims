using System;

namespace FixMySims.Core.Models;

public class ModFile
{
    public string Path { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public long Size { get; set; }
    public DateTime LastModified { get; set; }
    public string Hash { get; set; } = string.Empty;
    public ModFileType Type { get; set; }
    public bool IsInAllowedDepth { get; set; } = true;
}

