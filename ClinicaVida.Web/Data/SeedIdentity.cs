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

        await GarantirUsuarioComPerfilAsync(
            userManager, configuration, "recepcao@clinicavida.local", "Recepcao", "SeedRecepcao:Senha");
        await GarantirUsuarioComPerfilAsync(
            userManager, configuration, "medico@clinicavida.local", "Medico", "SeedMedico:Senha");
    }

    private static async Task GarantirUsuarioComPerfilAsync(
        UserManager<IdentityUser> userManager,
        IConfiguration configuration,
        string email,
        string perfil,
        string chaveSenha)
    {
        var usuario = await userManager.FindByEmailAsync(email);
        if (usuario is null)
        {
            var senha = configuration[chaveSenha];
            if (string.IsNullOrWhiteSpace(senha))
            {
                throw new InvalidOperationException($"Defina {chaveSenha} no user-secrets ou no ambiente.");
            }

            usuario = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var criacao = await userManager.CreateAsync(usuario, senha);
            if (!criacao.Succeeded)
            {
                throw new InvalidOperationException("Não foi possível criar um usuário de demonstração.");
            }
        }

        if (!await userManager.IsInRoleAsync(usuario, perfil))
        {
            var atribuicao = await userManager.AddToRoleAsync(usuario, perfil);
            if (!atribuicao.Succeeded)
            {
                throw new InvalidOperationException("Não foi possível atribuir o perfil de demonstração.");
            }
        }
    }
}
