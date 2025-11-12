using SuporteApi.Models;

namespace SuporteApi.Repositorios
{
    public interface IChamadoRepositorio
    {
        Task<IEnumerable<Chamado>> ObterTodosAsync();
        Task<IEnumerable<Chamado>> ObterPorFiltrosAsync(string? status, string? prioridade, string? emailSolicitante);
        Task<Chamado?> ObterPorIdAsync(int id);
        Task<Chamado> AdicionarAsync(Chamado chamado);
        Task<Chamado> AtualizarAsync(Chamado chamado);
        Task<bool> RemoverAsync(int id);
    }
}
