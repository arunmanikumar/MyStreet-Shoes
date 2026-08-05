using MyStreet.Domain.Entities;
namespace MyStreet.Application.Interfaces.Repositories;
public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAsync(string? brand, string? size, string? search, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    void Remove(Product product);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
