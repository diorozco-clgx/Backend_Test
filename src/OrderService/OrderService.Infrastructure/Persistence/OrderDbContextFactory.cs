using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OrderService.Infrastructure.Persistence;

public sealed class OrderDbContextFactory : IDesignTimeDbContextFactory<OrderDbContext>
{
    public OrderDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<OrderDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=OrderServiceDb;Trusted_Connection=True;TrustServerCertificate=True;",
            sqlServer => sqlServer.MigrationsAssembly(typeof(OrderDbContext).Assembly.FullName));

        return new OrderDbContext(optionsBuilder.Options);
    }
}
