using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo;
using AgenciaTurismo.Services;
using AgenciaTurismo.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=agencia.db"));

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Pacotes");
    options.Conventions.AuthorizeFolder("/Reservas");
    options.Conventions.AuthorizeFolder("/Clientes");
    options.Conventions.AuthorizePage("/ViewNotes");
    options.Conventions.AllowAnonymousToPage("/Login");
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.LogoutPath = "/Logout";
        options.AccessDeniedPath = "/Login";
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

builder.Services.AddSingleton<IUserAuth, AuthOptions>();

// === aqui: inscreve no evento antes do app ser construído ===
Reserva.CapacityReached += (_, e) =>
{
    Console.WriteLine(
        $"[ALERTA] Pacote '{e.Pacote.Titulo}' atingiu sua capacidade: {e.TotalReservas}/{e.Pacote.CapacidadeMaxima}"
    );
};

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    DemoSeed.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();