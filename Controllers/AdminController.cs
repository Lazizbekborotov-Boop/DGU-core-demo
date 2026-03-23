using DGU_Certificate.Data;
using DGU_Certificate.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DGU_Certificate.Controllers;

public class AdminController : Controller
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AdminController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    private bool IsAdmin => HttpContext.Session.GetString("IsAdmin") == "true";

    private IActionResult RequireAdmin()
    {
        if (!IsAdmin) return RedirectToAction("Login");
        return null!;
    }

    // ============ AUTH ============

    [HttpGet]
    public IActionResult Login()
    {
        if (IsAdmin) return RedirectToAction("Dashboard");
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password, bool rememberMe = false)
    {
        var adminUser = _config["AdminSettings:Username"];
        var adminPass = _config["AdminSettings:Password"];

        if (username == adminUser && password == adminPass)
        {
            HttpContext.Session.SetString("IsAdmin", "true");
            HttpContext.Session.SetString("AdminName", username);
            return RedirectToAction("Dashboard");
        }

        ViewBag.Error = "Login yoki parol noto'g'ri!";
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    // ============ DASHBOARD ============

    public async Task<IActionResult> Dashboard()
    {
        var check = RequireAdmin(); if (check != null) return check;

        ViewBag.TotalCerts  = await _db.Certificates.CountAsync();
        ViewBag.ActiveCerts = await _db.Certificates.CountAsync(c => c.Status == CertificateStatus.Active);
        ViewBag.TotalUsers  = await _db.Users.CountAsync();
        ViewBag.RecentCerts = await _db.Certificates
            .OrderByDescending(c => c.CreatedAt).Take(6).ToListAsync();

        return View();
    }

    // ============ SERTIFIKATLAR ============

    public async Task<IActionResult> Certificates(string search = "", int page = 1)
    {
        var check = RequireAdmin(); if (check != null) return check;

        int pageSize = 10;
        var query = _db.Certificates.AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(c =>
                c.CertificateNumber.Contains(search) ||
                c.FullName.Contains(search) ||
                c.OrganizationName.Contains(search));

        int total = await query.CountAsync();
        var certs = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.Search   = search;
        ViewBag.Page     = page;
        ViewBag.PageSize = pageSize;
        ViewBag.Total    = total;
        ViewBag.Pages    = (int)Math.Ceiling((double)total / pageSize);

        return View(certs);
    }

    [HttpGet]
    public async Task<IActionResult> CreateCertificate()
    {
        var check = RequireAdmin(); if (check != null) return check;
        ViewBag.Users = await _db.Users.Where(u => u.IsActive).ToListAsync();
        return View(new Certificate
        {
            IssuedDate = DateTime.Today,
            ExpiryDate = DateTime.Today.AddYears(3),
            SignedBy = "Bahodir Toshmatov",
            SignedByTitle = "Adliya vaziri"
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateCertificate(Certificate model)
    {
        var check = RequireAdmin(); if (check != null) return check;

        if (ModelState.IsValid)
        {
            int maxId = _db.Certificates.Any() ? await _db.Certificates.MaxAsync(c => c.Id) : 0;
            model.CertificateNumber = $"DGU-{DateTime.Now.Year}-{(maxId + 1):D5}";
            model.QrCodeData = model.CertificateNumber;
            model.CreatedAt  = DateTime.Now;

            _db.Certificates.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Sertifikat {model.CertificateNumber} muvaffaqiyatli yaratildi!";
            return RedirectToAction("Certificates");
        }

        ViewBag.Users = await _db.Users.Where(u => u.IsActive).ToListAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> EditCertificate(int id)
    {
        var check = RequireAdmin(); if (check != null) return check;
        var cert = await _db.Certificates.FindAsync(id);
        if (cert == null) return NotFound();
        ViewBag.Users = await _db.Users.Where(u => u.IsActive).ToListAsync();
        return View(cert);
    }

    [HttpPost]
    public async Task<IActionResult> EditCertificate(Certificate model)
    {
        var check = RequireAdmin(); if (check != null) return check;

        if (ModelState.IsValid)
        {
            var cert = await _db.Certificates.FindAsync(model.Id);
            if (cert == null) return NotFound();

            cert.FullName         = model.FullName;
            cert.OrganizationName = model.OrganizationName;
            cert.Address          = model.Address;
            cert.CertificateTitle = model.CertificateTitle;
            cert.Description      = model.Description;
            cert.IssuedDate       = model.IssuedDate;
            cert.ExpiryDate       = model.ExpiryDate;
            cert.SignedBy         = model.SignedBy;
            cert.SignedByTitle     = model.SignedByTitle;
            cert.Status           = model.Status;
            cert.UserId           = model.UserId;

            await _db.SaveChangesAsync();
            TempData["Success"] = "Sertifikat muvaffaqiyatli yangilandi!";
            return RedirectToAction("Certificates");
        }

        ViewBag.Users = await _db.Users.Where(u => u.IsActive).ToListAsync();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCertificate(int id)
    {
        var check = RequireAdmin(); if (check != null) return check;
        var cert = await _db.Certificates.FindAsync(id);
        if (cert != null)
        {
            _db.Certificates.Remove(cert);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Sertifikat o'chirildi.";
        }
        return RedirectToAction("Certificates");
    }

    // ============ FOYDALANUVCHILAR ============

    public async Task<IActionResult> Users(string search = "")
    {
        var check = RequireAdmin(); if (check != null) return check;
        var query = _db.Users.AsQueryable();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(u =>
                u.FullName.Contains(search) ||
                u.Email.Contains(search));

        ViewBag.Search = search;
        return View(await query.OrderBy(u => u.FullName).ToListAsync());
    }

    [HttpGet]
    public IActionResult CreateUser()
    {
        var check = RequireAdmin(); if (check != null) return check;
        return View(new AppUser());
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(AppUser model)
    {
        var check = RequireAdmin(); if (check != null) return check;
        if (ModelState.IsValid)
        {
            model.RegisteredAt = DateTime.Now;
            _db.Users.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Foydalanuvchi muvaffaqiyatli qo'shildi!";
            return RedirectToAction("Users");
        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> EditUser(int id)
    {
        var check = RequireAdmin(); if (check != null) return check;
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        return View(user);
    }

    [HttpPost]
    public async Task<IActionResult> EditUser(AppUser model)
    {
        var check = RequireAdmin(); if (check != null) return check;
        if (ModelState.IsValid)
        {
            var user = await _db.Users.FindAsync(model.Id);
            if (user == null) return NotFound();
            user.FullName       = model.FullName;
            user.Email          = model.Email;
            user.Phone          = model.Phone;
            user.Organization   = model.Organization;
            user.IdentityNumber = model.IdentityNumber;
            user.IsActive       = model.IsActive;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Foydalanuvchi yangilandi!";
            return RedirectToAction("Users");
        }
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var check = RequireAdmin(); if (check != null) return check;
        var user = await _db.Users.FindAsync(id);
        if (user != null)
        {
            user.IsActive = false;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Foydalanuvchi o'chirildi.";
        }
        return RedirectToAction("Users");
    }
}
