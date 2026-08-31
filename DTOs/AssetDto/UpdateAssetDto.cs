using Asset_Management_System_WebAPI.Models;
namespace Asset_Management_System_WebAPI.DTOs
{
    public class UpdateAssetDto
    {
        public string Name { get; set; } = string.Empty;

      
        public string? Author { get; set; }

        public DateTime? DateOfPublish { get; set; }

   
        public string? Manufacturer { get; set; }

        public string? Model { get; set; }

        public DateTime? PurchaseDate { get; set; }

     
        public string? LicenseKey { get; set; }

        public DateTime? ExpiryDate { get; set; }
    }
}