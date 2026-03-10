using ItemTransaction.Models;

namespace ItemTransaction.Interfaces
{
    public interface ITransactionService
    {
        Task<List<TransactionMaster>> GetAllAsync();
        Task<TransactionMaster?> GetByIdAsync(int id);
        Task<string> CreateAsync(TransactionMaster transaction);
        Task<string> UpdateAsync(TransactionMaster transaction);
        Task<string> DeleteAsync(int id);
        Task<List<Item>> GetActiveItemsAsync();
    }
}
