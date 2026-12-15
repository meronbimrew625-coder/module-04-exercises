namespace AddisEats.Api.Services;

public sealed class RequestScopedProbe
{
    public string InstanceId { get; } = Guid.NewGuid().ToString("N");
}
