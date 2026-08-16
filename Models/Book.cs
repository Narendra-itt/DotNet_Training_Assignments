using Asset_Management_System_WebAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace Asset_Management_System_WebAPI.Models;

public class Book : Asset
{
   

    [Required]
    public string Author { get; set; } = string.Empty;

    public DateTime DateOfPublish { get; set; }

}
