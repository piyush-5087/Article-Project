using FileStorage.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Submission.Domain.Entities;

public partial class Asset
{
    private Asset()
    {

    }
    internal static Asset Create(Article article , AssetTypeDefinition type)
    {
        return new Asset()
        {
            ArticleId = article.Id,
            Article = article,
            Name = AssetName.FromAssetType(type),
            Type = type.Name
        };
    }

    public File CreateFile(FileMetadata fileMetadata, AssetTypeDefinition assetType, IArticleAction<ArticleActionType> action)
    {
        File = File.CreateFile(fileMetadata, this, assetType);
        //State = AssetState.Uploaded;
        return File;
    }

    public string GenerateStorageFilePath(string fileName)
        => $"Articles/{ArticleId}/{Name}/{fileName}";
}
