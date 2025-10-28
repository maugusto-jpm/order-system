namespace Worker.Data;

using Microsoft.EntityFrameworkCore;
using Shared.Models;

public class WorkerDbContext : DbContext
{
    public DbSet<Pedido> Pedidos => Set<Pedido>();

    public WorkerDbContext(DbContextOptions<WorkerDbContext> options) : base(options) { }
}
