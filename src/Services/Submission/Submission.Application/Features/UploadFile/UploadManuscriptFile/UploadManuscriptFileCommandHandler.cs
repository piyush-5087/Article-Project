using Blocks.EntityFramework;
using FileStorage.Contracts;
using Submission.Application.Features.UploadFiles.Shared;
using Submission.Persistence;


namespace Submission.Application.Features.UploadFiles.UploadDraftFile;

public class UploadManuscriptFileCommandHandler(
    ArticleRepository articleRepository,
    AssetTypeRepository assetTypeRepository,
    IFileService fileService
   )
    : UploadFileCommandHandler<UploadManuscriptFileCommand>(articleRepository, assetTypeRepository, fileService)
{
    protected override ArticleStage NextStage => ArticleStage.ManuscriptUploaded;
}