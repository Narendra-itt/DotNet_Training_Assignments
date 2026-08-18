using Asset_Management_System_WebAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace Asset_Management_System_WebAPI.Models;

public class Hardware : Asset
{

    [Required]
    public string Manufacturer { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public DateTime PurchaseDate { get; set; }
}
