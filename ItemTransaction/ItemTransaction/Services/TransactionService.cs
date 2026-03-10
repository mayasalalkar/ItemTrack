using ItemTransaction.Data;
using ItemTransaction.Interfaces;
using ItemTransaction.Models;
using Microsoft.EntityFrameworkCore;

namespace ItemTransaction.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly AppDbContext _context;

        public TransactionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TransactionMaster>> GetAllAsync()
        {
            return await _context.Transactions
                .Include(t => t.Item)
                .ToListAsync();
        }

        public async Task<TransactionMaster?> GetByIdAsync(int id)
        {
            return await _context.Transactions
                .Include(t => t.Item)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<string> CreateAsync(TransactionMaster transaction)
        {
            var item = await _context.Items.FindAsync(transaction.ItemId);
            if (item == null)
                return "Item not found.";

            if (transaction.TransactionType == TransactionType.Sale)
            {
                if (item.Quantity < transaction.Quantity)
                    return "Insufficient stock. Available quantity: " + item.Quantity;

                item.Quantity -= transaction.Quantity;
            }
            else
            {
                item.Quantity += transaction.Quantity;
            }

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            return string.Empty;
        }

        public async Task<string> UpdateAsync(TransactionMaster transaction)
        {
            var existing = await _context.Transactions.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == transaction.Id);

            if (existing == null)
                return "Transaction not found.";

            var item = await _context.Items.FindAsync(transaction.ItemId);
            if (item == null)
                return "Item not found.";

            if (existing.ItemId == transaction.ItemId)
            {
                ReverseQuantity(item, existing);
            }
            else
            {
                var oldItem = await _context.Items.FindAsync(existing.ItemId);
                if (oldItem != null)
                    ReverseQuantity(oldItem, existing);
            }

            if (transaction.TransactionType == TransactionType.Sale)
            {
                if (item.Quantity < transaction.Quantity)
                    return "Insufficient stock. Available quantity: " + item.Quantity;

                item.Quantity -= transaction.Quantity;
            }
            else
            {
                item.Quantity += transaction.Quantity;
            }

            _context.Transactions.Update(transaction);
            await _context.SaveChangesAsync();
            return string.Empty;
        }

        public async Task<string> DeleteAsync(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
                return "Transaction not found.";

            var item = await _context.Items.FindAsync(transaction.ItemId);
            if (item != null)
                ReverseQuantity(item, transaction);

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return string.Empty;
        }

        public async Task<List<Item>> GetActiveItemsAsync()
        {
            return await _context.Items.Where(i => i.IsActive).ToListAsync();
        }

        private void ReverseQuantity(Item item, TransactionMaster transaction)
        {
            if (transaction.TransactionType == TransactionType.Purchase)
                item.Quantity -= transaction.Quantity;
            else
                item.Quantity += transaction.Quantity;
        }
    }
}
