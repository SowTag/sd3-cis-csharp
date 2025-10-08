using cis_csharp.Models;
using Microsoft.EntityFrameworkCore;

namespace cis_csharp.Data;

public class MySqlDbContext(DbContextOptions<MySqlDbContext> options) : DbContext(options)
{
    public DbSet<Topic> Topics { get; set; }
    public DbSet<Idea> Ideas { get; set; }
    public DbSet<Vote> Votes { get; set; }
}