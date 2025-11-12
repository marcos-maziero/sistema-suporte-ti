namespace SuporteAspNetCliente.Models
{
    public class ComentarioViewModel
    {
        public int Id { get; set; }
        public int ChamadoId { get; set; }
        public string EmailAutor { get; set; } = string.Empty;
        public string Mensagem { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
    }
}
