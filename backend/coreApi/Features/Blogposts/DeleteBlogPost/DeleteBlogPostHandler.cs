
namespace CoreApi.Features.Blogposts.DeleteBlogPost;

public static class DeleteBlogPostHandler
{
    public static async Task<IResult> DeleteBlogPostHandle(
        int id, IBlogpostRepository repository, CancellationToken cancellationToken)
    {
        var blogpost = await repository.GetByIdAsync(id, cancellationToken);

        if (blogpost is null)
        {
            return TypedResults.NotFound();
        }

        await repository.DeleteAsync(blogpost, cancellationToken);

        return TypedResults.NoContent();
    }
}
