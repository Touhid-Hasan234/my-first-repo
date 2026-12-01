using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRestaurentManagementSystem.Models;

namespace SmartRestaurentManagementSystem.Controllers;

[Authorize]
public class RoleController : Controller
{
    private readonly RoleManager<ApplicationRole> _roleManager;
    public RoleController(RoleManager<ApplicationRole> roleManager) => _roleManager = roleManager;

    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> GetRoles()
    {
        var data = await _roleManager.Roles
            .Select(r => new { r.Id, r.Name, r.Description, r.IsActive })
            .ToListAsync();
        return Json(data);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ApplicationRole role)
    {
        if (string.IsNullOrWhiteSpace(role.Name))
        {
            ModelState.AddModelError("Name", "Role name is required.");
            return View(role);
        }
        var result = await _roleManager.CreateAsync(role);
        if (result.Succeeded) return RedirectToAction(nameof(Index));
        foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
        return View(role);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());
        return role == null ? NotFound() : View(role);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ApplicationRole model)
    {
        var role = await _roleManager.FindByIdAsync(model.Id.ToString());
        if (role == null) return NotFound();
        role.Name = model.Name;
        role.Description = model.Description;
        role.IsActive = model.IsActive;
        var result = await _roleManager.UpdateAsync(role);
        if (result.Succeeded) return RedirectToAction(nameof(Index));
        foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());
        if (role == null) return NotFound();
        await _roleManager.DeleteAsync(role);
        return Ok();
    }
}