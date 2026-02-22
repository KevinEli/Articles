namespace Submission.API.Endpoints;

public static class EndpointRegistration
{
    public static IEndpointRouteBuilder MapAllEndpoint(this IEndpointRouteBuilder app)
    {
        CreateArticleEndpoint.Map(app);

        return app;
    }
}
