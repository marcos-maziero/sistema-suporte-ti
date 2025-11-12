using System.ComponentModel.DataAnnotations;

namespace SuporteApi.Models
{
    /// <summary>
    /// Dados de retorno do comentário.
    /// </summary>
    public class ComentarioDto
    {
        /// <summary>
        /// Identificador único do comentário.
        /// </summary>
        /// <example>1</example>
        public int Id { get; set; }
        /// <summary>
        /// ID do chamado ao qual pertence.
        /// </summary>
        /// <example>1</example>
        public int ChamadoId { get; set; }
        /// <summary>
        /// Email do autor do comentário.
        /// </summary>
        /// <example>admin@pim.local</example>
        public string EmailAutor { get; set; } = string.Empty;
        /// <summary>
        /// Conteúdo do comentário.
        /// </summary>
        /// <example>Problema resolvido trocando a fonte</example>
        public string Mensagem { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
    }
}
