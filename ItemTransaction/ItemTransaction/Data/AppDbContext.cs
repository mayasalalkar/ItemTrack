using ItemTransaction.Models;
using Microsoft.EntityFrameworkCore;

namespace ItemTransaction.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Item> Items { get; set; }
        public DbSet<TransactionMaster> Transactions { get; set; }
    }
}
