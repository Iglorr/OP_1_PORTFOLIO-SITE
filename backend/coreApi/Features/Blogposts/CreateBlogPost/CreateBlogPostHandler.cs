using CoreApi.Domain;
using System.Text.Json;

namespace CoreApi.Features.Blogposts.CreateBlogPost;

public static class CreateBlogPostHandler
{
    public static async Task<IResult> CreateBlogPostHandle(
        CreateBlogPostRequest request,
        IBlogpostRepository repository,
        CancellationToken cancellationToken)
    {
        var blogpost = new Blogpost
        {
            BlogName = request.Title,
            BlogText = request.Text,
            Datumnaangemaakt = DateTime.UtcNow,
            BronnenJson = JsonSerializer.Serialize(
                request.Sources,
                new JsonSerializerOptions(JsonSerializerDefaults.Web))
        };

        await repository.AddAsync(blogpost, cancellationToken);

        var response = new CreateBlogPostResponse(
            blogpost.Id,
            blogpost.BlogName,
            blogpost.BlogText,
            blogpost.Datumnaangemaakt);

        return TypedResults.CreatedAtRoute(
            response,
            "GetBlogPost",
            new { id = blogpost.Id });
    }
}
