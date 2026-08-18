using Asset_Management_System_WebAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace Asset_Management_System_WebAPI.Models;

public class SoftwareLicense : Asset
{
    [Required]
    public string LicenseKey { get; set; } = string.Empty;

    public DateTime? ExpiryDate { get; set; }
}
