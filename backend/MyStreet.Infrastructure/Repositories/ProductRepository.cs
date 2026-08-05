using Microsoft.EntityFrameworkCore;
using MyStreet.Application.Interfaces.Repositories;
using MyStreet.Domain.Entities;
using MyStreet.Infrastructure.Data;
namespace MyStreet.Infrastructure.Repositories;
public sealed class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _db; public ProductRepository(ApplicationDbContext db)=>_db=db;
    public async Task<IReadOnlyList<Product>> GetAsync(string? brand,string? size,string? search,CancellationToken ct=default)
    {
        IQueryable<Product> q=_db.Products.AsNoTracking();
        if(!string.IsNullOrWhiteSpace(brand)) q=q.Where(x=>x.Brand.ToLower()==brand.ToLower());
        if(!string.IsNullOrWhiteSpace(size)) q=q.Where(x=>(","+x.SizesCsv+",").Contains(","+size+","));
        if(!string.IsNullOrWhiteSpace(search)){var s=search.ToLower();q=q.Where(x=>x.Name.ToLower().Contains(s)||x.Brand.ToLower().Contains(s));}
        return await q.OrderBy(x=>x.Name).ToListAsync(ct);
    }
    public Task<Product?> GetByIdAsync(Guid id,CancellationToken ct=default)=>_db.Products.SingleOrDefaultAsync(x=>x.Id==id,ct);
    public async Task AddAsync(Product p,CancellationToken ct=default)=>await _db.Products.AddAsync(p,ct);
    public void Remove(Product p)=>_db.Products.Remove(p);
    public Task SaveChangesAsync(CancellationToken ct=default)=>_db.SaveChangesAsync(ct);
}
