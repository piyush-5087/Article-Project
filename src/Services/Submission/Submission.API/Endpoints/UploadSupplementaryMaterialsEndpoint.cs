using Articles.Abstractions.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Articles.Security;
using Submission.Application.Features.UploadFiles;

namespace Submission.API.Endpoints;

public static class UploadSupplementaryMaterialsEndpoint
{
    public static void Map(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/articles/{articleId:int}/files/supplementary-materials:upload",
            async ([FromRoute] int articleId, [FromForm] UploadSupplementaryFileCommand command, ISender sender) =>
            {
                var response = await sender.Send(command);
                return response;
            })
            .RequireRoleAuthorization(Role.Author)
            .WithName("UploadSupplementaryMaterials")
            .WithTags("Assets")
            .Produces(StatusCodes.Status201Created)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesValidationProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .DisableAntiforgery();
    }
}
