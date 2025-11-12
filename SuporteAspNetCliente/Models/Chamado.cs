using System.ComponentModel.DataAnnotations;

namespace SuporteAspNetCliente.Models
{
    public class Chamado
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Prioridade { get; set; } = "Media";
        public string Status { get; set; } = "Aberto";
        public string EmailSolicitante { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; } = DateTime.Now;
        public DateTime? FechadoEm { get; set; }
        public string? TecnicoResponsavel { get; set; }
        public DateTime? AtualizadoEm { get; set; }
    }
}
