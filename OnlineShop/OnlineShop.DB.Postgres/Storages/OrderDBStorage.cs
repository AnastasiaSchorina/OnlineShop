using Microsoft.EntityFrameworkCore;
using OnlineShop.DB.Postgres.Interface;
using OnlineShop.DB.Postgres.Models;

namespace OnlineShop.DB.Postgres.Storages
{

    public class OrderDBStorage : IOrderStorage
    {
        private readonly DatabaseContext databaseContext;

        public OrderDBStorage(DatabaseContext databaseContext)
        {
            this.databaseContext = databaseContext;
        }
      
        public List<Order> GetAll()
        {
            return databaseContext.Orders.Include(x => x.DeliveryUser).Include(x => x.Items).ToList();                         
        }

        public Order? TryGetById(Guid id)
        {
            return databaseContext.Orders.Include(x => x.DeliveryUser).Include(x => x.Items).FirstOrDefault(x => x.Id == id);                          
        }


        public void Add(Order order)
        {         
            databaseContext.Orders.Add(order);
            databaseContext.SaveChanges();
        }

        public void UpUpdateStatus(Guid id, OrderStatus status)
        {
            var order = TryGetById(id);
            if (order != null)
            {
                order.Status = status;
                databaseContext.SaveChanges();
            }
        }
    }
}
