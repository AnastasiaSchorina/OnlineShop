using Microsoft.EntityFrameworkCore;
using OnlineShop.DB.Postgres;
using OnlineShop.DB.Postgres.Interface;
using OnlineShop.DB.Postgres.Models;
using System.Net;

namespace OnlineShop.Db.Storages
{

    public class BasketDBStorage : IBasketStorage
    {
        private readonly DatabaseContext databaseContext;

        public BasketDBStorage(DatabaseContext databaseContext)
        {
            this.databaseContext = databaseContext;
        }

        public Basket? TryGetByUserId(string userId)
        {
           return databaseContext.Baskets.Include(x => x.Items).ThenInclude(x => x.Product).ThenInclude(x=>x.Images).FirstOrDefault(x => x.UserId == userId);// .Include(x=>x. basket => basket.UserId == userId);
        }

        public Basket Add(Product product, string userId)
        {
            var existingBasket = TryGetByUserId(userId);
            var newBasketItem = new BasketItem()
            {
                Product = product,
                Quantity = 1,
                Basket = existingBasket
            };

            if (existingBasket == null)
            {
                existingBasket = new Basket()
                {
                    UserId = userId,
                    Items = [newBasketItem]
                };

                databaseContext.Baskets.Add(existingBasket);
            }
            else
            {
                var existingBasketItem = existingBasket.Items
                    .FirstOrDefault(item => item.Product.Id == product.Id);

                if (existingBasketItem == null)
                {
                    existingBasket.Items.Add(newBasketItem);
                }
                else
                {
                    existingBasketItem.Quantity++;
                }
            }
            databaseContext.SaveChanges();  // Сохраняем изменения в БД
            return existingBasket;
        }


        public void Clear(string userId)
        {
            var basket = TryGetByUserId(userId);

            if (basket != null)
            {
                databaseContext.Baskets.Remove(basket);
                databaseContext.SaveChanges();
            }
        }

        public void Delete(Guid productId, string userId)
        {
            var existingBasket = TryGetByUserId(userId);
            var existingBasketItem = existingBasket?.Items
               .FirstOrDefault(item => item.Product.Id == productId);

            existingBasket?.Items.Remove(existingBasketItem);
            databaseContext.SaveChanges();
        }


        public void Subtract(Guid productId, string userId)
        {
            var existingBasket = TryGetByUserId(userId);

            var existingBasketItem = existingBasket?.Items
                .FirstOrDefault(item => item.Product.Id == productId);

            if (existingBasketItem == null)
            {
                return;
            }

            existingBasketItem.Quantity--;

            if (existingBasketItem.Quantity == 0)
            {
                existingBasket?.Items.Remove(existingBasketItem);
            }

            databaseContext.SaveChanges();  // Сохраняем изменения в БД
        }



        public void UpdateQuantity(Guid productId, string userId, int quantity)
        {
            var basket = TryGetByUserId(userId);

            var basketItem = basket?.Items.FirstOrDefault(item => item.Product.Id == productId);

            if (basketItem != null)
            {
                basketItem.Quantity = quantity;
                databaseContext.SaveChanges();  // Сохраняем изменения в БД
            }
        }

        public void MergeBaskets(string targetUserId, string sourceUserId)
        {
            var targetBasket = TryGetByUserId(targetUserId);
            var sourceBasket = TryGetByUserId(sourceUserId);

            if(sourceBasket == null)
                return;

            if (targetBasket == null)
                sourceBasket.UserId = targetUserId;
            else 
            {
                foreach (var sourceItem in sourceBasket.Items)
                {
                    var targetItem = targetBasket.Items.FirstOrDefault(x => x.Product.Id == sourceItem.Product.Id);

                    if (targetItem != null)
                    {
                        targetItem.Quantity += sourceItem.Quantity;
                    }
                    else 
                    {
                        targetBasket.Items.Add(sourceItem);
                        sourceItem.Basket = targetBasket;
                    }
                }
                databaseContext.Baskets.Remove(sourceBasket); 
            }

            databaseContext.SaveChanges() ;
        }

    }
}
