using Hidden.Models;
using Microsoft.EntityFrameworkCore;

namespace Hidden.Data;

public class MysqlDbContext : DbContext
{
    public MysqlDbContext(DbContextOptions<MysqlDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> users { get; set; }
}