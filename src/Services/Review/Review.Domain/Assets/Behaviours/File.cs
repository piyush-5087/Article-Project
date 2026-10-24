using Articles.Abstractions.Events.Dtos;
using FileStorage.Contracts;

namespace Review.Domain.Assets;

public partial class File
{

    public static File CreateFile(FileMetadata fileMetadata, Asset asset, AssetTypeDefinition assetType)
    {
        var fileName = Path.GetFileName(fileMetadata.StoragePath);
        var extension = FileExtension.FromFileName(fileName, assetType);

        var file = new File()
        {
            Name = FileName.FromAsset(asset, extension),
            Extension = extension,
            OriginalName = fileName,
            Size = fileMetadata.FileSize,
            FileServerId = fileMetadata.FileId
        };

        return file;
    }
}
