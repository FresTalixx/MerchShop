using MerchShop.Services;

namespace MerchShop.Models;

public class Order
{
    public uint Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public uint Quantity { get; set; }
    public uint Price { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalPrice => Items.Sum(item => (decimal)item.UnitPrice * item.Quantity);
    public OrderPlaceResult Status {get; set;}
}