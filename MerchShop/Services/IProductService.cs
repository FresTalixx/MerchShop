using MerchShop.Models;

namespace MerchShop.Services;

public interface IProductService
{
    public Task<Product> AddProduct(Product newProduct);
    public Task<ICollection<Product>> GetAllProducts();
    public Task<Product?> GetProductById(int id);
    public Task<ProductDeletionResult> DeleteProduct(int id);



}