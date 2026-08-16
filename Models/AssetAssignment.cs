using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Asset_Management_System_WebAPI.Models;

public class AssetAssignment
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int AssetId { get; set; }

    [Required]
    public int UserId { get; set; }

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    
    [JsonIgnore]
    public Asset Asset { get; set; } = null!;

    [JsonIgnore]
    public User User { get; set; } = null!;
}
