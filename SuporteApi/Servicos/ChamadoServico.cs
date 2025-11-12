using SuporteApi.Models;
using SuporteApi.Repositorios;

namespace SuporteApi.Servicos
{
    public class ChamadoServico
    {
        private readonly IChamadoRepositorio _repositorio;
        
        public ChamadoServico(IChamadoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public Task<IEnumerable<Chamado>> ObterTodosAsync() => _repositorio.ObterTodosAsync();
        
        public Task<IEnumerable<Chamado>> ObterPorFiltrosAsync(string? status, string? prioridade, string? emailSolicitante) 
            => _repositorio.ObterPorFiltrosAsync(status, prioridade, emailSolicitante);
        
        public Task<Chamado?> ObterPorIdAsync(int id) => _repositorio.ObterPorIdAsync(id);
        
        public async Task<Chamado> CriarAsync(CriarChamadoRequest request, string emailSolicitante)
        {
            var chamado = new Chamado
            {
                Titulo = request.Titulo,
                Descricao = request.Descricao,
                Categoria = request.Categoria,
                Prioridade = request.Prioridade,
                Status = "Aberto",
                EmailSolicitante = emailSolicitante,
                CriadoEm = DateTime.Now
            };
            
            return await _repositorio.AdicionarAsync(chamado);
        }
        
        public async Task<Chamado?> IniciarAsync(int id)
        {
            var chamado = await _repositorio.ObterPorIdAsync(id);
            if (chamado == null) return null;
            
            chamado.Status = "EmAndamento";
            return await _repositorio.AtualizarAsync(chamado);
        }
        
        public async Task<Chamado?> ResolverAsync(int id)
        {
            var chamado = await _repositorio.ObterPorIdAsync(id);
            if (chamado == null) return null;
            
            chamado.Status = "Resolvido";
            return await _repositorio.AtualizarAsync(chamado);
        }
        
        public async Task<Chamado?> FecharAsync(int id)
        {
            var chamado = await _repositorio.ObterPorIdAsync(id);
            if (chamado == null) return null;
            
            chamado.Status = "Fechado";
            chamado.FechadoEm = DateTime.Now;
            return await _repositorio.AtualizarAsync(chamado);
        }

        public async Task<Chamado?> AtualizarAsync(int id, CriarChamadoRequest request)
        {
            var chamado = await _repositorio.ObterPorIdAsync(id);
            if (chamado == null) return null;

            chamado.Titulo = request.Titulo;
            chamado.Descricao = request.Descricao;
            chamado.Categoria = request.Categoria;
            chamado.Prioridade = request.Prioridade;

            return await _repositorio.AtualizarAsync(chamado);
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            return await _repositorio.RemoverAsync(id);
        }
        
        public Task<bool> RemoverAsync(int id) => _repositorio.RemoverAsync(id);
    }
}
