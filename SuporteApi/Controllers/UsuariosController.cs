using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuporteApi.Data;
using SuporteApi.Models;
using System.Security.Cryptography;
using System.Text;

namespace SuporteApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Gestor")]
    public class UsuariosController : ControllerBase
    {
        private readonly SuporteContext _context;

        public UsuariosController(SuporteContext context)
        {
            _context = context;
        }

        // GET: api/Usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUsuarios()
        {
            var usuarios = await _context.Usuarios
                .Select(u => new
                {
                    u.Id,
                    u.Nome,
                    u.Email,
                    u.Role,
                    u.Ativo,
                    u.CriadoEm
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        // GET: api/Usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.Nome,
                    u.Email,
                    u.Role,
                    u.Ativo,
                    u.CriadoEm
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
            {
                return NotFound(new { message = "Usuário não encontrado" });
            }

            return Ok(usuario);
        }

        // POST: api/Usuarios
        [HttpPost]
        public async Task<ActionResult<Usuario>> PostUsuario(UsuarioCreateDto dto)
        {
            Console.WriteLine($"🔹 CRIAR USUÁRIO:");
            Console.WriteLine($"   Nome: {dto.Nome}");
            Console.WriteLine($"   Email: {dto.Email}");
            Console.WriteLine($"   Senha recebida: {dto.Senha}");
            Console.WriteLine($"   Role: {dto.Role}");
            
            // Verificar se email já existe
            if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
            {
                Console.WriteLine($"   ❌ Email já cadastrado");
                return BadRequest(new { message = "Email já cadastrado" });
            }

            var passwordHash = HashPassword(dto.Senha);
            Console.WriteLine($"   Hash gerado: {passwordHash}");

            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = dto.Role ?? "User",
                Ativo = true,
                CriadoEm = DateTime.Now
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            
            Console.WriteLine($"   ✅ Usuário criado com ID {usuario.Id}");

            return CreatedAtAction(nameof(GetUsuario), new { id = usuario.Id }, new
            {
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                usuario.Role,
                usuario.Ativo
            });
        }

        // PUT: api/Usuarios/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(int id, UsuarioUpdateDto dto)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound(new { message = "Usuário não encontrado" });
            }

            // Verificar se email já existe em outro usuário
            if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email && u.Id != id))
            {
                return BadRequest(new { message = "Email já cadastrado" });
            }

            usuario.Nome = dto.Nome;
            usuario.Email = dto.Email;
            usuario.Role = dto.Role;
            usuario.Ativo = dto.Ativo;

            // Atualizar senha se fornecida
            if (!string.IsNullOrEmpty(dto.Senha))
            {
                usuario.PasswordHash = HashPassword(dto.Senha);
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuário atualizado com sucesso" });
        }

        // DELETE: api/Usuarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound(new { message = "Usuário não encontrado" });
            }

            // Não permitir excluir o próprio usuário
            var userEmail = User.Identity?.Name;
            if (usuario.Email == userEmail)
            {
                return BadRequest(new { message = "Não é possível excluir o próprio usuário" });
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuário excluído com sucesso" });
        }

        // POST: api/Usuarios/5/ativar
        [HttpPost("{id}/ativar")]
        public async Task<IActionResult> AtivarUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound(new { message = "Usuário não encontrado" });
            }

            usuario.Ativo = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuário ativado com sucesso" });
        }

        // POST: api/Usuarios/5/desativar
        [HttpPost("{id}/desativar")]
        public async Task<IActionResult> DesativarUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound(new { message = "Usuário não encontrado" });
            }

            // Não permitir desativar o próprio usuário
            var userEmail = User.Identity?.Name;
            if (usuario.Email == userEmail)
            {
                return BadRequest(new { message = "Não é possível desativar o próprio usuário" });
            }

            usuario.Ativo = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuário desativado com sucesso" });
        }

        private string HashPassword(string senha)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(senha));
            return Convert.ToBase64String(bytes);
        }
    }

    public class UsuarioCreateDto
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string? Role { get; set; }
    }

    public class UsuarioUpdateDto
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Senha { get; set; }
        public string Role { get; set; } = string.Empty;
        public bool Ativo { get; set; }
    }
}
