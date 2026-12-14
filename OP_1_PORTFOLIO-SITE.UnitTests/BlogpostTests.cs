using CoreApi.Domain;
using CoreApi.Features.Blogposts.CreateBlogPost;
using CoreApi.Features.Blogposts.GetBlogPost;
using CoreApi.Features.Blogposts.GetBlogPosts;
using CoreApi.Features.Blogposts.UpdateBlogPost;
using CoreApi.Features.Blogposts.DeleteBlogPost;
using Microsoft.AspNetCore.Http.HttpResults;
using OP_1_PORTFOLIO_SITE.UnitTests.Fakes;
using System.Text.Json;

namespace OP_1_PORTFOLIO_SITE.UnitTests;

public class BlogpostTests
{
    [Fact]
    public async Task Create_ValidRequest_AddsEntityAndReturnsDto()
    {
        // Arrange
        var repository = new FakeBlogpostRepository();
        var request = new CreateBlogPostRequest
        {
            Title = "Mijn eerste blog",
            Text = "Dit heb ik geleerd",
            Sources = new List<SourceRequest>
            {
                new SourceRequest { Title = "Microsoft", Url = "https://learn.microsoft.com" }
            }
        };
        var before = DateTime.UtcNow;

        // Act
        var result = await CreateBlogPostHandler.CreateBlogPostHandle(request, repository, CancellationToken.None);

        // Assert
        var created = Assert.IsType<CreatedAtRoute<CreateBlogPostResponse>>(result);
        var saved = Assert.Single(repository.Items);
        Assert.Equal(1, repository.AddCount);
        Assert.Equal(request.Title, saved.BlogName);
        Assert.Equal(request.Text, saved.BlogText);
        Assert.InRange(saved.Datumnaangemaakt, before, DateTime.UtcNow);
        Assert.NotNull(created.Value);
        Assert.Equal(saved.Id, created.Value.Id);
        Assert.Equal(saved.BlogName, created.Value.Title);
        Assert.Equal(saved.BlogText, created.Value.Text);
        Assert.Equal(saved.Datumnaangemaakt, created.Value.Date);
        Assert.Equal("GetBlogPost", created.RouteName);
        Assert.Equal(saved.Id, created.RouteValues!["id"]);
        using var sources = JsonDocument.Parse(saved.BronnenJson);
        Assert.Equal("Microsoft", sources.RootElement[0].GetProperty("title").GetString());
        Assert.Equal("https://learn.microsoft.com", sources.RootElement[0].GetProperty("url").GetString());
    }

    [Fact]
    public async Task Get_ExistingId_ReturnsDto()
    {
        // Arrange
        var repository = new FakeBlogpostRepository();
        var item = new Blogpost
        {
            Id = 7,
            BlogName = "Bestaand",
            BlogText = "Beschrijving",
            BronnenJson = """[{"title":"Bron","url":"https://example.com"}]""",
            Datumnaangemaakt = new DateTime(2026, 1, 1)
        };
        repository.Items.Add(item);

        // Act
        var result = await GetBlogPostHandler.GetBlogPostHandle(7, repository, CancellationToken.None);

        // Assert
        var response = Assert.IsType<Ok<GetBlogPostResponse>>(result);
        Assert.NotNull(response.Value);
        Assert.Equal(7, response.Value.Id);
        Assert.Equal(item.BlogName, response.Value.Title);
        Assert.Equal(item.BlogText, response.Value.Text);
        Assert.Equal(item.Datumnaangemaakt, response.Value.Date);
        var source = Assert.Single(response.Value.Sources);
        Assert.Equal("Bron", source.Title);
        Assert.Equal("https://example.com", source.Url);
    }

    [Fact]
    public async Task Get_UnknownId_ReturnsNotFound()
    {
        // Arrange
        var repository = new FakeBlogpostRepository();

        // Act
        var result = await GetBlogPostHandler.GetBlogPostHandle(99, repository, CancellationToken.None);

        // Assert
        Assert.IsType<NotFound>(result);
    }

    [Fact]
    public async Task GetAll_EmptyList_ReturnsEmptyDtoList()
    {
        // Arrange
        var repository = new FakeBlogpostRepository();

        // Act
        var result = await GetBlogPostsHandler.GetBlogPostsHandle(repository, CancellationToken.None);

        // Assert
        var response = Assert.IsType<Ok<List<GetBlogPostsResponse>>>(result);
        Assert.NotNull(response.Value);
        Assert.Empty(response.Value);
    }

    [Fact]
    public async Task GetAll_TwoItems_ReturnsBothDtos()
    {
        // Arrange
        var repository = new FakeBlogpostRepository();
        repository.Items.Add(new Blogpost { Id = 1, BlogName = "Eerste" });
        repository.Items.Add(new Blogpost { Id = 2, BlogName = "Tweede" });

        // Act
        var result = await GetBlogPostsHandler.GetBlogPostsHandle(repository, CancellationToken.None);

        // Assert
        var response = Assert.IsType<Ok<List<GetBlogPostsResponse>>>(result);
        Assert.NotNull(response.Value);
        Assert.Equal(2, response.Value.Count);
        Assert.Contains(response.Value, item => item.Id == 1 && item.Title == "Eerste");
        Assert.Contains(response.Value, item => item.Id == 2 && item.Title == "Tweede");
    }

    [Fact]
    public async Task Update_ExistingId_ChangesFieldsButKeepsIdAndDate()
    {
        // Arrange
        var repository = new FakeBlogpostRepository();
        var originalDate = new DateTime(2026, 1, 1);
        var item = new Blogpost { Id = 7, BlogName = "Oud", Datumnaangemaakt = originalDate };
        repository.Items.Add(item);
        var request = new UpdateBlogPostRequest
        {
            Title = "Gewijzigd",
            Text = "Nieuwe tekst",
            Sources = new List<SourceRequest>
            {
                new SourceRequest { Title = "Nieuwe bron", Url = "https://example.org" }
            }
        };

        // Act
        var result = await UpdateBlogPostHandler.UpdateBlogPostHandle(7, request, repository, CancellationToken.None);

        // Assert
        Assert.IsType<NoContent>(result);
        Assert.Equal(1, repository.UpdateCount);
        Assert.Equal(7, item.Id);
        Assert.Equal(originalDate, item.Datumnaangemaakt);
        Assert.Equal(request.Title, item.BlogName);
        Assert.Equal(request.Text, item.BlogText);
        using var sources = JsonDocument.Parse(item.BronnenJson);
        Assert.Equal(1, sources.RootElement.GetArrayLength());
        Assert.Equal("Nieuwe bron", sources.RootElement[0].GetProperty("title").GetString());
        Assert.Equal("https://example.org", sources.RootElement[0].GetProperty("url").GetString());
    }


    [Fact]
    public async Task Delete_ExistingId_RemovesOnlyRequestedItem()
    {
        // Arrange
        var repository = new FakeBlogpostRepository();
        repository.Items.Add(new Blogpost { Id = 7 });
        repository.Items.Add(new Blogpost { Id = 8 });

        // Act
        var result = await DeleteBlogPostHandler.DeleteBlogPostHandle(7, repository, CancellationToken.None);

        // Assert
        Assert.IsType<NoContent>(result);
        Assert.Equal(1, repository.DeleteCount);
        Assert.Equal(8, Assert.Single(repository.Items).Id);
    }

}
