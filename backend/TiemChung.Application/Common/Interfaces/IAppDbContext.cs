using Microsoft.EntityFrameworkCore.Infrastructure;

namespace TiemChung.Application.Common.Interfaces;

/// <summary>CSDL mà tầng nghiệp vụ dùng. Các DbSet nằm ở IAppDbContext.Generated.cs (sinh từ ERD).</summary>
public partial interface IAppDbContext
{
    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
