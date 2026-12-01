using MerchShop.Models;
using Microsoft.EntityFrameworkCore;

namespace MerchShop.Repositories;

public class OrderRepository : BaseRepository<Order>
{
    private readonly ApiDbContext _context;

    public OrderRepository(ApiDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<ICollection<Order>> GetAllWithItems()
    {
        return await _context.Orders
            .Include(order => order.Items)
            .ThenInclude(item => item.Product)
            .ToListAsync();
    }

    public async Task<Order?> GetByIdWithItems(uint id)
    {
        return await _context.Orders
            .Include(order => order.Items)
            .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(order => order.Id == id);
    }
}