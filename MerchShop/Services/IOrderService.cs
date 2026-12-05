using MerchShop.Models;

namespace MerchShop.Services;

public interface IOrderService
{
    public Task<Order?> GetOrderById(int id);
    public Task<ICollection<Order>> GetAllOrders();
    public Task<Order> AddNewOrder(Order order);
    public Task<bool> DeleteOrder(int id);
    public Task SaveChangesAsync();
}