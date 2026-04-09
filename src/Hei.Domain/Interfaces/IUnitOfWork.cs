// src/Hei.Domain/Interfaces/IUnitOfWork.cs
namespace Hei.Domain.Interfaces;

/// <summary>Unidad de trabajo para transacciones.</summary>
public interface IUnitOfWork : IDisposable
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
