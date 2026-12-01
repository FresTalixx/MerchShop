namespace MerchShop.Models.DTO;

public class ProductDto
{
    public uint Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public uint Price { get; set; }
    public uint Quantity { get; set; }
    public bool? IsAvailable { get; set; }
}