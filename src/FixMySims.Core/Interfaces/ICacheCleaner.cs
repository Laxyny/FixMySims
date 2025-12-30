using System.Threading.Tasks;

namespace FixMySims.Core.Interfaces;

public interface ICacheCleaner
{
    Task CleanCacheAsync(string simsFolderPath);
}

