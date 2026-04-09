// src/Hei.Domain/Interfaces/IFileStorageService.cs
namespace Hei.Domain.Interfaces;

/// <summary>Abstracción del servicio de almacenamiento de archivos.</summary>
public interface IFileStorageService
{
    /// <summary>Almacena un archivo y devuelve la ruta relativa.</summary>
    Task<string> SaveAsync(Stream fileStream, string fileName, string subFolder, CancellationToken ct = default);

    /// <summary>Obtiene un stream de lectura del archivo.</summary>
    Task<Stream> GetAsync(string storagePath, CancellationToken ct = default);

    /// <summary>Elimina un archivo del almacenamiento.</summary>
    Task DeleteAsync(string storagePath, CancellationToken ct = default);

    /// <summary>Verifica si un archivo existe.</summary>
    Task<bool> ExistsAsync(string storagePath, CancellationToken ct = default);
}
