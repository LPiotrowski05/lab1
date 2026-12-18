using labapp.Gravity.Data;
using labapp.Gravity.Models;
using labapp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace labapp.Areas.Gravity.Controllers;

[Area("Gravity")]
public class BookLanguagesController : Controller
{
    private readonly GravityContext _context;
    public BookLanguagesController(GravityContext context) => _context = context;

    public async Task<IActionResult> Index(int page = 1, string? search = null)
    {
        const int pageSize = 20;
        IQueryable<BookLanguage> q = _context.BookLanguages.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.LanguageName!, pattern));
        }

        var total = await q.CountAsync();
        page = Math.Clamp(page, 1, Math.Max(1, (int)Math.Ceiling(total / (double)pageSize)));

        var items = await q.OrderBy(x => x.LanguageName).ThenBy(x => x.LanguageId)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new LanguageRow(x.LanguageId, x.LanguageCode, x.LanguageName, x.Books.Count))
            .ToListAsync();

        ViewBag.Search = search;
        return View(new PagedResult<LanguageRow>(items, page, pageSize, total));
    }

    public IActionResult Create() => View(new BookLanguage());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("LanguageCode,LanguageName")] BookLanguage entity)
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
        var entity = await _context.BookLanguages.FindAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("LanguageId,LanguageCode,LanguageName")] BookLanguage entity)
    {
        if (id != entity.LanguageId) return NotFound();
        if (!ModelState.IsValid) return View(entity);

        try
        {
            _context.Update(entity);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.BookLanguages.AnyAsync(x => x.LanguageId == id)) return NotFound();
            throw;
        }
        TempData["Success"] = "Zapisano zmiany.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.BookLanguages.AsNoTracking().FirstOrDefaultAsync(x => x.LanguageId == id);
        if (entity == null) return NotFound();

        ViewBag.BookCount = await _context.BookLanguages.Where(x => x.LanguageId == id)
            .Select(x => x.Books.Count).FirstOrDefaultAsync();
        return View(entity);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hasBooks = await _context.BookLanguages.AnyAsync(x => x.LanguageId == id && x.Books.Any());
        if (hasBooks)
        {
            TempData["Error"] = "Nie można usunąć – rekord ma powiązane książki.";
            return RedirectToAction(nameof(Index));
        }

        var entity = await _context.BookLanguages.FindAsync(id);
        if (entity != null)
        {
            _context.BookLanguages.Remove(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Rekord został usunięty.";
        }
        return RedirectToAction(nameof(Index));
    }
}
