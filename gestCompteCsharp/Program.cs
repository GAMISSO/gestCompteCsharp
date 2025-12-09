using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Data;
using System;
using System.Linq;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add DB (adjust connection string)
var defaultConn = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrWhiteSpace(defaultConn) && defaultConn.Contains("Server=", StringComparison.OrdinalIgnoreCase))
{
    // Use MySQL (Pomelo.EntityFrameworkCore.MySql). Ensure your connection string is like:
    // "Server=localhost;Database=banque;User=root;Password=yourpwd;"
    builder.Services.AddDbContext<DataContext>(options =>
        options.UseMySql(defaultConn, ServerVersion.AutoDetect(defaultConn)));
}
else
{
    // Fallback to SQLite for local development when no MySQL connection string is configured
    var sqliteConn = defaultConn ?? "Data Source=banque.db";
    builder.Services.AddDbContext<DataContext>(options =>
        options.UseSqlite(sqliteConn));
}

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Apply migrations & seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DataContext>();
    db.Database.Migrate(); // applique les migrations si existantes

    if (!db.Comptes.Any())
    {
        SeedDatabase(db);
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Compte}/{action=Index}/{id?}");

app.Run();

// ----- Seed method -----
static void SeedDatabase(DataContext db)
{
    var rand = new Random(1234);
    var comptes = Enumerable.Range(1, 5).Select(i =>
    {
        return new Compte
        {
            Numero = $"C{100000 + i}",
            Titulaire = $"Titulaire {i}",
            Type = i % 2 == 0 ? TypeCompte.Courant : TypeCompte.Epargne,
            Solde = 0m,
            DateCreation = DateTime.Today.AddMonths(-rand.Next(1, 24)),
            Statut = StatutCompte.Actif,
            DateDeblocage = null
        };
    }).ToList();

    db.Comptes.AddRange(comptes);
    db.SaveChanges();

    var allTransactions = new List<Transaction>();
    foreach (var compte in comptes)
    {
        decimal running = 0m;
        for (int t = 1; t <= 15; t++)
        {
            bool isDepot = (t % 3) != 0;
            decimal amount = (decimal)(rand.Next(1, 10) * 10000);
            if (isDepot)
            {
                running += amount;
            }
            else
            {
                running = Math.Max(0, running - amount);
            }

            var tx = new Transaction
            {
                Code = $"T{compte.Id:00}{t:000}",
                Date = DateTime.Today.AddDays(-t * (compte.Id)), 
                Type = isDepot ? TypeTransaction.Depot : TypeTransaction.Retrait,
                Montant = amount,
                SoldeApres = running,
                Description = isDepot ? "Dépôt automatique" : "Retrait automatique",
                CompteId = compte.Id
            };
            allTransactions.Add(tx);
        }

        compte.Solde = running;
    }

    db.Transactions.AddRange(allTransactions);
    db.SaveChanges();
}
