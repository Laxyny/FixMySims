using System.Collections.Generic;
using System.IO;
using FixMySims.Core.Interfaces;

namespace FixMySims.Infrastructure.Services;

public class SystemFileSystem : IFileSystem
{
    public bool FileExists(string path) => File.Exists(path);

    public bool DirectoryExists(string path) => Directory.Exists(path);

    public IEnumerable<string> GetFiles(string path, string searchPattern, SearchOption searchOption)
    {
        if (!Directory.Exists(path))
            return new string[0];
            
        return Directory.GetFiles(path, searchPattern, searchOption);
    }

    public void MoveFile(string source, string destination)
    {
        // Ensure directory exists
        var dir = Path.GetDirectoryName(destination);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        File.Move(source, destination);
    }

    public void DeleteFile(string path) => File.Delete(path);

    public void CopyFile(string source, string destination, bool overwrite = false)
    {
         var dir = Path.GetDirectoryName(destination);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        File.Copy(source, destination, overwrite);
    }

    public Stream OpenRead(string path) => File.OpenRead(path);

    public FileInfo GetFileInfo(string path) => new FileInfo(path);

    public void CreateDirectory(string path) => Directory.CreateDirectory(path);
}

