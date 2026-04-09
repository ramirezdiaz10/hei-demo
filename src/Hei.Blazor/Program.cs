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

// Diagnóstico: loguear la connection string activa
var connectionStringDiag = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration["ConnectionStrings__DefaultConnection"]
    ?? "(NO CONFIGURADA)";
Console.WriteLine($"[STARTUP] CONNECTION STRING USADA: {connectionStringDiag}");
Console.WriteLine($"[STARTUP] ASPNETCORE_ENVIRONMENT: {builder.Environment.EnvironmentName}");

// ForwardedHeaders: necesario para que Render (reverse proxy) pase correctamente
// el esquema HTTPS y la IP real del cliente a la app
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    // Render y proxies genéricos: limpiar restricciones de red conocidas
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddRazorPages();

// Blazor Server con opciones de circuito para mayor tolerancia en proxy
builder.Services.AddServerSideBlazor()
    .AddCircuitOptions(options =>
    {
        options.DetailedErrors = builder.Environment.IsDevelopment();
    });

// SignalR: configurar keep-alive y timeouts para conexiones detrás de Render
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = builder.Environment.IsDevelopment();
    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
    options.HandshakeTimeout = TimeSpan.FromSeconds(30);
    options.MaximumReceiveMessageSize = 32 * 1024; // 32KB
});

builder.Services.AddHeiInfrastructure(builder.Configuration);

// Servicios de UI – registro único: ambas interfaces resuelven la misma instancia
builder.Services.AddScoped<HeiAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<HeiAuthStateProvider>());
builder.Services.AddAuthorizationCore();

var app = builder.Build();

// 1. ForwardedHeaders primero: actualiza Request.Scheme y RemoteIpAddress desde cabeceras del proxy
app.UseForwardedHeaders();

// 2. Forzar esquema HTTPS explícitamente para garantizar compatibilidad con Render
//    aunque X-Forwarded-Proto no llegue correctamente en algún escenario
if (!app.Environment.IsDevelopment())
{
    app.Use((context, next) =>
    {
        context.Request.Scheme = "https";
        return next(context);
    });
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

Console.WriteLine("[STARTUP] Blazor Server iniciado correctamente con SignalR activo");

// Seed: ejecutar después de configurar el pipeline, antes de app.Run()
using (var scope = app.Services.CreateScope())
{
    var seeder = new Hei.Infrastructure.Data.Seed.HeiDataSeeder(scope.ServiceProvider);
    await seeder.SeedAsync();

    var demoSeeder = new Hei.Infrastructure.Data.Seed.DemoDataSeeder(scope.ServiceProvider);
    await demoSeeder.SeedAsync();
}

app.Run();
