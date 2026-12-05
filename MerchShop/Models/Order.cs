using MerchShop.Services;

namespace MerchShop.Models;

public class Order
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int Price { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalPrice => Items.Sum(item => (decimal)item.UnitPrice * item.Quantity);
    public OrderPlaceResult Status {get; set;}
}