using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SuporteApi.Models;
using SuporteApi.Servicos;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SuporteApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChamadosController : ControllerBase
    {
        private readonly ChamadoServico _servico;
        public ChamadosController(ChamadoServico servico)
        {
            _servico = servico;
        }


    /// <summary>
    /// Lista todos os chamados com filtros opcionais.
    /// Usuários comuns veem apenas seus próprios chamados.
    /// Técnicos e Gestores veem todos os chamados.
    /// </summary>
    [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ChamadoDto>), 200)]
        public async Task<ActionResult<IEnumerable<ChamadoDto>>> Get([FromQuery] string? status, [FromQuery] string? prioridade)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            
            Console.WriteLine($"🔍 GET /api/chamados - Email: {email}, Role: {role}");
            
            // Gestor e Técnico veem todos, Usuário vê apenas os seus
            var emailFiltro = (role == "Gestor" || role == "Tecnico") ? null : email;
            
            Console.WriteLine($"   Filtro aplicado: {(emailFiltro == null ? "TODOS OS CHAMADOS" : $"Apenas email={emailFiltro}")}");
            
            var chamados = await _servico.ObterPorFiltrosAsync(status, prioridade, emailFiltro);
            var dtos = new List<ChamadoDto>();
            foreach (var c in chamados)
            {
                var dto = new ChamadoDto
                {
                    Id = c.Id,
                    Titulo = c.Titulo,
                    Descricao = c.Descricao,
                    Categoria = c.Categoria,
                    Prioridade = c.Prioridade,
                    Status = c.Status,
                    EmailSolicitante = c.EmailSolicitante,
                    CriadoEm = c.CriadoEm,
                    FechadoEm = c.FechadoEm
                };
                dtos.Add(dto);
            }
            return Ok(dtos);
        }


    /// <summary>
    /// Busca um chamado pelo ID.
    /// Usuários comuns só podem ver seus próprios chamados.
    /// </summary>
    [HttpGet("{id}")]
        [ProducesResponseType(typeof(ChamadoDto), 200)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ChamadoDto>> Get(int id)
        {
            var chamado = await _servico.ObterPorIdAsync(id);
            if (chamado == null) return NotFound();
            
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            
            // Usuários comuns só podem ver seus próprios chamados
            if (role == "User" && chamado.EmailSolicitante != email)
            {
                return Forbid(); // 403 Forbidden
            }
            
            var dto = new ChamadoDto
            {
                Id = chamado.Id,
                Titulo = chamado.Titulo,
                Descricao = chamado.Descricao,
                Categoria = chamado.Categoria,
                Prioridade = chamado.Prioridade,
                Status = chamado.Status,
                EmailSolicitante = chamado.EmailSolicitante,
                CriadoEm = chamado.CriadoEm,
                FechadoEm = chamado.FechadoEm
            };
            return Ok(dto);
        }


        /// <summary>
        /// Cria um novo chamado.
        /// </summary>
        /// <param name="request">Dados do chamado (título, descrição, categoria, prioridade)</param>
        /// <returns>Chamado criado</returns>

        [HttpPost]
        [ProducesResponseType(typeof(ChamadoDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ChamadoDto>> Post([FromBody] CriarChamadoRequest request)
        {
            if (string.IsNullOrEmpty(request.Titulo)) return BadRequest("Título é obrigatório");
            if (string.IsNullOrEmpty(request.Descricao)) return BadRequest("Descrição é obrigatória");
            
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "";
            var chamado = await _servico.CriarAsync(request, email);
            var dto = new ChamadoDto
            {
                Id = chamado.Id,
                Titulo = chamado.Titulo,
                Descricao = chamado.Descricao,
                Categoria = chamado.Categoria,
                Prioridade = chamado.Prioridade,
                Status = chamado.Status,
                EmailSolicitante = chamado.EmailSolicitante,
                CriadoEm = chamado.CriadoEm,
                FechadoEm = chamado.FechadoEm
            };
            return CreatedAtAction(nameof(Get), new { id = chamado.Id }, dto);
        }


    /// <summary>
    /// Inicia um chamado (muda status para EmAndamento). Apenas Técnicos e Gestores.
    /// </summary>
    [HttpPost("{id}/iniciar")]
        [Authorize(Roles = "Gestor,Tecnico")]
        [ProducesResponseType(typeof(ChamadoDto), 200)]
        public async Task<ActionResult<ChamadoDto>> Iniciar(int id)
        {
            var chamado = await _servico.IniciarAsync(id);
            if (chamado == null) return NotFound();
            var dto = new ChamadoDto
            {
                Id = chamado.Id,
                Titulo = chamado.Titulo,
                Descricao = chamado.Descricao,
                Categoria = chamado.Categoria,
                Prioridade = chamado.Prioridade,
                Status = chamado.Status,
                EmailSolicitante = chamado.EmailSolicitante,
                CriadoEm = chamado.CriadoEm,
                FechadoEm = chamado.FechadoEm
            };
            return Ok(dto);
        }

    /// <summary>
    /// Resolve um chamado (marca como resolvido). Apenas Técnicos e Gestores.
    /// </summary>
    [HttpPost("{id}/resolver")]
        [Authorize(Roles = "Gestor,Tecnico")]
        [ProducesResponseType(typeof(ChamadoDto), 200)]
        public async Task<ActionResult<ChamadoDto>> Resolver(int id)
        {
            var chamado = await _servico.ResolverAsync(id);
            if (chamado == null) return NotFound();
            var dto = new ChamadoDto
            {
                Id = chamado.Id,
                Titulo = chamado.Titulo,
                Descricao = chamado.Descricao,
                Categoria = chamado.Categoria,
                Prioridade = chamado.Prioridade,
                Status = chamado.Status,
                EmailSolicitante = chamado.EmailSolicitante,
                CriadoEm = chamado.CriadoEm,
                FechadoEm = chamado.FechadoEm
            };
            return Ok(dto);
        }

    /// <summary>
    /// Fecha um chamado. Apenas Gestores.
    /// </summary>
    [HttpPost("{id}/fechar")]
        [Authorize(Roles = "Gestor")]
        [ProducesResponseType(typeof(ChamadoDto), 200)]
        public async Task<ActionResult<ChamadoDto>> Fechar(int id)
        {
            var chamado = await _servico.FecharAsync(id);
            if (chamado == null) return NotFound();
            var dto = new ChamadoDto
            {
                Id = chamado.Id,
                Titulo = chamado.Titulo,
                Descricao = chamado.Descricao,
                Categoria = chamado.Categoria,
                Prioridade = chamado.Prioridade,
                Status = chamado.Status,
                EmailSolicitante = chamado.EmailSolicitante,
                CriadoEm = chamado.CriadoEm,
                FechadoEm = chamado.FechadoEm
            };
            return Ok(dto);
        }

        /// <summary>
        /// Atualiza um chamado existente. Apenas Gestores e Técnicos.
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Gestor,Tecnico")]
        [ProducesResponseType(typeof(ChamadoDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ChamadoDto>> Put(int id, [FromBody] CriarChamadoRequest request)
        {
            var chamadoExistente = await _servico.ObterPorIdAsync(id);
            if (chamadoExistente == null) return NotFound();

            var chamado = await _servico.AtualizarAsync(id, request);
            if (chamado == null) return NotFound();
            
            var dto = new ChamadoDto
            {
                Id = chamado.Id,
                Titulo = chamado.Titulo,
                Descricao = chamado.Descricao,
                Categoria = chamado.Categoria,
                Prioridade = chamado.Prioridade,
                Status = chamado.Status,
                EmailSolicitante = chamado.EmailSolicitante,
                CriadoEm = chamado.CriadoEm,
                FechadoEm = chamado.FechadoEm
            };
            return Ok(dto);
        }

        /// <summary>
        /// Exclui um chamado. Apenas Gestores.
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Gestor")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> Delete(int id)
        {
            var chamado = await _servico.ObterPorIdAsync(id);
            if (chamado == null) return NotFound();

            await _servico.ExcluirAsync(id);
            return NoContent();
        }
    }
}
