using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebLabs.Models;
using WebLabs.Services;

namespace WebLabs.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ScheduleController(ScheduleService schedule, SchedulePdfService pdf) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(int? day)
    {
        if (!ModelState.IsValid || day is < 1 or > 6) return BadRequest();
        var all = await schedule.GetAsync(UserId);
        return View(new ScheduleViewModel
        {
            SelectedDay = day, WeekCount = all.Count,
            Lessons = day.HasValue ? all.Where(x => x.Day == day).ToArray() : all
        });
    }

    [HttpGet]
    public async Task<IActionResult> ExportPdf(int? day)
    {
        if (!ModelState.IsValid || day is < 1 or > 6) return BadRequest();
        var all = await schedule.GetAsync(UserId);
        var lessons = day.HasValue ? all.Where(x => x.Day == day).ToArray() : all;
        var bytes = pdf.Create(lessons, day);
        return File(bytes, "application/pdf",
            day.HasValue ? $"schedule-day-{day.Value}.pdf" : "schedule-week.pdf");
    }

    [HttpGet]
    public IActionResult Create() => View(new LessonInput());

    [HttpPost]
    public async Task<IActionResult> Create(LessonInput input)
    {
        if (!ModelState.IsValid) return View(input);
        if (!await schedule.AddAsync(UserId, input))
        {
            ModelState.AddModelError("", "В это время уже есть занятие. Проверьте день и время.");
            return View(input);
        }
        TempData["Notice"] = "Занятие добавлено.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await schedule.DeleteAsync(UserId, id)) return NotFound();
        TempData["Notice"] = "Занятие удалено.";
        return RedirectToAction(nameof(Index));
    }
}
