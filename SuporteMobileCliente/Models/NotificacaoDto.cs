namespace SuporteMobileCliente.Models
{
    public class NotificacaoDto
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Mensagem { get; set; } = string.Empty;
        public string EmailDestinatario { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
        public bool Lida { get; set; }
        public DateTime? LidaEm { get; set; }
        public int? ChamadoId { get; set; }
    }
}
