using Asset_Management_System_WebAPI.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Asset_Management_System_WebAPI.Models;

public class Asset
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string SerialNumber { get; set; } = string.Empty;

    [Required]
    public AssetType AssetType { get; set; }

    public AssetStatus Status { get; set; } = AssetStatus.Available;

    [JsonIgnore]
    public ICollection<AssetRequest> AssetRequests { get; set; }
        = new List<AssetRequest>();

    public ICollection<AssetAssignment> AssetAssignments { get; set; }
      = new List<AssetAssignment>();


}
