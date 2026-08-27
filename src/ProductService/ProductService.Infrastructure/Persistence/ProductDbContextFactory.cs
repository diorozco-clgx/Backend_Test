using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ProductService.Infrastructure.Persistence;

public sealed class ProductDbContextFactory : IDesignTimeDbContextFactory<ProductDbContext>
{
    public ProductDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ProductDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=ProductServiceDb;Trusted_Connection=True;TrustServerCertificate=True;",
            sqlServer => sqlServer.MigrationsAssembly(typeof(ProductDbContext).Assembly.FullName));

        return new ProductDbContext(optionsBuilder.Options);
    }
}
