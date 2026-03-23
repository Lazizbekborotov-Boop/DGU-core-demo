using DGU_Certificate.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DGU_Certificate.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalCerts  = await _db.Certificates.CountAsync();
        ViewBag.ActiveCerts = await _db.Certificates.CountAsync(c => c.Status == Models.CertificateStatus.Active);
        ViewBag.TotalUsers  = await _db.Users.CountAsync();
        return View();
    }

    public async Task<IActionResult> Search(string q = "")
    {
        ViewBag.Query = q;
        if (string.IsNullOrWhiteSpace(q))
            return View(new List<Models.Certificate>());

        var results = await _db.Certificates
            .Where(c => c.CertificateNumber.Contains(q) ||
                        c.FullName.Contains(q) ||
                        c.OrganizationName.Contains(q))
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return View(results);
    }
}
