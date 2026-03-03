using EShopp.DAL.UnitOfWork;
using EShopp.Domain.Entities;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task AddOrderAsync(Dictionary<int, int> productQuantities)
    {
        var order = new Order();
        decimal total = 0;

        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();

        foreach (var item in productQuantities)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.Key);
            if (product == null) continue;

            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Quantity = item.Value,
                UnitPrice = product.Price
            };

            total += product.Price * item.Value;
            await _unitOfWork.OrderItems.AddAsync(orderItem);
        }

        order.TotalPrice = total;
        _unitOfWork.Orders.Update(order);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        return await _unitOfWork.Orders.GetAllWithItemsAsync();
    }

    public async Task RemoveOrderAsync(int id)
    {
        var items = await _unitOfWork.OrderItems.GetByOrderIdAsync(id);
        _unitOfWork.OrderItems.RemoveRange(items);

        _unitOfWork.Orders.Delete(id);
        await _unitOfWork.SaveChangesAsync();
    }
}
