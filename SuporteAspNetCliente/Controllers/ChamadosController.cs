using Microsoft.AspNetCore.Mvc;
using SuporteAspNetCliente.Models;
using SuporteAspNetCliente.Services;

namespace SuporteAspNetCliente.Controllers
{
    public class ChamadosController : Controller
    {
        private readonly ApiService _api;

        public ChamadosController(ApiService api)
        {
            _api = api;
        }

        private bool CheckAuth()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return false;
            }
            _api.SetToken(token);
            return true;
        }

        public async Task<IActionResult> Dashboard()
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");

            var chamados = await _api.GetAsync<List<ChamadoViewModel>>("api/chamados") ?? new List<ChamadoViewModel>();
            
            ViewBag.TotalChamados = chamados.Count;
            ViewBag.ChamadosAbertos = chamados.Count(c => c.Status == "Aberto");
            ViewBag.ChamadosEmAndamento = chamados.Count(c => c.Status == "EmAndamento" || c.Status == "Em Andamento");
            ViewBag.ChamadosResolvidos = chamados.Count(c => c.Status == "Resolvido");
            ViewBag.ChamadosFechados = chamados.Count(c => c.Status == "Fechado");
            
            // Distribuição por categoria
            ViewBag.Hardware = chamados.Count(c => c.Categoria == "Hardware");
            ViewBag.Software = chamados.Count(c => c.Categoria == "Software");
            ViewBag.Rede = chamados.Count(c => c.Categoria == "Rede");
            ViewBag.Outro = chamados.Count(c => c.Categoria == "Outro");
            
            // Dados para gráficos (minúsculas para JavaScript)
            ViewBag.DadosStatus = new[]
            {
                new { label = "Aberto", value = ViewBag.ChamadosAbertos },
                new { label = "Em Andamento", value = ViewBag.ChamadosEmAndamento },
                new { label = "Resolvido", value = ViewBag.ChamadosResolvidos },
                new { label = "Fechado", value = ViewBag.ChamadosFechados }
            };
            
            ViewBag.DadosCategoria = new[]
            {
                new { label = "Hardware", value = ViewBag.Hardware },
                new { label = "Software", value = ViewBag.Software },
                new { label = "Rede", value = ViewBag.Rede },
                new { label = "Outro", value = ViewBag.Outro }
            };
            
            // Prioridades
            var alta = chamados.Count(c => c.Prioridade == "Alta");
            var media = chamados.Count(c => c.Prioridade == "Media" || c.Prioridade == "Média");
            var baixa = chamados.Count(c => c.Prioridade == "Baixa");
            
            ViewBag.DadosPrioridade = new[]
            {
                new { label = "Alta", value = alta },
                new { label = "Média", value = media },
                new { label = "Baixa", value = baixa }
            };
            
            return View(chamados);
        }

        public async Task<IActionResult> Index()
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");

            var chamados = await _api.GetAsync<List<ChamadoViewModel>>("api/chamados");
            return View(chamados ?? new List<ChamadoViewModel>());
        }

        public async Task<IActionResult> Details(int id)
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");

            var chamado = await _api.GetAsync<ChamadoViewModel>($"api/chamados/{id}");
            if (chamado == null) return NotFound();

            var comentarios = await _api.GetAsync<List<ComentarioViewModel>>($"api/comentarios/chamado/{id}");
            ViewBag.Comentarios = comentarios ?? new List<ComentarioViewModel>();

            return View(chamado);
        }

        public IActionResult Create()
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ChamadoViewModel model)
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");

            var resp = await _api.PostAsync("api/chamados", new
            {
                titulo = model.Titulo,
                descricao = model.Descricao,
                categoria = model.Categoria,
                prioridade = model.Prioridade
            });

            if (resp.IsSuccessStatusCode) return RedirectToAction("Index");
            ModelState.AddModelError("", "Erro ao criar chamado");
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");

            var chamado = await _api.GetAsync<ChamadoViewModel>($"api/chamados/{id}");
            if (chamado == null) return NotFound();
            return View(chamado);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ChamadoViewModel model)
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");

            var resp = await _api.PutAsync($"api/chamados/{id}", new
            {
                titulo = model.Titulo,
                descricao = model.Descricao,
                categoria = model.Categoria,
                prioridade = model.Prioridade,
                status = model.Status
            });

            if (resp.IsSuccessStatusCode) return RedirectToAction("Index");
            ModelState.AddModelError("", "Erro ao editar chamado");
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");

            var chamado = await _api.GetAsync<ChamadoViewModel>($"api/chamados/{id}");
            if (chamado == null) return NotFound();
            return View(chamado);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");

            var resp = await _api.DeleteAsync($"api/chamados/{id}");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Iniciar(int id)
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");

            var resp = await _api.PostAsync($"api/chamados/{id}/iniciar", new { });
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        public async Task<IActionResult> Resolver(int id)
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");

            var resp = await _api.PostAsync($"api/chamados/{id}/resolver", new { });
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        public async Task<IActionResult> Fechar(int id)
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");

            var resp = await _api.PostAsync($"api/chamados/{id}/fechar", new { });
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        public async Task<IActionResult> AdicionarComentario(int chamadoId, string mensagem)
        {
            if (!CheckAuth()) return RedirectToAction("Login", "Auth");

            var resp = await _api.PostAsync("api/comentarios", new
            {
                chamadoId,
                mensagem
            });

            return RedirectToAction("Details", new { id = chamadoId });
        }
    }
}
