using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartRestaurentManagementSystem.Data;
using SmartRestaurentManagementSystem.Models;

namespace SmartRestaurentManagementSystem.Controllers;

[Authorize]
public class MenuItemController : Controller
{
    private readonly ApplicationDbContext _context;
    public MenuItemController(ApplicationDbContext context) => _context = context;

    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> GetMenuItems()
    {
        var data = await _context.MenuItems
            .Include(m => m.FoodCategory)
            .OrderByDescending(m => m.Id)
            .Select(m => new
            {
                m.Id,
                m.Name,
                CategoryName = m.FoodCategory != null ? m.FoodCategory.Name : "N/A",
                m.Price,
                m.IsAvailable
            })
            .ToListAsync();
        return Json(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Categories = new SelectList(_context.FoodCategories.Where(c => c.IsActive), "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MenuItem item)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = new SelectList(_context.FoodCategories.Where(c => c.IsActive), "Id", "Name", item.FoodCategoryId);
            return View(item);
        }
        _context.MenuItems.Add(item);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _context.MenuItems.FindAsync(id);
        if (item == null) return NotFound();
        ViewBag.Categories = new SelectList(_context.FoodCategories.Where(c => c.IsActive), "Id", "Name", item.FoodCategoryId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MenuItem item)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = new SelectList(_context.FoodCategories.Where(c => c.IsActive), "Id", "Name", item.FoodCategoryId);
            return View(item);
        }
        _context.Update(item);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.MenuItems.FindAsync(id);
        if (item == null) return NotFound();
        _context.MenuItems.Remove(item);
        await _context.SaveChangesAsync();
        return Ok();
    }
}