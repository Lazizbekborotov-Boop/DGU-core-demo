using System.ComponentModel.DataAnnotations;

namespace DGU_Certificate.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "To'liq ism")]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = "";

    [Display(Name = "Telefon")]
    public string? Phone { get; set; }

    [Display(Name = "Tashkilot")]
    public string? Organization { get; set; }

    [Display(Name = "STIR / Pasport")]
    public string? IdentityNumber { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime RegisteredAt { get; set; } = DateTime.Now;

    public virtual ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
}
