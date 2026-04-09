// src/Hei.Blazor/Program.cs
using Hei.Blazor.Services;
using Hei.Infrastructure;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.HttpOverrides;
using Serilog;

// IMPORTANTE: debe ejecutarse ANTES de WebApplication.CreateBuilder y de cualquier
// código que inicialice Npgsql. Npgsql 6+ mapea DateTime (CLR) a timestamptz y
// rechaza Kind=Unspecified. Este switch restaura el comportamiento previo (como SQL Server).
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Asegurar que las variables de entorno se carguen con prioridad máxima
builder.Configuration.AddEnvironmentVariables();

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();

// Diagnóstico: loguear la connection string activa (sin credenciales completas en prod real,
// pero necesario para verificar que la env var se está leyendo correctamente)
var connectionStringDiag = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration["ConnectionStrings__DefaultConnection"]
    ?? "(NO CONFIGURADA)";
Console.WriteLine($"[STARTUP] CONNECTION STRING USADA: {connectionStringDiag}");
Console.WriteLine($"[STARTUP] ASPNETCORE_ENVIRONMENT: {builder.Environment.EnvironmentName}");

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    // Render y proxies genéricos: limpiar restricciones de red conocidas
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddHeiInfrastructure(builder.Configuration);

// Servicios de UI – registro único: ambas interfaces resuelven la misma instancia
builder.Services.AddScoped<HeiAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<HeiAuthStateProvider>());
builder.Services.AddAuthorizationCore();

var app = builder.Build();

app.UseForwardedHeaders();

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
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

// Seed
using (var scope = app.Services.CreateScope())
{
    var seeder = new Hei.Infrastructure.Data.Seed.HeiDataSeeder(scope.ServiceProvider);
    await seeder.SeedAsync();

    var demoSeeder = new Hei.Infrastructure.Data.Seed.DemoDataSeeder(scope.ServiceProvider);
    await demoSeeder.SeedAsync();
}

app.Run();
