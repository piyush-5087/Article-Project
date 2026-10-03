using Blocks.Core.FluentValidation;
using Microsoft.AspNetCore.Http;
using Submission.Application.Features.UploadFile.Shared;
using System.ComponentModel.DataAnnotations;
using static Submission.Application.Features.UploadFile.Shared.UploadFileCommand;

namespace Submission.Application.Features.UploadFiles;

public record UploadManuscriptFileCommand : UploadFileCommand;


public class UploadManuscriptCommandValidator : UploadFileValidator<UploadManuscriptFileCommand>
{
    public UploadManuscriptCommandValidator(AssetTypeRepository assetTypeRepository)
       : base(assetTypeRepository) { }

    public override IReadOnlyCollection<AssetType> AllowedAssetTypes => AssetTypeCategories.ManuscriptAsset;
}

