using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRestaurentManagementSystem.Data;
using SmartRestaurentManagementSystem.Models;

namespace SmartRestaurentManagementSystem.Controllers;

[Authorize]
public class FoodCategoryController : Controller
{
    private readonly ApplicationDbContext _context;
    public FoodCategoryController(ApplicationDbContext context) => _context = context;

    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var data = await _context.FoodCategories
            .OrderByDescending(c => c.Id)
            .Select(c => new { c.Id, c.Name, c.Description, c.IsActive })
            .ToListAsync();
        return Json(data);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FoodCategory category)
    {
        if (!ModelState.IsValid) return View(category);
        _context.FoodCategories.Add(category);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _context.FoodCategories.FindAsync(id);
        return category == null ? NotFound() : View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(FoodCategory category)
    {
        if (!ModelState.IsValid) return View(category);
        _context.Update(category);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.FoodCategories.FindAsync(id);
        if (category == null) return NotFound();
        _context.FoodCategories.Remove(category);
        await _context.SaveChangesAsync();
        return Ok();
    }
}