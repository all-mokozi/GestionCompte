using System.Collections.Generic;
using System.Threading.Tasks;
using DevoirC_;

namespace DevoirC_.Services.impl
{
    public class TransactionService : ITransactionService
    {
        private readonly DevoirCDbContext _context;

        public TransactionService(DevoirCDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Transaction transaction)
        {
            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<Transaction> transactions)
        {
            await _context.Transactions.AddRangeAsync(transactions);
            await _context.SaveChangesAsync();
        }
    }
}
