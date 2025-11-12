using Microsoft.EntityFrameworkCore;
using SuporteApi.Data;
using SuporteApi.Models;

namespace SuporteApi.Repositorios
{
    public class ChamadoRepositorio : IChamadoRepositorio
    {
        private readonly SuporteContext _context;
        
        public ChamadoRepositorio(SuporteContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Chamado>> ObterTodosAsync()
        {
            return await _context.Chamados.OrderByDescending(c => c.CriadoEm).ToListAsync();
        }

        public async Task<IEnumerable<Chamado>> ObterPorFiltrosAsync(string? status, string? prioridade, string? emailSolicitante)
        {
            var query = _context.Chamados.AsQueryable();
            
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(c => c.Status == status);
            }
            
            if (!string.IsNullOrEmpty(prioridade))
            {
                query = query.Where(c => c.Prioridade == prioridade);
            }
            
            if (!string.IsNullOrEmpty(emailSolicitante))
            {
                query = query.Where(c => c.EmailSolicitante == emailSolicitante);
            }
            
            return await query.OrderByDescending(c => c.CriadoEm).ToListAsync();
        }

        public async Task<Chamado?> ObterPorIdAsync(int id)
        {
            return await _context.Chamados.FindAsync(id);
        }

        public async Task<Chamado> AdicionarAsync(Chamado chamado)
        {
            _context.Chamados.Add(chamado);
            await _context.SaveChangesAsync();
            return chamado;
        }

        public async Task<Chamado> AtualizarAsync(Chamado chamado)
        {
            _context.Chamados.Update(chamado);
            await _context.SaveChangesAsync();
            return chamado;
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var chamado = await _context.Chamados.FindAsync(id);
            if (chamado == null) return false;
            _context.Chamados.Remove(chamado);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
