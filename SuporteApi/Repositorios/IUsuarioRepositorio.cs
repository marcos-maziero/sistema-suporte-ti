using SuporteApi.Models;

namespace SuporteApi.Repositorios
{
    public interface IUsuarioRepositorio
    {
        Task<IEnumerable<Usuario>> ObterTodosAsync();
        Task<Usuario?> ObterPorIdAsync(int id);
        Task<Usuario?> ObterPorEmailAsync(string email);
        Task<Usuario> AdicionarAsync(Usuario usuario);
        Task<Usuario> AtualizarAsync(Usuario usuario);
        Task<bool> RemoverAsync(int id);
    }
}
