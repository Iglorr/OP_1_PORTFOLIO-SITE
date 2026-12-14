using System.Text.Json;

namespace CoreApi.Features.Blogposts.GetBlogPosts;

public static class GetBlogPostsHandler
{
    public static async Task<IResult> GetBlogPostsHandle(
        IBlogpostRepository repository, CancellationToken cancellationToken)
    {
        var blogposts = await repository.GetAllAsync(cancellationToken);

        var responses = blogposts.Select(blogpost => new GetBlogPostsResponse(
            blogpost.Id,
            blogpost.BlogName,
            blogpost.BlogText,
            blogpost.Datumnaangemaakt,
            JsonSerializer.Deserialize<List<SourceResponse>>(
                blogpost.BronnenJson,
                new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? new List<SourceResponse>()
        )).ToList();

        return TypedResults.Ok(responses);
    }
}
