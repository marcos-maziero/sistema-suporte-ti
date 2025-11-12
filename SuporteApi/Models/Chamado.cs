using System.ComponentModel.DataAnnotations;

namespace SuporteApi.Models
{
    public class Chamado
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Titulo { get; set; } = string.Empty;
        [Required]
        public string Descricao { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        [Required]
        public string Prioridade { get; set; } = "Media"; // Baixa, Media, Alta
        [Required]
        public string Status { get; set; } = "Aberto"; // Aberto, EmAndamento, Fechado
        [Required]
        public string EmailSolicitante { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; } = DateTime.Now;
        public DateTime? FechadoEm { get; set; }
    }
}
