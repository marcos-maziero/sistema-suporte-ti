using System.Net.Http.Json;

namespace SuporteMobileCliente.Services;

public class ChatService
{
    private readonly HttpClient _http;
    public ChatService(HttpClient http) { _http = http; }

    public record ChatRequest(string Mensagem);
    public record ChatResponse(string Resposta, int? ChamadoId, bool ChamadoCriado);
    public record ChatResult(string Resposta, int? ChamadoId, bool ChamadoCriado);

    public async Task<ChatResult> PerguntarAsync(string pergunta)
    {
        var resp = await _http.PostAsJsonAsync("/api/chat", new ChatRequest(pergunta));
        if (!resp.IsSuccessStatusCode) 
            return new ChatResult($"Erro: {resp.StatusCode}", null, false);
        
        var r = await resp.Content.ReadFromJsonAsync<ChatResponse>();
        return new ChatResult(
            r?.Resposta ?? string.Empty,
            r?.ChamadoId,
            r?.ChamadoCriado ?? false
        );
    }
}
