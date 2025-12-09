using System;

namespace DevoirC_
{
    public enum TransactionType
    {
        Depot,
        Retrait
    }

    public class Transaction
    {
        public int Id { get; set; }

        public TransactionType Type { get; set; }

        public DateTime Date { get; set; }

        public decimal Montant { get; set; }

        public decimal SoldeApres { get; set; }

        public string? Description { get; set; }

        public int CompteId { get; set; }

        public required Compte Compte { get; set; }
    }
}
