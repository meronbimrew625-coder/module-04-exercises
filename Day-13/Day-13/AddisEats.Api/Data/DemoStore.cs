using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

public sealed class DemoStore
{
    public List<User> Users { get; } = [];
    public List<object> Orders { get; } = [];
}
