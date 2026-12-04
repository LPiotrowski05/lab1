using System.Text;
using labapp.Filters;
using labapp.Models;
using labapp.Services;
using Microsoft.AspNetCore.Mvc;

namespace labapp.Controllers;

[ServiceFilter(typeof(LogActionFilter), Order = 1)]
[SecondLog(Order = 2)]
[MeasureTime]
public class BookController : Controller
{
    private readonly IBookService _books;
    public BookController(IBookService books) => _books = books;


    public async Task<IActionResult> Index(int page = 1, int pageSize = 5, string? search = null,
                                           string? sort = null, string? dir = null)
    {
        var result = await _books.GetPageAsync(page, pageSize, search, sort, dir);
        ViewBag.Search = search;
        ViewBag.Sort = sort;
        ViewBag.Dir = dir;
        return View(result);
    }

    [HttpGet("Book/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null) return NotFound();
        return View(book);
    }

    [HttpGet]
    public IActionResult Create() => View(new BookFormViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(BookFormViewModel vm)
    {
        if (await _books.IsbnExistsAsync(vm.Isbn))
            ModelState.AddModelError(nameof(vm.Isbn), "Książka z takim ISBN już istnieje");

        if (!ModelState.IsValid) return View(vm);

        await _books.AddAsync(ToBook(vm));

        TempData["Success"] = $"Dodano książkę „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null) return NotFound();
        return View(new BookFormViewModel
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            PublicationDate = book.PublicationDate,
            NumPages = book.NumPages,
            Price = book.Price,
            Author = book.Author
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, BookFormViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        if (await _books.IsbnExistsAsync(vm.Isbn, id))
            ModelState.AddModelError(nameof(vm.Isbn), "Inna książka ma już taki ISBN");

        if (!ModelState.IsValid) return View(vm);

        var book = ToBook(vm);
        book.Id = id;
        if (!await _books.UpdateAsync(book)) return NotFound();

        TempData["Success"] = $"Zapisano zmiany w książce „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null) return NotFound();
        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!await _books.DeleteAsync(id)) return NotFound();

        TempData["Success"] = "Książka została usunięta.";
        return RedirectToAction(nameof(Index));
    }

    private static Book ToBook(BookFormViewModel vm) => new()
    {
        Title = vm.Title,
        Isbn = vm.Isbn,
        PublicationDate = vm.PublicationDate,
        NumPages = vm.NumPages,
        Price = vm.Price,
        Author = vm.Author
    };


    public async Task<IActionResult> ByYear(int year)
    {
        var list = await _books.GetByYearAsync(year);
        return View("Index", SinglePage(list));
    }

    public async Task<IActionResult> ByIsbn(string isbn)
    {
        var book = await _books.GetByIsbnAsync(isbn);
        if (book is null) return NotFound();
        return RedirectToAction(nameof(Details), new { id = book.Id });
    }

    public async Task<IActionResult> Archive(int year, int month)
    {
        var list = await _books.GetByYearAsync(year);
        return View("Index", SinglePage(list));
    }

    private static PagedResult<Book> SinglePage(List<Book> list) =>
        new(list, 1, Math.Max(list.Count, 1), list.Count);

    public IActionResult Hello() => Content("Witaj w BookStore!", "text/plain; charset=utf-8");

    public IActionResult Status(int code = 200) => StatusCode(code);

    public IActionResult Echo([FromQuery] string name = "nieznajomy", [FromQuery] int count = 1) =>
        Content(string.Join("\n", Enumerable.Repeat($"Cześć, {name}!", Math.Clamp(count, 1, 20))));

    public IActionResult Square(int id) => Content($"{id}^2 = {id * id}");

    [HttpPost]
    public IActionResult Import([FromBody] BookDto dto) =>
        Json(new { received = dto.Title, dto.Isbn, dto.Price });

    public IActionResult Inspect()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Method: {Request.Method}");
        sb.AppendLine($"Path:   {Request.Path}{Request.QueryString}");
        foreach (var h in Request.Headers) sb.AppendLine($"{h.Key}: {h.Value}");
        return Content(sb.ToString(), "text/plain; charset=utf-8");
    }

    public IActionResult Sum(int a, int b)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Content((a + b).ToString());
    }

    public IActionResult UserAgent() => Content(Request.Headers.UserAgent.ToString());

    public IActionResult Health() => Json(new { status = "ok", time = DateTime.Now });
}