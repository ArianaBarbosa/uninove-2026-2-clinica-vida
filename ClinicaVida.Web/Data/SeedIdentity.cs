using Microsoft.AspNetCore.Identity;

namespace ClinicaVida.Web.Data;

public static class SeedIdentity
{
    public static async Task CriarPerfisEUsuarioInicialAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var configuration = services.GetRequiredService<IConfiguration>();

        foreach (var perfil in new[] { "Recepcao", "Medico" })
        {
            if (!await roleManager.RoleExistsAsync(perfil))
            {
                await roleManager.CreateAsync(new IdentityRole(perfil));
            }
        }

        const string email = "recepcao@clinicavida.local";

        if (await userManager.FindByEmailAsync(email) is null)
        {
            var senha = configuration["SeedRecepcao:Senha"]
                ?? throw new InvalidOperationException(
                    "Defina SeedRecepcao:Senha no user-secrets.");

            var usuario = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            await userManager.CreateAsync(usuario, senha);
            await userManager.AddToRoleAsync(usuario, "Recepcao");
        }
    }
}
