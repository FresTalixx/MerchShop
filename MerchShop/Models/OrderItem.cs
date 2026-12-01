namespace MerchShop.Models;

public class OrderItem
{
    public uint OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public uint ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public uint Quantity { get; set; }
    public uint UnitPrice { get; set; }
}
