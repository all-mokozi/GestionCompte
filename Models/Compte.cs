using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DevoirC_
{
    public enum CompteType
    {
        Epargne,
        Courant
    }

    public enum StatutCompte
    {
        Actif,
        Bloque,
        Ferme
    }

    public class Compte
    {
        public int Id { get; set; }

        [Required]
        public string NumCompte { get; set; } = string.Empty;

        public decimal Solde { get; set; }

        public DateTime DateCreation { get; set; }

        public CompteType Type { get; set; }

        public StatutCompte Statut { get; set; }

        public DateTime? DateDeblocage { get; set; }

        public IEnumerable<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
