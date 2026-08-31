using Asset_Management_System_WebAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Asset_Management_System_WebAPI.Models;

public class AssetRequest
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int AssetId { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public string Reason { get; set; } = string.Empty;

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

    public RequestStatus Status { get; set; }
        = RequestStatus.Pending;

    [JsonIgnore]
    public Asset Asset { get; set; } = null!;

    [JsonIgnore]
    public User User { get; set; } = null!;
}
