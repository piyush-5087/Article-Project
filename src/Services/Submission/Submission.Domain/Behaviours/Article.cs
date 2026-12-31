using Articles.Abstractions.Enums;
using Blocks.Domain;
using Submission.Domain.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Submission.Domain.Entities;

public partial class Article
{
    public void AssignAuthor(Author author, HashSet<ContributionArea> contributionAreas, bool isCorrespondingAuthor)
    {
        var role = isCorrespondingAuthor ? UserRoleType.CORAUT : UserRoleType.AUT;

        if (Actors.Exists(a => a.PersonId == author.Id && a.Role == role))
            throw new DomainException($"Author {author.Email} is already assigned to the article.");


        Actors.Add(new ArticleAuthor()
        {
            ContributionAreas = contributionAreas,
            Person = author,
            Role = role

        });


        // todo - create domain event
    }

    public Asset CreateAsset(AssetTypeDefinition type)
    {
        var assetCount = _assets.Where(a => a.Type == type.Id).Count();

        if (assetCount >= type.MaxAssetCount)
            throw new DomainException($"The maximum number of files allowed for {type.Name} was already reached.");
        var asset = Asset.Create(this, type);

        _assets.Add(asset);

        return asset;
    }

    public Asset GetOrCreateAsset(AssetTypeDefinition assetType)
    {
        Asset? asset = default;

        if (!assetType.AllowsMultipleAssets) // if the asset type doesn't support multiple assets, we are overriding the single one.
            asset = this.Assets.SingleOrDefault(a => a.Type == assetType.Id);

        if (asset is null)
            asset = this.CreateAsset(assetType);

        return asset;
    }

    public void Approve(Person editor)
    {
        Actors.Add(new ArticleActor
        {
            Person = editor,
            Role = UserRoleType.REVED
        });

        AddDomainEvent(new ArticleApproved(this));
    }

    public void Submit(IArticleAction<ArticleActionType> action)
    {
        // check if all mandatory contribution areas are covered
        //var contributionAreas = _actors.OfType<ArticleAuthor>()
        //    .SelectMany(author => author.ContributionAreas)
        //    .ToHashSet();

        //var missingMandatoryAreas = ContributionAreaCategories.MandatoryAreas
        //    .Except(contributionAreas)
        //    .ToList();

        //if (missingMandatoryAreas.Count > 0)
        //    throw new DomainException($"Cannot submit article: Missing mandatory contribution areas: {string.Join(", ", missingMandatoryAreas)}");
        var authorActor = Actors.FirstOrDefault(a => a.Person.UserId == action.CreatedById);
        if (authorActor is null)
            throw new DomainException("Only an assigned author of this article can submit it.");
        SubmittedById = authorActor.PersonId; 
        SubmittedOn = action.CreatedOn;
        Stage = ArticleStage.Submitted;
        // todo add an ArticleSubmitted domain event
        //SetStage(ArticleStage.Submitted, action);
    }

   
}
