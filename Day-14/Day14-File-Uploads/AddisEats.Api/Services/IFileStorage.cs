namespace AddisEats.Api.Services;

public interface IFileStorage
{
    Task SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default);
    Task<Stream?> OpenReadAsync(string fileName, CancellationToken cancellationToken = default);
    Task DeleteIfExistsAsync(string? fileName, CancellationToken cancellationToken = default);
}
