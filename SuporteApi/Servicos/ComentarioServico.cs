using SuporteApi.Models;
using SuporteApi.Repositorios;

namespace SuporteApi.Servicos
{
    public class ComentarioServico
    {
        private readonly IComentarioRepositorio _repositorio;
        
        public ComentarioServico(IComentarioRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public Task<IEnumerable<Comentario>> ObterPorChamadoAsync(int chamadoId) 
            => _repositorio.ObterPorChamadoAsync(chamadoId);
        
        public async Task<Comentario> AdicionarAsync(int chamadoId, string emailAutor, string mensagem)
        {
            var comentario = new Comentario
            {
                ChamadoId = chamadoId,
                EmailAutor = emailAutor,
                Mensagem = mensagem,
                CriadoEm = DateTime.Now
            };
            
            return await _repositorio.AdicionarAsync(comentario);
        }
        
        public Task<bool> RemoverAsync(int id) => _repositorio.RemoverAsync(id);
    }
}
