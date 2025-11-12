namespace SuporteApi.Models
{
    /// <summary>
    /// Requisição para criar comentário.
    /// </summary>
    public class CriarComentarioRequest
    {
        /// <summary>
        /// ID do chamado.
        /// </summary>
        /// <example>1</example>
        public int ChamadoId { get; set; }

        /// <summary>
        /// Mensagem do comentário.
        /// </summary>
        /// <example>Verificando o problema agora</example>
        public string Mensagem { get; set; } = string.Empty;
    }
}
