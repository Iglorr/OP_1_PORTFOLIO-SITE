using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CoreApi.Features.Auth.CurrentUser;
using CoreApi.Features.Auth.Register;
using Microsoft.AspNetCore.Http.HttpResults;

namespace OP_1_PORTFOLIO_SITE.UnitTests;

public class AuthTests
{
    [Fact]
    public void CurrentUser_WithClaims_ReturnsEmailAndRoles()
    {
        // Arrange
        var claims = new[]
        {
            new Claim(ClaimTypes.Email, "student@example.com"),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim(ClaimTypes.Role, "Editor")
        };
        var user = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));

        // Act
        var result = CurrentUserHandler.Handle(user);

        // Assert
        var response = Assert.IsType<Ok<CurrentUserResponse>>(result);
        Assert.NotNull(response.Value);
        Assert.Equal("student@example.com", response.Value.Email);
        Assert.Equal(new[] { "Admin", "Editor" }, response.Value.Roles);
    }

    [Fact]
    public void CurrentUser_WithoutEmailClaim_UsesName()
    {
        // Arrange
        var claims = new[] { new Claim(ClaimTypes.Name, "student@example.com") };
        var user = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));

        // Act
        var result = CurrentUserHandler.Handle(user);

        // Assert
        var response = Assert.IsType<Ok<CurrentUserResponse>>(result);
        Assert.NotNull(response.Value);
        Assert.Equal("student@example.com", response.Value.Email);
        Assert.Empty(response.Value.Roles);
    }

    [Fact]
    public void CurrentUser_WithoutClaims_ReturnsEmptyValues()
    {
        // Arrange
        var user = new ClaimsPrincipal();

        // Act
        var result = CurrentUserHandler.Handle(user);

        // Assert
        var response = Assert.IsType<Ok<CurrentUserResponse>>(result);
        Assert.NotNull(response.Value);
        Assert.Equal("", response.Value.Email);
        Assert.Empty(response.Value.Roles);
    }

    [Theory]
    [InlineData("", "Password1!", "Email")]
    [InlineData("geen-email", "Password1!", "Email")]
    [InlineData("student@example.com", "", "Password")]
    [InlineData("student@example.com", "kort", "Password")]
    public void Register_InvalidInput_HasValidationError(string email, string password, string field)
    {
        // Arrange
        var request = new RegisterRequest { Email = email, Password = password };
        var errors = new List<ValidationResult>();

        // Act
        var valid = Validator.TryValidateObject(request, new ValidationContext(request), errors, true);

        // Assert
        Assert.False(valid);
        Assert.Contains(errors, error => error.MemberNames.Contains(field));
    }

    [Fact]
    public void Register_ValidInput_PassesDtoValidation()
    {
        // Arrange
        var request = new RegisterRequest { Email = "student@example.com", Password = "Password1!" };
        var errors = new List<ValidationResult>();

        // Act
        var valid = Validator.TryValidateObject(request, new ValidationContext(request), errors, true);

        // Assert
        Assert.True(valid);
        Assert.Empty(errors);
    }
}
