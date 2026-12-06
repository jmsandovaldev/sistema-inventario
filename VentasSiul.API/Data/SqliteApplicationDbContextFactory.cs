using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VentasSiul.API.Data;

public sealed class SqliteApplicationDbContextFactory
    : IDesignTimeDbContextFactory<SqliteApplicationDbContext>
{
    public SqliteApplicationDbContext CreateDbContext(string[] args)
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var projectDirectory = File.Exists(Path.Combine(currentDirectory, "VentasSiul.API.csproj"))
            ? currentDirectory
            : Path.Combine(currentDirectory, "VentasSiul.API");
        var databaseDirectory = Path.Combine(projectDirectory, "App_Data");
        Directory.CreateDirectory(databaseDirectory);

        var databasePath = Path.Combine(databaseDirectory, "ventas-siul.db");
        var options = new DbContextOptionsBuilder<SqliteApplicationDbContext>()
            .UseSqlite($"Data Source={databasePath}")
            .Options;

        return new SqliteApplicationDbContext(options);
    }
}
