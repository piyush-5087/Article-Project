namespace Submission.API.Endpoints
{
    public static class EndpointRegistration
    {

        public static IEndpointRouteBuilder MapAllEndpoints(this IEndpointRouteBuilder app)
        {
            CreateArticleEndpoint.Map(app);
            AssignAuthorEndpoint.Map(app);
            CreateAndAssignAuthorEndpoint.Map(app);
            UploadManuscriptFileEndpoint.Map(app);
            //UploadSupplementaryMaterialsEndpoint.Map(app);
            ApproveArticleEndpoint.Map(app);
            SubmitArticleEndpoint.Map(app);
            return app;
        }
    }
}
