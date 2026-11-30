namespace CoreApi.Features.Projects.DeleteProject;

public static class DeleteProjectEndpoint
{
    public static RouteHandlerBuilder MapDeleteProjectEndpoint(this RouteGroupBuilder routeGroupBuilder)
    {
        return routeGroupBuilder
            .MapDelete("/{id:int}", DeleteProjectHandler.DeleteProjectHandle)
            .RequireAuthorization("CanWrite").Produces(401).Produces(403)
            .WithName("DeleteProject")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);
    }
}
