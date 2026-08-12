namespace AssetMS.Application.Interfaces;

public interface IFileStorageService
{
    /// <summary>Saves a file stream. Returns the stored file identifier/path.</summary>
    Task<string> SaveFileAsync(Stream fileStream, string storedFileName, string contentType, CancellationToken cancellationToken = default);

    /// <summary>Returns a stream for a stored file.</summary>
    Task<Stream> GetFileAsync(string storedFileName, CancellationToken cancellationToken = default);

    /// <summary>Deletes a stored file by its identifier.</summary>
    Task DeleteFileAsync(string storedFileName, CancellationToken cancellationToken = default);

    /// <summary>Checks whether a stored file exists.</summary>
    Task<bool> ExistsAsync(string storedFileName, CancellationToken cancellationToken = default);
}
