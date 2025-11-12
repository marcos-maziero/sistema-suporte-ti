namespace SuporteAspNetCliente.Models
{
    public class ChamadoViewModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Prioridade { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string EmailSolicitante { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
        public DateTime? FechadoEm { get; set; }
    }
}
