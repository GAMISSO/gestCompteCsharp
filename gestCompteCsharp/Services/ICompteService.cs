

using Models;

namespace Services
{
    public interface ICompteService
    {
        IEnumerable<Transaction> GetTransactionsByCompteId(int compteId);
    }
}