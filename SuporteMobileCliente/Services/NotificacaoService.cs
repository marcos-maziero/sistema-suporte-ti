using SuporteMobileCliente.Models;

namespace SuporteMobileCliente.Services;

/// <summary>
/// Serviço de notificações em tempo real
/// </summary>
public class NotificacaoService
{
    private readonly List<Notificacao> _notificacoes = new();
    private int _proximoId = 1;

    public event Action? OnNotificacoesAtualizadas;

    public IReadOnlyList<Notificacao> ObterTodas() => _notificacoes.AsReadOnly();
    
    public IReadOnlyList<Notificacao> ObterNaoLidas() => 
        _notificacoes.Where(n => !n.Lida).ToList().AsReadOnly();

    public int ContarNaoLidas() => _notificacoes.Count(n => !n.Lida);

    public void Adicionar(string titulo, string mensagem, string tipo = "info", int? chamadoId = null)
    {
        var notificacao = new Notificacao
        {
            Id = _proximoId++,
            Titulo = titulo,
            Mensagem = mensagem,
            Tipo = tipo,
            DataHora = DateTime.Now,
            Lida = false,
            ChamadoId = chamadoId
        };

        _notificacoes.Insert(0, notificacao);
        
        // Manter apenas as últimas 50 notificações
        if (_notificacoes.Count > 50)
        {
            _notificacoes.RemoveRange(50, _notificacoes.Count - 50);
        }

        OnNotificacoesAtualizadas?.Invoke();
    }

    public void MarcarComoLida(int id)
    {
        var notificacao = _notificacoes.FirstOrDefault(n => n.Id == id);
        if (notificacao != null)
        {
            notificacao.Lida = true;
            OnNotificacoesAtualizadas?.Invoke();
        }
    }

    public void MarcarTodasComoLidas()
    {
        foreach (var notificacao in _notificacoes)
        {
            notificacao.Lida = true;
        }
        OnNotificacoesAtualizadas?.Invoke();
    }

    public void Limpar()
    {
        _notificacoes.Clear();
        OnNotificacoesAtualizadas?.Invoke();
    }

    // Métodos auxiliares para tipos específicos de notificações
    public void NotificarNovoChamado(int chamadoId, string titulo)
    {
        Adicionar(
            "Novo Chamado Criado",
            $"Chamado #{chamadoId}: {titulo}",
            "success",
            chamadoId
        );
    }

    public void NotificarChamadoAtualizado(int chamadoId, string mudanca)
    {
        Adicionar(
            "Chamado Atualizado",
            $"Chamado #{chamadoId}: {mudanca}",
            "info",
            chamadoId
        );
    }

    public void NotificarNovoComentario(int chamadoId, string autor)
    {
        Adicionar(
            "Novo Comentário",
            $"{autor} comentou no chamado #{chamadoId}",
            "info",
            chamadoId
        );
    }

    public void NotificarErro(string mensagem)
    {
        Adicionar(
            "Erro",
            mensagem,
            "error"
        );
    }

    public void NotificarSucesso(string mensagem)
    {
        Adicionar(
            "Sucesso",
            mensagem,
            "success"
        );
    }

    public void NotificarAviso(string mensagem)
    {
        Adicionar(
            "Aviso",
            mensagem,
            "warning"
        );
    }
}
