namespace MerchShop.Models.DTO;

public class OrderDto
{
    public uint Id { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
    public decimal TotalPrice => Items.Sum(item => item.TotalPrice);
}
