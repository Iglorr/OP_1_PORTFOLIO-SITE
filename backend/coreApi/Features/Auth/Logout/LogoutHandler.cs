using CoreApi.Domain;
using Microsoft.AspNetCore.Identity;

namespace CoreApi.Features.Auth.Logout;

public static class LogoutHandler
{
    public static async Task<IResult> Handle(SignInManager<User> manager)
    {
        await manager.SignOutAsync();
        return TypedResults.NoContent();
    }
}
