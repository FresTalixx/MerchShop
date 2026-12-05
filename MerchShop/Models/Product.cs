namespace MerchShop.Models;

public class Product
{
    /// <summary>
    /// The unique identifier of the product.
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// The name of the product.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// The description of the product.
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// The price of the product.
    /// </summary>
    public int Price { get; set; }
    
    /// <summary>
    /// The quantity of the product.
    /// </summary>
    public int Quantity { get; set; }
    
    /// <summary>
    /// Indicates whether the product is available.
    /// </summary>
    public bool IsAvailable { get; set; }
    
    public List<OrderItem> OrderItems { get; set; } = new();
}