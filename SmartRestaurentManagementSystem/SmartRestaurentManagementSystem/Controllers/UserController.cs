using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartRestaurentManagementSystem.Data;
using SmartRestaurentManagementSystem.Models;

namespace SmartRestaurentManagementSystem.Controllers;

[Authorize]
public class UserController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly ApplicationDbContext _context;

    public UserController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }

    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userManager.Users.Include(u => u.Company).ToListAsync();
        var list = new List<object>();
        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            list.Add(new
            {
                u.Id,
                u.FullName,
                u.Email,
                CompanyName = u.Company?.Name ?? "N/A",
                Role = roles.FirstOrDefault() ?? "None",
                u.IsActive
            });
        }
        return Json(list);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Companies = new SelectList(_context.Companies, "Id", "Name");
        ViewBag.Roles = new SelectList(_roleManager.Roles, "Name", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ApplicationUser user, string password, string selectedRole)
    {
        user.UserName = user.Email;
        user.EmailConfirmed = true;
        var result = await _userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(selectedRole))
                await _userManager.AddToRoleAsync(user, selectedRole);
            return RedirectToAction(nameof(Index));
        }
        foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
        ViewBag.Companies = new SelectList(_context.Companies, "Id", "Name", user.CompanyId);
        ViewBag.Roles = new SelectList(_roleManager.Roles, "Name", "Name", selectedRole);
        return View(user);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null) return NotFound();
        var userRoles = await _userManager.GetRolesAsync(user);
        ViewBag.Companies = new SelectList(_context.Companies, "Id", "Name", user.CompanyId);
        ViewBag.Roles = new SelectList(_roleManager.Roles, "Name", "Name", userRoles.FirstOrDefault());
        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ApplicationUser model, string selectedRole)
    {
        var user = await _userManager.FindByIdAsync(model.Id.ToString());
        if (user == null) return NotFound();
        user.FullName = model.FullName;
        user.Email = model.Email;
        user.UserName = model.Email;
        user.CompanyId = model.CompanyId;
        user.IsActive = model.IsActive;
       
        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!string.IsNullOrEmpty(selectedRole))
                await _userManager.AddToRoleAsync(user, selectedRole);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null) return NotFound();
        await _userManager.DeleteAsync(user);
        return Ok();
    }
}