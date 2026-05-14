using BookStoreMvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStoreMvc.Controllers;

public class BooksController : Controller
{
    private readonly ApplicationDbContext _context;
    public BooksController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? search, string? category)
    {
        var query = _context.Books.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var lowerSearch = search.ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(lowerSearch) || b.Author.ToLower().Contains(lowerSearch));
        }
        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(b => b.Category == category);
        }

        ViewBag.Categories = await _context.Books.Select(b => b.Category).Distinct().ToListAsync();
        return View(await query.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();
        return View(book);
    }
}
