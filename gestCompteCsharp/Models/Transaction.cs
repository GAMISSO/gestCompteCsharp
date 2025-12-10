using System;
using System.ComponentModel.DataAnnotations.Schema;
using Models;

public class Transaction
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    [Column("Date")]
    public DateTime Date { get; set; }

    public TypeTransaction Type { get; set; }
    public decimal Montant { get; set; } // positive
    public decimal SoldeApres { get; set; }
    public string Description { get; set; } = null!;
    public int CompteId { get; set; }
    public Compte? Compte { get; set; }
}
