using System.ComponentModel.DataAnnotations;

namespace SuporteApi.Models
{
    /// <summary>
    /// Dados de retorno do chamado.
    /// </summary>
    public class ChamadoDto
    {
        /// <summary>
        /// Identificador único do chamado.
        /// </summary>
        /// <example>1</example>
        public int Id { get; set; }
        /// <summary>
        /// Título do chamado.
        /// </summary>
        /// <example>Computador não liga</example>
        [Required]
        public string Titulo { get; set; } = string.Empty;
        /// <summary>
        /// Descrição detalhada do problema.
        /// </summary>
        /// <example>O computador da sala 203 não está ligando</example>
        [Required]
        public string Descricao { get; set; } = string.Empty;
        /// <summary>
        /// Categoria do chamado.
        /// </summary>
        /// <example>Hardware</example>
        public string Categoria { get; set; } = string.Empty;
        /// <summary>
        /// Prioridade do chamado.
        /// </summary>
        /// <remarks>Valores aceitos: 'Baixa', 'Media', 'Alta'</remarks>
        /// <example>Alta</example>
        [Required]
        public string Prioridade { get; set; } = string.Empty;
        /// <summary>
        /// Status atual do chamado.
        /// </summary>
        /// <remarks>Valores: 'Aberto', 'EmAndamento', 'Fechado'</remarks>
        /// <example>Aberto</example>
        [Required]
        public string Status { get; set; } = string.Empty;
        /// <summary>
        /// Email do solicitante.
        /// </summary>
        /// <example>aluno@pim.local</example>
        [Required]
        public string EmailSolicitante { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
        public DateTime? FechadoEm { get; set; }
    }
}
