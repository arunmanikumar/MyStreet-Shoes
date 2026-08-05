using Microsoft.EntityFrameworkCore;
using MyStreet.Application.Interfaces.Repositories;
using MyStreet.Domain.Entities;
using MyStreet.Infrastructure.Data;
namespace MyStreet.Infrastructure.Repositories;
public sealed class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _db; public OrderRepository(ApplicationDbContext db)=>_db=db;
    public async Task AddAsync(Order o,CancellationToken ct=default)=>await _db.Orders.AddAsync(o,ct);
    public async Task<IReadOnlyList<Order>> GetMineAsync(Guid userId,CancellationToken ct=default)=>await _db.Orders.AsNoTracking().Include(x=>x.Items).Where(x=>x.UserId==userId).OrderByDescending(x=>x.CreatedAt).ToListAsync(ct);
    public Task<Order?> GetByIdAsync(Guid id,CancellationToken ct=default)=>_db.Orders.AsNoTracking().Include(x=>x.Items).SingleOrDefaultAsync(x=>x.Id==id,ct);
    public Task SaveChangesAsync(CancellationToken ct=default)=>_db.SaveChangesAsync(ct);
}
