using labapp.Services;
using Microsoft.AspNetCore.Mvc;

namespace labapp.Areas.Admin.Controllers;

[Area("Admin")]
public class PublishersController : Controller
{
    private readonly PublisherReportRepository _repo;
    public PublishersController(PublisherReportRepository repo) => _repo = repo;

    [HttpGet]
    public IActionResult Merge() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Merge(int fromId, int toId)
    {
        try
        {
            var moved = await _repo.MergePublishersAsync(fromId, toId);
            TempData["Success"] = $"Scalono wydawców: {fromId} → {toId}. Przeniesiono książek: {moved}.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Merge));
    }
}
