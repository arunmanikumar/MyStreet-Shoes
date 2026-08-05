using MyStreet.Application.DTOs.Products;
using MyStreet.Application.Exceptions;
using MyStreet.Application.Interfaces.Repositories;
using MyStreet.Application.Interfaces.Services;
using MyStreet.Domain.Entities;
namespace MyStreet.Application.Services;
public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    public ProductService(IProductRepository repository) => _repository = repository;
    public async Task<IReadOnlyList<ProductResponse>> GetAsync(string? brand,string? size,string? search,CancellationToken ct=default)
        => (await _repository.GetAsync(brand,size,search,ct)).Select(Map).ToList();
    public async Task<ProductResponse> GetByIdAsync(Guid id,CancellationToken ct=default)
        => Map(await _repository.GetByIdAsync(id,ct) ?? throw new AppException("PRODUCT_NOT_FOUND","Product was not found.",404));
    public async Task<ProductResponse> CreateAsync(ProductUpsertRequest r,CancellationToken ct=default)
    {
        var p=new Product{Name=r.Name.Trim(),Brand=r.Brand.Trim(),Description=r.Description.Trim(),Price=r.Price,ImageUrl=r.ImageUrl.Trim(),SizesCsv=NormalizeSizes(r.SizesCsv),StockQty=r.StockQty};
        await _repository.AddAsync(p,ct); await _repository.SaveChangesAsync(ct); return Map(p);
    }
    public async Task<ProductResponse> UpdateAsync(Guid id,ProductUpsertRequest r,CancellationToken ct=default)
    {
        var p=await _repository.GetByIdAsync(id,ct) ?? throw new AppException("PRODUCT_NOT_FOUND","Product was not found.",404);
        p.Name=r.Name.Trim(); p.Brand=r.Brand.Trim(); p.Description=r.Description.Trim(); p.Price=r.Price; p.ImageUrl=r.ImageUrl.Trim(); p.SizesCsv=NormalizeSizes(r.SizesCsv); p.StockQty=r.StockQty;
        await _repository.SaveChangesAsync(ct); return Map(p);
    }
    public async Task DeleteAsync(Guid id,CancellationToken ct=default)
    {
        var p=await _repository.GetByIdAsync(id,ct) ?? throw new AppException("PRODUCT_NOT_FOUND","Product was not found.",404);
        _repository.Remove(p); await _repository.SaveChangesAsync(ct);
    }
    private static string NormalizeSizes(string csv)
    {
        var values=csv.Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if(values.Length==0) throw new AppException("VALIDATION_ERROR","At least one size is required.");
        return string.Join(',',values);
    }
    private static ProductResponse Map(Product p)=>new(){Id=p.Id,Name=p.Name,Brand=p.Brand,Description=p.Description,Price=p.Price,ImageUrl=p.ImageUrl,Sizes=p.SizesCsv.Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries),StockQty=p.StockQty};
}
