using SuporteApi.Models;

namespace SuporteApi.Repositorios
{
    public interface IComentarioRepositorio
    {
        Task<IEnumerable<Comentario>> ObterPorChamadoAsync(int chamadoId);
        Task<Comentario?> ObterPorIdAsync(int id);
        Task<Comentario> AdicionarAsync(Comentario comentario);
        Task<bool> RemoverAsync(int id);
    }
}
