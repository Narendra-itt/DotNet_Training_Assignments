using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.Enums;

namespace Asset_Management_System_WebAPI.DTOs
{
    public class CreateAssetDto
    {
        public string Name { get; set; } = string.Empty;

        public AssetType AssetType { get; set; }

       
        public string? Author { get; set; }

        public DateTime? DateOfPublish { get; set; }
        public string SerialNumber { get; set; } = string.Empty;

        public string? Manufacturer { get; set; }

        public string? Model { get; set; }

        public DateTime? PurchaseDate { get; set; }

        public string? LicenseKey { get; set; }

        public DateTime? ExpiryDate { get; set; }
    }
}