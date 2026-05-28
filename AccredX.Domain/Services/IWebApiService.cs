using AccredX.Domain.Data;

namespace AccredX.Domain.Services;

public interface IWebApiService {
    Task<IEnumerable<Order>?> GetItemsAsync();
    Task<bool> DeleteItemAsync(int id);
    Task<Order?> GetItemAsync(int id);
    Task<Order?> AddItemAsync(Order item);
    Task<bool> UpdateItemAsync(Order item);
}