using Microsoft.EntityFrameworkCore;
using SuporteApi.Models;

namespace SuporteApi.Data
{
    public class SuporteContext : DbContext
    {
        public SuporteContext(DbContextOptions<SuporteContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Chamado> Chamados { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
    }
}
