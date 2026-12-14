using System.Text.Json;

namespace CoreApi.Features.Blogposts.UpdateBlogPost;

public static class UpdateBlogPostHandler
{
    public static async Task<IResult> UpdateBlogPostHandle(
        int id, UpdateBlogPostRequest request,
        IBlogpostRepository repository, CancellationToken cancellationToken)
    {
        var blogpost = await repository.GetByIdAsync(id, cancellationToken);

        if (blogpost is null)
        {
            return TypedResults.NotFound();
        }

        blogpost.BlogName = request.Title;
        blogpost.BlogText = request.Text;
        blogpost.BronnenJson = JsonSerializer.Serialize(
            request.Sources, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        await repository.UpdateAsync(blogpost, cancellationToken);

        return TypedResults.NoContent();
    }
}
