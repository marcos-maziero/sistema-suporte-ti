namespace SuporteApi.Models
{
    /// <summary>
    /// Requisição de login.
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// Email do usuário.
        /// </summary>
        /// <example>admin@pim.local</example>
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// Senha do usuário.
        /// </summary>
        /// <example>Admin@123</example>
        public string Password { get; set; } = string.Empty;
    }
}
