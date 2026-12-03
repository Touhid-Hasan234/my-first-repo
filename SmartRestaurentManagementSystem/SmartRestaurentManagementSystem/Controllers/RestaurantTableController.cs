using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRestaurentManagementSystem.Data;
using SmartRestaurentManagementSystem.Models;

namespace SmartRestaurentManagementSystem.Controllers;

[Authorize]
public class RestaurantTableController : Controller
{
    private readonly ApplicationDbContext _context;
    public RestaurantTableController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var tables = await _context.RestaurantTables
            .OrderBy(t => t.TableNumber)
            .ToListAsync();
        return View(tables);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RestaurantTable table)
    {
        if (!ModelState.IsValid) return View(table);
        _context.RestaurantTables.Add(table);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var table = await _context.RestaurantTables.FindAsync(id);
        return table == null ? NotFound() : View(table);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(RestaurantTable table)
    {
        if (!ModelState.IsValid) return View(table);
        _context.Update(table);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var table = await _context.RestaurantTables.FindAsync(id);
        if (table == null) return NotFound();
        table.IsOccupied = !table.IsOccupied;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var table = await _context.RestaurantTables.FindAsync(id);
        if (table == null) return NotFound();
        _context.RestaurantTables.Remove(table);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}