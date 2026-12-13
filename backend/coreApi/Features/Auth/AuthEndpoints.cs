using CoreApi.Features.Auth.Register;
using CoreApi.Features.Auth.Login;
using CoreApi.Features.Auth.CurrentUser;
using CoreApi.Features.Auth.Logout;

namespace CoreApi.Features.Auth;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/auth").WithTags("Accounts");
        
        group.MapPost("/register", RegisterHandler.Handle).WithName("Register")
            .Produces<RegisterResponse>(201).ProducesValidationProblem();

        group.MapPost("/login", LoginHandler.Handle).WithName("Login")
            .Produces<LoginResponse>(200).Produces(401).ProducesValidationProblem();
        group.MapGet("/me", CurrentUserHandler.Handle).RequireAuthorization()
            .Produces<CurrentUserResponse>(200).Produces(401);

        group.MapPost("/logout", LogoutHandler.Handle).RequireAuthorization()
            .Produces(204).Produces(401);

        return group;
    }
}
