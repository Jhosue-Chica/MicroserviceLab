using Microsoft.EntityFrameworkCore;
using PedidoService.Models;
using System.Collections.Generic;

namespace PedidoService.Data
{
    public class PedidoContext : DbContext
    {
        public PedidoContext(DbContextOptions<PedidoContext> options) : base(options) { }

        public DbSet<Pedido> Pedidos => Set<Pedido>();
        public DbSet<PedidoItem> PedidoItems => Set<PedidoItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurar Pedido
            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Fecha).IsRequired();
                entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
                
                // Configurar relación con PedidoItems
                entity.HasMany(e => e.Items)
                    .WithOne()
                    .HasForeignKey("PedidoId")
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configurar PedidoItem
            modelBuilder.Entity<PedidoItem>(entity =>
            {
                entity.HasKey(e => new { e.PedidoId, e.ProductoId });
                entity.Property(e => e.Cantidad).IsRequired();
                entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18,2)");
                entity.Property(e => e.ProductoId).IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
