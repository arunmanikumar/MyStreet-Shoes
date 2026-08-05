using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyStreet.Application.DTOs.Products;
using MyStreet.Application.Interfaces.Services;
namespace MyStreet.Api.Controllers;
[ApiController,Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductService _service; public ProductsController(IProductService service)=>_service=service;
    [HttpGet] public Task<IReadOnlyList<ProductResponse>> Get([FromQuery]string? brand,[FromQuery]string? size,[FromQuery]string? search,CancellationToken ct)=>_service.GetAsync(brand,size,search,ct);
    [HttpGet("{id:guid}")] public Task<ProductResponse> GetById(Guid id,CancellationToken ct)=>_service.GetByIdAsync(id,ct);
    [Authorize(Policy="AdminOnly"),HttpPost] public async Task<ActionResult<ProductResponse>> Create(ProductUpsertRequest r,CancellationToken ct){var p=await _service.CreateAsync(r,ct);return CreatedAtAction(nameof(GetById),new{id=p.Id},p);}
    [Authorize(Policy="AdminOnly"),HttpPut("{id:guid}")] public Task<ProductResponse> Update(Guid id,ProductUpsertRequest r,CancellationToken ct)=>_service.UpdateAsync(id,r,ct);
    [Authorize(Policy="AdminOnly"),HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id,CancellationToken ct){await _service.DeleteAsync(id,ct);return NoContent();}
}
