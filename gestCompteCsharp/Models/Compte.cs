using System;
using System.Collections.Generic;
using Models;

namespace Models
{
public class Compte
{
    public int Id { get; set; }
    public string Numero { get; set; } = null!;
    public string Titulaire { get; set; } = null!;
    public TypeCompte Type { get; set; }
    public decimal Solde { get; set; }
    public DateTime DateCreation { get; set; }
    public StatutCompte Statut { get; set; }
    public DateTime? DateDeblocage { get; set; }

    public List<Transaction> Transactions { get; set; } = new();
}
}
