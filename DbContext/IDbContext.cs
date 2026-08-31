using Asset_Management_System_WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Asset_Management_System_WebAPI.Data;

public interface IAssetDbContext
{
    DbSet<Asset> Assets { get; }
    DbSet<Book> Books { get; }
    DbSet<Hardware> Hardwares { get; }
    DbSet<SoftwareLicense> SoftwareLicenses { get; }
    DbSet<User> Users { get; }
    DbSet<AssetRequest> AssetRequests { get; }
    DbSet<AssetAssignment> AssetAssignments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
