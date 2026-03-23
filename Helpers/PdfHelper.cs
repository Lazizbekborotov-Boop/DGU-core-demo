using DGU_Certificate.Models;
using System.Text;

namespace DGU_Certificate.Helpers;

public static class PdfHelper
{
    public static string GenerateCertificateHtml(Certificate cert, string qrSvgBase64, string verifyUrl)
    {
        var issued  = cert.IssuedDate.ToString("dd MMMM yyyy");
        var expiry  = cert.ExpiryDate.HasValue
            ? cert.ExpiryDate.Value.ToString("dd MMMM yyyy")
            : "Muddatsiz";

        var statusText  = cert.Status switch
        {
            CertificateStatus.Active    => "FAOL",
            CertificateStatus.Suspended => "TO'XTATILGAN",
            CertificateStatus.Revoked   => "BEKOR QILINGAN",
            _                           => "MUDDATI TUGAGAN"
        };
        var statusColor = cert.IsValid ? "#27ae60" : "#c0392b";

        var qrImg = string.IsNullOrEmpty(qrSvgBase64)
            ? ""
            : "<img src='data:image/svg+xml;base64," + qrSvgBase64 + "' width='130' height='130' alt='QR'/>";

        var desc = string.IsNullOrEmpty(cert.Description)
            ? ""
            : "<p class='desc'>" + cert.Description + "</p>";

        var addr = string.IsNullOrEmpty(cert.Address)
            ? ""
            : "<div class='info-item'><span class='lbl'>Manzil</span><span>" + cert.Address + "</span></div>";

        var validBanner = cert.IsValid
            ? "&#10003;&nbsp; SERTIFIKAT FAOL VA HAQIQIY"
            : "&#10007;&nbsp; SERTIFIKAT FAOL EMAS";

        var sb = new StringBuilder();

        sb.Append("<!DOCTYPE html><html lang='uz'><head>");
        sb.Append("<meta charset='UTF-8'/>");
        sb.Append("<title>Sertifikat " + cert.CertificateNumber + "</title>");
        sb.Append("<link href='https://fonts.googleapis.com/css2?family=Playfair+Display:wght@400;700&family=Source+Sans+3:wght@300;400;600&display=swap' rel='stylesheet'/>");
        sb.Append("<style>");

        // Reset
        sb.Append("*{box-sizing:border-box;margin:0;padding:0;}");
        sb.Append("body{font-family:'Source Sans 3',Arial,sans-serif;background:#f0f2f8;display:flex;align-items:center;justify-content:center;min-height:100vh;padding:20px;}");

        // Page
        sb.Append(".page{width:297mm;min-height:210mm;background:white;display:flex;flex-direction:column;box-shadow:0 8px 40px rgba(0,0,0,.2);position:relative;overflow:hidden;}");
        sb.Append(".page::before{content:'';position:absolute;left:0;top:0;bottom:0;width:14px;background:linear-gradient(180deg,#0c234b,#163a7a);}");
        sb.Append(".page::after{content:'';position:absolute;left:14px;top:0;bottom:0;width:3px;background:#b48c3c;}");

        // Header
        sb.Append(".header{background:linear-gradient(135deg,#0c234b 0%,#163a7a 100%);color:white;padding:28px 50px 24px 40px;text-align:center;position:relative;}");
        sb.Append(".header::after{content:'';position:absolute;bottom:0;left:0;right:0;height:3px;background:linear-gradient(90deg,#b48c3c,#e6c878,#b48c3c);}");
        sb.Append(".header .org{font-size:11px;letter-spacing:3px;opacity:.7;text-transform:uppercase;margin-bottom:8px;}");
        sb.Append(".header h1{font-family:'Playfair Display',serif;font-size:22px;font-weight:700;margin-bottom:8px;}");
        sb.Append(".cert-num-box{display:inline-block;border:1px solid #b48c3c;background:rgba(180,140,60,.2);color:#e6c878;padding:4px 20px;border-radius:20px;font-size:13px;font-weight:700;letter-spacing:1.5px;}");

        // Body
        sb.Append(".body{display:flex;flex:1;padding:0;}");
        sb.Append(".main{flex:1;padding:28px 28px 24px 44px;}");
        sb.Append(".side{width:170px;border-left:2px solid #eef0f8;display:flex;flex-direction:column;align-items:center;justify-content:center;padding:24px 16px;}");
        sb.Append(".side .qr-label{font-size:10px;color:#9ca3af;text-align:center;margin-top:8px;line-height:1.4;}");

        // Name
        sb.Append(".given-to{font-size:10px;color:#9ca3af;letter-spacing:2px;text-transform:uppercase;margin-bottom:6px;}");
        sb.Append(".person-name{font-family:'Playfair Display',serif;font-size:28px;font-weight:700;color:#0c234b;border-bottom:2px solid #b48c3c;padding-bottom:10px;margin-bottom:16px;}");

        // Title box
        sb.Append(".title-box{background:#f5f7fa;border-left:4px solid #b48c3c;padding:12px 16px;border-radius:0 6px 6px 0;margin-bottom:14px;}");
        sb.Append(".title-box .tl{font-size:10px;color:#9ca3af;font-weight:700;letter-spacing:1px;text-transform:uppercase;}");
        sb.Append(".title-box .tv{font-family:'Playfair Display',serif;font-size:16px;color:#0c234b;margin-top:4px;}");

        // Desc
        sb.Append(".desc{font-size:13px;color:#374151;line-height:1.6;margin-bottom:16px;}");

        // Info grid
        sb.Append(".info-grid{display:grid;grid-template-columns:1fr 1fr;gap:12px 20px;margin-bottom:16px;}");
        sb.Append(".info-item{display:flex;flex-direction:column;gap:2px;}");
        sb.Append(".info-item .lbl{font-size:10px;font-weight:700;color:#9ca3af;letter-spacing:1px;text-transform:uppercase;}");
        sb.Append(".info-item span:not(.lbl){font-size:13px;color:#1f2937;}");

        // Footer row
        sb.Append(".footer-row{display:flex;justify-content:space-between;align-items:flex-end;border-top:1px solid #e5e7eb;padding-top:16px;margin-top:8px;}");
        sb.Append(".date-col .dl{font-size:10px;color:#9ca3af;font-weight:700;letter-spacing:1px;text-transform:uppercase;}");
        sb.Append(".date-col .dv{font-size:13px;color:#1f2937;margin-top:2px;}");
        sb.Append(".sig-col{text-align:right;}");
        sb.Append(".sig-line{border-top:1.5px solid #0c234b;width:180px;margin:0 0 6px auto;}");
        sb.Append(".sig-name{font-weight:700;color:#0c234b;font-size:13px;}");
        sb.Append(".sig-title{font-size:11px;color:#9ca3af;}");

        // Status bar
        sb.Append(".status-bar{background:" + statusColor + ";color:white;text-align:center;font-size:11px;font-weight:700;letter-spacing:2px;padding:6px;}");

        // No-print button
        sb.Append(".no-print{position:fixed;top:16px;right:16px;z-index:999;display:flex;gap:8px;}");
        sb.Append(".btn-print{background:#0c234b;color:white;border:none;padding:10px 20px;border-radius:6px;font-size:14px;cursor:pointer;font-family:inherit;}");
        sb.Append(".btn-close{background:#6b7280;color:white;border:none;padding:10px 16px;border-radius:6px;font-size:14px;cursor:pointer;}");

        // Print media
        sb.Append("@media print{body{background:white;padding:0;}.page{box-shadow:none;width:100%;min-height:auto;}.no-print{display:none !important;}}");

        sb.Append("</style></head><body>");

        // Print button
        sb.Append("<div class='no-print'>");
        sb.Append("<button class='btn-print' onclick='window.print()'>&#128438; PDF sifatida saqlash</button>");
        sb.Append("<button class='btn-close' onclick='window.close()'>&#10005;</button>");
        sb.Append("</div>");

        // Page
        sb.Append("<div class='page'>");

        // Header
        sb.Append("<div class='header'>");
        sb.Append("<div class='org'>O'zbekiston Respublikasi Adliya Vazirligi &nbsp;&middot;&nbsp; Ministry of Justice</div>");
        sb.Append("<h1>DAVLAT GUVOHNOMASI &nbsp;/&nbsp; STATE CERTIFICATE</h1>");
        sb.Append("<div class='cert-num-box'>&#8470;&nbsp;&nbsp;" + cert.CertificateNumber + "</div>");
        sb.Append("</div>");

        // Body
        sb.Append("<div class='body'>");

        // Main
        sb.Append("<div class='main'>");
        sb.Append("<div class='given-to'>Berildi &nbsp;/&nbsp; Issued to</div>");
        sb.Append("<div class='person-name'>" + cert.FullName.ToUpper() + "</div>");

        sb.Append("<div class='title-box'>");
        sb.Append("<div class='tl'>Sertifikat mavzusi</div>");
        sb.Append("<div class='tv'>" + cert.CertificateTitle + "</div>");
        sb.Append("</div>");

        sb.Append(desc);

        sb.Append("<div class='info-grid'>");
        sb.Append("<div class='info-item'><span class='lbl'>Tashkilot</span><span>" + cert.OrganizationName + "</span></div>");
        sb.Append(addr);
        sb.Append("<div class='info-item'><span class='lbl'>Holat</span><span style='color:" + statusColor + ";font-weight:700;'>" + statusText + "</span></div>");
        sb.Append("</div>");

        // Footer row
        sb.Append("<div class='footer-row'>");
        sb.Append("<div>");
        sb.Append("<div class='date-col'><div class='dl'>Berilgan sana</div><div class='dv'>" + issued + "</div></div>");
        sb.Append("<div class='date-col' style='margin-top:8px;'><div class='dl'>Amal qilish muddati</div><div class='dv'>" + expiry + "</div></div>");
        sb.Append("</div>");

        sb.Append("<div class='sig-col'>");
        sb.Append("<div class='sig-line'></div>");
        sb.Append("<div class='sig-name'>" + (cert.SignedBy ?? "") + "</div>");
        sb.Append("<div class='sig-title'>" + (cert.SignedByTitle ?? "") + "</div>");
        sb.Append("</div>");
        sb.Append("</div>"); // footer-row

        sb.Append("</div>"); // main

        // Side (QR)
        sb.Append("<div class='side'>");
        sb.Append(qrImg);
        sb.Append("<div class='qr-label'>Haqiqiyligini<br/>tekshirish uchun<br/>skaner qiling</div>");
        sb.Append("<div style='font-size:9px;color:#b48c3c;margin-top:10px;text-align:center;word-break:break-all;'>" + cert.CertificateNumber + "</div>");
        sb.Append("</div>"); // side

        sb.Append("</div>"); // body

        // Status bar
        sb.Append("<div class='status-bar'>" + validBanner + "&nbsp;&nbsp;&middot;&nbsp;&nbsp;" + verifyUrl + "</div>");

        sb.Append("</div>"); // page
        sb.Append("</body></html>");

        return sb.ToString();
    }
}
