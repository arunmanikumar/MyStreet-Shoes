using FluentAssertions;using Moq;using MyStreet.Application.DTOs.Orders;using MyStreet.Application.Interfaces.Repositories;using MyStreet.Application.Services;using MyStreet.Domain.Entities;
namespace MyStreet.Tests;
public class OrderServiceTests
{
 [Fact] public async Task Create_calculates_total_and_reduces_stock(){var p=new Product{Id=Guid.NewGuid(),Name="Shoe",Price=50,SizesCsv="9",StockQty=5};var products=new Mock<IProductRepository>();products.Setup(x=>x.GetByIdAsync(p.Id,default)).ReturnsAsync(p);var orders=new Mock<IOrderRepository>();var sut=new OrderService(orders.Object,products.Object);var result=await sut.CreateAsync(Guid.NewGuid(),new CreateOrderRequest{ShippingAddress="1 Main St",PaymentMethod="COD",Items=new(){new(){ProductId=p.Id,Size="9",Quantity=2}}});result.TotalAmount.Should().Be(100);p.StockQty.Should().Be(3);orders.Verify(x=>x.AddAsync(It.IsAny<Order>(),default),Times.Once);}
}
