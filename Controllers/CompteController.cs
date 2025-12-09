using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DevoirC_;
using DevoirC_.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace DevoirC_.Controllers
{
    public class CompteController : Controller
    {
        private readonly DevoirCDbContext _context;
        private const int PageSize = 10;

        public CompteController(DevoirCDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string numero, string type, int page = 1)
        {
            if (string.IsNullOrEmpty(numero))
            {
                ViewBag.Message = "Veuillez entrer un numéro de compte";
                return View(null);
            }

            var compte = await _context.Comptes
                .Include(c => c.Transactions)
                .FirstOrDefaultAsync(c => c.NumCompte == numero);

            if (compte == null)
            {
                ViewBag.Message = "Compte introuvable";
                return View(null);
            }

            var transactions = compte.Transactions.AsQueryable();

            if (!string.IsNullOrEmpty(type))
            {
                if (type.ToLower() == "depot")
                    transactions = transactions.Where(t => t.Type == TransactionType.Depot);
                else if (type.ToLower() == "retrait")
                    transactions = transactions.Where(t => t.Type == TransactionType.Retrait);
            }

            // Pagination simple
            var totalCount = transactions.Count();
            var items = transactions
                .OrderByDescending(t => t.Date)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            var vm = new CompteDetailsViewModel
            {
                Id = compte.Id,
                NumeroCompte = compte.NumCompte,
                NomComplet = "Titulaire inconnu",
                Type = compte.Type,
                SoldeActuel = compte.Solde,
                DateCreation = compte.DateCreation,
                Statut = compte.Statut,
                Transactions = items
            };

            ViewBag.Numero = numero;
            ViewBag.Type = type;
            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            ViewBag.TotalDepots = vm.TotalDepots;
            ViewBag.TotalRetraits = vm.TotalRetraits;
            ViewBag.NombreTransactions = vm.NombreTransactions;
            ViewBag.DerniereTransaction = vm.DerniereTransaction;

            return View(vm);
        }
    }
}
