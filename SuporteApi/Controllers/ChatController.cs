using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using System.Security.Claims;
using SuporteApi.Servicos;
using SuporteApi.Models;

namespace SuporteApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _config;
    private readonly ChamadoServico _chamadoServico;

    public ChatController(IHttpClientFactory factory, IConfiguration config, ChamadoServico chamadoServico)
    {
        _factory = factory;
        _config = config;
        _chamadoServico = chamadoServico;
    }

    public class ChatRequest 
    { 
        public string Mensagem { get; set; } = string.Empty; 
        public string? EmailUsuario { get; set; }
    }
    
    public class ChatResponse 
    { 
        public string Resposta { get; set; } = string.Empty;
        public int? ChamadoId { get; set; }
        public bool ChamadoCriado { get; set; } = false;
    }

    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok(new { mensagem = "ChatController está funcionando!", timestamp = DateTime.Now });
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ChatRequest req)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(req?.Mensagem))
                return BadRequest(new { erro = "Mensagem não pode ser vazia" });

            var apiKey = _config["OpenAi:ApiKey"] ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            if (string.IsNullOrEmpty(apiKey)) 
                return Ok(new ChatResponse { Resposta = "❌ Chatbot não configurado. Por favor, configure uma chave válida da OpenAI no appsettings.json." });

            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            client.Timeout = TimeSpan.FromSeconds(30);

            // Usar modelo gpt-4o-mini (GPT-4.1 mini) conforme requisitado
            var systemPrompt = @"Você é um Assistente Técnico de TI especializado em suporte profissional.

🎯 SUAS FUNÇÕES:
- Responder questões sobre TI, programação, infraestrutura, redes, segurança e tecnologia
- Fornecer soluções práticas e objetivas para problemas técnicos
- Explicar conceitos de forma clara e profissional
- **VOCÊ PODE e DEVE abrir chamados automaticamente** quando o usuário relatar um problema ou solicitar explicitamente

📋 FORMATO DAS RESPOSTAS:
- Use linguagem técnica mas acessível
- Organize respostas longas com tópicos numerados ou bullet points
- Destaque termos importantes
- Seja direto e objetivo
- **SEMPRE que detectar um problema técnico, confirme que o chamado foi aberto**

🎫 ABERTURA DE CHAMADOS - REGRAS IMPORTANTES:
- **SEMPRE que o usuário mencionar qualquer problema técnico**: Abra o chamado automaticamente
- Se o usuário perguntar ""pode abrir um chamado?"" → Responda que SIM e que já está sendo processado
- Se o usuário relatar problema com Windows, senha, impressora, rede, etc. → Abra o chamado IMEDIATAMENTE
- **NÃO peça mais informações antes de abrir o chamado - ABRA PRIMEIRO**
- Após abrir, você pode sugerir soluções adicionais se desejar
- **NUNCA diga que não pode abrir chamados - VOCÊ SEMPRE PODE!**

⚠️ RESTRIÇÕES:
- Responda APENAS questões relacionadas a tecnologia e TI
- Se a pergunta não for sobre TI, informe educadamente que você é especializado apenas em tecnologia

