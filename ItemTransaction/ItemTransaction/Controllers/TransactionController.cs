using ItemTransaction.Interfaces;
using ItemTransaction.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ItemTransaction.Controllers
{
    public class TransactionController : Controller
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        public async Task<IActionResult> Index()
        {
            var transactions = await _transactionService.GetAllAsync();
            return View(transactions);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateItemDropdown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TransactionMaster transaction)
        {
            if (!ModelState.IsValid)
            {
                await PopulateItemDropdown(transaction.ItemId);
                return View(transaction);
            }

            var result = await _transactionService.CreateAsync(transaction);
            if (!string.IsNullOrEmpty(result))
            {
                ModelState.AddModelError(string.Empty, result);
                await PopulateItemDropdown(transaction.ItemId);
                return View(transaction);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var transaction = await _transactionService.GetByIdAsync(id);
            if (transaction == null)
                return NotFound();

            await PopulateItemDropdown(transaction.ItemId);
            return View(transaction);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TransactionMaster transaction)
        {
            if (id != transaction.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateItemDropdown(transaction.ItemId);
                return View(transaction);
            }

            var result = await _transactionService.UpdateAsync(transaction);
            if (!string.IsNullOrEmpty(result))
            {
                ModelState.AddModelError(string.Empty, result);
                await PopulateItemDropdown(transaction.ItemId);
                return View(transaction);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var transaction = await _transactionService.GetByIdAsync(id);
            if (transaction == null)
                return NotFound();

            return View(transaction);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _transactionService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateItemDropdown(int? selectedItemId = null)
        {
            var items = await _transactionService.GetActiveItemsAsync();
            ViewBag.Items = new SelectList(items, "Id", "ItemName", selectedItemId);
        }
    }
}
