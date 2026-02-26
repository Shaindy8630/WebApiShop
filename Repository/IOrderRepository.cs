using Entities;

namespace Repository
{
    public interface IOrderRepository
    {

        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId);
        Task<Order> AddOrder(Order oredr);

        Task<IEnumerable<Order>> GetAllOrdersAsync();

        Task<bool> UpdateOrderStatusAsync(int orderId, string status);

        Task<Order?> GetByIdAsync(int orderId);

    }
}