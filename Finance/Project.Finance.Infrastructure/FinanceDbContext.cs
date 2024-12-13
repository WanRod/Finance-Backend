using Microsoft.EntityFrameworkCore;
using Project.Finance.Domain.Entites;

namespace Project.Finance.Infrastructure;

public class FinanceDbContext : DbContext
{
    //Create database if not exists
    public FinanceDbContext(DbContextOptions<FinanceDbContext> options) : base(options)
    {
        Database.EnsureCreated();
    }

    //Configure enums and schemas
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Input> InputDbSet { get; set; } = null!;

    public DbSet<InputType> InputTypeDbSet { get; set; } = null!;

    public DbSet<Output> OutputDbSet { get; set; } = null!;

    public DbSet<OutputType> OutputTypeDbSet { get; set; } = null!;

    public DbSet<User> UserDbSet { get; set; } = null!;
}
