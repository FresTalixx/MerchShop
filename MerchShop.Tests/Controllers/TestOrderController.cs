using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using MerchShop.Controllers;
using MerchShop.Models;
using MerchShop.Models.DTO;
using MerchShop.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace MerchShop.Tests.Controllers;

[Collection("TestOrderController")]
public class TestOrderController
{
    private readonly Mock<IOrderService> _orderServiceMock;
    private readonly Mock<IProductService> _productServiceMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<IValidator<CreateOrderDto>> _validatorMock = new();
    private readonly OrderControlller  _orderController;

    private static Order GetTestOrder()
    {
        {
            const int orderId = 1;
            var shirt = new Product { Id = 1, Name = "T-shirt", Price = 6 };
            var mug = new Product { Id = 2, Name = "Mug", Price = 4 };

            return new Order
            {
                Id = orderId,
                Name = "Test",
                Quantity = 2,
                Price = 10,
                Status = OrderPlaceResult.Created,
                Items =
                [
                    new OrderItem
                    {
                        OrderId = orderId,
                        ProductId = shirt.Id,
                        Product = shirt,
                        Quantity = 1,
                        UnitPrice = shirt.Price
                    },
                    new OrderItem
                    {
                        OrderId = orderId,
                        ProductId = mug.Id,
                        Product = mug,
                        Quantity = 1,
                        UnitPrice = mug.Price
                    }
                ]
            };
        }
    }
    public TestOrderController()
    {
        _orderServiceMock = new Mock<IOrderService>();
        _orderController = new OrderControlller(
            orderService: _orderServiceMock.Object,
            productService: _productServiceMock.Object,
            mapper: _mapperMock.Object,
            validator: _validatorMock.Object);
    }

    [Fact]
    public async Task GetOrderById_ReturnsOk()
    {
        var order = GetTestOrder();

        _orderServiceMock
            .Setup(service => service.GetOrderById(order.Id))
            .ReturnsAsync(order);
        
        var result = await _orderController.GetOrderById(order.Id);
        
        var okResult = Assert.IsType<OkObjectResult>(result);
        
        Assert.Equal(200, okResult.StatusCode);
        _orderServiceMock.Verify(s => s.GetOrderById(order.Id), Times.Once);
        
    }

    [Fact]
    public async Task GetOrderById_ReturnsNotFound()
    {
        var order =  GetTestOrder();
        
        _orderServiceMock
            .Setup(service => service.GetOrderById(order.Id))
            .ReturnsAsync((Order?)null);
        
        var result = await _orderController.GetOrderById(order.Id);
        var notFoundResult = Assert.IsType<NotFoundResult>(result);
        Assert.Equal(404, notFoundResult.StatusCode);
        _orderServiceMock.Verify(s => s.GetOrderById(order.Id), Times.Once);
    }
    
    [Fact]
    public async Task AddNewOrder_ReturnsCreated()
    {
        var request = new CreateOrderDto
        {
            Items = [new CreateOrderItemDto { ProductId = 3, Quantity = 2 }]
        };
        var product = new Product { Id = 3, Price = 10 };
        var order = new Order();
        var orderDto = new OrderDto { Id = 1 };

        _validatorMock
            .Setup(validator => validator.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _mapperMock.Setup(mapper => mapper.Map<Order>(request)).Returns(order);
        _productServiceMock.Setup(service => service.GetProductById(product.Id)).ReturnsAsync(product);

        _orderServiceMock
            .Setup(s => s.AddNewOrder(order))
            .ReturnsAsync(() =>
            {
                order.Id = 1;
                return order;
            });
        _mapperMock.Setup(mapper => mapper.Map<OrderDto>(order)).Returns(orderDto);

        var result = await _orderController.CreateOrder(request);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(201, createdResult.StatusCode);
        Assert.Same(orderDto, createdResult.Value);
        Assert.Equal(OrderPlaceResult.Created, order.Status);
        
        var item = Assert.Single(order.Items);
        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(product.Price, item.UnitPrice);
        _orderServiceMock.Verify(s => s.AddNewOrder(order), Times.Once);
    }
    
    [Fact]
    public async Task AddNewOrder_ReturnsBadRequest()
    {
        var request = new CreateOrderDto
        {
            Items = [new CreateOrderItemDto { ProductId = 3, Quantity = 2 }]
        };
        
        var product = new Product { Id = 3, Price = 10 };
        var order = new Order();
        
        _validatorMock
            .Setup(validator => validator.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult
            {
                Errors = new List<ValidationFailure>
                {
                    new ValidationFailure("Name", "Name is required")
                }
            });
        _mapperMock.Setup(mapper => mapper.Map<Order>(request)).Returns(order);
        _productServiceMock.Setup(service => service.GetProductById(product.Id)).ReturnsAsync(product);

        var result = await _orderController.CreateOrder(request);

        var createdResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, createdResult.StatusCode);
        _orderServiceMock.Verify(s => s.AddNewOrder(order), Times.Never);
    }
    
