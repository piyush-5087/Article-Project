using Submission.Application.Features.UploadFile.Shared;
using Submission.Application.Features.UploadFiles.Shared;
using static Submission.Application.Features.UploadFile.Shared.UploadFileCommand;

namespace Submission.Application.Features.UploadFiles;

public record UploadSupplementaryFileCommand : UploadFileCommand;

public class UploadSupplementaryFileValidator : UploadFileValidator<UploadSupplementaryFileCommand>
{
    public UploadSupplementaryFileValidator(AssetTypeRepository assetTypeRepository)
        : base(assetTypeRepository) { }

    public override IReadOnlyCollection<AssetType> AllowedAssetTypes => AssetTypeCategories.SupplementaryAssets;
}