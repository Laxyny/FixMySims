using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FixMySims.Core.Interfaces;
using FixMySims.Core.Models;
using Microsoft.Extensions.Logging;

namespace FixMySims.Core.Services;

public class ModScanner : IModScanner
{
    private readonly IFileSystem _fileSystem;
    private readonly IHasher _hasher;
    private readonly ILogger<ModScanner> _logger;

    public ModScanner(IFileSystem fileSystem, IHasher hasher, ILogger<ModScanner> logger)
    {
        _fileSystem = fileSystem;
        _hasher = hasher;
        _logger = logger;
    }

    public async Task<IEnumerable<ModFile>> ScanFolderAsync(string folderPath, IProgress<string>? progress = null, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting scan of {FolderPath}", folderPath);

        if (!_fileSystem.DirectoryExists(folderPath))
        {
            _logger.LogWarning("Folder {FolderPath} does not exist.", folderPath);
            return Enumerable.Empty<ModFile>();
        }

        var files = _fileSystem.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);
        var modFiles = new ConcurrentBag<ModFile>();
        
        var fileList = files.ToList();
        int total = fileList.Count;
        int current = 0;

        await Parallel.ForEachAsync(fileList, new ParallelOptions 
        { 
            MaxDegreeOfParallelism = Environment.ProcessorCount, 
            CancellationToken = cancellationToken 
        }, async (filePath, ct) =>
        {
            try
            {
                var fileInfo = _fileSystem.GetFileInfo(filePath);
                var type = DetermineFileType(fileInfo.Extension);
                
                string hash = string.Empty;
                if (fileInfo.Length > 0)
                {
                    hash = await _hasher.ComputeHashAsync(filePath, ct);
                }
                
                var modFile = new ModFile
                {
                    Path = filePath,
                    Name = fileInfo.Name,
                    Size = fileInfo.Length,
                    LastModified = fileInfo.LastWriteTime,
                    Hash = hash,
                    Type = type
                };
                
                modFiles.Add(modFile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing file {FilePath}", filePath);
            }
            finally
            {
                int c = Interlocked.Increment(ref current);
                if (progress != null && c % 10 == 0)
                {
                    progress.Report($"Scanning {c}/{total}: {Path.GetFileName(filePath)}");
                }
            }
        });

        _logger.LogInformation("Scan completed. Found {Count} files.", modFiles.Count);
        return modFiles;
    }

    private ModFileType DetermineFileType(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            ".package" => ModFileType.Package,
            ".ts4script" => ModFileType.Script,
            ".zip" or ".rar" or ".7z" => ModFileType.Archive,
            _ => ModFileType.Unknown
        };
    }
}
