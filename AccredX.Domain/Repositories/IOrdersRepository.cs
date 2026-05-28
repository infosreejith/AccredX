using AccredX.Domain.Data;

namespace AccredX.Domain.Repositories;

public interface IOrdersRepository {
    public Task<IEnumerable<Order>?> GetAsync();
    public Task<Order?> AddAsync(Order item);
    public Task<bool> DeleteAsync(Order item);
    public Task<Order?> GetByIdAsync(int id);
    public Task<bool> UpdateAsync(Order item);
}