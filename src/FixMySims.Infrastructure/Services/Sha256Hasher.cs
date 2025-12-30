using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FixMySims.Core.Interfaces;

namespace FixMySims.Infrastructure.Services;

public class Sha256Hasher : IHasher
{
    public string ComputeHash(string filePath)
    {
        using var stream = File.OpenRead(filePath);
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(stream);
        return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
    }

    public async Task<string> ComputeHashAsync(string filePath, CancellationToken cancellationToken = default)
    {
        using var stream = File.OpenRead(filePath);
        using var sha256 = SHA256.Create();
        // .NET 6+ has ComputeHashAsync, but let's stick to standard stream copy if needed or use the async method if available in the target framework.
        // Assuming .NET 8/9, we can use SHA256.HashDataAsync or ComputeHashAsync depending on version.
        // For compatibility and simplicity with stream:
        var hashBytes = await sha256.ComputeHashAsync(stream, cancellationToken);
        return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
    }
}

