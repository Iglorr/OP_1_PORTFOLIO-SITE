
namespace CoreApi.Features.Projects.DeleteProject;

public static class DeleteProjectHandler
{
    public static async Task<IResult> DeleteProjectHandle(
        int id, IProjectRepository repository, CancellationToken cancellationToken)
    {
        var project = await repository.GetByIdAsync(id, cancellationToken);

        if (project is null)
        {
            return TypedResults.NotFound();
        }

        await repository.DeleteAsync(project, cancellationToken);

        return TypedResults.NoContent();
    }
}
