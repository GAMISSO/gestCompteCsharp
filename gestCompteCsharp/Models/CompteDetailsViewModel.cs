using System.Collections.Generic;
namespace Models
{
public class CompteDetailsViewModel
{
    public Compte Compte { get; set; } = null!;
    public List<Transaction> Transactions { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public string Filter { get; set; } = "All";

    public decimal TotalDeposits { get; set; }
    public decimal TotalWithdrawals { get; set; }
    public int TotalTransactions { get; set; }
    public string? NumeroRecherche { get; set; }

}
}
