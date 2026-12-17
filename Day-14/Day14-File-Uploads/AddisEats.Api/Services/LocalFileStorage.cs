namespace AddisEats.Api.Services;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _root;
    public LocalFileStorage(IWebHostEnvironment environment, IConfiguration configuration)
    {
        // Keep uploads outside the project directory; configure with FileStorage:Root if desired.
        _root = configuration["FileStorage:Root"] ??
            Path.Combine(environment.ContentRootPath, "..", "AddisEats.Uploads");
        Directory.CreateDirectory(_root);
    }

    public async Task SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default)
    {
        var path = SafePath(fileName);
        await using var output = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(output, cancellationToken);
    }

    public Task<Stream?> OpenReadAsync(string fileName, CancellationToken cancellationToken = default)
    {
        var path = SafePath(fileName);
        Stream? stream = File.Exists(path)
            ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)
            : null;
        return Task.FromResult(stream);
    }

    public Task DeleteIfExistsAsync(string? fileName, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(fileName))
        {
            var path = SafePath(fileName);
            if (File.Exists(path)) File.Delete(path);
        }
        return Task.CompletedTask;
    }

    private string SafePath(string fileName)
    {
        if (Path.GetFileName(fileName) != fileName) throw new ArgumentException("Invalid storage filename.");
        return Path.Combine(_root, fileName);
    }
}
