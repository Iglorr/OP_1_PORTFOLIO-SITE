namespace CoreApi.Features.Projects.CreateProject;

public static class CreateProjectEndpoint
{
    public static RouteHandlerBuilder MapCreateProjectEndpoint(this RouteGroupBuilder routeGroupBuilder)
    {
        return routeGroupBuilder
            .MapPost("", CreateProjectHandler.CreateProjectHandle)
            .RequireAuthorization("CanWrite").Produces(401).Produces(403)
            .WithName("CreateProject")
            .Produces<CreateProjectResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem();
    }
}
