using System.Threading;
using System.Threading.Tasks;

namespace FixMySims.Core.Interfaces;

public interface IHasher
{
    string ComputeHash(string filePath);
    Task<string> ComputeHashAsync(string filePath, CancellationToken cancellationToken = default);
}

