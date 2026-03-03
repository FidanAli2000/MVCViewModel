using EShopp.Domain.Entities;

public interface IOrderService
{
    Task AddOrderAsync(Dictionary<int, int> productQuantities);
    Task<IEnumerable<Order>> GetAllOrdersAsync();
    Task RemoveOrderAsync(int id);
}
