using SuporteMobileCliente.Models;

namespace SuporteMobileCliente.Services;

/// <summary>
/// Serviço de autorização que controla permissões por perfil de usuário
/// </summary>
public class AuthorizationService
{
    private readonly ApiService _apiService;

    public AuthorizationService(ApiService apiService)
    {
        _apiService = apiService;
    }

    public PerfilUsuario PerfilAtual => 
        EnumHelpers.ConverterRole(_apiService.UsuarioRole ?? "");

    public bool EhGestor => PerfilAtual == PerfilUsuario.Gestor;
    public bool EhTecnico => PerfilAtual == PerfilUsuario.Tecnico;
    public bool EhUsuario => PerfilAtual == PerfilUsuario.Usuario;

    // Permissões de visualização
    public bool PodeVisualizarTodosChamados => EhGestor || EhTecnico;
    public bool PodeVisualizarDashboard => true;
    public bool PodeVisualizarRelatorios => EhGestor;
    public bool PodeVisualizarEstatisticas => EhGestor || EhTecnico;

    // Permissões de criação
    public bool PodeCriarChamado => true;
    public bool PodeCriarComentario => true;

    // Permissões de edição
    public bool PodeEditarChamado(string emailSolicitante) => 
        EhGestor || (EhUsuario && _apiService.UsuarioEmail == emailSolicitante);
    
    public bool PodeAlterarStatus => EhGestor || EhTecnico;
    public bool PodeAlterarPrioridade => EhGestor || EhTecnico;
    public bool PodeAtribuirTecnico => EhGestor || EhTecnico;
    
    // Permissões de exclusão
    public bool PodeExcluirChamado => EhGestor;
    public bool PodeExcluirComentario(string emailAutor) => 
        EhGestor || _apiService.UsuarioEmail == emailAutor;

    // Permissões especiais
    public bool PodeIniciarChamado => EhGestor || EhTecnico;
    public bool PodeFecharChamado => EhGestor || EhTecnico;
    public bool PodeCancelarChamado(string emailSolicitante) => 
        EhGestor || (EhUsuario && _apiService.UsuarioEmail == emailSolicitante);

    // Permissões de gerenciamento
    public bool PodeGerenciarUsuarios => EhGestor;
    public bool PodeExportarDados => EhGestor;
    public bool PodeVisualizarLogs => EhGestor;

    /// <summary>
    /// Obtém as ações disponíveis para um chamado baseado no perfil e status
    /// </summary>
    public List<AcaoChamado> ObterAcoesDisponiveis(ChamadoDto chamado)
    {
        var acoes = new List<AcaoChamado>();
        var status = ConverterStatus(chamado.Status);

        // Ações do Gestor (controle total)
        if (EhGestor)
        {
            if (status == StatusChamado.Aberto)
            {
                acoes.Add(new AcaoChamado("Iniciar Atendimento", "start", "🚀", "#4CAF50"));
                acoes.Add(new AcaoChamado("Alterar Prioridade", "priority", "⚡", "#FF9800"));
            }
            if (status == StatusChamado.EmAndamento)
            {
                acoes.Add(new AcaoChamado("Resolver", "resolve", "✅", "#4CAF50"));
                acoes.Add(new AcaoChamado("Aguardar Retorno", "wait", "⏱️", "#9C27B0"));
            }
            if (status == StatusChamado.Resolvido)
            {
                acoes.Add(new AcaoChamado("Fechar Chamado", "close", "🔒", "#607D8B"));
                acoes.Add(new AcaoChamado("Reabrir", "reopen", "🔄", "#2196F3"));
            }
            acoes.Add(new AcaoChamado("Excluir", "delete", "🗑️", "#F44336"));
        }
        // Ações do Técnico
        else if (EhTecnico)
        {
            if (status == StatusChamado.Aberto)
            {
                acoes.Add(new AcaoChamado("Iniciar Atendimento", "start", "🚀", "#4CAF50"));
            }
            if (status == StatusChamado.EmAndamento)
            {
                acoes.Add(new AcaoChamado("Resolver", "resolve", "✅", "#4CAF50"));
                acoes.Add(new AcaoChamado("Aguardar Retorno", "wait", "⏱️", "#9C27B0"));
            }
            if (status == StatusChamado.Resolvido)
            {
                acoes.Add(new AcaoChamado("Fechar Chamado", "close", "🔒", "#607D8B"));
            }
        }
        // Ações do Usuário
        else if (EhUsuario && _apiService.UsuarioEmail == chamado.EmailSolicitante)
        {
            if (status == StatusChamado.Aberto || status == StatusChamado.EmAndamento)
            {
                acoes.Add(new AcaoChamado("Cancelar", "cancel", "❌", "#F44336"));
            }
            if (status == StatusChamado.Resolvido)
            {
                acoes.Add(new AcaoChamado("Confirmar Resolução", "close", "✅", "#4CAF50"));
                acoes.Add(new AcaoChamado("Reabrir", "reopen", "🔄", "#FF9800"));
            }
        }

        // Todos podem adicionar comentários
        acoes.Add(new AcaoChamado("Adicionar Comentário", "comment", "💬", "#2196F3"));

        return acoes;
    }

    private StatusChamado ConverterStatus(string status) => status?.ToLower() switch
    {
        "aberto" => StatusChamado.Aberto,
        "em andamento" => StatusChamado.EmAndamento,
        "emandamento" => StatusChamado.EmAndamento,
        "aguardando" => StatusChamado.Aguardando,
        "resolvido" => StatusChamado.Resolvido,
        "fechado" => StatusChamado.Fechado,
        "cancelado" => StatusChamado.Cancelado,
        _ => StatusChamado.Aberto
    };
}

/// <summary>
/// Representa uma ação disponível para um chamado
/// </summary>
public class AcaoChamado
{
    public string Texto { get; set; }
    public string Acao { get; set; }
    public string Icone { get; set; }
    public string Cor { get; set; }

    public AcaoChamado(string texto, string acao, string icone, string cor)
    {
        Texto = texto;
        Acao = acao;
        Icone = icone;
        Cor = cor;
    }
}
