using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FixMySims.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace FixMySims.Core.Services;

public class CacheCleaner : ICacheCleaner
{
    private readonly IFileSystem _fileSystem;
    private readonly ILogger<CacheCleaner> _logger;

    private static readonly HashSet<string> SafeCacheFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "localthumbcache.package",
        "avatarcache.package",
        "clientDB.package",
        "spotlight.package"
    };

    private static readonly HashSet<string> SafeCacheDirectories = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "cache",
        "cachestr",
        "onlinethumbnailcache"
    };

    private static readonly string[] LogPatterns = new[] { "lastException*.txt", "lastUIException*.txt" };

    public CacheCleaner(IFileSystem fileSystem, ILogger<CacheCleaner> logger)
    {
        _fileSystem = fileSystem;
        _logger = logger;
    }

    public Task CleanCacheAsync(string simsFolderPath)
    {
        _logger.LogInformation("Starting cache cleaning for {Path}", simsFolderPath);

        if (!_fileSystem.DirectoryExists(simsFolderPath))
        {
            _logger.LogWarning("Sims folder not found: {Path}", simsFolderPath);
            return Task.CompletedTask;
        }

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string backupFolder = Path.Combine(simsFolderPath, "_Backup", timestamp);
        
        var filesToDelete = new List<string>();

        var rootFiles = _fileSystem.GetFiles(simsFolderPath, "*.*", SearchOption.TopDirectoryOnly);
        foreach (var file in rootFiles)
        {
            string fileName = Path.GetFileName(file);
            if (SafeCacheFiles.Contains(fileName))
            {
                filesToDelete.Add(file);
            }
        }
        
        foreach (var pattern in LogPatterns)
        {
             var logFiles = _fileSystem.GetFiles(simsFolderPath, pattern, SearchOption.TopDirectoryOnly);
             filesToDelete.AddRange(logFiles);
        }

        if (filesToDelete.Count > 0)
        {
             _fileSystem.CreateDirectory(backupFolder);
        }

        foreach (var file in filesToDelete)
        {
            try
            {
                string fileName = Path.GetFileName(file);
                string backupPath = Path.Combine(backupFolder, fileName);
                
                _fileSystem.CopyFile(file, backupPath);
                
                _fileSystem.DeleteFile(file);
                _logger.LogInformation("Deleted cache file: {File}", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to clean file {File}", file);
            }
        }

        foreach (var dirName in SafeCacheDirectories)
        {
            string dirPath = Path.Combine(simsFolderPath, dirName);
            if (_fileSystem.DirectoryExists(dirPath))
            {
                 var cacheFiles = _fileSystem.GetFiles(dirPath, "*.*", SearchOption.AllDirectories);
                 foreach (var cf in cacheFiles)
                 {
                     try
                     {
                        string relative = cf.Substring(simsFolderPath.Length).TrimStart(Path.DirectorySeparatorChar);
                        string backupPath = Path.Combine(backupFolder, relative);
                        
                        var backupDir = Path.GetDirectoryName(backupPath);
                        if (!string.IsNullOrEmpty(backupDir))
                        {
                            _fileSystem.CreateDirectory(backupDir);
                        }

                        _fileSystem.CopyFile(cf, backupPath);
                        _fileSystem.DeleteFile(cf);
                     }
                     catch (Exception ex)
                     {
                         _logger.LogError(ex, "Failed to clean cache file {File}", cf);
                     }
                 }
            }
        }

        return Task.CompletedTask;
    }
}
