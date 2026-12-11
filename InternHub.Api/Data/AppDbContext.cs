using Microsoft.EntityFrameworkCore;
using InternHub.Api.Models;

namespace InternHub.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<InternshipApplication> Applications => Set<InternshipApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InternshipApplication>()
            .Property(a => a.Status)
            .HasConversion<string>();
    }
}