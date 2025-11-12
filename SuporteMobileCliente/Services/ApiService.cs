using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace SuporteMobileCliente.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly NavigationManager _navigationManager;
    private readonly IJSRuntime _jsRuntime;
    private string? _token;

    public ApiService(HttpClient httpClient, NavigationManager navigationManager, IJSRuntime jsRuntime)
    {
        _httpClient = httpClient;
        _navigationManager = navigationManager;
        _jsRuntime = jsRuntime;
    }

    public bool EstaAutenticado => !string.IsNullOrEmpty(_token);
    public string? UsuarioEmail { get; private set; }
    public string? UsuarioRole { get; private set; }

    private const string TokenKey = "suporte_token";
    private const string UsuarioKey = "suporte_usuario";
    private const string RoleKey = "suporte_role";

    // Restaurar token do localStorage (chamar no OnInitialized do app)
    public async Task RestaurarSessaoAsync()
    {
        try
        {
            var token = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", TokenKey);
            var email = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", UsuarioKey);
            var role = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", RoleKey);
            if (!string.IsNullOrEmpty(token))
            {
                _token = token;
                UsuarioEmail = email;
                UsuarioRole = role;
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
            }
        }
        catch
        {
            // ignore
        }
    }

    public async Task<(bool sucesso, int statusCode, string mensagem)> LoginAsync(string email, string senha)
    {
        try
        {
            // DEBUG: Mostrar a URL base configurada
            Console.WriteLine($"🔍 HttpClient.BaseAddress: {_httpClient.BaseAddress}");
            
            // API espera o campo 'Password' no corpo
            var loginDto = new { Email = email, Password = senha };
            
            var loginUrl = "/api/auth/login";
            Console.WriteLine($"🔍 URL completa será: {_httpClient.BaseAddress}{loginUrl}");
            
            var response = await _httpClient.PostAsJsonAsync(loginUrl, loginDto);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (result != null)
                {
                    _token = result.Token;
                    UsuarioEmail = email;
                    UsuarioRole = result.Role;
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
                    try
                    {
                        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, _token);
                        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", UsuarioKey, UsuarioEmail ?? string.Empty);
                        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", RoleKey, UsuarioRole ?? string.Empty);
                    }
                    catch
                    {
                        // ignore storage errors
                    }
                    return (true, 200, "Login realizado com sucesso");
                }
            }
            
            // Mapear códigos de erro para mensagens amigáveis
            var statusCode = (int)response.StatusCode;
            var mensagem = statusCode switch
            {
                401 => "❌ Email ou senha incorretos.",
                400 => "❌ Dados inválidos. Verifique email e senha.",
                500 => "❌ Erro no servidor. Tente novamente mais tarde.",
                _ => $"❌ Erro ao conectar (Código: {statusCode})"
            };
            
            return (false, statusCode, mensagem);
        }
        catch (Exception ex)
        {
            return (false, 0, $"❌ Erro de conexão: {ex.Message}");
        }
    }

    public void Logout()
    {
        _token = null;
        UsuarioEmail = null;
        _httpClient.DefaultRequestHeaders.Authorization = null;
        _navigationManager.NavigateTo("/");
        try
        {
            _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
            _jsRuntime.InvokeVoidAsync("localStorage.removeItem", UsuarioKey);
        }
        catch
        {
            // ignore
        }
    }

    public async Task<List<ChamadoDto>> ObterChamadosAsync()
    {
        try
        {
            var chamados = await _httpClient.GetFromJsonAsync<List<ChamadoDto>>("/api/chamados");
            return chamados ?? new List<ChamadoDto>();
        }
        catch
        {
            return new List<ChamadoDto>();
        }
    }

    public async Task<ChamadoDto?> ObterChamadoPorIdAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<ChamadoDto>($"/api/chamados/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> CriarChamadoAsync(ChamadoDto chamado)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/chamados", chamado);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> IniciarChamadoAsync(int id)
    {
        try
        {
            var response = await _httpClient.PostAsync($"/api/chamados/{id}/iniciar", null);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao iniciar chamado: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> ResolverChamadoAsync(int id)
    {
        try
        {
            var response = await _httpClient.PostAsync($"/api/chamados/{id}/resolver", null);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao resolver chamado: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> FecharChamadoAsync(int id)
    {
        try
        {
            var response = await _httpClient.PostAsync($"/api/chamados/{id}/fechar", null);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao fechar chamado: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> AtualizarStatusAsync(int id, string novoStatus)
    {
        try
        {
            // A API expõe endpoints específicos para iniciar e fechar um chamado
            HttpResponseMessage response;
            // Normalizar: remover espaços e comparar em minúsculas
            var chave = (novoStatus ?? string.Empty).Replace(" ", string.Empty, StringComparison.OrdinalIgnoreCase).ToLowerInvariant();

            if (chave == "emandamento" || chave == "iniciar" || chave == "iniciando")
            {
                response = await _httpClient.PostAsync($"/api/chamados/{id}/iniciar", null);
            }
            else if (chave == "resolvido" || chave == "fechar" || chave == "fechado")
            {
                response = await _httpClient.PostAsync($"/api/chamados/{id}/fechar", null);
            }
            else
            {
                // Se não reconhecer o status, não faz nada
                return false;
            }

            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<ComentarioDto>> ObterComentariosAsync(int chamadoId)
    {
        try
        {
            var comentarios = await _httpClient.GetFromJsonAsync<List<ComentarioDto>>($"/api/chamados/{chamadoId}/comentarios");
            return comentarios ?? new List<ComentarioDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao obter comentários: {ex.Message}");
            return new List<ComentarioDto>();
        }
    }

    public async Task<bool> AdicionarComentarioAsync(ComentarioDto comentario)
    {
        try
        {
            var body = new { Mensagem = comentario.Mensagem };
            var response = await _httpClient.PostAsJsonAsync($"/api/chamados/{comentario.ChamadoId}/comentarios", body);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao adicionar comentário: {ex.Message}");
            return false;
        }
    }

    // Métodos genéricos HTTP
    public async Task<T?> GetAsync<T>(string endpoint)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<T>(endpoint);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro no GET {endpoint}: {ex.Message}");
            return default;
        }
    }

    public async Task<bool> PostAsync<T>(string endpoint, T data)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(endpoint, data);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro no POST {endpoint}: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> PutAsync<T>(string endpoint, T data)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync(endpoint, data);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro no PUT {endpoint}: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> DeleteAsync(string endpoint)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(endpoint);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro no DELETE {endpoint}: {ex.Message}");
            return false;
        }
    }

    // Método para download de arquivos (PDF/Excel)
    public async Task<byte[]?> PostArquivoAsync<T>(string endpoint, T data)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(endpoint, data);
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsByteArrayAsync();
            }
            
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao baixar arquivo de {endpoint}: {ex.Message}");
            return null;
        }
    }

    // Métodos específicos de Usuários
    public async Task<List<SuporteMobileCliente.Models.UsuarioDto>> ObterUsuariosAsync()
    {
        try
        {
            var usuarios = await _httpClient.GetFromJsonAsync<List<SuporteMobileCliente.Models.UsuarioDto>>("/api/usuarios");
            return usuarios ?? new List<SuporteMobileCliente.Models.UsuarioDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao obter usuários: {ex.Message}");
            return new List<SuporteMobileCliente.Models.UsuarioDto>();
        }
    }

    private class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}

public class ChamadoDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Status { get; set; } = "Aberto";
    public string Categoria { get; set; } = "Técnico";
    public string Prioridade { get; set; } = "Média";
    public string EmailSolicitante { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; }
    public DateTime? AtualizadoEm { get; set; }
}

public class ComentarioDto
{
    public int Id { get; set; }
    public int ChamadoId { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public string EmailAutor { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; }
}
