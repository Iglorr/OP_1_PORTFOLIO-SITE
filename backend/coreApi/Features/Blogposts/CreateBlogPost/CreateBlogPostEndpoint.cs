namespace CoreApi.Features.Blogposts.CreateBlogPost;

public static class CreateBlogPostEndpoint
{
    public static RouteHandlerBuilder MapCreateBlogPostEndpoint(this RouteGroupBuilder routeGroupBuilder)
    {
        return routeGroupBuilder
            .MapPost("", CreateBlogPostHandler.CreateBlogPostHandle)
            .RequireAuthorization("CanWrite").Produces(401).Produces(403)
            .WithName("CreateBlogPost")
            .Produces<CreateBlogPostResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem();
    }
}
