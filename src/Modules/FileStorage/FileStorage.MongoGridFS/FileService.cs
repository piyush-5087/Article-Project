

using FileStorage.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.GridFS;

namespace FileStorage.MongoGridFS;

public class FileService : IFileService
{
    private readonly GridFSBucket _bucket;
    private readonly MongoGridFsFileStorageOptions _options;
    public FileService(GridFSBucket bucket, IOptions<MongoGridFsFileStorageOptions> options)
        => (_bucket, _options) = (bucket, options.Value);

    private const string FilePathMetadataKey = "filepath";
    private const string ContentTypeMetadataKey = "contentType";
    private const string DefaultContentType = "application/octet-stream";


    public async Task<FileMetadata> UploadAsync(string storagePath, IFormFile file, bool overwrite = false, Dictionary<string, string>? tags = null, CancellationToken ct = default)
    {
        using var stream = file.OpenReadStream();

        var request = new FileUploadRequest(storagePath, file.FileName, file.ContentType, file.Length);

        return await UploadInternalAsync(request, stream, overwrite, tags, ct);
    }
    public async Task<(Stream FileStream, string ContentType)> DownloadFileAsync(string fileId)
    {
        if (!ObjectId.TryParse(fileId, out var objectId))
            throw new FileNotFoundException($"Invalid file Id: {fileId}");

        var fileInfo =await _bucket.Find(Builders<GridFSFileInfo>.Filter.Eq("_id", objectId)).FirstOrDefaultAsync();
        if(fileInfo is null)
            throw new FileNotFoundException($"No file found with Id: {fileId}");

        var stream = await _bucket.OpenDownloadStreamAsync(objectId);
        var contentType = fileInfo.Metadata?.GetValue(ContentTypeMetadataKey,DefaultContentType)?.AsString ?? DefaultContentType;

        return (stream, contentType);
    }

    public async Task<bool> TryDeleteAsync(string fileId, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(fileId, out var objectId))
            return false;

        try
        {
            await _bucket.DeleteAsync(objectId, ct);
            return true;
        }
        catch (GridFSFileNotFoundException) { return false; }
    }


    private async Task<FileMetadata> UploadInternalAsync(FileUploadRequest request, Stream stream, bool overwrite, Dictionary<string, string>? tags, CancellationToken ct)
    {
        if (request.FileSize > _options.FileSizeLimitInBytes)
            throw new InvalidOperationException($"File exceeds maximum allowed size of {_options.FileSizeLimitInMB} MB.");

        if (overwrite)
            await TryDeleteAsync(request.StoragePath);

        var metadata = new BsonDocument(tags ?? new Dictionary<string, string>())
        {
            { nameof(FileMetadata.StoragePath), request.StoragePath },
            { nameof(FileMetadata.FileName), request.FileName },
            { nameof(FileMetadata.ContentType), request.ContentType ?? DefaultContentType }
        };

        var uploadOptions = new GridFSUploadOptions
        {
            Metadata = metadata,
            ChunkSizeBytes = _options.ChunkSizeBytes
        };

        var fileId = await _bucket.UploadFromStreamAsync(request.FileName, stream, uploadOptions, ct);

        return new FileMetadata(
            StoragePath: request.StoragePath,
            FileName: request.FileName,
            ContentType: request.ContentType ?? DefaultContentType,
            FileSize: request.FileSize,
            FileId: fileId.ToString()
        );
    }

}
