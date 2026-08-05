using MyStreet.Application.DTOs.Orders;
namespace MyStreet.Application.Interfaces.Services;
public interface IOrderService
{
    Task<OrderResponse> CreateAsync(Guid userId, CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderResponse>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<OrderResponse> GetByIdAsync(Guid userId, bool isAdmin, Guid orderId, CancellationToken cancellationToken = default);
}
