using labapp.Services;
using Microsoft.AspNetCore.Mvc;

namespace labapp.Areas.Gravity.Controllers;

[Area("Gravity")]
public class ReportsController : Controller
{
    private readonly PublisherReportRepository _repo;
    public ReportsController(PublisherReportRepository repo) => _repo = repo;

    public async Task<IActionResult> Index(string? search, int top = 20)
    {
        top = Math.Clamp(top, 1, 200);
        ViewBag.Search = search;
        ViewBag.Top = top;
        return View(await _repo.GetStatsAsync(search, top));
    }
}
