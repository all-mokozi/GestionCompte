using System.Collections.Generic;
using System.Threading.Tasks;
using DevoirC_;

namespace DevoirC_.Services
{
    public interface ITransactionService
    {
        Task AddAsync(Transaction transaction);
        Task AddRangeAsync(IEnumerable<Transaction> transactions);
    }
}
