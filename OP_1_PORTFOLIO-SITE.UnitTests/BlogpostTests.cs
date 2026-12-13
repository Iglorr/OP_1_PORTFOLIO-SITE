using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CoreApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace OP_1_PORTFOLIO_SITE.UnitTests;

public class BlogpostTests : IClassFixture<PortfolioApiFactory>
{
    private const string Route = "/api/blogposts";
    private readonly PortfolioApiFactory factory;

    public BlogpostTests(PortfolioApiFactory factory) => this.factory = factory;

    [Theory]
    [InlineData("Editor")]
    [InlineData("Admin")]
    public async Task CreateBlogpost_ValidInput_Returns201AndSavesBlogpost(string role)
    {
        // Arrange
        using var client = await factory.SignedInAsync(role);

        // Act
        var response = await client.PostAsJsonAsync(Route, ValidRequest("Nieuw"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<JsonElement>();
        int id = created.GetProperty("id").GetInt32();
        Assert.EndsWith($"{Route}/{id}", response.Headers.Location!.ToString());
        Assert.Equal("Nieuw", await ReadStoredNameAsync(id));
    }

    [Fact]
    public async Task GetBlogposts_Anonymous_ReturnsCreatedBlogpost()
    {
        // Arrange
        using var editor = await factory.SignedInAsync("Editor");
        int id = await CreateBlogpostAsync(editor);
        using var visitor = factory.NewClient();

        // Act
        var response = await visitor.GetAsync(Route);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains(items.EnumerateArray(), item => item.GetProperty("id").GetInt32() == id);
    }

    [Fact]
    public async Task GetBlogpost_Anonymous_ReturnsCorrectData()
    {
        // Arrange
        using var editor = await factory.SignedInAsync("Editor");
        int id = await CreateBlogpostAsync(editor);
        using var visitor = factory.NewClient();

        // Act
        var response = await visitor.GetAsync($"{Route}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(id, item.GetProperty("id").GetInt32());
        Assert.Equal("Bestaand", item.GetProperty("title").GetString());
        Assert.Equal("Microsoft", item.GetProperty("sources")[0].GetProperty("title").GetString());
    }

    [Fact]
    public async Task GetBlogpost_UnknownId_Returns404()
    {
        // Arrange
        using var visitor = factory.NewClient();

        // Act
        var response = await visitor.GetAsync($"{Route}/-1");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("Editor")]
    [InlineData("Admin")]
    public async Task UpdateBlogpost_ValidInput_ChangesBlogpost(string role)
    {
        // Arrange
        using var client = await factory.SignedInAsync(role);
        int id = await CreateBlogpostAsync(client);
        var before = await client.GetFromJsonAsync<JsonElement>($"{Route}/{id}");

        // Act
        var response = await client.PutAsJsonAsync($"{Route}/{id}", ValidRequest("Gewijzigd"));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var after = await client.GetFromJsonAsync<JsonElement>($"{Route}/{id}");
        Assert.Equal("Gewijzigd", after.GetProperty("title").GetString());
        Assert.Equal(before.GetProperty("date").GetString(), after.GetProperty("date").GetString());
        Assert.Equal("Gewijzigd", await ReadStoredNameAsync(id));
    }

    [Fact]
    public async Task UpdateBlogpost_UnknownId_Returns404()
    {
        // Arrange
        using var client = await factory.SignedInAsync("Editor");

        // Act
        var response = await client.PutAsJsonAsync($"{Route}/-1", ValidRequest("Gewijzigd"));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("Editor")]
    [InlineData("Admin")]
    public async Task DeleteBlogpost_ExistingId_RemovesBlogpost(string role)
    {
        // Arrange
        using var client = await factory.SignedInAsync(role);
        int id = await CreateBlogpostAsync(client);

        // Act
        var response = await client.DeleteAsync($"{Route}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var getResponse = await client.GetAsync($"{Route}/{id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        var items = await client.GetFromJsonAsync<JsonElement>(Route);
        Assert.DoesNotContain(items.EnumerateArray(), item => item.GetProperty("id").GetInt32() == id);
    }

    [Fact]
    public async Task DeleteBlogpost_UnknownId_Returns404()
    {
        // Arrange
        using var client = await factory.SignedInAsync("Editor");

        // Act
        var response = await client.DeleteAsync($"{Route}/-1");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("Anonymous", HttpStatusCode.Unauthorized)]
    [InlineData("Gast", HttpStatusCode.Forbidden)]
    public async Task CreateBlogpost_WithoutPermission_DoesNotSaveBlogpost(string role, HttpStatusCode expectedStatus)
    {
        // Arrange
        using var client = await ClientWithRoleAsync(role);
        string before = await client.GetStringAsync(Route);

        // Act
        var response = await client.PostAsJsonAsync(Route, ValidRequest("Verboden"));

        // Assert
        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal(before, await client.GetStringAsync(Route));
    }

    [Theory]
    [InlineData("Anonymous", HttpStatusCode.Unauthorized)]
    [InlineData("Gast", HttpStatusCode.Forbidden)]
    public async Task UpdateBlogpost_WithoutPermission_DoesNotChangeBlogpost(string role, HttpStatusCode expectedStatus)
    {
        // Arrange
        using var editor = await factory.SignedInAsync("Editor");
        int id = await CreateBlogpostAsync(editor);
        using var client = await ClientWithRoleAsync(role);
        string before = await client.GetStringAsync($"{Route}/{id}");

        // Act
        var response = await client.PutAsJsonAsync($"{Route}/{id}", ValidRequest("Verboden"));

        // Assert
        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal(before, await client.GetStringAsync($"{Route}/{id}"));
    }

    [Theory]
    [InlineData("Anonymous", HttpStatusCode.Unauthorized)]
    [InlineData("Gast", HttpStatusCode.Forbidden)]
    public async Task DeleteBlogpost_WithoutPermission_DoesNotRemoveBlogpost(string role, HttpStatusCode expectedStatus)
    {
        // Arrange
        using var editor = await factory.SignedInAsync("Editor");
        int id = await CreateBlogpostAsync(editor);
        using var client = await ClientWithRoleAsync(role);
        string before = await client.GetStringAsync($"{Route}/{id}");

        // Act
        var response = await client.DeleteAsync($"{Route}/{id}");

        // Assert
        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal(before, await client.GetStringAsync($"{Route}/{id}"));
    }

    [Fact]
    public async Task CreateBlogpost_InvalidInput_Returns400WithoutSaving()
    {
        // Arrange
        using var client = await factory.SignedInAsync("Editor");
        string before = await client.GetStringAsync(Route);

        // Act
        var response = await client.PostAsJsonAsync(Route, new { });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await client.GetStringAsync(Route));
    }

    [Fact]
    public async Task UpdateBlogpost_InvalidInput_Returns400WithoutChanges()
    {
        // Arrange
        using var client = await factory.SignedInAsync("Editor");
        int id = await CreateBlogpostAsync(client);
        string before = await client.GetStringAsync($"{Route}/{id}");

        // Act
        var response = await client.PutAsJsonAsync($"{Route}/{id}", new { });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await client.GetStringAsync($"{Route}/{id}"));
    }

    // Hulpmethoden voor het voorbereiden van de tests.
    private static object ValidRequest(string title) => new
    {
        title,
        text = "Testblog",
        sources = new[] { new { title = "Microsoft", url = "https://learn.microsoft.com/" } }
    };

    private static async Task<int> CreateBlogpostAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(Route, ValidRequest("Bestaand"));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var item = await response.Content.ReadFromJsonAsync<JsonElement>();
        return item.GetProperty("id").GetInt32();
    }

    private async Task<HttpClient> ClientWithRoleAsync(string role)
    {
        if (role == "Anonymous")
            return factory.NewClient();

        return await factory.SignedInAsync(role);
    }

    // Een nieuwe DbContext leest de werkelijk opgeslagen waarde uit SQL Server.
    private async Task<string> ReadStoredNameAsync(int id)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PortfolioDBContext>();
        var item = await db.Blogposts.AsNoTracking().SingleAsync(item => item.Id == id);
        return item.BlogName;
    }
}
