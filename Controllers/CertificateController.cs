using DGU_Certificate.Data;
using DGU_Certificate.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DGU_Certificate.Controllers;

public class CertificateController : Controller
{
    private readonly AppDbContext _db;
    public CertificateController(AppDbContext db) => _db = db;

    // GET /Certificate/Details/DGU-2024-00001
    public async Task<IActionResult> Details(string id)
    {
        var cert = await _db.Certificates.Include(c => c.User)
            .FirstOrDefaultAsync(c => c.CertificateNumber == id);
        if (cert == null) return NotFound();

        string verifyUrl = QrCodeHelper.GetVerifyUrl(cert.CertificateNumber, Request);
        ViewBag.QrSvgBase64 = QrCodeHelper.GenerateQrSvgBase64(verifyUrl);
        ViewBag.VerifyUrl   = verifyUrl;
        return View(cert);
    }

    // GET /verify/DGU-2024-00001
    public async Task<IActionResult> Verify(string id)
    {
        var cert = await _db.Certificates.FirstOrDefaultAsync(c => c.CertificateNumber == id);
        if (cert == null)
        {
            ViewBag.IsValid = false;
            ViewBag.Message = $"'{id}' raqamli sertifikat topilmadi.";
            return View();
        }
        ViewBag.IsValid = cert.IsValid;
        ViewBag.Message = cert.IsValid
            ? "Sertifikat haqiqiy va faol."
            : "Sertifikat faol emas yoki muddati tugagan.";
        return View(cert);
    }

    // GET /Certificate/PrintPdf/DGU-2024-00001
    // Brauzerda chiroyli HTML ko'rsatadi — Ctrl+P → "Save as PDF"
    public async Task<IActionResult> PrintPdf(string id)
    {
        var cert = await _db.Certificates.FirstOrDefaultAsync(c => c.CertificateNumber == id);
        if (cert == null) return NotFound();

        string verifyUrl   = QrCodeHelper.GetVerifyUrl(cert.CertificateNumber, Request);
        string qrSvgBase64 = QrCodeHelper.GenerateQrSvgBase64(verifyUrl);
        string html        = PdfHelper.GenerateCertificateHtml(cert, qrSvgBase64, verifyUrl);

        return Content(html, "text/html", System.Text.Encoding.UTF8);
    }

    // Qisqa alias — eski URL lar uchun
    public Task<IActionResult> DownloadPdf(string id) => PrintPdf(id);
    public Task<IActionResult> ViewPdf(string id)     => PrintPdf(id);
}
