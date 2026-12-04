using labapp.Data;
using labapp.Models;
using Microsoft.EntityFrameworkCore;

namespace labapp.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _db;
    public BookService(AppDbContext db) => _db = db;

    public async Task<PagedResult<Book>> GetPageAsync(int page, int pageSize, string? search = null,
                                                      string? sort = null, string? dir = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        IQueryable<Book> q = _db.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            q = q.Where(b => EF.Functions.Like(b.Title, pattern) || EF.Functions.Like(b.Isbn, pattern));
        }

        var total = await q.CountAsync();

        bool desc = string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase);
        IOrderedQueryable<Book> ordered = (sort?.ToLowerInvariant(), desc) switch
        {
            ("price", false) => q.OrderBy(b => (double)b.Price),
            ("price", true) => q.OrderByDescending(b => (double)b.Price),
            ("date", false) => q.OrderBy(b => b.PublicationDate),
            ("date", true) => q.OrderByDescending(b => b.PublicationDate),
            ("title", true) => q.OrderByDescending(b => b.Title),
            _ => q.OrderBy(b => b.Title)
        };

        var items = await ordered.ThenBy(b => b.Id)
                                 .Skip((page - 1) * pageSize).Take(pageSize)
                                 .ToListAsync();

        return new PagedResult<Book>(items, page, pageSize, total);
    }

    public async Task<Book?> GetByIdAsync(int id) =>
        await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);

    public async Task<Book?> GetByIsbnAsync(string isbn) =>
        await _db.Books.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Isbn.Replace("-", "").Replace(" ", "") == isbn);

    public async Task<List<Book>> GetByYearAsync(int year)
    {
        var from = new DateTime(year, 1, 1);
        var to = from.AddYears(1);
        return await _db.Books.AsNoTracking()
            .Where(b => b.PublicationDate >= from && b.PublicationDate < to)
            .OrderBy(b => b.Title)
            .ToListAsync();
    }

    public async Task<Book> AddAsync(Book book)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return book;
    }

    public async Task<bool> UpdateAsync(Book book)
    {
        var existing = await _db.Books.FindAsync(book.Id);
        if (existing is null) return false;

        existing.Title = book.Title;
        existing.Isbn = book.Isbn;
        existing.PublicationDate = book.PublicationDate;
        existing.NumPages = book.NumPages;
        existing.Price = book.Price;
        existing.Author = book.Author;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Books.FindAsync(id);
        if (existing is null) return false;

        _db.Books.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null) =>
        await _db.Books.AnyAsync(b => b.Isbn == isbn && (excludeId == null || b.Id != excludeId));
}