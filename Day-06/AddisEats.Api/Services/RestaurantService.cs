using AddisEats.Api.Entities;
using AddisEats.Api.Models;
namespace AddisEats.Api.Services;
public class RestaurantService : IRestaurantService {
 private readonly List<Restaurant> _data = [
 new(){Id=1,Name="Bole Addis Kitchen",Area="Bole",Address="Bole Road",DeliveryFeeEtb=25,OwnerPhone="0911000001",CommissionRate=.12m},
 new(){Id=2,Name="Yod Abyssinia",Area="Bole",Address="Bole Atlas",DeliveryFeeEtb=30,OwnerPhone="0911000002",CommissionRate=.14m},
 new(){Id=3,Name="Muna's Cafe",Area="Bole",Address="Bole Medhanialem",DeliveryFeeEtb=20,OwnerPhone="0911000003",CommissionRate=.10m},
 new(){Id=4,Name="Savor Bole",Area="Bole",Address="Bole Friendship area",DeliveryFeeEtb=35,OwnerPhone=null,CommissionRate=.13m},
 new(){Id=5,Name="Kazanchis Corner",Area="Kazanchis",Address="Near ECA",DeliveryFeeEtb=25,OwnerPhone="0911000005",CommissionRate=.11m},
 new(){Id=6,Name="Habesha Table",Area="Kazanchis",Address="Kazanchis road",DeliveryFeeEtb=40,OwnerPhone="0911000006",CommissionRate=.15m},
 new(){Id=7,Name="Piazza Pasta House",Area="Piazza",Address="Churchill Avenue",DeliveryFeeEtb=30,OwnerPhone="0911000007",CommissionRate=.12m},
 new(){Id=8,Name="Taitu Traditional",Area="Piazza",Address="Near Taitu Hotel",DeliveryFeeEtb=45,OwnerPhone="0911000008",CommissionRate=.16m},
 new(){Id=9,Name="Abesha Delight",Area="Piazza",Address="Piazza",DeliveryFeeEtb=25,OwnerPhone="0911000009",CommissionRate=.10m},
 new(){Id=10,Name="CMC Family Restaurant",Area="CMC",Address="CMC square",DeliveryFeeEtb=35,OwnerPhone="0911000010",CommissionRate=.13m},
 new(){Id=11,Name="Green Fork CMC",Area="CMC",Address="CMC residential area",DeliveryFeeEtb=50,OwnerPhone="0911000011",CommissionRate=.17m},
 new(){Id=12,Name="Lomi Cafe",Area="CMC",Address="CMC Addis Ababa",DeliveryFeeEtb=20,OwnerPhone="0911000012",CommissionRate=.11m}
 ];
 public IReadOnlyList<Restaurant> Search(RestaurantQuery q) {
  IEnumerable<Restaurant> r=_data;
  if(q.Areas.Count>0) { var areas=q.Areas.Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase); r=r.Where(x=>areas.Contains(x.Area)); }
  else if(!string.IsNullOrWhiteSpace(q.Area)) r=r.Where(x=>x.Area.Equals(q.Area.Trim(),StringComparison.OrdinalIgnoreCase));
  if(q.MaxFeeEtb.HasValue) r=r.Where(x=>x.DeliveryFeeEtb<=q.MaxFeeEtb.Value);
  return r.OrderBy(x=>x.Id).Skip((q.Page-1)*q.Limit).Take(q.Limit).ToList();
 }
 public Restaurant? GetById(int id)=>_data.FirstOrDefault(x=>x.Id==id);
}