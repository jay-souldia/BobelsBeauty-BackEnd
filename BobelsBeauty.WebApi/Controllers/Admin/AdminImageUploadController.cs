using BobelsBeauty.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/upload")]
[Authorize(Roles = "Admin")]
public class AdminImageUploadController : ControllerBase
{
    private readonly IFileStorageService _fileStorageService;

    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    private static readonly string[] AllowedMimeTypes = ["image/jpeg", "image/png", "image/webp", "image/gif"];
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 Mo

    public AdminImageUploadController(IFileStorageService fileStorageService)
    {
        _fileStorageService = fileStorageService;
    }

    /// <summary>
    /// Upload et optimise une image. Retourne l'URL relative de l'image sauvegardée.
    /// L'image est redimensionnée (max 800px de large) et convertie en WebP (qualité 80).
    /// </summary>
    [HttpPost("image")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> UploadImage(
        IFormFile file,
        [FromQuery] string folder = "services",
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "Aucun fichier reçu." });

        if (file.Length > MaxFileSizeBytes)
            return BadRequest(new { message = "Le fichier est trop volumineux. Taille maximum : 5 Mo." });

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return BadRequest(new { message = "Format non supporté. Utilisez JPG, PNG, WebP ou GIF." });

        if (!AllowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
            return BadRequest(new { message = "Type de fichier non autorisé." });

        await using var stream = file.OpenReadStream();
        var url = await _fileStorageService.UploadFileAsync(stream, file.FileName, folder, cancellationToken);

        return Ok(new { url });
    }

    /// <summary>
    /// Supprime une image à partir de son URL relative.
    /// </summary>
    [HttpDelete("image")]
    public async Task<IActionResult> DeleteImage([FromQuery] string url, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(url))
            return BadRequest(new { message = "URL manquante." });

        await _fileStorageService.DeleteFileAsync(url, cancellationToken);
        return NoContent();
    }
}
