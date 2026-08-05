using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyStreet.Application.DTOs.Orders;
using MyStreet.Application.Interfaces.Services;
namespace MyStreet.Api.Controllers;
[Authorize,ApiController,Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _service; public OrdersController(IOrderService service)=>_service=service;
    [HttpPost] public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request,CancellationToken ct){var result=await _service.CreateAsync(GetUserId(),request,ct);return CreatedAtAction(nameof(GetById),new{id=result.Id},result);}
    [HttpGet("mine")] public Task<IReadOnlyList<OrderResponse>> Mine(CancellationToken ct)=>_service.GetMineAsync(GetUserId(),ct);
    [HttpGet("{id:guid}")] public Task<OrderResponse> GetById(Guid id,CancellationToken ct)=>_service.GetByIdAsync(GetUserId(),User.HasClaim("isAdmin","true"),id,ct);
    private Guid GetUserId()=>Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException());
}
