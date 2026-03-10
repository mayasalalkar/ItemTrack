using ItemTransaction.Models;

namespace ItemTransaction.Interfaces
{
    public interface IItemService
    {
        Task<List<Item>> GetAllAsync();
        Task<Item?> GetByIdAsync(int id);
        Task CreateAsync(Item item);
        Task UpdateAsync(Item item);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
