using CoreApi.Features.Auth.Register;
using CoreApi.Features.Auth.Login;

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
        return group;
    }
}
