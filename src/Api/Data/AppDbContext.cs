namespace Api.Data;

using Microsoft.EntityFrameworkCore;
using Shared.Models;

public class AppDbContext : DbContext
{
    public DbSet<Pedido> Pedidos => Set<Pedido>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.ToTable("pedidos");
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Cliente).IsRequired().HasMaxLength(100);
            entity.Property(o => o.Produto).IsRequired().HasMaxLength(100);
            entity.Property(o => o.Valor).HasPrecision(10, 2);
            entity.Property(o => o.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20);
        });
    }
}