    [Fact]
    public async Task AddNewOrder_ReturnsNotFound()
    {
        var request = new CreateOrderDto
        {
            Items = [new CreateOrderItemDto { ProductId = 3, Quantity = 2 }]
        };
        
        var product = new Product { Id = 3, Price = 10 };
        var order = new Order();
        
        _validatorMock
            .Setup(validator => validator.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _mapperMock.Setup(mapper => mapper.Map<Order>(request)).Returns(order);
        _productServiceMock.Setup(service => service.GetProductById(product.Id)).ReturnsAsync((Product?)null);
        

        var result = await _orderController.CreateOrder(request);

        var createdResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(404, createdResult.StatusCode);
        _orderServiceMock.Verify(s => s.AddNewOrder(order), Times.Never);
    }

    [Fact]
    public async Task CheckoutOrder_ReturnsNoContent()
    {
        var order = GetTestOrder();
        _orderServiceMock.Setup(s =>
            s.GetOrderById(order.Id)).
            ReturnsAsync(order);
        
        var result = await _orderController.CheckoutOrder(order.Id);
        Assert.IsType<NoContentResult>(result);
        _orderServiceMock.Verify(s => s.GetOrderById(order.Id), Times.Once);
    }
    
    [Fact]
    public async Task CheckoutOrder_ReturnsNotFound()
    {
        var orderId = GetTestOrder().Id;
        _orderServiceMock.Setup(s =>
            s.GetOrderById(orderId)).
            ReturnsAsync((Order?)null);
        
        var result = await _orderController.CheckoutOrder(orderId);
        Assert.IsType<NotFoundObjectResult>(result);
        _orderServiceMock.Verify(s => s.GetOrderById(orderId), Times.Once);
    }
    
    [Fact]
    public async Task CheckoutOrder_ReturnsBadRequest()
    {
        var order = GetTestOrder();
        order.Items = new List<OrderItem>();
        
        _orderServiceMock.Setup(s =>
            s.GetOrderById(order.Id)).
            ReturnsAsync(order);
        
        var result = await _orderController.CheckoutOrder(order.Id);
        Assert.IsType<BadRequestObjectResult>(result);
        _orderServiceMock.Verify(s => s.GetOrderById(order.Id), Times.Once);
    }

    [Fact]
    public async Task AddItemToOrder_ReturnsOrderNotFound()
    {
        const int orderId = 1;
        var product = new Product { Id = 3 };
        _productServiceMock.Setup(s => s.GetProductById(product.Id)).ReturnsAsync(product);
        _orderServiceMock.Setup(s => s.GetOrderById(orderId)).ReturnsAsync((Order?)null);

        var result = await _orderController.AddItemToOrder(orderId, product.Id, 2);
        
        Assert.IsType<NotFoundResult>(result);
        _orderServiceMock.Verify(s => s.GetOrderById(orderId), Times.Once);
    }

    [Fact]
    public async Task AddItemToOrder_ReturnsItemNotFound()
    {
        const int orderId = 1;
        const int productId = 999;
        _productServiceMock.Setup(s => s.GetProductById(productId)).ReturnsAsync((Product?)null);

        var result = await _orderController.AddItemToOrder(orderId, productId, 2);

        Assert.IsType<NotFoundResult>(result);
        _productServiceMock.Verify(s => s.GetProductById(productId), Times.Once);
        _orderServiceMock.Verify(s => s.GetOrderById(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task AddItemToOrder_ReturnsConflict()
    {
        var order = GetTestOrder();
        var product = order.Items.First().Product;
        order.Status = OrderPlaceResult.Placed;

        _productServiceMock.Setup(s => s.GetProductById(product.Id)).ReturnsAsync(product);
        _orderServiceMock.Setup(s => s.GetOrderById(order.Id)).ReturnsAsync(order);

        var result = await _orderController.AddItemToOrder(order.Id, product.Id, order.Quantity);
        
        Assert.IsType<ConflictObjectResult>(result);
        _orderServiceMock.Verify(s => s.GetOrderById(order.Id), Times.Once);
    }
    
    [Fact]
    public async Task AddItemToOrder_ReturnsNoContent()
    {
        var order = GetTestOrder();
        var product = order.Items.First().Product;
        _productServiceMock.Setup(s => s.GetProductById(product.Id)).ReturnsAsync(product);
        _orderServiceMock.Setup(s => s.GetOrderById(order.Id)).ReturnsAsync(order);

        var result = await _orderController.AddItemToOrder(order.Id, product.Id, order.Quantity);
        
        Assert.IsType<NoContentResult>(result);
        _orderServiceMock.Verify(s => s.GetOrderById(order.Id), Times.Once);
    }
    
    [Fact]
    public async Task DeleteProduct_ReturnsOrderNotFound()
    {
        var order = GetTestOrder();
        _orderServiceMock.Setup(s =>
            s.GetOrderById(order.Id)).
            ReturnsAsync((Order?)null);
        
        var orderItem = new OrderItem { ProductId = 3, Quantity = 2 };
        var result = await _orderController.DeleteProduct(
            order.Id,
            orderItem.ProductId);
        
        Assert.IsType<NotFoundResult>(result);
        _orderServiceMock.Verify(s => s.GetOrderById(order.Id), Times.Once);
       }

    [Fact]
    public async Task DeleteProduct_ReturnsItemNotFound()
    {
        var order = GetTestOrder();
        _orderServiceMock.Setup(s =>
            s.GetOrderById(order.Id)).ReturnsAsync(order);

        const int productId = 999;
        var result = await _orderController.DeleteProduct(
            order.Id,
            productId);

        Assert.IsType<NotFoundResult>(result);
        _orderServiceMock.Verify(s => s.GetOrderById(order.Id), Times.Once);
    }

    [Fact]
    public async Task DeleteProduct_ReturnsConflict()
    {
        var order = GetTestOrder();
        _orderServiceMock.Setup(s =>
            s.GetOrderById(order.Id))
            .ReturnsAsync(order);
        
        const int productId = 1;
        order.Status = OrderPlaceResult.Placed;
        var result = await _orderController.DeleteProduct(
            order.Id,
            productId);
        
        Assert.IsType<ConflictObjectResult>(result);
        _orderServiceMock.Verify(s => s.GetOrderById(order.Id), Times.Once);
        
    }
    
    [Fact]
    public async Task DeleteProduct_ReturnsNoContent()
    {
        var order = GetTestOrder();
        _orderServiceMock.Setup(s =>
            s.GetOrderById(order.Id))
            .ReturnsAsync(order);
        
        const int productId = 1;
        var result = await _orderController.DeleteProduct(
            order.Id,
            productId);
        
        Assert.IsType<NoContentResult>(result);
        _orderServiceMock.Verify(s => s.GetOrderById(order.Id), Times.Once);
        
    }
}
