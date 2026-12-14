namespace AddisEats.Api.Services;

public sealed class RequestMarker : IRequestMarker
{
    public Guid Id { get; } = Guid.NewGuid();
}
