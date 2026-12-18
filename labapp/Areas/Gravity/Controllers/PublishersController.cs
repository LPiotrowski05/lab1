using labapp.Gravity.Data;
using labapp.Gravity.Models;
using labapp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace labapp.Areas.Gravity.Controllers;

[Area("Gravity")]
public class PublishersController : Controller
{
    private readonly GravityContext _context;
    public PublishersController(GravityContext context) => _context = context;

    public async Task<IActionResult> Index(int page = 1, string? search = null)
    {
        const int pageSize = 20;
        IQueryable<Publisher> q = _context.Publishers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.PublisherName!, pattern));
        }

        var total = await q.CountAsync();
        page = Math.Clamp(page, 1, Math.Max(1, (int)Math.Ceiling(total / (double)pageSize)));

        var items = await q.OrderBy(x => x.PublisherName).ThenBy(x => x.PublisherId)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new PublisherRow(x.PublisherId, x.PublisherName, x.Books.Count))
            .ToListAsync();

        ViewBag.Search = search;
        return View(new PagedResult<PublisherRow>(items, page, pageSize, total));
    }

    public IActionResult Create() => View(new Publisher());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PublisherName")] Publisher entity)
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
        var entity = await _context.Publishers.FindAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("PublisherId,PublisherName")] Publisher entity)
    {
        if (id != entity.PublisherId) return NotFound();
        if (!ModelState.IsValid) return View(entity);

        try
        {
            _context.Update(entity);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Publishers.AnyAsync(x => x.PublisherId == id)) return NotFound();
            throw;
        }
        TempData["Success"] = "Zapisano zmiany.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var entity = await _context.Publishers.AsNoTracking().FirstOrDefaultAsync(x => x.PublisherId == id);
        if (entity == null) return NotFound();

        ViewBag.BookCount = await _context.Publishers.Where(x => x.PublisherId == id)
            .Select(x => x.Books.Count).FirstOrDefaultAsync();
        return View(entity);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hasBooks = await _context.Publishers.AnyAsync(x => x.PublisherId == id && x.Books.Any());
        if (hasBooks)
        {
            TempData["Error"] = "Nie można usunąć – rekord ma powiązane książki.";
            return RedirectToAction(nameof(Index));
        }

        var entity = await _context.Publishers.FindAsync(id);
        if (entity != null)
        {
            _context.Publishers.Remove(entity);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Rekord został usunięty.";
        }
        return RedirectToAction(nameof(Index));
    }
}
