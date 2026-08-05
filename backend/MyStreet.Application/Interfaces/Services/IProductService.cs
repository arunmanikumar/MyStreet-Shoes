using MyStreet.Application.DTOs.Products;
namespace MyStreet.Application.Interfaces.Services;
public interface IProductService
{
    Task<IReadOnlyList<ProductResponse>> GetAsync(string? brand, string? size, string? search, CancellationToken cancellationToken = default);
    Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProductResponse> CreateAsync(ProductUpsertRequest request, CancellationToken cancellationToken = default);
    Task<ProductResponse> UpdateAsync(Guid id, ProductUpsertRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