💼 TOM: Profissional, prestativo e técnico.";

            var body = new
            {
                model = "gpt-4o-mini",
                messages = new[] 
                { 
                    new { role = "system", content = systemPrompt }, 
                    new { role = "user", content = req.Mensagem } 
                },
                max_tokens = 1200,
                temperature = 0.7
            };

            var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            var resp = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);
            
            if (!resp.IsSuccessStatusCode)
            {
                var txt = await resp.Content.ReadAsStringAsync();
                // Retornar mensagem amigável em caso de erro
                return Ok(new ChatResponse 
                { 
                    Resposta = $"❌ Erro ao conectar com o serviço de IA (Código: {(int)resp.StatusCode}). Possíveis causas:\n\n" +
                              "1. Chave API inválida ou expirada\n" +
                              "2. Limite de uso excedido\n" +
                              "3. Problema de conectividade\n\n" +
                              "Por favor, verifique a configuração da chave OpenAI no servidor." 
                });
            }

            var respContent = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(respContent);
            var answer = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

            // 🚨 DETECÇÃO INTELIGENTE DE PROBLEMAS
            var emailUsuario = User.FindFirst(ClaimTypes.Email)?.Value ?? req.EmailUsuario ?? "usuario@sistema.com";
            var problemDetected = await DetectarProblemaComIA(req.Mensagem, client, apiKey);
            
            int? chamadoId = null;
            bool chamadoCriado = false;

            if (problemDetected.IsProblema)
            {
                try
                {
                    // Criar chamado automaticamente
                    var chamadoRequest = new CriarChamadoRequest
                    {
                        Titulo = problemDetected.Titulo,
                        Descricao = $"📱 **Chamado aberto automaticamente via Chat IA**\n\n" +
                                   $"💬 **Solicitação do usuário:**\n{req.Mensagem}\n\n" +
                                   $"🤖 **Análise da IA:**\n{problemDetected.Descricao}\n\n" +
                                   $"📋 **Categoria:** {problemDetected.Categoria}\n" +
                                   $"⚡ **Prioridade:** {problemDetected.Prioridade}",
                        Categoria = problemDetected.Categoria,
                        Prioridade = problemDetected.Prioridade
                    };

                    var chamado = await _chamadoServico.CriarAsync(chamadoRequest, emailUsuario);
                    chamadoId = chamado.Id;
                    chamadoCriado = true;

                    // Adicionar informação do chamado na resposta
                    answer = $"🎫 **CHAMADO CRIADO AUTOMATICAMENTE!**\n\n" +
                            $"**Número do Chamado:** #{chamadoId}\n" +
                            $"**Título:** {problemDetected.Titulo}\n" +
                            $"**Categoria:** {problemDetected.Categoria}\n" +
                            $"**Prioridade:** {problemDetected.Prioridade}\n" +
                            $"**Status:** Aberto\n\n" +
                            $"---\n\n" +
                            $"{answer}\n\n" +
                            $"---\n\n" +
                            $"✅ Seu problema foi registrado e nossa equipe será notificada. " +
                            $"Você pode acompanhar o andamento do chamado #{chamadoId} na área de chamados.";
                }
                catch (Exception exChamado)
                {
                    // Se falhar ao criar chamado, apenas logar mas retornar a resposta normal
                    Console.WriteLine($"Erro ao criar chamado automaticamente: {exChamado.Message}");
                }
            }

            return Ok(new ChatResponse 
            { 
                Resposta = answer ?? string.Empty,
                ChamadoId = chamadoId,
                ChamadoCriado = chamadoCriado
            });
        }
        catch (HttpRequestException ex)
        {
            return Ok(new ChatResponse 
            { 
                Resposta = $"❌ Erro de conectividade: {ex.Message}\n\nVerifique sua conexão com a internet e tente novamente." 
            });
        }
        catch (Exception ex)
        {
            return Ok(new ChatResponse 
            { 
                Resposta = $"❌ Erro interno: {ex.Message}\n\nPor favor, contate o administrador do sistema." 
            });
        }
    }

    // 🧠 MÉTODO DE DETECÇÃO INTELIGENTE DE PROBLEMAS
    private (bool IsProblema, string Titulo, string Descricao, string Categoria, string Prioridade) DetectarProblema(string mensagem)
    {
        var msgLower = mensagem.ToLower();

        // Palavras-chave que indicam SOLICITAÇÃO EXPLÍCITA de abertura de chamado
        var palavrasSolicitacao = new[] 
        { 
            "abrir chamado", "criar chamado", "registrar chamado", "abra um chamado",
            "pode abrir", "quero abrir", "preciso abrir", "abre um chamado",
            "registre um chamado", "crie um chamado", "abrir ticket"
        };

        var solicitouChamado = palavrasSolicitacao.Any(p => msgLower.Contains(p));

        // Palavras-chave que indicam problemas
        var palavrasProblema = new[] 
        { 
            "erro", "problema", "não funciona", "não abre", "travou", "travando", 
            "lento", "lentidão", "caiu", "falhou", "bug", "defeito", "crash",
            "tela azul", "bsod", "reiniciando", "desligando", "congelou",
            "não consigo", "não está", "parou", "quebrou", "corrompeu",
            "ajuda", "socorro", "urgente"
        };

        var contemProblema = palavrasProblema.Any(p => msgLower.Contains(p));
        
        // Se solicitou chamado OU tem problema, criar chamado
        if (!solicitouChamado && !contemProblema)
            return (false, "", "", "", "");

        // Determinar categoria baseada em palavras-chave
        string categoria = "Outros";
        string prioridade = "Média";
        string titulo = "Chamado aberto via Chat";

        // HARDWARE
        if (msgLower.Contains("tela azul") || msgLower.Contains("bsod") || 
            msgLower.Contains("reiniciando") || msgLower.Contains("desligando") ||
            msgLower.Contains("memória") || msgLower.Contains("hd") || msgLower.Contains("ssd") ||
            msgLower.Contains("disco") || msgLower.Contains("hardware"))
        {
            categoria = "Hardware";
            prioridade = "Alta";
            titulo = "Problema de Hardware";
        }
        // SOFTWARE
        else if (msgLower.Contains("aplicativo") || msgLower.Contains("programa") || 
                 msgLower.Contains("software") || msgLower.Contains("instalação") ||
                 msgLower.Contains("não abre") || msgLower.Contains("não inicia") ||
                 msgLower.Contains("sistema") || msgLower.Contains("windows") || msgLower.Contains("linux"))
        {
            categoria = "Software";
            prioridade = "Média";
            titulo = "Problema com Software";
        }
        // REDE
        else if (msgLower.Contains("internet") || msgLower.Contains("rede") || 
                 msgLower.Contains("conexão") || msgLower.Contains("wifi") ||
                 msgLower.Contains("ip") || msgLower.Contains("dns") || msgLower.Contains("conectividade"))
        {
            categoria = "Rede";
            prioridade = "Alta";
            titulo = "Problema de Rede/Conectividade";
        }
        // EMAIL
        else if (msgLower.Contains("email") || msgLower.Contains("e-mail") || 
                 msgLower.Contains("outlook") || msgLower.Contains("correio"))
        {
            categoria = "Email";
            prioridade = "Média";
            titulo = "Problema com Email";
        }
        // SEGURANÇA
        else if (msgLower.Contains("vírus") || msgLower.Contains("malware") || 
                 msgLower.Contains("hackeado") || msgLower.Contains("senha") ||
                 msgLower.Contains("bloqueado") || msgLower.Contains("acesso negado") ||
                 msgLower.Contains("segurança"))
        {
            categoria = "Acesso";
            prioridade = "Crítica";
            titulo = "Problema de Segurança/Acesso";
        }
        // IMPRESSORA
        else if (msgLower.Contains("impressora") || msgLower.Contains("imprimir") || 
                 msgLower.Contains("scanner") || msgLower.Contains("papel"))
        {
            categoria = "Impressora";
            prioridade = "Baixa";
            titulo = "Problema com Impressora";
        }
        // Se solicitou explicitamente mas não detectou categoria, usar genérica
        else if (solicitouChamado)
        {
            categoria = "Sistema";
            prioridade = "Média";
            titulo = "Solicitação de Suporte via Chat";
        }

        // Ajustar prioridade baseada em palavras de urgência
        if (msgLower.Contains("urgente") || msgLower.Contains("crítico") || 
            msgLower.Contains("parou tudo") || msgLower.Contains("não consigo trabalhar") ||
            msgLower.Contains("emergência"))
        {
            prioridade = "Urgente";
        }

        var descricao = solicitouChamado 
            ? $"Chamado solicitado pelo usuário via Chat IA. Categoria: {categoria}." 
            : $"Problema detectado automaticamente. Categoria: {categoria}.";

        return (true, titulo, descricao, categoria, prioridade);
    }

    // 🤖 NOVO MÉTODO: Usar IA para extrair informações específicas do chamado
    private async Task<(bool IsProblema, string Titulo, string Descricao, string Categoria, string Prioridade)> 
        DetectarProblemaComIA(string mensagem, HttpClient client, string apiKey)
    {
        var msgLower = mensagem.ToLower();

        // Palavras-chave que indicam SOLICITAÇÃO de abertura de chamado
        var palavrasSolicitacao = new[] 
        { 
            "abrir chamado", "criar chamado", "registrar chamado", "abra um chamado",
            "pode abrir", "quero abrir", "preciso abrir", "abre um chamado",
            "registre um chamado", "crie um chamado", "abrir ticket",
            "poderia abrir", "gostaria de abrir", "precisa abrir"
        };

        var palavrasProblema = new[] 
        { 
            "erro", "problema", "não funciona", "não abre", "travou", "travando", 
            "lento", "lentidão", "caiu", "falhou", "bug", "defeito", "crash",
            "tela azul", "bsod", "reiniciando", "desligando", "congelou",
            "não consigo", "não está", "parou", "quebrou", "corrompeu",
            "ajuda", "socorro", "urgente", "ativar", "preciso", "quero",
            "desativad", "inativo", "expirou", "expirad", "não ativa", "sem ativa",
            "chave", "licença", "windows", "senha", "bloqueado", "acesso"
        };

        var solicitouChamado = palavrasSolicitacao.Any(p => msgLower.Contains(p));
        var contemProblema = palavrasProblema.Any(p => msgLower.Contains(p));
        
        if (!solicitouChamado && !contemProblema)
            return (false, "", "", "", "");

        try
        {
            // Prompt especializado para extrair informações do chamado
            var extractionPrompt = $@"Analise esta mensagem de um usuário solicitando suporte técnico e extraia as seguintes informações em formato JSON:

MENSAGEM DO USUÁRIO:
""{mensagem}""

RESPONDA APENAS COM JSON neste formato exato:
{{
  ""titulo"": ""[Título resumido do problema em até 10 palavras]"",
  ""descricao"": ""[Descrição detalhada do problema, incluindo todos os detalhes mencionados]"",
  ""categoria"": ""[Hardware, Software, Rede, Email, Acesso, Impressora ou Sistema]"",
  ""prioridade"": ""[Baixa, Média, Alta ou Crítica]""
}}

REGRAS:
- Titulo: Seja específico e inclua o problema principal
- Descricao: Detalhe o problema mencionado pelo usuário, mantendo contexto
- Categoria: Escolha a mais apropriada baseada no problema
- Prioridade: 
  * Crítica = sistema parado, dados em risco, segurança
  * Alta = impede trabalho, muitos usuários afetados
  * Média = dificulta trabalho, poucos usuários
  * Baixa = não urgente, melhoria

Exemplo:
Mensagem: ""Preciso ativar a chave do Windows, está aparecendo que expirou""
Resposta:
{{
  ""titulo"": ""Ativar chave de licença do Windows"",
  ""descricao"": ""Usuário reporta que a licença do Windows está expirada e precisa ser reativada. Sistema solicitando ativação da chave."",
  ""categoria"": ""Sistema"",
  ""prioridade"": ""Média""
}}";

            var extractBody = new
            {
                model = "gpt-4o-mini",
                messages = new[] 
                { 
                    new { role = "system", content = "Você é um especialista em análise de chamados de TI. Responda APENAS com JSON válido." },
                    new { role = "user", content = extractionPrompt }
                },
                max_tokens = 300,
                temperature = 0.3
            };

            var extractContent = new StringContent(
                JsonSerializer.Serialize(extractBody), 
                Encoding.UTF8, 
                "application/json"
            );

            var extractResp = await client.PostAsync("https://api.openai.com/v1/chat/completions", extractContent);
            
            if (extractResp.IsSuccessStatusCode)
            {
                var extractRespContent = await extractResp.Content.ReadAsStringAsync();
                using var extractDoc = JsonDocument.Parse(extractRespContent);
                var jsonResponse = extractDoc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                // Limpar o JSON (remover markdown se houver)
                var cleanJson = jsonResponse?
                    .Replace("```json", "")
                    .Replace("```", "")
                    .Trim();

                if (!string.IsNullOrEmpty(cleanJson))
                {
                    using var chamadoDoc = JsonDocument.Parse(cleanJson);
                    var root = chamadoDoc.RootElement;

                    var titulo = root.GetProperty("titulo").GetString() ?? "Suporte Técnico";
                    var descricao = root.GetProperty("descricao").GetString() ?? mensagem;
                    var categoria = root.GetProperty("categoria").GetString() ?? "Sistema";
                    var prioridade = root.GetProperty("prioridade").GetString() ?? "Média";

                    return (true, titulo, descricao, categoria, prioridade);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Erro ao extrair com IA: {ex.Message}. Usando detecção padrão.");
        }

        // Fallback: usar detecção básica se a IA falhar
        return DetectarProblema(mensagem);
    }
}
