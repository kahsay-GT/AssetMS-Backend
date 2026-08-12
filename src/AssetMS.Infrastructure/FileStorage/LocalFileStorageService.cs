using AssetMS.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AssetMS.Infrastructure.FileStorage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _storagePath;

    public LocalFileStorageService(IConfiguration config)
    {
        _storagePath = config["FileStorage:LocalPath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        Directory.CreateDirectory(_storagePath);
    }

    public async Task<string> SaveFileAsync(Stream fileStream, string storedFileName, string contentType, CancellationToken cancellationToken = default)
    {
        // Prevent path traversal
        var safeName = Path.GetFileName(storedFileName);
        var fullPath = Path.Combine(_storagePath, safeName);

        await using var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
        await fileStream.CopyToAsync(fs, cancellationToken);

        return safeName;
    }

    public Task<Stream> GetFileAsync(string storedFileName, CancellationToken cancellationToken = default)
    {
        var safeName = Path.GetFileName(storedFileName);
        var fullPath = Path.Combine(_storagePath, safeName);

        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"File '{storedFileName}' not found.");

        Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult(stream);
    }

    public Task DeleteFileAsync(string storedFileName, CancellationToken cancellationToken = default)
    {
        var safeName = Path.GetFileName(storedFileName);
        var fullPath = Path.Combine(_storagePath, safeName);

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string storedFileName, CancellationToken cancellationToken = default)
    {
        var safeName = Path.GetFileName(storedFileName);
        var fullPath = Path.Combine(_storagePath, safeName);
        return Task.FromResult(File.Exists(fullPath));
    }
}
