using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/courier-confirmations")]
[Authorize(Roles = "Courier")]
public sealed class CourierConfirmationsController(MenuPhotoService photos, DemoMenuStore store, IFileStorage storage) : ControllerBase
{
    [HttpPost]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(typeof(UploadResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> Upload(IFormFile? file, CancellationToken ct)
    {
        if (file is null || file.Length == 0) return BadRequest(new ApiError(UploadCatalogue.InvalidUpload, "Choose a non-empty photo."));
        var result = await photos.SaveMenuPhotoAsync(0, file, ct);
        if (result.Code is not null) return BadRequest(new ApiError(result.Code, result.Message!));
        var id = store.AddCourierPhoto(result.StoredName!, file.FileName);
        var url = Url.ActionLink(nameof(Get), values: new { id });
        return Created(url, new UploadResponse(id, file.FileName, url!));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var photo = store.FindCourierPhoto(id);
        if (photo is null) return NotFound(new ApiError(UploadCatalogue.PhotoNotFound, "Photo was not found."));
        var stream = await storage.OpenReadAsync(photo.StoredName, ct);
        if (stream is null) return NotFound(new ApiError(UploadCatalogue.PhotoNotFound, "Photo was not found."));
        Response.Headers.CacheControl = "private, no-store";
        var type = Path.GetExtension(photo.StoredName).Equals(".png", StringComparison.OrdinalIgnoreCase) ? "image/png" : "image/jpeg";
        return File(stream, type);
    }
}
