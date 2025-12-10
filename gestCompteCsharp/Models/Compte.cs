using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Models;

namespace Models
{
public class Compte
{
    public int Id { get; set; }
    [MaxLength(50)]
    public string Numero { get; set; }

    public string Titulaire { get; set; } = null!;
    public TypeCompte Type { get; set; }
    public decimal Solde { get; set; }
    public DateTime DateCreation { get; set; }
    public StatutCompte Statut { get; set; }
    public DateTime? DateDeblocage { get; set; }

    public List<Transaction> Transactions { get; set; } = new();
}
}
