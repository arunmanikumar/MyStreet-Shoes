using MyStreet.Application.DTOs.Orders;
using MyStreet.Application.Exceptions;
using MyStreet.Application.Interfaces.Repositories;
using MyStreet.Application.Interfaces.Services;
using MyStreet.Domain.Entities;
namespace MyStreet.Application.Services;
public sealed class OrderService : IOrderService
{
    private readonly IOrderRepository _orders; private readonly IProductRepository _products;
    public OrderService(IOrderRepository orders,IProductRepository products){_orders=orders;_products=products;}
    public async Task<OrderResponse> CreateAsync(Guid userId,CreateOrderRequest request,CancellationToken ct=default)
    {
        if(request.Items.Count==0) throw new AppException("VALIDATION_ERROR","Cart cannot be empty.");
        var payment=request.PaymentMethod.Trim().ToUpperInvariant();
        if(payment is not ("COD" or "UPI")) throw new AppException("VALIDATION_ERROR","Payment method must be COD or UPI.");
        var order=new Order{Id=Guid.NewGuid(),UserId=userId,ShippingAddress=request.ShippingAddress.Trim(),PaymentMethod=payment,Status="PLACED",CreatedAt=DateTime.UtcNow};
        foreach(var item in request.Items)
        {
            var p=await _products.GetByIdAsync(item.ProductId,ct) ?? throw new AppException("PRODUCT_NOT_FOUND","A cart product was not found.",404);
            var sizes=p.SizesCsv.Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
            if(!sizes.Contains(item.Size,StringComparer.OrdinalIgnoreCase)) throw new AppException("INVALID_SIZE",$"Size {item.Size} is unavailable for {p.Name}.");
            if(p.StockQty<item.Quantity) throw new AppException("OUT_OF_STOCK",$"Insufficient stock for {p.Name}.");
            p.StockQty-=item.Quantity;
            order.Items.Add(new OrderItem{Id=Guid.NewGuid(),ProductId=p.Id,ProductName=p.Name,Size=item.Size,Quantity=item.Quantity,Price=p.Price});
        }
        order.TotalAmount=order.Items.Sum(x=>x.Price*x.Quantity);
        await _orders.AddAsync(order,ct); await _orders.SaveChangesAsync(ct); return Map(order);
    }
    public async Task<IReadOnlyList<OrderResponse>> GetMineAsync(Guid userId,CancellationToken ct=default)
        => (await _orders.GetMineAsync(userId,ct)).Select(Map).ToList();
    public async Task<OrderResponse> GetByIdAsync(Guid userId,bool isAdmin,Guid orderId,CancellationToken ct=default)
    {
        var o=await _orders.GetByIdAsync(orderId,ct) ?? throw new AppException("ORDER_NOT_FOUND","Order was not found.",404);
        if(!isAdmin && o.UserId!=userId) throw new AppException("FORBIDDEN","You cannot access this order.",403);
        return Map(o);
    }
    private static OrderResponse Map(Order o)=>new(){Id=o.Id,ShippingAddress=o.ShippingAddress,PaymentMethod=o.PaymentMethod,Status=o.Status,TotalAmount=o.TotalAmount,CreatedAt=o.CreatedAt,Items=o.Items.Select(i=>new OrderItemResponse{ProductId=i.ProductId,ProductName=i.ProductName,Size=i.Size,Quantity=i.Quantity,Price=i.Price}).ToList()};
}
