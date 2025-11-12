using Microsoft.AspNetCore.Mvc;
using SuporteAspNetCliente.Models;
using SuporteAspNetCliente.Services;

namespace SuporteAspNetCliente.Controllers
{
    public class RelatoriosController : Controller
    {
        private readonly ApiService _api;
        private readonly ExportService _exportService;

        public RelatoriosController(ApiService api, ExportService exportService)
        {
            _api = api;
            _exportService = exportService;
        }

        public async Task<IActionResult> Index(DateTime? dataInicio, DateTime? dataFim, string? tipo)
        {
            // Verificar se é Gestor
            var role = HttpContext.Session.GetString("UserRole") ?? "";
            if (role != "Gestor")
            {
                TempData["Error"] = "Acesso negado. Apenas gestores podem acessar relatórios.";
                return RedirectToAction("Dashboard", "Chamados");
            }
            
            try
            {
                var chamados = await _api.GetAsync<List<Chamado>>("api/chamados");
                var lista = chamados ?? new List<Chamado>();

                // Filtrar por data se fornecido
                if (dataInicio.HasValue)
                    lista = lista.Where(c => c.CriadoEm >= dataInicio.Value).ToList();
                
                if (dataFim.HasValue)
                    lista = lista.Where(c => c.CriadoEm <= dataFim.Value.AddDays(1)).ToList();

                // Estatísticas
                ViewBag.TotalChamados = lista.Count;
                var resolvidos = lista.Count(c => c.Status == "Resolvido" || c.Status == "Fechado");
                ViewBag.TaxaResolucao = lista.Count > 0 ? (resolvidos * 100.0 / lista.Count) : 0;
                ViewBag.TempoMedio = lista.Any() ? lista.Average(c => (DateTime.Now - c.CriadoEm).TotalHours) : 0;
                ViewBag.TotalUsuarios = lista.Select(c => c.EmailSolicitante).Distinct().Count();

                // Dados para gráficos
                var statusAgrupado = lista.GroupBy(c => c.Status ?? "Sem Status").ToList();
                ViewBag.DadosStatus = statusAgrupado
                    .Select(g => new { label = g.Key, value = g.Count() })
                    .OrderByDescending(x => x.value)
                    .ToList();

                var categoriaAgrupada = lista.GroupBy(c => c.Categoria ?? "Sem Categoria").ToList();
                ViewBag.DadosCategoria = categoriaAgrupada
                    .Select(g => new { label = g.Key, value = g.Count() })
                    .OrderByDescending(x => x.value)
                    .ToList();

                var prioridadeAgrupada = lista.GroupBy(c => c.Prioridade ?? "Sem Prioridade").ToList();
                ViewBag.DadosPrioridade = prioridadeAgrupada
                    .Select(g => new { label = g.Key, value = g.Count() })
                    .OrderByDescending(x => x.value)
                    .ToList();

                // Dados da tabela conforme tipo
                object dadosTabela = tipo switch
                {
                    "categoria" => categoriaAgrupada
                        .Select(g => new { Categoria = g.Key, Quantidade = g.Count() })
                        .OrderByDescending(x => x.Quantidade).ToList(),
                    
                    "prioridade" => prioridadeAgrupada
                        .Select(g => new { Prioridade = g.Key, Quantidade = g.Count() })
                        .OrderByDescending(x => x.Quantidade).ToList(),
                    
                    "tempo" => lista.Where(c => c.Status == "Resolvido" || c.Status == "Fechado")
                        .Select(c => new { 
                            Id = c.Id, 
                            Titulo = c.Titulo ?? "Sem título",
                            TempoResolucao = $"{(DateTime.Now - c.CriadoEm).TotalHours:F1}h"
                        }).ToList(),
                    
                    _ => lista.Select(c => new {
                        c.Id,
                        Titulo = c.Titulo ?? "Sem título",
                        Categoria = c.Categoria ?? "Sem Categoria",
                        Prioridade = c.Prioridade ?? "Sem Prioridade",
                        Status = c.Status ?? "Sem Status",
                        EmailSolicitante = c.EmailSolicitante ?? "Sem Email",
                        CriadoEm = c.CriadoEm.ToString("dd/MM/yyyy HH:mm")
                    }).ToList()
                };

                ViewBag.DadosTabela = dadosTabela;
                ViewBag.TipoRelatorio = tipo ?? "completo";
                ViewBag.DataInicio = dataInicio?.ToString("yyyy-MM-dd");
                ViewBag.DataFim = dataFim?.ToString("yyyy-MM-dd");

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Erro = $"Erro ao carregar relatórios: {ex.Message}";
                ViewBag.TotalChamados = 0;
                ViewBag.TaxaResolucao = 0;
                ViewBag.TempoMedio = 0;
                ViewBag.TotalUsuarios = 0;
                ViewBag.DadosStatus = new List<object>();
                ViewBag.DadosCategoria = new List<object>();
                ViewBag.DadosPrioridade = new List<object>();
                ViewBag.DadosTabela = new List<object>();
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> ExportarExcel(DateTime? dataInicio, DateTime? dataFim)
        {
            try
            {
                var chamados = await _api.GetAsync<List<Chamado>>("api/chamados");
                var lista = chamados ?? new List<Chamado>();

                // Filtrar por data se fornecido
                if (dataInicio.HasValue)
                    lista = lista.Where(c => c.CriadoEm >= dataInicio.Value).ToList();
                
                if (dataFim.HasValue)
                    lista = lista.Where(c => c.CriadoEm <= dataFim.Value.AddDays(1)).ToList();

                var excel = _exportService.GerarExcel(lista);
                var fileName = $"Relatorio_Chamados_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                
                return File(excel, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Erro ao gerar Excel: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ExportarPdf(DateTime? dataInicio, DateTime? dataFim)
        {
            try
            {
                var chamados = await _api.GetAsync<List<Chamado>>("api/chamados");
                var lista = chamados ?? new List<Chamado>();

                // Filtrar por data se fornecido
                if (dataInicio.HasValue)
                    lista = lista.Where(c => c.CriadoEm >= dataInicio.Value).ToList();
                
                if (dataFim.HasValue)
                    lista = lista.Where(c => c.CriadoEm <= dataFim.Value.AddDays(1)).ToList();

                var pdf = _exportService.GerarPDF(lista);
                var fileName = $"Relatorio_Chamados_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                
                return File(pdf, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Erro ao gerar PDF: {ex.Message}" });
            }
        }
    }
}

