using Microsoft.EntityFrameworkCore;
using Models;
namespace Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Compte> Comptes { get; set; } = null!;
        public DbSet<Transaction> Transactions { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Only configure if not already configured (e.g., via dependency injection)
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(
                    "Server=localhost;Port=3306;Database=GestCompteDb;User=root;Password=;",
                    new MySqlServerVersion(new Version(5, 7, 39)) // Spécifiez votre version MySQL
                );
            }
        }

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
