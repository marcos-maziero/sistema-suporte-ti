using SuporteApi.Models;
using SuporteApi.Repositorios;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SuporteApi.Servicos
{
    /// <summary>
    /// Serviço de autenticação com JWT.
    /// </summary>
    public class AuthServico
    {
        private readonly IUsuarioRepositorio _repositorio;
        private readonly IConfiguration _configuration;
        
        public AuthServico(IUsuarioRepositorio repositorio, IConfiguration configuration)
        {
            _repositorio = repositorio;
            _configuration = configuration;
        }

        /// <summary>
        /// Autentica usuário e retorna token JWT.
        /// </summary>
        public async Task<LoginResponse?> LoginAsync(string email, string password)
        {
            var usuario = await _repositorio.ObterPorEmailAsync(email);
            if (usuario == null)
            {
                Console.WriteLine($"❌ LOGIN FALHOU: Usuário '{email}' não encontrado");
                return null;
            }
            
            var passwordHash = HashPassword(password);
            
            Console.WriteLine($"🔐 LOGIN TENTATIVA:");
            Console.WriteLine($"   Email: {email}");
            Console.WriteLine($"   Senha informada: {password}");
            Console.WriteLine($"   Hash gerado: {passwordHash}");
            Console.WriteLine($"   Hash no banco: {usuario.PasswordHash}");
            Console.WriteLine($"   Match: {usuario.PasswordHash == passwordHash}");
            
            if (usuario.PasswordHash != passwordHash)
            {
                Console.WriteLine($"❌ LOGIN FALHOU: Hash não confere");
                return null;
            }
            
            Console.WriteLine($"✅ LOGIN SUCESSO: {usuario.Nome}");
            var token = GerarToken(usuario);
            
            return new LoginResponse
            {
                Token = token,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Role = usuario.Role
            };
        }

        /// <summary>
        /// Gera token JWT para o usuário.
        /// </summary>
        private string GerarToken(Usuario usuario)
        {
            var secretKey = _configuration["JwtSettings:SecretKey"] ?? throw new InvalidOperationException("SecretKey não configurada");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            
            var claims = new[]
            {
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Role, usuario.Role),
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString())
            };
            
            var expirationMinutes = int.Parse(_configuration["JwtSettings:ExpirationMinutes"] ?? "480");
            
            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(expirationMinutes),
                signingCredentials: credentials
            );
            
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        /// Gera hash da senha usando SHA256.
        /// </summary>
        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
