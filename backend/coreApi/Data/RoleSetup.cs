using CoreApi.Domain;
using Microsoft.AspNetCore.Identity;

namespace CoreApi.Data;

public static class RoleSetup
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var manager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (string role in new[] { "Gast", "Editor", "Admin" })
        {
            if (!await manager.RoleExistsAsync(role))
                Check(await manager.CreateAsync(new IdentityRole(role)));
        }
    }

    public static async Task AssignAsync(IServiceProvider services, string? email, string? role)
    {
        if (string.IsNullOrWhiteSpace(email) || role is not ("Gast" or "Editor" or "Admin"))
            throw new ArgumentException("Gebruik --assign-role true --email adres --role Gast/Editor/Admin.");

        await SeedAsync(services);
        using var scope = services.CreateScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var user = await manager.FindByEmailAsync(email)
            ?? throw new InvalidOperationException(
                "Registreer deze gebruiker eerst via /api/auth/register.");
                
        var roles = await manager.GetRolesAsync(user);
        Check(await manager.RemoveFromRolesAsync(user, roles));
        Check(await manager.AddToRoleAsync(user, role));
        Check(await manager.UpdateSecurityStampAsync(user));
        Console.WriteLine($"Rol {role} toegekend. Log opnieuw in.");
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
    }
}
