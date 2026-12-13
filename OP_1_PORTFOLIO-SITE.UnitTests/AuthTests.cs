using System.Net;
using System.Net.Http.Json;
using CoreApi.Data;
using CoreApi.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace OP_1_PORTFOLIO_SITE.UnitTests;

public class AuthTests : IClassFixture<PortfolioApiFactory>
{
    private readonly PortfolioApiFactory factory;
    public AuthTests(PortfolioApiFactory factory) => this.factory = factory;

    [Fact]
    public async Task CurrentUser_Anonymous_Returns401()
    {
        using var client = factory.NewClient();
        var response = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("Gast")]
    [InlineData("Editor")]
    [InlineData("Admin")]
    public async Task CurrentUser_AfterLogin_ReturnsEmailAndRole(string role)
    {
        using var client = await factory.SignedInAsync(role);
        var response = await client.GetAsync("/api/auth/me");
        var account = await response.Content.ReadFromJsonAsync<CoreApi.Features.Auth.CurrentUser.CurrentUserResponse>();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(account);
        Assert.EndsWith("@example.test", account.Email);
        Assert.Equal(new[] { role }, account.Roles);
    }

    [Fact]
    public async Task Logout_RemovesCookieAndBlocksWriting()
    {
        using var client = await factory.SignedInAsync("Admin");
        var logout = await client.PostAsync("/api/auth/logout", null);
        var currentUser = await client.GetAsync("/api/auth/me");
        var write = await client.PostAsJsonAsync("/api/projects", new
        {
            name = "Geen toegang", description = "Mag niet worden opgeslagen", category = "school",
            gitHubUrl = "https://github.com/Iglorr/OP_1_PORTFOLIO-SITE"
        });
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, currentUser.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, write.StatusCode);
    }

    [Fact]
    public async Task RegisterAndLogin_AssignsGastAndReturnsCookie()
    {
        // Arrange
        using var client = factory.NewClient();
        var account = await factory.RegisterAsync(client);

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
        var account = await factory.RegisterAsync(client);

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
        var account = await factory.RegisterAsync(client);

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/login", new { account.Email, password = Guid.NewGuid().ToString() });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task RoleChange_TakesEffectAfterNewLogin()
    {
        // Arrange
        using var client = factory.NewClient();
        var account = await factory.RegisterAsync(client);
        await client.PostAsJsonAsync("/api/auth/login", new { account.Email, account.Password });

        var project = new { name = "Test", description = "Testbeschrijving", category = "school",
            gitHubUrl = "https://github.com/Iglorr/OP_1_PORTFOLIO-SITE" };

        // Act
        await RoleSetup.AssignAsync(factory.Services, account.Email, "Editor");
        var oldCookie = await client.PostAsJsonAsync("/api/projects", project);
        await client.PostAsJsonAsync("/api/auth/login", new { account.Email, account.Password });
        var newCookie = await client.PostAsJsonAsync("/api/projects", project);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, oldCookie.StatusCode);
        Assert.Equal(HttpStatusCode.Created, newCookie.StatusCode);
        await client.DeleteAsync(newCookie.Headers.Location);
    }
}
