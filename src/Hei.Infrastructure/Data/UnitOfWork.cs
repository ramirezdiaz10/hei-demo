// src/Hei.Infrastructure/Data/UnitOfWork.cs
using Hei.Domain.Interfaces;

namespace Hei.Infrastructure.Data;

/// <summary>Implementación de unidad de trabajo sobre EF Core.</summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly HeiDbContext _context;

    public UnitOfWork(HeiDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await _context.SaveChangesAsync(ct);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
