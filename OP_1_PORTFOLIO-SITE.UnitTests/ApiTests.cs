using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CoreApi.Data;
using CoreApi.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace OP_1_PORTFOLIO_SITE.UnitTests;

public class ApiTests : IClassFixture<PortfolioApiFactory>
{
    private readonly PortfolioApiFactory factory;
    public ApiTests(PortfolioApiFactory factory) => this.factory = factory;

    private static object Payload(string resource, string title) => resource == "projects"
        ? new { name = title, description = "Testbeschrijving", category = "school",
            gitHubUrl = "https://github.com/Iglorr/OP_1_PORTFOLIO-SITE", image = "test.jpg", altText = "Test" }
        : new { title, text = "Testblog", sources = new[] { new { title = "Microsoft", url = "https://learn.microsoft.com/" } } };

    private async Task<(string Email, string Password)> Register(HttpClient client)
    {
        string email = $"test-{Guid.NewGuid():N}@example.test";
        string password = Guid.NewGuid().ToString("N") + "aA1!";
        var response = await client.PostAsJsonAsync("/api/auth/register", new { email, password });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (email, password);
    }

    private async Task<HttpClient> SignedIn(string role)
    {
        var client = factory.NewClient();
        var account = await Register(client);
        if (role != "Gast")
            await RoleSetup.AssignAsync(factory.Services, account.Email, role);
        var response = await client.PostAsJsonAsync("/api/auth/login", new { account.Email, account.Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return client;
    }

    [Fact]
    public async Task RegisterAndLogin_AssignsGastAndReturnsCookie()
    {
        // Arrange
        using var client = factory.NewClient();
        var account = await Register(client);

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/login", new { account.Email, account.Password });

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(response.Headers.GetValues("Set-Cookie"), cookie => cookie.StartsWith("Portfolio.Auth=") && cookie.Contains("httponly"));
        using var scope = factory.Services.CreateScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var user = await manager.FindByEmailAsync(account.Email);
        Assert.NotNull(user);
        Assert.Equal(new[] { "Gast" }, await manager.GetRolesAsync(user));
        Assert.NotEqual(account.Password, user.PasswordHash);
    }

    [Fact]
    public async Task Register_DuplicateAndInvalidInput_Return400()
    {
        // Arrange
        using var client = factory.NewClient();
        var account = await Register(client);

        // Act
        var duplicate = await client.PostAsJsonAsync("/api/auth/register", new { account.Email, account.Password });
        var invalid = await client.PostAsJsonAsync("/api/auth/register", new { email = "geen-email", password = "x" });
        var weak = await client.PostAsJsonAsync("/api/auth/register", new { email = "weak@example.test", password = "abcdef" });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401WithoutCookie()
    {
        // Arrange
        using var client = factory.NewClient();
        var account = await Register(client);

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/login", new { account.Email, password = Guid.NewGuid().ToString() });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Theory]
    [InlineData("projects", "Editor")]
    [InlineData("projects", "Admin")]
    [InlineData("blogposts", "Editor")]
    [InlineData("blogposts", "Admin")]
    public async Task Crud_EditorAndAdmin_ChangesPersistAndGetIsPublic(string resource, string role)
    {
        // Arrange
        using var writer = await SignedIn(role);
        using var visitor = factory.NewClient();
        string route = "/api/" + resource;
        string nameField = resource == "projects" ? "name" : "title";

        // Act: POST
        var created = await writer.PostAsJsonAsync(route, Payload(resource, "Nieuw"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var item = await created.Content.ReadFromJsonAsync<JsonElement>();
        int id = item.GetProperty("id").GetInt32();
        string itemRoute = route + "/" + id;
        Assert.EndsWith(itemRoute, created.Headers.Location!.ToString());

        // Assert: beide GET-routes zijn publiek en tonen het nieuwe item.
        var allResponse = await visitor.GetAsync(route);
        Assert.Equal(HttpStatusCode.OK, allResponse.StatusCode);
        var all = await allResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains(all.EnumerateArray(), row => row.GetProperty("id").GetInt32() == id);
        var get = await visitor.GetAsync(itemRoute);
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var before = await get.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Nieuw", before.GetProperty(nameField).GetString());
        if (resource == "blogposts")
            Assert.Equal("Microsoft", before.GetProperty("sources")[0].GetProperty("title").GetString());

        // Act: PUT
        var updated = await writer.PutAsJsonAsync(itemRoute, Payload(resource, "Gewijzigd"));
        Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);
        var after = await visitor.GetFromJsonAsync<JsonElement>(itemRoute);
        Assert.Equal("Gewijzigd", after.GetProperty(nameField).GetString());
        Assert.Equal(before.GetProperty("date").GetString(), after.GetProperty("date").GetString());

        // Assert: een nieuwe DbContext leest de opgeslagen SQL Server-waarde.
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PortfolioDBContext>();
            string? saved = resource == "projects"
                ? (await db.Projects.AsNoTracking().SingleAsync(row => row.Id == id)).ProjectName
                : (await db.Blogposts.AsNoTracking().SingleAsync(row => row.Id == id)).BlogName;
            Assert.Equal("Gewijzigd", saved);
        }

        // Act en Assert: DELETE verwijdert het item, onbekende ids geven 404.
        var deleted = await writer.DeleteAsync(itemRoute);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync(itemRoute)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await writer.PutAsJsonAsync(itemRoute, Payload(resource, "Weg"))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await writer.DeleteAsync(itemRoute)).StatusCode);
        var remaining = await visitor.GetFromJsonAsync<JsonElement>(route);
        Assert.DoesNotContain(remaining.EnumerateArray(), row => row.GetProperty("id").GetInt32() == id);
    }

    [Theory]
    [InlineData("projects", "Anonymous", 401)]
    [InlineData("blogposts", "Anonymous", 401)]
    [InlineData("projects", "Gast", 403)]
    [InlineData("blogposts", "Gast", 403)]
    public async Task Writes_WithoutAllowedRole_AreRejectedWithoutChangingData(string resource, string role, int status)
    {
        // Arrange
        using var writer = await SignedIn("Editor");
        using var client = role == "Anonymous" ? factory.NewClient() : await SignedIn("Gast");
        string route = "/api/" + resource;
        var created = await writer.PostAsJsonAsync(route, Payload(resource, "Beschermd"));
        var item = await created.Content.ReadFromJsonAsync<JsonElement>();
        string itemRoute = route + "/" + item.GetProperty("id").GetInt32();
        string before = await writer.GetStringAsync(route);

        // Act
        var post = await client.PostAsJsonAsync(route, Payload(resource, "Verboden"));
        var put = await client.PutAsJsonAsync(itemRoute, Payload(resource, "Verboden"));
        var delete = await client.DeleteAsync(itemRoute);

        // Assert
        Assert.Equal(status, (int)post.StatusCode);
        Assert.Equal(status, (int)put.StatusCode);
        Assert.Equal(status, (int)delete.StatusCode);
        Assert.Equal(before, await writer.GetStringAsync(route));
        await writer.DeleteAsync(itemRoute);
    }

    [Theory]
    [InlineData("projects")]
    [InlineData("blogposts")]
    public async Task InvalidPostAndPut_Return400AndKeepData(string resource)
    {
        // Arrange
        using var client = await SignedIn("Editor");
        string route = "/api/" + resource;
        var created = await client.PostAsJsonAsync(route, Payload(resource, "Ongewijzigd"));
        var item = await created.Content.ReadFromJsonAsync<JsonElement>();
        string itemRoute = route + "/" + item.GetProperty("id").GetInt32();
        string before = await client.GetStringAsync(route);

        // Act
        var post = await client.PostAsJsonAsync(route, new { });
        var put = await client.PutAsJsonAsync(itemRoute, new { });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
        Assert.Equal(before, await client.GetStringAsync(route));
        await client.DeleteAsync(itemRoute);
    }

    [Fact]
    public async Task RoleChange_TakesEffectAfterNewLogin()
    {
        // Arrange
        using var client = factory.NewClient();
        var account = await Register(client);
        await client.PostAsJsonAsync("/api/auth/login", new { account.Email, account.Password });

        // Act
        await RoleSetup.AssignAsync(factory.Services, account.Email, "Editor");
        var oldCookie = await client.PostAsJsonAsync("/api/projects", Payload("projects", "Test"));
        await client.PostAsJsonAsync("/api/auth/login", new { account.Email, account.Password });
        var newCookie = await client.PostAsJsonAsync("/api/projects", Payload("projects", "Test"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, oldCookie.StatusCode);
        Assert.Equal(HttpStatusCode.Created, newCookie.StatusCode);
        await client.DeleteAsync(newCookie.Headers.Location);
    }
}
