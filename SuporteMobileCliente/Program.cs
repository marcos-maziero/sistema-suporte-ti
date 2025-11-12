using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SuporteMobileCliente;
using SuporteMobileCliente.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Ler configuração da API
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5080";
// Garantir que a URL base termine com /
if (!apiBaseUrl.EndsWith("/"))
{
    apiBaseUrl += "/";
}
Console.WriteLine($"🔧 Configurando HttpClient para: {apiBaseUrl}");

// Configurar serviços
builder.Services.AddScoped<ApiService>();
builder.Services.AddScoped<AuthorizationService>();
builder.Services.AddSingleton<NotificacaoService>();
builder.Services.AddScoped<ChatService>();

// Configurar HttpClient para a API
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

var host = builder.Build();

// Restaurar sessão (token) do localStorage antes de iniciar
try
{
	var api = host.Services.GetRequiredService<ApiService>();
	await api.RestaurarSessaoAsync();
}
catch
{
	// ignore
}

await host.RunAsync();
