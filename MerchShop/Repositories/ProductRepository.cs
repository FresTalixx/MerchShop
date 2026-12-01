using MerchShop.Models;
using Microsoft.EntityFrameworkCore;

namespace MerchShop.Repositories;

public class ProductRepository : BaseRepository<Product>
{
    private readonly ApiDbContext _context;

    public ProductRepository(ApiDbContext context) : base(context)
    {
        _context = context;
    }

    public Task<bool> IsInOrderAsync(uint productId)
    {
        return _context.OrderItems.AnyAsync(item => item.ProductId == productId);
    }
}