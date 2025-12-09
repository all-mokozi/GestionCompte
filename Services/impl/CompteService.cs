using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using DevoirC_;

namespace DevoirC_.Services.impl
{
    public class CompteService : ICompteService
    {
        private readonly DevoirCDbContext _context;
        private readonly ITransactionService _transactionService;

        public CompteService(DevoirCDbContext context, ITransactionService transactionService)
        {
            _context = context;
            _transactionService = transactionService;
        }

        public async Task GenerateAsync()
        {
            if (_context.Comptes.Any()) return;

            var rng = new Random();
            var compteTypes = Enum.GetValues(typeof(CompteType)).Cast<CompteType>().ToArray();
            var transTypes = Enum.GetValues(typeof(TransactionType)).Cast<TransactionType>().ToArray();

            var comptesToAdd = new List<Compte>();
            var transactionsToAdd = new List<Transaction>();

            for (int i = 1; i <= 5; i++)
            {
                var ctype = compteTypes[rng.Next(compteTypes.Length)];
                var compte = new Compte
                {
                    NumCompte = $"Compte-{i}",
                    Solde = 0m,
                    DateCreation = DateTime.UtcNow,
                    Type = ctype,
                    Statut = StatutCompte.Actif,
                    DateDeblocage = null
                };

                decimal balance = 0m;

                for (int j = 0; j < 15; j++)
                {
                    var ttype = transTypes[rng.Next(transTypes.Length)];
                    var montant = Math.Round((decimal)(rng.NextDouble() * (500_000 - 1_000) + 1_000), 2);

                    if (ttype == TransactionType.Retrait && montant > balance)
                    {
                        ttype = TransactionType.Depot;
                    }

                    if (ttype == TransactionType.Depot)
                        balance += montant;
                    else
                        balance -= montant;

                    var transaction = new Transaction
                    {
                        Type = ttype,
                        Date = DateTime.UtcNow.AddDays(-rng.Next(0, 365)).AddMinutes(rng.Next(0, 1440)),
                        Montant = montant,
                        SoldeApres = balance,
                        Description = ttype == TransactionType.Depot ? "Dépôt automatique" : "Retrait automatique",
                        Compte = compte
                    };

                    transactionsToAdd.Add(transaction);
                }

                compte.Solde = balance;
                comptesToAdd.Add(compte);
            }

            await _context.Comptes.AddRangeAsync(comptesToAdd);
           
            await _transactionService.AddRangeAsync(transactionsToAdd);
            await _context.SaveChangesAsync();
        }
    }
}
