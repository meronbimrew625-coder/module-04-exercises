namespace AddisEats.Api.Services;

public sealed class DemoMenuStore
{
    private readonly Dictionary<int, MenuItemRecord> _items = new()
    {
        [1] = new(1, "Doro Wat", "restaurant-1", null, null),
        [2] = new(2, "Shiro", "restaurant-2", null, null)
    };
    private readonly Dictionary<Guid, CourierPhotoRecord> _courierPhotos = new();

    public MenuItemRecord? FindMenuItem(int id) => _items.GetValueOrDefault(id);
    public void SetMenuPhoto(int id, string? storedName, string? originalName)
    {
        var item = _items[id]; _items[id] = item with { PhotoStoredName = storedName, PhotoOriginalName = originalName };
    }
    public Guid AddCourierPhoto(string storedName, string originalName)
    {
        var id = Guid.NewGuid(); _courierPhotos[id] = new(id, storedName, originalName); return id;
    }
    public CourierPhotoRecord? FindCourierPhoto(Guid id) => _courierPhotos.GetValueOrDefault(id);
}
public sealed record MenuItemRecord(int Id, string Name, string RestaurantId, string? PhotoStoredName, string? PhotoOriginalName);
public sealed record CourierPhotoRecord(Guid Id, string StoredName, string OriginalName);
