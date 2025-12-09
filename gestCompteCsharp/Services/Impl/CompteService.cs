using System.Collections.Generic;
using Data;
using Models;

namespace Services
{
    public class CompteService : ICompteService
    {
        private readonly DataContext _context;
        private readonly ILogger<CompteService> _logger;
        public CompteService(DataContext context, ILogger<CompteService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public IEnumerable<Transaction> GetTransactionsByCompteId(int compteId)
        {
            return _context.Transactions.Where(t => t.CompteId == compteId).ToList();
        }
    }
}