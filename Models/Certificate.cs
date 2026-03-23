using System.ComponentModel.DataAnnotations;

namespace DGU_Certificate.Models;

public class Certificate
{
    public int Id { get; set; }

    [Required]
    public string CertificateNumber { get; set; } = "";

    [Required]
    [Display(Name = "To'liq ism")]
    public string FullName { get; set; } = "";

    [Required]
    [Display(Name = "Tashkilot nomi")]
    public string OrganizationName { get; set; } = "";

    [Display(Name = "Manzil")]
    public string? Address { get; set; }

    [Required]
    [Display(Name = "Sertifikat mavzusi")]
    public string CertificateTitle { get; set; } = "";

    [Display(Name = "Tavsif")]
    public string? Description { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Berilgan sana")]
    public DateTime IssuedDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Amal qilish muddati")]
    public DateTime? ExpiryDate { get; set; }

    [Display(Name = "Imzo egasi")]
    public string? SignedBy { get; set; }

    [Display(Name = "Lavozim")]
    public string? SignedByTitle { get; set; }

    [Required]
    [Display(Name = "Holat")]
    public CertificateStatus Status { get; set; } = CertificateStatus.Active;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string? QrCodeData { get; set; }

    public int? UserId { get; set; }
    public virtual AppUser? User { get; set; }

    public bool IsValid =>
        Status == CertificateStatus.Active &&
        (!ExpiryDate.HasValue || ExpiryDate.Value >= DateTime.Today);
}

public enum CertificateStatus
{
    Active = 1,
    Suspended = 2,
    Revoked = 3,
    Expired = 4
}
