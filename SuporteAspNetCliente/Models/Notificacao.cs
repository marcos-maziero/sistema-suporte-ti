using System;

namespace SuporteAspNetCliente.Models
{
    public class Notificacao
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Mensagem { get; set; } = string.Empty;
        public string Tipo { get; set; } = "Info"; // Info, Sucesso, Aviso, Erro
        public DateTime CriadoEm { get; set; }
        public bool Lida { get; set; }
        public string? Link { get; set; }
        public int? ChamadoId { get; set; }

        public string IconeTipo
        {
            get
            {
                return Tipo switch
                {
                    "Sucesso" => "✅",
                    "Aviso" => "⚠️",
                    "Erro" => "❌",
                    _ => "ℹ️"
                };
            }
        }

        public string CorTipo
        {
            get
            {
                return Tipo switch
                {
                    "Sucesso" => "#4CAF50",
                    "Aviso" => "#FF9800",
                    "Erro" => "#F44336",
                    _ => "#2196F3"
                };
            }
        }

        public string TempoDecorrido
        {
            get
            {
                var diff = DateTime.Now - CriadoEm;
                if (diff.TotalMinutes < 1)
                    return "Agora";
                if (diff.TotalMinutes < 60)
                    return $"há {(int)diff.TotalMinutes} min";
                if (diff.TotalHours < 24)
                    return $"há {(int)diff.TotalHours}h";
                if (diff.TotalDays < 7)
                    return $"há {(int)diff.TotalDays}d";
                return CriadoEm.ToString("dd/MM/yyyy");
            }
        }
    }
}
