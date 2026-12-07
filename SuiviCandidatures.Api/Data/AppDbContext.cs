using Microsoft.EntityFrameworkCore;
using SuiviCandidatures.Api.Models;

namespace SuiviCandidatures.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Candidature> Candidatures => Set<Candidature>();
    public DbSet<EntreeHeures> EntreesHeures => Set<EntreeHeures>();
    public DbSet<EntreeJournal> EntreesJournal => Set<EntreeJournal>();
    public DbSet<Objectif> Objectifs => Set<Objectif>();
    public DbSet<Evaluation> Evaluations => Set<Evaluation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Candidature>(e =>
        {
            e.Property(c => c.Entreprise).IsRequired().HasMaxLength(200);
            e.Property(c => c.Poste).IsRequired().HasMaxLength(200);
            e.Property(c => c.Statut).HasConversion<string>();
        });
        modelBuilder.Entity<Evaluation>()
            .Property(e => e.Type).HasConversion<string>();
    }
}
