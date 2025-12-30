using System.Collections.Generic;
using System.IO;

namespace FixMySims.Core.Interfaces;

public interface IFileSystem
{
    bool FileExists(string path);
    bool DirectoryExists(string path);
    IEnumerable<string> GetFiles(string path, string searchPattern, SearchOption searchOption);
    void MoveFile(string source, string destination);
    void DeleteFile(string path);
    void CopyFile(string source, string destination, bool overwrite = false);
    Stream OpenRead(string path);
    FileInfo GetFileInfo(string path);
    void CreateDirectory(string path);
}

