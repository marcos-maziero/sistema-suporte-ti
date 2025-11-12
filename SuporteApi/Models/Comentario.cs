using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SuporteApi.Models
{
    public class Comentario
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int ChamadoId { get; set; }
        [ForeignKey("ChamadoId")]
        public Chamado Chamado { get; set; } = null!;
        [Required]
        public string EmailAutor { get; set; } = string.Empty;
        [Required]
        public string Mensagem { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; } = DateTime.Now;
    }
}
