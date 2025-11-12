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
    [Route("api/comentarios")]
    [Authorize]
    public class ComentariosAlternativoController : ControllerBase
    {
        private readonly ComentarioServico _servico;
        private readonly ChamadoServico _chamadoServico;
        
        public ComentariosAlternativoController(ComentarioServico servico, ChamadoServico chamadoServico)
        {
            _servico = servico;
            _chamadoServico = chamadoServico;
        }

        /// <summary>
        /// Lista todos os comentários de um chamado (rota alternativa).
        /// </summary>
        [HttpGet("chamado/{chamadoId}")]
        [ProducesResponseType(typeof(IEnumerable<ComentarioDto>), 200)]
        public async Task<ActionResult<IEnumerable<ComentarioDto>>> GetPorChamado(int chamadoId)
        {
            var chamado = await _chamadoServico.ObterPorIdAsync(chamadoId);
            if (chamado == null) return NotFound("Chamado não encontrado");
            
            var comentarios = await _servico.ObterPorChamadoAsync(chamadoId);
            var dtos = new List<ComentarioDto>();
            foreach (var c in comentarios)
            {
                var dto = new ComentarioDto
                {
                    Id = c.Id,
                    ChamadoId = c.ChamadoId,
                    EmailAutor = c.EmailAutor,
                    Mensagem = c.Mensagem,
                    CriadoEm = c.CriadoEm
                };
                dtos.Add(dto);
            }
            return Ok(dtos);
        }

        /// <summary>
        /// Adiciona um comentário a um chamado (rota alternativa).
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ComentarioDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ComentarioDto>> Post([FromBody] CriarComentarioRequest request)
        {
            if (string.IsNullOrEmpty(request.Mensagem)) return BadRequest("Mensagem é obrigatória");
            if (request.ChamadoId <= 0) return BadRequest("ChamadoId é obrigatório");
            
            var chamado = await _chamadoServico.ObterPorIdAsync(request.ChamadoId);
            if (chamado == null) return NotFound("Chamado não encontrado");
            
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "";
            var comentario = await _servico.AdicionarAsync(request.ChamadoId, email, request.Mensagem);
            var dto = new ComentarioDto
            {
                Id = comentario.Id,
                ChamadoId = comentario.ChamadoId,
                EmailAutor = comentario.EmailAutor,
                Mensagem = comentario.Mensagem,
                CriadoEm = comentario.CriadoEm
            };
            return CreatedAtAction(nameof(GetPorChamado), new { chamadoId = comentario.ChamadoId }, dto);
        }
    }
}
