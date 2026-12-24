using Lab6_OnlineStoreBlazor.Components;
using Lab6_OnlineStoreBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5080";

// Регистрация именованного HttpClient через IHttpClientFactory
builder.Services.AddHttpClient("StoreApi", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
});

// Scoped-сервисы в рамках пользовательской сессии Blazor (SignalR circuit)
builder.Services.AddScoped<AuthStateService>();
builder.Services.AddScoped<StoreApiClient>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
