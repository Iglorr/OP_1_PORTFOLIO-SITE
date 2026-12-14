
namespace CoreApi.Features.Projects.GetProjects;

public static class GetProjectsHandler
{
    public static async Task<IResult> GetProjectsHandle(
        IProjectRepository repository, CancellationToken cancellationToken)
    {
        var items = await repository.GetAllAsync(cancellationToken);

        var projects = items
            .Select(project => new GetProjectsResponse(
                project.Id, project.ProjectName, project.ProjectText,
                project.ProjectCategory, project.GitHubUrl, project.Date,
                project.ProjectImage, project.ProjectAltText))
            .ToList();

        return TypedResults.Ok(projects);
    }
}
