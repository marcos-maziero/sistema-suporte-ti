using Microsoft.EntityFrameworkCore;
using SuporteApi.Data;
using SuporteApi.Models;

namespace SuporteApi.Repositorios
{
    public class ComentarioRepositorio : IComentarioRepositorio
    {
        private readonly SuporteContext _context;
        
        public ComentarioRepositorio(SuporteContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Comentario>> ObterPorChamadoAsync(int chamadoId)
        {
            return await _context.Comentarios
                .Where(c => c.ChamadoId == chamadoId)
                .OrderBy(c => c.CriadoEm)
                .ToListAsync();
        }

        public async Task<Comentario?> ObterPorIdAsync(int id)
        {
            return await _context.Comentarios.FindAsync(id);
        }

        public async Task<Comentario> AdicionarAsync(Comentario comentario)
        {
            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();
            return comentario;
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var comentario = await _context.Comentarios.FindAsync(id);
            if (comentario == null) return false;
            _context.Comentarios.Remove(comentario);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
