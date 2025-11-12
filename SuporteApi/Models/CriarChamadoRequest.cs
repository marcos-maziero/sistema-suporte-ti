namespace SuporteApi.Models
{
    /// <summary>
    /// Requisição para criar chamado.
    /// </summary>
    public class CriarChamadoRequest
    {
        /// <summary>
        /// Título do chamado.
        /// </summary>
        /// <example>Impressora não funciona</example>
        public string Titulo { get; set; } = string.Empty;
        /// <summary>
        /// Descrição do problema.
        /// </summary>
        /// <example>A impressora da sala 101 não está imprimindo</example>
        public string Descricao { get; set; } = string.Empty;
        /// <summary>
        /// Categoria do problema.
        /// </summary>
        /// <example>Hardware</example>
        public string Categoria { get; set; } = string.Empty;
        /// <summary>
        /// Prioridade do chamado.
        /// </summary>
        /// <example>Media</example>
        public string Prioridade { get; set; } = "Media";
    }
}
