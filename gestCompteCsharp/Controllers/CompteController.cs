using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Models;
using System.Threading.Tasks;
using Data;
namespace Controllers
{
public class CompteController : Controller
{
    private readonly DataContext _context;
    public CompteController(DataContext context) => _context = context;

    // Page d'entrée : champ numéro de compte + affichage si trouvé

    [HttpGet]
    public async Task<IActionResult> Index(
        string numero,
        int page = 1,
        int pageSize = 5,
        string filter = "All")
    {
        // 1) Aucun numéro → Page de recherche simple
        if (string.IsNullOrWhiteSpace(numero))
            return View(new CompteDetailsViewModel());

        // 2) Chercher le compte
        var compte = await _context.Comptes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Numero == numero);

        if (compte == null)
        {
            TempData["NotFound"] = $"Compte {numero} introuvable.";
            return View(new CompteDetailsViewModel());
        }

        // 3) Charger les transactions filtrées
        var txQuery = _context.Transactions
            .Where(t => t.CompteId == compte.Id)
            .OrderByDescending(t => t.Date)
            .AsNoTracking();

        if (filter == "Depot")
            txQuery = txQuery.Where(t => t.Type == TypeTransaction.Depot);
        if (filter == "Retrait")
            txQuery = txQuery.Where(t => t.Type == TypeTransaction.Retrait);

        var total = await txQuery.CountAsync();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);

        var transactions = await txQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // 4) Construire le ViewModel
        var vm = new CompteDetailsViewModel
        {
            Compte = compte,
            Transactions = transactions,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages,
            Filter = filter,
            NumeroRecherche = numero,

            TotalDeposits = await _context.Transactions
                .Where(t => t.CompteId == compte.Id && t.Type == TypeTransaction.Depot)
                .SumAsync(t => (decimal?)t.Montant) ?? 0m,

            TotalWithdrawals = await _context.Transactions
                .Where(t => t.CompteId == compte.Id && t.Type == TypeTransaction.Retrait)
                .SumAsync(t => (decimal?)t.Montant) ?? 0m,

            TotalTransactions = await _context.Transactions
                .Where(t => t.CompteId == compte.Id)
                .CountAsync()
        };

        return View(vm);
    }

    // =============================
    // POST → redirection GET Index()
    // =============================
    [HttpPost]
    public IActionResult Recherche(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            return RedirectToAction(nameof(Index));

        // Requête GET avec paramètres
        return RedirectToAction(nameof(Index), new { numero = numero.Trim(), page = 1, filter = "All" });
    }
}
}
