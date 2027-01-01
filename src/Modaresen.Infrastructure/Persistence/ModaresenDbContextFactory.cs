using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Modaresen.Infrastructure.Persistence;

/// <summary>Used by `dotnet ef` at design time, so migrations never need a live database.</summary>
public class ModaresenDbContextFactory : IDesignTimeDbContextFactory<ModaresenDbContext>
{
    public ModaresenDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ModaresenDbContext>()
            .UseSqlServer("Server=localhost;Database=Modaresen;User Id=sa;Password=Your_password123;TrustServerCertificate=True")
            .Options;

        return new ModaresenDbContext(options);
    }
}
