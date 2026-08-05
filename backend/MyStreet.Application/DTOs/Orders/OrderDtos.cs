using System.ComponentModel.DataAnnotations;
namespace MyStreet.Application.DTOs.Orders;
public sealed class CreateOrderItemRequest
{
    public Guid ProductId { get; set; }
    [Required] public string Size { get; set; } = string.Empty;
    [Range(1, 20)] public int Quantity { get; set; }
}
public sealed class CreateOrderRequest
{
    [Required, MaxLength(500)] public string ShippingAddress { get; set; } = string.Empty;
    [Required] public string PaymentMethod { get; set; } = string.Empty;
    [MinLength(1)] public List<CreateOrderItemRequest> Items { get; set; } = new();
}
public sealed class OrderItemResponse
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}
public sealed class OrderResponse
{
    public Guid Id { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public IReadOnlyList<OrderItemResponse> Items { get; set; } = Array.Empty<OrderItemResponse>();
}
