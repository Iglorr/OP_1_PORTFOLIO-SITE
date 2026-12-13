using System.Security.Claims;

namespace CoreApi.Features.Auth.CurrentUser;

public static class CurrentUserHandler
{
    public static IResult Handle(ClaimsPrincipal user)
    {
        var email = user.FindFirstValue(ClaimTypes.Email) ?? user.Identity?.Name ?? "";
        var roles = user.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToArray();

        return TypedResults.Ok(new CurrentUserResponse(email, roles));
    }
}
