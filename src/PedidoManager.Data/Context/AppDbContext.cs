using Microsoft.EntityFrameworkCore;
using PedidoManager.Domain.Entities;

namespace PedidoManager.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Pedido> Pedidos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pedido>().HasKey(p => p.Id);
        modelBuilder.Entity<Pedido>().HasIndex(p => p.PedidoId).IsUnique();
    }
}