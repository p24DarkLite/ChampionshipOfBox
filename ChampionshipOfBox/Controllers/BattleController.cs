using ChampionshipOfBox.Models;
using ChampionshipOfBox.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChampionshipOfBox.Controllers;

public class BattleController : Controller
{
    private readonly BattleService _service;

    public BattleController(BattleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (!id.HasValue)
        {
            var now = DateTime.Now;
            var model = new BattleFormViewModel
            {
                Date = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0),
                Rounds = 12
            };
            return View(model);
        }

        var existing = await _service.GetByIdAsync(id.Value);
        if (existing == null) return NotFound();

        return View(existing);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BattleFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var error = await _service.SaveAsync(model);
        if (error != null)
        {
            ModelState.AddModelError("", error);
            return View(model);
        }

        return RedirectToAction(nameof(Overview));
    }

    [HttpGet]
    public IActionResult Overview()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetBattles(
        string? boxerName,
        string? result,
        int page = 1,
        int rows = 10,
        string? sidx = "id",
        string? sord = "asc")
    {
        var pagedResult = await _service.GetBattlesPagedAsync(boxerName, result, page, rows, sidx, sord);
        return Json(pagedResult);
    }
}