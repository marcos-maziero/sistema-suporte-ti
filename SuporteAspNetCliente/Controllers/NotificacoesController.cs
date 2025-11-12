using Microsoft.AspNetCore.Mvc;
using SuporteAspNetCliente.Services;

namespace SuporteAspNetCliente.Controllers
{
    public class NotificacoesController : Controller
    {
        private readonly NotificacaoService _notificacaoService;

        public NotificacoesController()
        {
            _notificacaoService = NotificacaoService.Instance;
        }

        // GET: Notificacoes
        public IActionResult Index()
        {
            var notificacoes = _notificacaoService.ObterTodas();
            ViewBag.NaoLidas = _notificacaoService.ContarNaoLidas();
            return View(notificacoes);
        }

        // GET: API para obter contador de não lidas (AJAX)
        [HttpGet]
        public IActionResult GetCount()
        {
            var count = _notificacaoService.ContarNaoLidas();
            return Json(new { count });
        }

        // POST: Marcar como lida
        [HttpPost]
        public IActionResult MarcarLida(int id)
        {
            _notificacaoService.MarcarComoLida(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: Marcar todas como lidas
        [HttpPost]
        public IActionResult MarcarTodasLidas()
        {
            _notificacaoService.MarcarTodasComoLidas();
            return RedirectToAction(nameof(Index));
        }

        // POST: Limpar todas
        [HttpPost]
        public IActionResult Limpar()
        {
            _notificacaoService.Limpar();
            return RedirectToAction(nameof(Index));
        }
    }
}
