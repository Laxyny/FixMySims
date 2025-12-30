using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FixMySims.Core.Interfaces;
using FixMySims.Core.Models;
using Microsoft.Win32;

namespace FixMySims.App.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly IModScanner _modScanner;
    private readonly IDuplicateDetector _duplicateDetector;
    private readonly IDepthValidator _depthValidator;
    private readonly ICacheCleaner _cacheCleaner;
    private readonly IFileSystem _fileSystem;

    [ObservableProperty]
    private string _modsFolderPath;

    [ObservableProperty]
    private string _statusMessage;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private bool _isSafeMode;

    public ObservableCollection<ModFile> Files { get; } = new();

    public MainWindowViewModel(
        IModScanner modScanner,
        IDuplicateDetector duplicateDetector,
        IDepthValidator depthValidator,
        ICacheCleaner cacheCleaner,
        IFileSystem fileSystem)
    {
        _modScanner = modScanner;
        _duplicateDetector = duplicateDetector;
        _depthValidator = depthValidator;
        _cacheCleaner = cacheCleaner;
        _fileSystem = fileSystem;
        
        _modsFolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "Electronic Arts", "The Sims 4", "Mods");
            
        StatusMessage = "Ready";
        IsSafeMode = true; // Default to Safe Mode
    }

    [RelayCommand]
    private void BrowseFolder()
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Select Sims 4 Mods Folder",
            InitialDirectory = Directory.Exists(ModsFolderPath) ? ModsFolderPath : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (dialog.ShowDialog() == true)
        {
            ModsFolderPath = dialog.FolderName;
        }
    }

    [RelayCommand]
    private async Task ScanAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        StatusMessage = "Scanning...";
        Files.Clear();

        try
        {
            var progress = new Progress<string>(msg => StatusMessage = msg);
            var results = await _modScanner.ScanFolderAsync(ModsFolderPath, progress);
            
            _depthValidator.FindDepthIssues(results, ModsFolderPath);

            foreach (var file in results)
            {
                Files.Add(file);
            }

            StatusMessage = $"Scan complete. Found {Files.Count} files.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void FindDuplicates()
    {
        if (IsBusy) return;
        StatusMessage = "Finding duplicates...";
        
        var duplicates = _duplicateDetector.FindDuplicates(Files);
        int dupCount = duplicates.Sum(x => x.Value.Count - 1);
        
        if (dupCount == 0)
        {
             StatusMessage = "No duplicates found.";
             return;
        }

        if (IsSafeMode)
        {
            StatusMessage = $"Safe Mode: {duplicates.Count} duplicate groups found ({dupCount} files). Uncheck Safe Mode to fix.";
            return;
        }

        string quarantinePath = Path.Combine(ModsFolderPath, "_Quarantine");
        int movedCount = 0;

        foreach (var group in duplicates)
        {
            var keep = group.Value.OrderBy(f => f.Path.Length).First();
            var toMove = group.Value.Where(f => f != keep);

            foreach (var file in toMove)
            {
                try
                {
                    string fileName = Path.GetFileName(file.Path);
                    string dest = Path.Combine(quarantinePath, fileName);
                    
                    if (_fileSystem.FileExists(dest))
                    {
                        dest = Path.Combine(quarantinePath, $"{Path.GetFileNameWithoutExtension(fileName)}_{Guid.NewGuid().ToString().Substring(0, 4)}{Path.GetExtension(fileName)}");
                    }

                    _fileSystem.MoveFile(file.Path, dest);
                    Files.Remove(file);
                    movedCount++;
                }
                catch
                {
                    // Log
                }
            }
        }
        
        StatusMessage = $"Moved {movedCount} duplicates to _Quarantine.";
    }

    [RelayCommand]
    private void FixDepth()
    {
        if (IsBusy) return;
        var issues = Files.Where(f => !f.IsInAllowedDepth).ToList();
        
        if (issues.Count == 0)
        {
            StatusMessage = "No depth issues found.";
            return;
        }

        if (IsSafeMode)
        {
            StatusMessage = $"Safe Mode: {issues.Count} depth issues found. Uncheck Safe Mode to fix.";
            return;
        }

        string fixedPath = Path.Combine(ModsFolderPath, "_FixedDepth");
        int fixedCount = 0;

        foreach (var file in issues)
        {
            try
            {
                string fileName = Path.GetFileName(file.Path);
                string dest = Path.Combine(fixedPath, fileName);
                 
                if (_fileSystem.FileExists(dest))
                {
                     dest = Path.Combine(fixedPath, $"{Path.GetFileNameWithoutExtension(fileName)}_{Guid.NewGuid().ToString().Substring(0, 4)}{Path.GetExtension(fileName)}");
                }

                _fileSystem.MoveFile(file.Path, dest);
                
                file.Path = dest;
                file.IsInAllowedDepth = true;
                fixedCount++;
            }
            catch
            {
                // Log
            }
        }

        StatusMessage = $"Moved {fixedCount} files to _FixedDepth.";
    }

    [RelayCommand]
    private async Task CleanCacheAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        StatusMessage = "Cleaning cache...";

        if (IsSafeMode)
        {
            StatusMessage = "Safe Mode: Cache cleaning simulated. Uncheck Safe Mode to clean.";
            IsBusy = false;
            return;
        }

        try
        {
            string? simsFolder = Path.GetDirectoryName(ModsFolderPath);
            if (string.IsNullOrEmpty(simsFolder) || !Directory.Exists(simsFolder))
            {
                 simsFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "Electronic Arts", "The Sims 4");
            }

            await _cacheCleaner.CleanCacheAsync(simsFolder);
            StatusMessage = "Cache cleaned successfully (Backups created).";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error cleaning cache: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
