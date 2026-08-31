
using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.Enums;

namespace Asset_Management_System_WebAPI.DTOs
{
	public class AssetResponseDto
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string SerialNumber { get; set; } = string.Empty;
		public AssetType AssetType { get; set; }
		public AssetStatus Status { get; set; }

		public int? AssignedUserId { get; set; }
	}

}
