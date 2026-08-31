using Asset_Management_System_WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Asset_Management_System_WebAPI.Data;

public class AssetDbContext : DbContext, IAssetDbContext
{
    public AssetDbContext(DbContextOptions<AssetDbContext> options)
        : base(options)
    {
    }

    public DbSet<Asset> Assets { get; set; }

    public DbSet<Book> Books { get; set; }

    public DbSet<Hardware> Hardwares { get; set; }

    public DbSet<SoftwareLicense> SoftwareLicenses { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<AssetRequest> AssetRequests { get; set; }

    public DbSet<AssetAssignment> AssetAssignments { get; set; }
}
