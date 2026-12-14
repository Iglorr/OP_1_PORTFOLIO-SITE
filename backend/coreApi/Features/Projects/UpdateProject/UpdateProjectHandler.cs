
namespace CoreApi.Features.Projects.UpdateProject;

public static class UpdateProjectHandler
{
    public static async Task<IResult> UpdateProjectHandle(
        int id, UpdateProjectRequest request,
        IProjectRepository repository, CancellationToken cancellationToken)
    {
        var project = await repository.GetByIdAsync(id, cancellationToken);

        if (project is null)
        {
            return TypedResults.NotFound();
        }

        project.ProjectName = request.Name;
        project.ProjectText = request.Description;
        project.ProjectCategory = request.Category;
        project.GitHubUrl = request.GitHubUrl;
        project.ProjectImage = request.Image;
        project.ProjectAltText = request.AltText;

        await repository.UpdateAsync(project, cancellationToken);

        return TypedResults.NoContent();
    }
}
