using Microsoft.EntityFrameworkCore;
using Models;
namespace Data
{
public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    public DbSet<Compte> Comptes { get; set; } = null!;
    public DbSet<Transaction> Transactions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Index pour Numero de compte pour recherche rapide
        modelBuilder.Entity<Compte>()
            .HasIndex(c => c.Numero)
            .IsUnique(false);
    }
}
}
