using Microsoft.AspNetCore.Http;


namespace FileStorage.Contracts;

public interface IFileService
{
    Task<FileMetadata> UploadAsync(string storagePath, IFormFile file, bool overwrite = false, Dictionary<string, string>? tags = null, CancellationToken ct = default);
    Task<(Stream FileStream, string ContentType)> DownloadFileAsync(string fileId);

    Task<bool> TryDeleteAsync(string fileId, CancellationToken ct = default);


}

public record FileMetadata(string StoragePath, string FileName, string ContentType, long FileSize, string FileId);
public record FileUploadRequest(string StoragePath, string FileName, string ContentType, long FileSize = default);