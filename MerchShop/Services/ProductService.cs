using System.ComponentModel.DataAnnotations;
using MerchShop.Models;
using MerchShop.Models.DTO;
using MerchShop.Models.Validation;
using MerchShop.Repositories;

namespace MerchShop.Services;

public class ProductService : IProductService
{
    private readonly ProductRepository _productRepository;
    public readonly ProductDtoValidator _productValidator;

    public ProductService(ProductRepository productRepository, ProductDtoValidator productValidator)
    {
        _productRepository = productRepository;
        _productValidator = productValidator;
    }

    public async Task<Product> AddProduct(Product newProduct)
    {
        _productRepository.Add(newProduct);
        await _productRepository.SaveChangesAsync();
        return newProduct;
    }

    public async Task<ICollection<Product>> GetAllProducts()
    {
        return await _productRepository.GetAll();
    }
    
    public async Task<Product?> GetProductById(int id)
    {
        return await _productRepository.GetById(id);
    }
    
    public async Task<ProductDeletionResult> DeleteProduct(int id)
    {
        var product = await _productRepository.GetById(id);
        if (product == null)
        {
            return ProductDeletionResult.NotFound;
        }

        if (await _productRepository.IsInOrderAsync(id))
        {
            return ProductDeletionResult.InUse;
        }

        _productRepository.Delete(product);
        await _productRepository.SaveChangesAsync();
        return ProductDeletionResult.Deleted;
    }
    
    
}