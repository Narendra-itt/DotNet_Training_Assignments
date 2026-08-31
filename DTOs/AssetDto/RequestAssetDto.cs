namespace Asset_Management_System_WebAPI.DTOs;

public class RequestAssetDto
{
    public int AssetId { get; set; }
    public int Id { get; set; }
    public string Reason { get; set; } = string.Empty;
}
