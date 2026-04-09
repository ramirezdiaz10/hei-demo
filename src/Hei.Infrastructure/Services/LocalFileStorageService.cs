// src/Hei.Infrastructure/Services/LocalFileStorageService.cs
using Hei.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Hei.Infrastructure.Services;

/// <summary>Servicio de almacenamiento de archivos en sistema de archivos local.</summary>
public class LocalFileStorageService : IFileStorageService
{
    private readonly string _basePath;

    public LocalFileStorageService(IConfiguration configuration)
    {
        _basePath = configuration["FileStorage:BasePath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> SaveAsync(Stream fileStream, string fileName, string subFolder, CancellationToken ct = default)
    {
        var folder = Path.Combine(_basePath, subFolder);
        Directory.CreateDirectory(folder);

        // Generar nombre único para evitar colisiones
        var uniqueName = $"{Guid.NewGuid():N}_{fileName}";
        var fullPath = Path.Combine(folder, uniqueName);
        var relativePath = Path.Combine(subFolder, uniqueName);

        using var fileStreamOut = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
        await fileStream.CopyToAsync(fileStreamOut, ct);

        return relativePath;
    }

    public Task<Stream> GetAsync(string storagePath, CancellationToken ct = default)
    {
        var fullPath = Path.Combine(_basePath, storagePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Archivo no encontrado: {storagePath}");

        Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string storagePath, CancellationToken ct = default)
    {
        var fullPath = Path.Combine(_basePath, storagePath);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string storagePath, CancellationToken ct = default)
    {
        var fullPath = Path.Combine(_basePath, storagePath);
        return Task.FromResult(File.Exists(fullPath));
    }
}
