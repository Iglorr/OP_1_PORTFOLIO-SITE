namespace CoreApi.Features.Projects.GetProject;

public static class GetProjectHandler
{
    public static async Task<IResult> GetProjectHandle(
        int id, IProjectRepository repository, CancellationToken cancellationToken)
    {
        var project = await repository.GetByIdAsync(id, cancellationToken);

        if (project is null)
        {
            return TypedResults.NotFound();
        }

        var response = new GetProjectResponse(
            project.Id, project.ProjectName, project.ProjectText,
            project.ProjectCategory, project.GitHubUrl, project.Date,
            project.ProjectImage, project.ProjectAltText);

        return TypedResults.Ok(response);
    }
}
