using Microsoft.AspNetCore.Components.Authorization;
using TiendaTech.Components;
using TiendaTech.Components.Security;
using TiendaTech.Components.Services;

var builder = WebApplication.CreateBuilder(args);

// Servicios de Blazor
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// Autorizacion de componentes Blazor (AuthorizeView, [Authorize], RouteGuard)
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<JwtAuthenticationStateProvider>());

// Notificaciones emergentes (toasts) por usuario
builder.Services.AddScoped<Notificaciones>();

// Clientes HTTP hacia la API JHipster (las llamadas salen del servidor Blazor: no requiere CORS)
var apiUrl = new Uri(builder.Configuration["Api:BaseUrl"] ?? "http://localhost:9999/");
builder.Services.AddTransient<LogApiHandler>();
var api = builder.Services.AddHttpClient<ApiClient>(c => { c.BaseAddress = apiUrl; c.Timeout = TimeSpan.FromSeconds(30); });
var auth = builder.Services.AddHttpClient<AuthService>(c => { c.BaseAddress = apiUrl; c.Timeout = TimeSpan.FromSeconds(30); });
if (builder.Environment.IsDevelopment())
{
    // traza de llamadas a la API en la consola de dotnet run
    api.AddHttpMessageHandler<LogApiHandler>();
    auth.AddHttpMessageHandler<LogApiHandler>();
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/no-encontrado");
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
