using AutoMapper;
using FluentValidation;
using MerchShop.Models;
using MerchShop.Models.DTO;
using MerchShop.Services;
using Microsoft.AspNetCore.Mvc;

namespace MerchShop.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly ProductService _productService;
    private readonly IValidator<ProductDto> _productDtoValidator;
    private readonly IMapper _mapper;
    
    public ProductController(
        ProductService productService,
        IValidator<ProductDto> productDtoValidator,
        IMapper mapper)
    {
        _productService = productService;
        _productDtoValidator = productDtoValidator;
        _mapper = mapper;
    }
    
    /// <summary>
    /// Gets all products.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _productService.GetAllProducts();
        var productDtos = _mapper.Map<List<ProductDto>>(products);
        return Ok(productDtos);
    }
    
    /// <summary>
    /// Gets a product by its ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(uint id)
    {
        var product = await _productService.GetProductById(id);
        if (product == null)
        {
            return NotFound();
        }

        var productDto = _mapper.Map<ProductDto>(product);
        return Ok(productDto);
    }
    
    /// <summary>
    /// Adds a new product.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> AddProduct(ProductDto request)
    {
        var validationResults = await _productDtoValidator.ValidateAsync(request);
        if (!validationResults.IsValid)
        {
            return BadRequest(new ValidationProblemDetails(validationResults.ToDictionary()));
        }

        var product = _mapper.Map<Product>(request);
        var createdProduct = await _productService.AddProduct(product);
        var productDto = _mapper.Map<ProductDto>(createdProduct);
        return CreatedAtAction(nameof(GetProductById), new { id = createdProduct.Id }, productDto);
    }
    
    /// <summary>
    /// Deletes a product by its ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(uint id)
    {
        var result = await _productService.DeleteProduct(id);
        if (result == ProductDeletionResult.NotFound)
        {
            return NotFound();
        }

        if (result == ProductDeletionResult.InUse)
        {
            return Conflict("Products on existing orders cannot be deleted.");
        }

        return NoContent();
    }
}