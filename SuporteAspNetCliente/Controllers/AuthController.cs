using Microsoft.AspNetCore.Mvc;
using SuporteAspNetCliente.Models;
using SuporteAspNetCliente.Services;
using System.Text.Json;

namespace SuporteAspNetCliente.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApiService _api;

        public AuthController(ApiService api)
        {
            _api = api;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _api.PostAsync("api/auth/login", new
                {
                    email = model.Email,
                    password = model.Password
                });

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<JsonElement>();
                    var token = result.GetProperty("token").GetString();
                    var email = result.GetProperty("email").GetString();
                    var role = result.GetProperty("role").GetString();

                    if (!string.IsNullOrEmpty(token))
                    {
                        HttpContext.Session.SetString("JwtToken", token);
                        HttpContext.Session.SetString("UserEmail", email ?? "");
                        HttpContext.Session.SetString("UserRole", role ?? "");
                        _api.SetToken(token);
                        return RedirectToAction("Dashboard", "Chamados");
                    }
                }
                else
                {
                    // Mensagens amigáveis baseadas no código de status
                    var mensagem = response.StatusCode switch
                    {
                        System.Net.HttpStatusCode.Unauthorized => "❌ Email ou senha incorretos",
                        System.Net.HttpStatusCode.BadRequest => "❌ Dados inválidos. Verifique os campos",
                        System.Net.HttpStatusCode.InternalServerError => "❌ Erro no servidor. Tente novamente mais tarde",
                        _ => "❌ Erro ao fazer login. Tente novamente"
                    };
                    ModelState.AddModelError("", mensagem);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erro ao conectar com a API: {ex.Message}");
            }

            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
