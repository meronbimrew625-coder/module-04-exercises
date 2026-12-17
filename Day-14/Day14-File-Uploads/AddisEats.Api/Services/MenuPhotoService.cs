using AddisEats.Api.Models;
using Microsoft.AspNetCore.Http;

namespace AddisEats.Api.Services;

public sealed class MenuPhotoService(IFileStorage storage, DemoMenuStore store)
{
    public const long MaxBytes = 5 * 1024 * 1024;
    private static readonly HashSet<string> Extensions = new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png" };
    private static readonly Dictionary<string, string> ContentTypes = new(StringComparer.OrdinalIgnoreCase)
    { [".jpg"] = "image/jpeg", [".jpeg"] = "image/jpeg", [".png"] = "image/png" };

    public async Task<(string? Code, string? Message, string? StoredName)> SaveMenuPhotoAsync(
        int menuItemId, IFormFile file, CancellationToken ct)
    {
        if (file.Length > MaxBytes) return (UploadCatalogue.FileTooLarge, "Photo must be 5 MB or smaller.", null);
        var ext = Path.GetExtension(file.FileName);
        if (!Extensions.Contains(ext)) return (UploadCatalogue.ExtensionNotAllowed, "Only JPG, JPEG, and PNG files are allowed.", null);
        if (!ContentTypes.TryGetValue(ext, out var expected) ||
            !string.Equals(file.ContentType, expected, StringComparison.OrdinalIgnoreCase))
            return (UploadCatalogue.ContentTypeMismatch, "Declared content type does not match the extension.", null);

        await using var input = file.OpenReadStream();
        if (!await HasValidSignatureAsync(input, ext, ct))
            return (UploadCatalogue.InvalidSignature, "File signature does not match an allowed image format.", null);

        // Required: rewind after signature inspection before copying to storage.
        input.Position = 0;
        var storedName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        await storage.SaveAsync(storedName, input, ct);
        return (null, null, storedName);
    }

    public async Task<bool> HasValidSignatureAsync(Stream stream, string extension, CancellationToken ct)
    {
        var header = new byte[8];
        var read = await stream.ReadAsync(header.AsMemory(0, header.Length), ct);
        if (extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
            extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase))
            return read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
            return read == 8 && header.SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        return false;
    }
}
