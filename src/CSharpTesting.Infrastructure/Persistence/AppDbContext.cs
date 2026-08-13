using CSharpTesting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSharpTesting.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccount>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.Username).HasMaxLength(80).IsRequired();
        });
        modelBuilder.Entity<Project>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasMany(x => x.Tasks).WithOne(x => x.Project!).HasForeignKey(x => x.ProjectId);
        });
        modelBuilder.Entity<TaskItem>(e => e.HasKey(x => x.Id));
    }
}
