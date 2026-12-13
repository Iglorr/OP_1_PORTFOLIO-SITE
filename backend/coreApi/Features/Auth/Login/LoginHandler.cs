using CoreApi.Domain;
using Microsoft.AspNetCore.Identity;

namespace CoreApi.Features.Auth.Login;

public static class LoginHandler
{
    public static async Task<IResult> Handle(
        LoginRequest request,
        SignInManager<User> manager
        )
    {
        manager.AuthenticationScheme = IdentityConstants.ApplicationScheme;
        var result = await manager.PasswordSignInAsync(
            request.Email,
            request.Password,
            isPersistent: false,
            lockoutOnFailure: true);
            
        if (!result.Succeeded)
            return TypedResults.Unauthorized();

        return TypedResults.Ok(new LoginResponse("Je bent ingelogd."));
    }
}
