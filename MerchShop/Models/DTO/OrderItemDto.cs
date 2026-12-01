namespace MerchShop.Models.DTO;

public class OrderItemDto
{
    public uint ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public uint Quantity { get; set; }
    public uint UnitPrice { get; set; }
    public decimal TotalPrice => (decimal)UnitPrice * Quantity;
}
