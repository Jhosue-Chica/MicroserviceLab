using Microsoft.EntityFrameworkCore;
using CatalogoService.Models;

namespace CatalogoService.Data
{
    public class CatalogoContext : DbContext
    {
        public CatalogoContext(DbContextOptions<CatalogoContext> options) : base(options) { }

        public DbSet<Producto> Productos => Set<Producto>();
    }
}