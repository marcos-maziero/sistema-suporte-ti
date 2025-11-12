using Microsoft.AspNetCore.Mvc;
using SuporteApi.Models;
using SuporteApi.Servicos;

namespace SuporteApi.Controllers
{
    /// <summary>
    /// Controller de autenticação.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthServico _servico;
        
        public AuthController(AuthServico servico)
        {
            _servico = servico;
        }

        /// <summary>
        /// Realiza login e retorna token JWT.
        /// </summary>
        /// <param name="request">Credenciais de login</param>
        /// <returns>Token JWT e dados do usuário</returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponse), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest("Email e senha são obrigatórios");
            }
            
            var response = await _servico.LoginAsync(request.Email, request.Password);
            
            if (response == null)
            {
                return Unauthorized("Email ou senha inválidos");
            }
            
            return Ok(response);
        }
    }
}
