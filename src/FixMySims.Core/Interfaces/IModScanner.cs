using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FixMySims.Core.Models;

namespace FixMySims.Core.Interfaces;

public interface IModScanner
{
    Task<IEnumerable<ModFile>> ScanFolderAsync(string folderPath, IProgress<string>? progress = null, CancellationToken cancellationToken = default);
}

