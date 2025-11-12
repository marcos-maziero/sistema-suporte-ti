using Microsoft.AspNetCore.Mvc;
using SuporteAspNetCliente.Models;
using SuporteAspNetCliente.Services;

namespace SuporteAspNetCliente.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly ApiService _api;

        public UsuariosController(ApiService api)
        {
            _api = api;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Gestor")
            {
                TempData["Error"] = "Acesso negado. Apenas gestores podem gerenciar usuários.";
                return RedirectToAction("Index", "Chamados");
            }

            try
            {
                var token = HttpContext.Session.GetString("JwtToken");
                if (!string.IsNullOrEmpty(token))
                {
                    _api.SetToken(token);
                }
                
                var usuarios = await _api.GetAsync<List<UsuarioViewModel>>("api/usuarios");
                return View(usuarios ?? new List<UsuarioViewModel>());
            }
            catch
            {
                TempData["Error"] = "Erro ao carregar usuários";
                return View(new List<UsuarioViewModel>());
            }
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UsuarioCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _api.PostAsync("api/usuarios", model);
                response.EnsureSuccessStatusCode();
                
                TempData["Success"] = "Usuário criado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["Error"] = "Erro ao criar usuário. Verifique se o email já não está cadastrado.";
                return View(model);
            }
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var usuario = await _api.GetAsync<UsuarioViewModel>($"api/usuarios/{id}");
                if (usuario == null)
                {
                    TempData["Error"] = "Usuário não encontrado";
                    return RedirectToAction(nameof(Index));
                }

                return View(usuario);
            }
            catch
            {
                TempData["Error"] = "Erro ao carregar usuário";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UsuarioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _api.PutAsync($"api/usuarios/{id}", model);
                response.EnsureSuccessStatusCode();
                
                TempData["Success"] = "Usuário atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["Error"] = "Erro ao atualizar usuário";
                return View(model);
            }
        }

        // POST: Usuarios/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _api.DeleteAsync($"api/usuarios/{id}");
                response.EnsureSuccessStatusCode();
                
                TempData["Success"] = "Usuário excluído com sucesso!";
            }
            catch
            {
                TempData["Error"] = "Erro ao excluir usuário";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Usuarios/ToggleAtivo/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAtivo(int id, bool ativo)
        {
            try
            {
                var endpoint = ativo ? "desativar" : "ativar";
                var response = await _api.PostAsync<object>($"api/usuarios/{id}/{endpoint}", new { });
                response.EnsureSuccessStatusCode();
                
                TempData["Success"] = $"Usuário {(ativo ? "desativado" : "ativado")} com sucesso!";
            }
            catch
            {
                TempData["Error"] = "Erro ao alterar status do usuário";
            }

            return RedirectToAction(nameof(Index));
        }
    }

    public class UsuarioViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Senha { get; set; }
        public string Role { get; set; } = string.Empty;
        public bool Ativo { get; set; }
        public DateTime CriadoEm { get; set; }
    }

    public class UsuarioCreateViewModel
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
    }
}
