using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/menu-items")]
public sealed class MenuItemsController(MenuPhotoService photos, DemoMenuStore store, IFileStorage storage) : ControllerBase
{
    [HttpPost("{id:int}/photo")]
    [Authorize(Roles = "Restaurant")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(typeof(UploadResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status415UnsupportedMediaType)]
    public async Task<IActionResult> UploadPhoto(int id, IFormFile? file, CancellationToken ct)
    {
        var item = store.FindMenuItem(id);
        if (item is null) return NotFound(new ApiError(UploadCatalogue.MenuItemNotFound, "Menu item was not found."));
        var restaurantId = User.FindFirst("restaurant_id")?.Value ?? User.FindFirst("sub")?.Value;
        if (restaurantId != item.RestaurantId) return Forbid();
        if (file is null || file.Length == 0) return BadRequest(new ApiError(UploadCatalogue.InvalidUpload, "Choose a non-empty photo."));

        var result = await photos.SaveMenuPhotoAsync(id, file, ct);
        if (result.Code is not null) return StatusCode(result.Code == UploadCatalogue.FileTooLarge ? 413 :
            result.Code == UploadCatalogue.ContentTypeMismatch ? 415 : 400, new ApiError(result.Code, result.Message!));

        var oldName = item.PhotoStoredName;
        store.SetMenuPhoto(id, result.StoredName, file.FileName);
        await storage.DeleteIfExistsAsync(oldName, ct); // replacement cleanup
        var url = Url.ActionLink(nameof(GetPhoto), values: new { id });
        return Created(url, new UploadResponse(Guid.NewGuid(), file.FileName, url!));
    }

    [HttpGet("{id:int}/photo")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPhoto(int id, CancellationToken ct)
    {
        var item = store.FindMenuItem(id);
        if (item?.PhotoStoredName is null) return NotFound(new ApiError(UploadCatalogue.PhotoNotFound, "Photo was not found."));
        var stream = await storage.OpenReadAsync(item.PhotoStoredName, ct);
        if (stream is null) return NotFound(new ApiError(UploadCatalogue.PhotoNotFound, "Photo was not found."));
        Response.Headers.CacheControl = "public, max-age=3600";
        var type = Path.GetExtension(item.PhotoStoredName).Equals(".png", StringComparison.OrdinalIgnoreCase) ? "image/png" : "image/jpeg";
        return File(stream, type, enableRangeProcessing: true);
    }
}
