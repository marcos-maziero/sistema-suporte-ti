using System;

namespace SuporteWpfCliente.Models
{
    public class Comentario
    {
        public int Id { get; set; }
        public int ChamadoId { get; set; }
        public string EmailAutor { get; set; } = string.Empty;
        public string Mensagem { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
    }
}
