namespace AddisEats.Api.Models;

public static class UploadCatalogue
{
    public const string FileTooLarge = "UPLOAD_FILE_TOO_LARGE";
    public const string ExtensionNotAllowed = "UPLOAD_EXTENSION_NOT_ALLOWED";
    public const string ContentTypeMismatch = "UPLOAD_CONTENT_TYPE_MISMATCH";
    public const string InvalidSignature = "UPLOAD_INVALID_SIGNATURE";
    public const string PhotoNotFound = "PHOTO_NOT_FOUND";
    public const string MenuItemNotFound = "MENU_ITEM_NOT_FOUND";
    public const string NotOwner = "RESTAURANT_NOT_OWNER";
    public const string InvalidUpload = "UPLOAD_INVALID";
}

public sealed record ApiError(string Code, string Message);
public sealed record UploadResponse(Guid Id, string OriginalFileName, string Url);
