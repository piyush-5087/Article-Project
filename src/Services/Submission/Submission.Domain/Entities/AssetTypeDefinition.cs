

using Blocks.Core.Cache;
using Blocks.Domain.Entities;

namespace Submission.Domain.Entities;

public class AssetTypeDefinition:EnumEntity<AssetType>, ICacheable
{
    public byte MaxFileSizeInMB { get; init; }
    public int MaxFileSizeInBytes => (MaxFileSizeInMB * 1024 * 1024);
    public string DefaultFileExtension { get; init; } = default!;
    public required FileExtensions AllowedFileExtensions { get; init; } 
    public int MaxAssetCount {  get; init; }

    public bool AllowsMultipleAssets => MaxAssetCount > 1;
}
