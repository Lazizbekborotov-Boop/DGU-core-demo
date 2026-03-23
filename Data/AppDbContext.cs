using DGU_Certificate.Models;
using Microsoft.EntityFrameworkCore;

namespace DGU_Certificate.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Certificate> Certificates => Set<Certificate>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Certificate>()
            .HasOne(c => c.User)
            .WithMany(u => u.Certificates)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Certificates.Any()) return; // allaqachon seed qilingan

        var user = new AppUser
        {
            FullName = "Alisher Karimov",
            Email = "alisher@example.com",
            Phone = "+998901234567",
            Organization = "Toshkent Davlat Yuridik Universiteti",
            IdentityNumber = "AA1234567",
            IsActive = true,
            RegisteredAt = DateTime.Now
        };
        db.Users.Add(user);
        db.SaveChanges();

        db.Certificates.AddRange(
            new Certificate
            {
                CertificateNumber = "DGU-2024-00001",
                FullName = "Alisher Karimov",
                OrganizationName = "Toshkent Davlat Yuridik Universiteti",
                Address = "Toshkent sh., Yusuf Xos Hojib ko'ch., 6-uy",
                CertificateTitle = "Huquqshunoslik bo'yicha davlat akkreditatsiyasi",
                Description = "Mazkur sertifikat O'zbekiston Respublikasi qonunchiligiga muvofiq berilgan. Egasi belgilangan talablarni to'liq bajardi.",
                IssuedDate = DateTime.Today.AddMonths(-3),
                ExpiryDate = DateTime.Today.AddYears(3),
                SignedBy = "Bahodir Toshmatov",
                SignedByTitle = "Adliya vaziri",
                Status = CertificateStatus.Active,
                UserId = user.Id,
                QrCodeData = "DGU-2024-00001",
                CreatedAt = DateTime.Now
            },
            new Certificate
            {
                CertificateNumber = "DGU-2024-00002",
                FullName = "Zulfiya Rahimova",
                OrganizationName = "Samarqand yuridik kolleji",
                Address = "Samarqand sh., Registon ko'ch., 15-uy",
                CertificateTitle = "Parahuquqshunos mutaxassislik sertifikati",
                Description = "Professional tayyorgarlik kursi muvaffaqiyatli tugatilganligi haqida sertifikat.",
                IssuedDate = DateTime.Today.AddMonths(-1),
                ExpiryDate = DateTime.Today.AddYears(2),
                SignedBy = "Bahodir Toshmatov",
                SignedByTitle = "Adliya vaziri",
                Status = CertificateStatus.Active,
                QrCodeData = "DGU-2024-00002",
                CreatedAt = DateTime.Now
            },
            new Certificate
            {
                CertificateNumber = "DGU-2023-00099",
                FullName = "Bobur Yusupov",
                OrganizationName = "Namangan huquq markazi",
                Address = "Namangan sh., Mustaqillik ko'ch., 22-uy",
                CertificateTitle = "Mediatsiya bo'yicha malaka sertifikati",
                Description = "Mediator sifatida faoliyat yuritish huquqini beruvchi sertifikat.",
                IssuedDate = DateTime.Today.AddYears(-1),
                ExpiryDate = DateTime.Today.AddMonths(-2),
                SignedBy = "Bahodir Toshmatov",
                SignedByTitle = "Adliya vaziri",
                Status = CertificateStatus.Expired,
                QrCodeData = "DGU-2023-00099",
                CreatedAt = DateTime.Now
            }
        );
        db.SaveChanges();
    }
}
