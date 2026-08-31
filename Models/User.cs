using Asset_Management_System_WebAPI.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Asset_Management_System_WebAPI.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; }

    public UserRole Role { get; set; }

    [JsonIgnore]
    public ICollection<AssetRequest> AssetRequests { get; set; }
        = new List<AssetRequest>();

    [JsonIgnore]
    public ICollection<AssetAssignment> AssetAssignments { get; set; }
    = new List<AssetAssignment>();



}
