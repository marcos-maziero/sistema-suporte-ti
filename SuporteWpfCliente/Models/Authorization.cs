namespace SuporteWpfCliente.Models
{
    public enum PerfilUsuario
    {
        Usuario,
        Tecnico,
        Gestor
    }

    public static class AuthorizationHelper
    {
        public static PerfilUsuario ConverterRole(string? role)
        {
            return role?.ToLower() switch
            {
                "admin" => PerfilUsuario.Gestor,
                "gestor" => PerfilUsuario.Gestor,
                "tecnico" => PerfilUsuario.Tecnico,
                "technician" => PerfilUsuario.Tecnico,
                _ => PerfilUsuario.Usuario
            };
        }

        public static string ObterIcone(PerfilUsuario perfil) => perfil switch
        {
            PerfilUsuario.Gestor => "👔",
            PerfilUsuario.Tecnico => "🔧",
            PerfilUsuario.Usuario => "👤",
            _ => "👤"
        };

        public static string ObterTexto(PerfilUsuario perfil) => perfil switch
        {
            PerfilUsuario.Gestor => "Gestor",
            PerfilUsuario.Tecnico => "Técnico",
            PerfilUsuario.Usuario => "Usuário",
            _ => "Usuário"
        };
    }

    public class DashboardStats
    {
        public int TotalChamados { get; set; }
        public int ChamadosAbertos { get; set; }
        public int ChamadosEmAndamento { get; set; }
        public int ChamadosResolvidos { get; set; }
        public int MeusChamados { get; set; }
        public int ChamadosUrgentes { get; set; }
    }
}
