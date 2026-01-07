using Microsoft.EntityFrameworkCore;
using WebApi.Cloths.Entitie;

namespace WebApi.Cloths.Context
{
    public class Dbasecontext : DbContext
    {
        public Dbasecontext(DbContextOptions<Dbasecontext> options) : base(options)
        {
        }

        public DbSet<Gcloth> Gcloths { get; set; }
        public DbSet<Cloth> Cloths { get; set; }
        public DbSet<DetailCloth> DetailCloths { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<UserDetail> UserDetails { get; set; }
    }
}
