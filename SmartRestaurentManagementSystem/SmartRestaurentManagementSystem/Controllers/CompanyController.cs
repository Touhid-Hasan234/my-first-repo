using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SmartRestaurentManagementSystem.Data;
using SmartRestaurentManagementSystem.Models;

namespace SmartRestaurentManagementSystem.Controllers;

[Authorize]
public class CompanyController : Controller
{
    private readonly ApplicationDbContext _context;
    public CompanyController(ApplicationDbContext context) => _context = context;

    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> GetCompanies()
    {
        var data = await _context.Companies
            .OrderByDescending(c => c.Id)
            .Select(c => new { c.Id, c.Name, c.Address, c.Phone, c.Email, c.IsActive })
            .ToListAsync();
        return Json(data);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Company company)
    {
        if (!ModelState.IsValid) return View(company);
        _context.Companies.Add(company);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var company = await _context.Companies.FindAsync(id);
        return company == null ? NotFound() : View(company);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Company company)
    {
        if (!ModelState.IsValid) return View(company);
        _context.Update(company);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var company = await _context.Companies.FindAsync(id);
        if (company == null) return NotFound();
        _context.Companies.Remove(company);
        await _context.SaveChangesAsync();
        return Ok();
    }

    public async Task<IActionResult> ExportExcel()
    {
        var list = await _context.Companies.OrderBy(c => c.Id).ToListAsync();
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Companies");
        ws.Cell(1, 1).Value = "ID";
        ws.Cell(1, 2).Value = "Company Name";
        ws.Cell(1, 3).Value = "Address";
        ws.Cell(1, 4).Value = "Phone";
        ws.Cell(1, 5).Value = "Email";
        ws.Cell(1, 6).Value = "Status";
        ws.Row(1).Style.Font.Bold = true;

        int row = 2;
        foreach (var c in list)
        {
            ws.Cell(row, 1).Value = c.Id;
            ws.Cell(row, 2).Value = c.Name;
            ws.Cell(row, 3).Value = c.Address;
            ws.Cell(row, 4).Value = c.Phone;
            ws.Cell(row, 5).Value = c.Email;
            ws.Cell(row, 6).Value = c.IsActive ? "Active" : "Inactive";
            row++;
        }
        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Companies.xlsx");
    }

    public async Task<IActionResult> ExportPdf()
    {
        var list = await _context.Companies.OrderBy(c => c.Id).ToListAsync();
        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.Header().Text("Smart Restaurant - Company List").FontSize(18).Bold().FontColor(Colors.Blue.Darken2);
                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        cols.ConstantColumn(40);
                        cols.RelativeColumn(2);
                        cols.RelativeColumn(2);
                        cols.RelativeColumn(1.5f);
                        cols.RelativeColumn(1);
                    });

                    table.Header(h =>
                    {
                        h.Cell().Text("ID").Bold();
                        h.Cell().Text("Name").Bold();
                        h.Cell().Text("Address").Bold();
                        h.Cell().Text("Phone").Bold();
                        h.Cell().Text("Status").Bold();
                    });

                    foreach (var c in list)
                    {
                        table.Cell().Text(c.Id.ToString());
                        table.Cell().Text(c.Name);
                        table.Cell().Text(c.Address ?? "-");
                        table.Cell().Text(c.Phone ?? "-");
                        table.Cell().Text(c.IsActive ? "Active" : "Inactive");
                    }
                });
            });
        }).GeneratePdf();

        return File(pdf, "application/pdf", "Companies.pdf");
    }
}