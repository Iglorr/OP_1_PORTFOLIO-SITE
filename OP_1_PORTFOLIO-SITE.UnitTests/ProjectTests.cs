using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CoreApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace OP_1_PORTFOLIO_SITE.UnitTests;

public class ProjectTests : IClassFixture<PortfolioApiFactory>
{
    private const string Route = "/api/projects";
    private readonly PortfolioApiFactory factory;

    public ProjectTests(PortfolioApiFactory factory) => this.factory = factory;

    [Theory]
    [InlineData("Editor")]
    [InlineData("Admin")]
    public async Task CreateProject_ValidInput_Returns201AndSavesProject(string role)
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
    public async Task GetProjects_Anonymous_ReturnsCreatedProject()
    {
        // Arrange
        using var editor = await factory.SignedInAsync("Editor");
        int id = await CreateProjectAsync(editor);
        using var visitor = factory.NewClient();

        // Act
        var response = await visitor.GetAsync(Route);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains(items.EnumerateArray(), item => item.GetProperty("id").GetInt32() == id);
    }

    [Fact]
    public async Task GetProject_Anonymous_ReturnsCorrectData()
    {
        // Arrange
        using var editor = await factory.SignedInAsync("Editor");
        int id = await CreateProjectAsync(editor);
        using var visitor = factory.NewClient();

        // Act
        var response = await visitor.GetAsync($"{Route}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(id, item.GetProperty("id").GetInt32());
        Assert.Equal("Bestaand", item.GetProperty("name").GetString());

    }

    [Fact]
    public async Task GetProject_UnknownId_Returns404()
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
    public async Task UpdateProject_ValidInput_ChangesProject(string role)
    {
        // Arrange
        using var client = await factory.SignedInAsync(role);
        int id = await CreateProjectAsync(client);
        var before = await client.GetFromJsonAsync<JsonElement>($"{Route}/{id}");

        // Act
        var response = await client.PutAsJsonAsync($"{Route}/{id}", ValidRequest("Gewijzigd"));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var after = await client.GetFromJsonAsync<JsonElement>($"{Route}/{id}");
        Assert.Equal("Gewijzigd", after.GetProperty("name").GetString());
        Assert.Equal(before.GetProperty("date").GetString(), after.GetProperty("date").GetString());
        Assert.Equal("Gewijzigd", await ReadStoredNameAsync(id));
    }

    [Fact]
    public async Task UpdateProject_UnknownId_Returns404()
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
    public async Task DeleteProject_ExistingId_RemovesProject(string role)
    {
        // Arrange
        using var client = await factory.SignedInAsync(role);
        int id = await CreateProjectAsync(client);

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
    public async Task DeleteProject_UnknownId_Returns404()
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
    public async Task CreateProject_WithoutPermission_DoesNotSaveProject(string role, HttpStatusCode expectedStatus)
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
    public async Task UpdateProject_WithoutPermission_DoesNotChangeProject(string role, HttpStatusCode expectedStatus)
    {
        // Arrange
        using var editor = await factory.SignedInAsync("Editor");
        int id = await CreateProjectAsync(editor);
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
    public async Task DeleteProject_WithoutPermission_DoesNotRemoveProject(string role, HttpStatusCode expectedStatus)
    {
        // Arrange
        using var editor = await factory.SignedInAsync("Editor");
        int id = await CreateProjectAsync(editor);
        using var client = await ClientWithRoleAsync(role);
        string before = await client.GetStringAsync($"{Route}/{id}");

        // Act
        var response = await client.DeleteAsync($"{Route}/{id}");

        // Assert
        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal(before, await client.GetStringAsync($"{Route}/{id}"));
    }

    [Fact]
    public async Task CreateProject_InvalidInput_Returns400WithoutSaving()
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
    public async Task UpdateProject_InvalidInput_Returns400WithoutChanges()
    {
        // Arrange
        using var client = await factory.SignedInAsync("Editor");
        int id = await CreateProjectAsync(client);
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
        name = title,
        description = "Testbeschrijving",
        category = "school",
        gitHubUrl = "https://github.com/Iglorr/OP_1_PORTFOLIO-SITE",
        image = "test.jpg",
        altText = "Test"
    };

    private static async Task<int> CreateProjectAsync(HttpClient client)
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
        var item = await db.Projects.AsNoTracking().SingleAsync(item => item.Id == id);
        return item.ProjectName;
    }
}
