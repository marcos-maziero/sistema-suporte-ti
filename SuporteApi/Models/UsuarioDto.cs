using System.ComponentModel.DataAnnotations;

namespace SuporteApi.Models
{
    /// <summary>
    /// Dados de retorno do usuário (sem senha).
    /// </summary>
    public class UsuarioDto
    {
        /// <summary>
        /// Identificador único do usuário.
        /// </summary>
        /// <example>1</example>
        public int Id { get; set; }
        /// <summary>
        /// Nome completo do usuário.
        /// </summary>
        /// <example>João Silva</example>
        public string Nome { get; set; } = string.Empty;
        /// <summary>
        /// Email do usuário.
        /// </summary>
        /// <example>joao@pim.local</example>
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// Perfil do usuário.
        /// </summary>
        /// <example>Admin</example>
        public string Role { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
    }
}
