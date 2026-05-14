using System.Security.Claims;
using BookStoreMvc.Data;
using BookStoreMvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStoreMvc.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ApplicationDbContext _context;
    public CartController(ApplicationDbContext context) => _context = context;

    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index()
    {
        int userId = CurrentUserId();
        var items = await _context.CartItems.Include(c => c.Book).Where(c => c.UserId == userId).ToListAsync();
        return View(items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int bookId)
    {
        int userId = CurrentUserId();
        var book = await _context.Books.FindAsync(bookId);
        if (book == null) return NotFound();

        var item = await _context.CartItems.FirstOrDefaultAsync(c => c.UserId == userId && c.BookId == bookId);
        if (item == null)
        {
            if (book.Quantity <= 0) return RedirectToAction("Index", "Books");
            _context.CartItems.Add(new CartItem { UserId = userId, BookId = bookId, Quantity = 1 });
        }
        else if (item.Quantity < book.Quantity)
        {
            item.Quantity++;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("Index", "Books");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Increase(int id)
    {
        int userId = CurrentUserId();
        var item = await _context.CartItems.Include(c => c.Book).FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        if (item == null) return NotFound();
        if (item.Quantity < item.Book!.Quantity) item.Quantity++;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Decrease(int id)
    {
        int userId = CurrentUserId();
        var item = await _context.CartItems.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        if (item == null) return NotFound();
        item.Quantity--;
        if (item.Quantity <= 0) _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout()
    {
        int userId = CurrentUserId();
        var items = await _context.CartItems.Include(c => c.Book).Where(c => c.UserId == userId).ToListAsync();
        foreach (var item in items)
        {
            if (item.Book == null || item.Book.Quantity < item.Quantity) return RedirectToAction(nameof(Index));
            item.Book.Quantity -= item.Quantity;
        }
        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync();
        return View("CheckoutSuccess");
    }
}
