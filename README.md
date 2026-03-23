# DGU Sertifikat Tizimi — ASP.NET Core 8

MacOS, Linux va Windows da ishlaydi.

## Tezkor ishga tushirish

```bash
# 1. Papkaga kiring
cd DGU_Certificate

# 2. Paketlarni yuklab oling
dotnet restore

# 3. Ishga tushiring
dotnet run
```

Brauzerda oching: **http://localhost:5000**

---

## Admin kirish
| Maydon | Qiymat |
|--------|--------|
| Login  | `admin` |
| Parol  | `Admin@123` |

---

## Asosiy URLlar

| Sahifa | URL |
|--------|-----|
| Bosh sahifa | `http://localhost:5000` |
| Qidirish | `http://localhost:5000/Home/Search?q=Alisher` |
| Sertifikat | `http://localhost:5000/Certificate/Details/DGU-2024-00001` |
| QR tekshirish | `http://localhost:5000/verify/DGU-2024-00001` |
| PDF yuklash | `http://localhost:5000/Certificate/DownloadPdf/DGU-2024-00001` |
| Admin | `http://localhost:5000/Admin/Login` |

---

## Loyiha tuzilmasi

```
DGU_Certificate/
├── Controllers/
│   ├── HomeController.cs
│   ├── CertificateController.cs   ← Ko'rish, PDF, QR
│   └── AdminController.cs         ← To'liq CRUD + Session auth
├── Models/
│   ├── Certificate.cs
│   └── AppUser.cs
├── Data/
│   └── AppDbContext.cs            ← EF Core + SQLite + Seed
├── Helpers/
│   ├── PdfHelper.cs               ← iText7 PDF (A4 landscape)
│   └── QrCodeHelper.cs            ← ZXing + SkiaSharp
├── Views/
│   ├── Shared/_Layout.cshtml
│   ├── Home/{Index, Search}.cshtml
│   ├── Certificate/{Details, Verify}.cshtml
│   └── Admin/{Login, Dashboard, Certificates,
│            CreateCertificate, EditCertificate,
│            Users, CreateUser, EditUser,
│            _Sidebar, _CertForm}.cshtml
├── wwwroot/css/site.css
├── Program.cs
├── appsettings.json               ← Admin login bu yerda
└── DGU_Certificate.csproj
```

---

## Muammo bo'lsa

**Port band bo'lsa:**
```bash
dotnet run --urls "http://localhost:5001"
```

**SQLite xatosi bo'lsa:**
```bash
rm dgu_certificates.db
dotnet run
```
