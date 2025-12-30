using System.Collections.Generic;
using FixMySims.Core.Models;

namespace FixMySims.Core.Interfaces;

public interface IDepthValidator
{
    IEnumerable<ModFile> FindDepthIssues(IEnumerable<ModFile> files, string rootPath);
}

