using MerchShop.Models;
using MerchShop.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MerchShop.Services;


public class OrderService : IOrderService
{
    private readonly OrderRepository _orderRepository;

    public OrderService(OrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }
    
    /// <summary>
    /// Returns all orders from the repository.
    /// </summary>
    /// <returns></returns>
    public async Task<ICollection<Order>> GetAllOrders()
    {
        return await _orderRepository.GetAllWithItems();
    }
    
    /// <summary>
    /// Gets an order by its ID from the repository.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Order?> GetOrderById(int id)
    {
        return await _orderRepository.GetByIdWithItems(id);
    }
    
    /// <summary>
    /// Adds a new order to the repository.
    /// </summary>
    /// <param name="order"></param>
    /// <returns></returns>
    public async Task<Order> AddNewOrder(Order order)
    {
        _orderRepository.Add(order);
        await _orderRepository.SaveChangesAsync();
        return order;
    }
    
    /// <summary>
    /// Deletes an order by its ID from the repository.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<bool> DeleteOrder(int id)
    {
        var order = await _orderRepository.GetById(id);
        if (order == null)
        {
            return false;
        }
        _orderRepository.Delete(order);
        await _orderRepository.SaveChangesAsync();
        return true;
    }
    
    public Task SaveChangesAsync()
    {
        return _orderRepository.SaveChangesAsync();
    }
}