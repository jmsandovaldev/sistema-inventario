using Microsoft.EntityFrameworkCore;

namespace VentasSiul.API.Data;

public sealed class SqliteApplicationDbContext : ApplicationDbContext
{
    public SqliteApplicationDbContext(DbContextOptions<SqliteApplicationDbContext> options)
        : base(options)
    {
    }
}
