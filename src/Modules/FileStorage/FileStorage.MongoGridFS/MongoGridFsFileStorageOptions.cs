using FileStorage.Contracts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FileStorage.MongoGridFS;

public class MongoGridFsFileStorageOptions:IFileStorageOptions
{
    public string ConnectionStringName { get; init; } = default!;
    [Required]
    public string DatabaseName { get; init; } = default;
    [Required]
    public string BucketName { get; init; } = "files";
    public int ChunkSizeBytes { get; init; } = 1048576;  // 1MB

    public long FileSizeLimitInMB { get; init; } = 50;

    public long FileSizeLimitInBytes => FileSizeLimitInMB * 1024 * 1024;



}
