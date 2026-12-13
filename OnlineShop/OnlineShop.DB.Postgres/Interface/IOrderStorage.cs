using OnlineShop.DB.Postgres.Models;

namespace OnlineShop.DB.Postgres.Interface
{
    public interface IOrderStorage
    {
        void Add(Order order);

        Order? TryGetById(Guid id);

        List<Order> GetAll();
        void UpUpdateStatus(Guid id, OrderStatus status);
    }
}
