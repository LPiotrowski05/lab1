using labapp.Gravity.Data;
using labapp.Gravity.Models;
using labapp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace labapp.Areas.Gravity.Controllers;

[Area("Gravity")]
public class AuthorsController : Controller
{
    private readonly GravityContext _context;
    public AuthorsController(GravityContext context) => _context = context;

    public async Task<IActionResult> Index(int page = 1, string? search = null)
    {
        const int pageSize = 20;
        IQueryable<Author> q = _context.Authors.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.AuthorName!, pattern));
        }

        var total = await q.CountAsync();
        page = Math.Clamp(page, 1, Math.Max(1, (int)Math.Ceiling(total / (double)pageSize)));

        var items = await q.OrderBy(x => x.AuthorName).ThenBy(x => x.AuthorId)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new AuthorRow(x.AuthorId, x.AuthorName, x.Books.Count))
            .ToListAsync();

        ViewBag.Search = search;
        return View(new PagedResult<AuthorRow>(items, page, pageSize, total));
    }

    public IActionResult Create() => View(new Author());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AuthorName")] Author entity)
    {
        if (!ModelState.IsValid) return View(entity);

        _context.Add(entity);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Dodano rekord.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Authors.FindAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("AuthorId,AuthorName")] Author entity)
    {
        if (id != entity.AuthorId) return NotFound();
        if (!ModelState.IsValid) return View(entity);

        try
        {
            _context.Update(entity);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Authors.AnyAsync(x => x.AuthorId == id)) return NotFound();
            throw;
        }
        TempData["Success"] = "Zapisano zmiany.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Authors.AsNoTracking().FirstOrDefaultAsync(x => x.AuthorId == id);
        if (entity == null) return NotFound();

        ViewBag.BookCount = await _context.Authors.Where(x => x.AuthorId == id)
            .Select(x => x.Books.Count).FirstOrDefaultAsync();
        return View(entity);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hasBooks = await _context.Authors.AnyAsync(x => x.AuthorId == id && x.Books.Any());
        if (hasBooks)
        {
            TempData["Error"] = "Nie można usunąć – rekord ma powiązane książki.";
            return RedirectToAction(nameof(Index));
        }

        var entity = await _context.Authors.FindAsync(id);
        if (entity != null)
        {
            _context.Authors.Remove(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Rekord został usunięty.";
        }
        return RedirectToAction(nameof(Index));
    }
}
