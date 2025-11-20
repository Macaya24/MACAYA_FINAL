using DomainDB.Models;
using Microsoft.EntityFrameworkCore;

namespace FrameworkDB.Data;

public class MacayaDbContext : DbContext
{
    public MacayaDbContext(DbContextOptions<MacayaDbContext> options) : base(options)
    {
    }

    public DbSet<SmartPhone> SmartPhones { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SmartPhone>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Brand).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Model).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Color).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Rom).IsRequired();
            entity.Property(e => e.Ram).IsRequired();
        });
    }
}
