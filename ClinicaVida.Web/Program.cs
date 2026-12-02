using ClinicaVida.Web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.Name = ".ClinicaVida.Sessao";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var conexao = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string DefaultConnection não configurada.");

builder.Services.AddDbContext<ClinicaContext>(opcoes =>
    opcoes.UseMySql(conexao, ServerVersion.AutoDetect(conexao)));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(opcoes =>
{
    opcoes.Password.RequiredLength = 8;
    opcoes.Password.RequireNonAlphanumeric = false;
    opcoes.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ClinicaContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(opcoes =>
{
    opcoes.LoginPath = "/Conta/Login";
    opcoes.AccessDeniedPath = "/Conta/AcessoNegado";
    opcoes.ExpireTimeSpan = TimeSpan.FromHours(2);
    opcoes.Events.OnRedirectToLogin = contexto =>
    {
        if (contexto.Request.Path.StartsWithSegments("/api"))
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
        }
        else
        {
            contexto.Response.Redirect(contexto.RedirectUri);
        }

        return Task.CompletedTask;
    };
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var contexto = scope.ServiceProvider.GetRequiredService<ClinicaContext>();
    contexto.Database.Migrate();
    await SeedIdentity.CriarPerfisEUsuarioInicialAsync(scope.ServiceProvider);
}

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapStaticAssets();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
