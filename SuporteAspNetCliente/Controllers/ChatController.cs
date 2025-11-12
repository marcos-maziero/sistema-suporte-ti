using Microsoft.AspNetCore.Mvc;
using SuporteAspNetCliente.Services;
using System.Text.Json;

namespace SuporteAspNetCliente.Controllers
{
    public class ChatController : Controller
    {
        private readonly ApiService _api;

        public ChatController(ApiService api)
        {
            _api = api;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Perguntar([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.mensagem)) 
                return Json(new { resposta = "⚠️ Por favor, digite uma pergunta!" });

            try
            {
                var response = await _api.PostAsync("api/chat", new { Mensagem = request.mensagem });
                
                if (!response.IsSuccessStatusCode)
                {
                    var txt = await response.Content.ReadAsStringAsync();
                    return Json(new { resposta = $"❌ Erro ao conectar com a API: {response.StatusCode}\n{txt}" });
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                
                // Tentar buscar "Resposta" (maiúsculo) ou "resposta" (minúsculo)
                string? resp = null;
                if (doc.RootElement.TryGetProperty("Resposta", out var respostaProp))
                    resp = respostaProp.GetString();
                else if (doc.RootElement.TryGetProperty("resposta", out var respostaMinProp))
                    resp = respostaMinProp.GetString();
                else
                    return Json(new { resposta = $"❌ Formato de resposta inválido. JSON recebido: {json}" });

                // Verificar se foi criado um chamado automaticamente
                int? chamadoId = null;
                bool chamadoCriado = false;
                
                if (doc.RootElement.TryGetProperty("ChamadoId", out var chamadoIdProp))
                    chamadoId = chamadoIdProp.GetInt32();
                    
                if (doc.RootElement.TryGetProperty("ChamadoCriado", out var chamadoCriadoProp))
                    chamadoCriado = chamadoCriadoProp.GetBoolean();

                return Json(new 
                { 
                    resposta = resp ?? "Sem resposta",
                    chamadoId = chamadoId,
                    chamadoCriado = chamadoCriado
                });
            }
            catch (Exception ex)
            {
                return Json(new { resposta = $"❌ Erro: {ex.Message}" });
            }
        }

        public class ChatRequest
        {
            public string mensagem { get; set; } = string.Empty;
        }
    }
}
