using Blocks.EntityFrameworkCore;
using FileStorage.Contracts;
using FileStorage.MongoGridFS;
using Submission.Persistence;


namespace Submission.Application.Features.UploadFile.UploadManuscriptFile;

public class UploadManuscriptFileCommandHandler
    (ArticleRepository _articleRepository, CachedAssetRepo _assetTypeRepository, IFileService _fileService)
    : IRequestHandler<UploadManuscriptFileCommand, IdResponse>
{
    public async Task<IdResponse> Handle(UploadManuscriptFileCommand command, CancellationToken cancellationToken)
    {
        var article = await _articleRepository.GetByIdOrThrowAsync(command.ArticleId);

        var assetType = _assetTypeRepository.GetById(command.AssetType);
        Asset asset = null!;
        if (!assetType.AllowsMultipleAssets)
            asset = article.Assets.SingleOrDefault(e => e.Type == assetType.Id);

        if (asset is null)
            asset = article.CreateAsset(assetType);

        var filePath = asset.GenerateStorageFilePath(command.File.FileName);
        //insight about tags
        var uploadResponse = await _fileService.UploadAsync(
            filePath,
            command.File,
            //overwrite: !assetType.AllowsMultipleAssets, // if the asset type does not support multiple assets, we are overriding the file.
            overwrite: true,
            tags: new Dictionary<string, string>{
                    {"entity", nameof(Asset)},
                    {"entityId", asset.Id.ToString()}
                }, cancellationToken);
        try
        {
            asset.CreateFile(uploadResponse, assetType);
            // todo : upload the file
            await _articleRepository.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            await _fileService.TryDeleteAsync(uploadResponse.FileId);
            throw;
        }
        return new IdResponse(asset.Id);
    }
}
