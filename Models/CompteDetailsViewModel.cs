using System;
using System.Collections.Generic;
using DevoirC_;

namespace DevoirC_.ViewModels
{
    public class CompteDetailsViewModel
    {
        public int Id { get; set; }
        public string NumeroCompte { get; set; } = string.Empty;
        public string NomComplet { get; set; } = "Titulaire inconnu"; // si tu veux mettre un nom complet
        public CompteType Type { get; set; }
        public decimal SoldeActuel { get; set; }
        public DateTime DateCreation { get; set; }
        public bool IsActive => Statut == StatutCompte.Actif;
        public StatutCompte Statut { get; set; }

        public List<Transaction> Transactions { get; set; } = new List<Transaction>();

        // Statistiques
        public decimal TotalDepots => Transactions.Where(t => t.Type == TransactionType.Depot).Sum(t => t.Montant);
        public decimal TotalRetraits => Transactions.Where(t => t.Type == TransactionType.Retrait).Sum(t => t.Montant);
        public int NombreTransactions => Transactions.Count;
        public DateTime? DerniereTransaction => Transactions.OrderByDescending(t => t.Date).FirstOrDefault()?.Date;
    }
}
