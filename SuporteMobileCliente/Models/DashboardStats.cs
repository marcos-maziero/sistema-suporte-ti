namespace SuporteMobileCliente.Models;

/// <summary>
/// Estatísticas para o dashboard
/// </summary>
public class DashboardStats
{
    public int TotalChamados { get; set; }
    public int ChamadosAbertos { get; set; }
    public int ChamadosEmAndamento { get; set; }
    public int ChamadosResolvidos { get; set; }
    public int ChamadosPendentes { get; set; }
    public int MeusChamados { get; set; }
    public int ChamadosUrgentes { get; set; }
    public double TempoMedioResolucao { get; set; }
    public double TaxaResolucao { get; set; }
    
    public Dictionary<string, int> ChamadosPorCategoria { get; set; } = new();
    public Dictionary<string, int> ChamadosPorPrioridade { get; set; } = new();
    public Dictionary<string, int> ChamadosPorStatus { get; set; } = new();
}

/// <summary>
/// Item de notificação
/// </summary>
public class Notificacao
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public string Tipo { get; set; } = "info"; // info, success, warning, error
    public DateTime DataHora { get; set; } = DateTime.Now;
    public bool Lida { get; set; }
    public int? ChamadoId { get; set; }
}

/// <summary>
/// Atividade/Histórico do sistema
/// </summary>
public class AtividadeHistorico
{
    public int Id { get; set; }
    public int ChamadoId { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataHora { get; set; } = DateTime.Now;
    public string Icone { get; set; } = "📝";
}
