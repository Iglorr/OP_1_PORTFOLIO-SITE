using CoreApi.Data;
using CoreApi.Domain;
using Microsoft.AspNetCore.Identity;

namespace CoreApi.Features.Auth.Register;

public static class RegisterHandler
{
    public static async Task<IResult> Handle(RegisterRequest request, UserManager<User> manager,
        PortfolioDBContext db)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var user = new User { 
            UserName = request.Email, 
            Email = request.Email 
            };

        var result = await manager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            return TypedResults.ValidationProblem(result.Errors.GroupBy(error => error.Code)
                .ToDictionary(group => group.Key, group => group.Select(error => error.Description).ToArray()));

        var roleResult = await manager.AddToRoleAsync(user, "Gast");
        if (!roleResult.Succeeded)
            return TypedResults.Problem("De gebruiker kon niet aan de rol Gast worden gekoppeld.");

        await transaction.CommitAsync();

        return TypedResults.Created((string?)
        null, new RegisterResponse(user.Id, user.Email, "Gast"));
    }
}
