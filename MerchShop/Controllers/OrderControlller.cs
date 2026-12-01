using AutoMapper;
using FluentValidation;
using MerchShop.Models;
using MerchShop.Models.DTO;
using MerchShop.Services;
using Microsoft.AspNetCore.Mvc;

namespace MerchShop.Controllers;

// POST /api/orders — створює порожній кошик, повертає 201 і його id
// GET /api/orders/{id} — перегляд кошика (OrderDto): позиції з назвою, кількістю, ціною та сумою рядка + загальна сума
// POST /api/orders/{id}/items — тіло { "productId": 3, "quantity": 2 }. Якщо товар уже є в кошику, збільшити кількість
// DELETE /api/orders/{id}/items/{productId} — прибрати позицію з кошика

[ApiController]
[Route("api/orders")]
public class OrderControlller : ControllerBase
{
    private readonly OrderService _orderService;
    private readonly ProductService _productService;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateOrderDto> _validator;

    public OrderControlller(
        OrderService orderService,
        ProductService productService,
        IMapper mapper,
        IValidator<CreateOrderDto> validator)
    {
        _orderService = orderService;
        _productService = productService;
        _mapper = mapper;
        _validator = validator;
    }
    
    /// <summary>
    /// Returns all orders.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrders();
        var orderDtos = _mapper.Map<List<OrderDto>>(orders);
        return Ok(orderDtos);
    }
    
    /// <summary>
    /// Gets an order by its ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(uint id)
    {
        var order = await _orderService.GetOrderById(id);
        if (order == null)
        {
            return NotFound();
        }
        
        var orderDto = _mapper.Map<OrderDto>(order);
        return Ok(orderDto);
    }
    
    /// <summary>
    /// Creates a new order.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderDto request)
    {
        var validationResults = await _validator.ValidateAsync(request);
        if (!validationResults.IsValid)
        {
            return BadRequest(new ValidationProblemDetails(validationResults.ToDictionary()));
        }

        var order = _mapper.Map<Order>(request);
        order.Status = OrderPlaceResult.Created;
        foreach (var requestedItem in request.Items)
        {
            var product = await _productService.GetProductById(requestedItem.ProductId);
            if (product == null)
            {
                return NotFound($"Product {requestedItem.ProductId} was not found.");
            }

            order.Items.Add(new OrderItem
            {
                Product = product,
                ProductId = product.Id,
                Quantity = requestedItem.Quantity,
                UnitPrice = product.Price
            });
        }

        var createdOrder = await _orderService.AddNewOrder(order);
        var orderDto = _mapper.Map<OrderDto>(createdOrder);

        return CreatedAtAction(nameof(GetOrderById), new { id = createdOrder.Id }, orderDto);
    }
    
    /// <summary>
    /// Adds an item to an order.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="productId"></param>
    /// <param name="quantity"></param>
    /// <returns></returns>
    [HttpPost("{id}/items")]
    public async Task<IActionResult> AddItemToOrder(uint id, uint productId, uint quantity)
    {
        if (quantity == 0)
        {
            return BadRequest("Quantity must be greater than 0.");
        }

        var product = await _productService.GetProductById(productId);
        if (product == null)
        {
            return NotFound();
        }

        var order = await _orderService.GetOrderById(id);
        if (order == null)
        {
            return NotFound();
        }
        
        if (order.Status == OrderPlaceResult.Placed)
        {
            return Conflict("Cannot delete order because it is placed");
        }
        
        var existingItem = order.Items.FirstOrDefault(item => item.ProductId == productId);
        if (existingItem != null)
        {
            if (uint.MaxValue - existingItem.Quantity < quantity)
            {
                return BadRequest("The requested quantity is too large.");
            }

            existingItem.Quantity += quantity;
        }
        else
        {
            order.Items.Add(new OrderItem
            {
                Order = order,
                Product = product,
                ProductId = product.Id,
                Quantity = quantity,
                UnitPrice = product.Price
            });
        }

        await _orderService.SaveChangesAsync();

        return NoContent();
    }
    
    /// <summary>
    /// Deletes an item from an order.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="productId"></param>
    /// <returns></returns>
    [HttpDelete("{id}/items/{productId}")]
    public async Task<IActionResult> DeleteProduct(uint id, uint productId)
    {
        var order = await _orderService.GetOrderById(id);
        if (order == null)
        {
            return NotFound();
        }

        var item = order.Items.FirstOrDefault(item => item.ProductId == productId);
        if (item == null)
        {
            return NotFound();
        }
        
        if (order.Status == OrderPlaceResult.Placed)
        {
            return Conflict("Cannot delete order because it is placed");
        }
        
        order.Items.Remove(item);
        await _orderService.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{id}/checkout")]
    public async Task<IActionResult> CheckoutOrder(uint id)
    {
        var order = await _orderService.GetOrderById(id);
        if (order == null)
        {
            return NotFound("Order is not found"); //404
        }

        if (order.Items.Count == 0)
        {
            return BadRequest("Cannot checkout an empty order."); //400
        }
        
        order.Status = OrderPlaceResult.Placed;
        await _orderService.SaveChangesAsync();
        return NoContent();
    }
    
    
}