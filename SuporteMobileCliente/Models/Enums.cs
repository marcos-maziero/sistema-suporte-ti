namespace SuporteMobileCliente.Models;

/// <summary>
/// Perfis de usuário no sistema
/// </summary>
public enum PerfilUsuario
{
    /// <summary>
    /// Usuário comum - pode criar e visualizar seus próprios chamados
    /// </summary>
    Usuario,
    
    /// <summary>
    /// Técnico de suporte - pode atender e resolver chamados
    /// </summary>
    Tecnico,
    
    /// <summary>
    /// Gestor - acesso total, relatórios e administração
    /// </summary>
    Gestor
}

/// <summary>
/// Status possíveis de um chamado
/// </summary>
public enum StatusChamado
{
    Aberto,
    EmAndamento,
    Aguardando,
    Resolvido,
    Fechado,
    Cancelado
}

/// <summary>
/// Níveis de prioridade
/// </summary>
public enum Prioridade
{
    Baixa,
    Media,
    Alta,
    Urgente,
    Critica
}

/// <summary>
/// Categorias de chamado
/// </summary>
public enum CategoriaChamado
{
    Hardware,
    Software,
    Rede,
    Impressora,
    Email,
    Sistema,
    Acesso,
    Outro
}

/// <summary>
/// Helpers para conversão e exibição
/// </summary>
public static class EnumHelpers
{
    public static string ObterTexto(this StatusChamado status) => status switch
    {
        StatusChamado.Aberto => "Aberto",
        StatusChamado.EmAndamento => "Em Andamento",
        StatusChamado.Aguardando => "Aguardando",
        StatusChamado.Resolvido => "Resolvido",
        StatusChamado.Fechado => "Fechado",
        StatusChamado.Cancelado => "Cancelado",
        _ => status.ToString()
    };

    public static string ObterCor(this StatusChamado status) => status switch
    {
        StatusChamado.Aberto => "#2196F3",
        StatusChamado.EmAndamento => "#FF9800",
        StatusChamado.Aguardando => "#9C27B0",
        StatusChamado.Resolvido => "#4CAF50",
        StatusChamado.Fechado => "#607D8B",
        StatusChamado.Cancelado => "#F44336",
        _ => "#757575"
    };

    public static string ObterIcone(this StatusChamado status) => status switch
    {
        StatusChamado.Aberto => "📋",
        StatusChamado.EmAndamento => "⚙️",
        StatusChamado.Aguardando => "⏱️",
        StatusChamado.Resolvido => "✅",
        StatusChamado.Fechado => "🔒",
        StatusChamado.Cancelado => "❌",
        _ => "📄"
    };

    public static string ObterTexto(this Prioridade prioridade) => prioridade switch
    {
        Prioridade.Baixa => "Baixa",
        Prioridade.Media => "Média",
        Prioridade.Alta => "Alta",
        Prioridade.Urgente => "Urgente",
        Prioridade.Critica => "Crítica",
        _ => prioridade.ToString()
    };

    public static string ObterCor(this Prioridade prioridade) => prioridade switch
    {
        Prioridade.Baixa => "#4CAF50",
        Prioridade.Media => "#2196F3",
        Prioridade.Alta => "#FF9800",
        Prioridade.Urgente => "#FF5722",
        Prioridade.Critica => "#F44336",
        _ => "#757575"
    };

    public static string ObterIcone(this Prioridade prioridade) => prioridade switch
    {
        Prioridade.Baixa => "⬇️",
        Prioridade.Media => "➡️",
        Prioridade.Alta => "⬆️",
        Prioridade.Urgente => "🔥",
        Prioridade.Critica => "🚨",
        _ => "📌"
    };

    public static string ObterTexto(this CategoriaChamado categoria) => categoria switch
    {
        CategoriaChamado.Hardware => "Hardware",
        CategoriaChamado.Software => "Software",
        CategoriaChamado.Rede => "Rede",
        CategoriaChamado.Impressora => "Impressora",
        CategoriaChamado.Email => "E-mail",
        CategoriaChamado.Sistema => "Sistema",
        CategoriaChamado.Acesso => "Acesso",
        CategoriaChamado.Outro => "Outro",
        _ => categoria.ToString()
    };

    public static string ObterIcone(this CategoriaChamado categoria) => categoria switch
    {
        CategoriaChamado.Hardware => "💻",
        CategoriaChamado.Software => "📱",
        CategoriaChamado.Rede => "🌐",
        CategoriaChamado.Impressora => "🖨️",
        CategoriaChamado.Email => "📧",
        CategoriaChamado.Sistema => "⚙️",
        CategoriaChamado.Acesso => "🔑",
        CategoriaChamado.Outro => "📦",
        _ => "📄"
    };

    public static string ObterTexto(this PerfilUsuario perfil) => perfil switch
    {
        PerfilUsuario.Usuario => "Usuário",
        PerfilUsuario.Tecnico => "Técnico",
        PerfilUsuario.Gestor => "Gestor",
        _ => perfil.ToString()
    };

    public static string ObterIcone(this PerfilUsuario perfil) => perfil switch
    {
        PerfilUsuario.Usuario => "👤",
        PerfilUsuario.Tecnico => "🔧",
        PerfilUsuario.Gestor => "👔",
        _ => "👤"
    };

    public static PerfilUsuario ConverterRole(string role) => role?.ToLower() switch
    {
        "admin" => PerfilUsuario.Gestor,
        "gestor" => PerfilUsuario.Gestor,
        "tecnico" => PerfilUsuario.Tecnico,
        "technician" => PerfilUsuario.Tecnico,
        "user" => PerfilUsuario.Usuario,
        "usuario" => PerfilUsuario.Usuario,
        _ => PerfilUsuario.Usuario
    };
}
