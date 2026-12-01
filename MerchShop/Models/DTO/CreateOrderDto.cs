namespace MerchShop.Models.DTO;

public class CreateOrderDto
{
    public List<CreateOrderItemDto> Items { get; set; } = new();
}

public class CreateOrderItemDto
{
    public uint ProductId { get; set; }
    public uint Quantity { get; set; }
}
