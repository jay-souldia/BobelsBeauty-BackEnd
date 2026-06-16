using BobelsBeauty.Application.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace BobelsBeauty.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<LocalFileStorageService> _logger;

    private const int MaxWidthPx = 800;
    private const int WebpQuality = 80;

    public LocalFileStorageService(IWebHostEnvironment env, ILogger<LocalFileStorageService> logger)
    {
        _env = env;
        _logger = logger;
    }

    public async Task<string> UploadFileAsync(
        Stream fileStream,
        string fileName,
        string folder,
        CancellationToken cancellationToken = default)
    {
        var uploadPath = Path.Combine(_env.WebRootPath, "uploads", folder);
        Directory.CreateDirectory(uploadPath);

        var uniqueFileName = $"{Guid.NewGuid():N}.webp";
        var filePath = Path.Combine(uploadPath, uniqueFileName);

        using var image = await Image.LoadAsync(fileStream, cancellationToken);

        // Redimensionner si plus large que la largeur maximale
        if (image.Width > MaxWidthPx)
        {
            var ratio = (float)MaxWidthPx / image.Width;
            var newHeight = (int)(image.Height * ratio);
            image.Mutate(x => x.Resize(MaxWidthPx, newHeight));
        }

        // Sauvegarder en WebP avec compression
        var encoder = new WebpEncoder { Quality = WebpQuality };
        await image.SaveAsync(filePath, encoder, cancellationToken);

        _logger.LogInformation("Image optimisée et sauvegardée : {FilePath}", filePath);

        return $"/uploads/{folder}/{uniqueFileName}";
    }

    public Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fileUrl))
            return Task.CompletedTask;

        // Restreindre strictement la suppression au dossier des uploads (anti path-traversal).
        var uploadsRoot = Path.GetFullPath(Path.Combine(_env.WebRootPath, "uploads"));

        var relativePath = fileUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var filePath = Path.GetFullPath(Path.Combine(_env.WebRootPath, relativePath));

        // Le chemin résolu doit rester sous /uploads — refuse les "../" et chemins absolus.
        if (!filePath.StartsWith(uploadsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Tentative de suppression hors du dossier uploads bloquée : {FileUrl}", fileUrl);
            return Task.CompletedTask;
        }

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            _logger.LogInformation("Image supprimée : {FilePath}", filePath);
        }

        return Task.CompletedTask;
    }
}
