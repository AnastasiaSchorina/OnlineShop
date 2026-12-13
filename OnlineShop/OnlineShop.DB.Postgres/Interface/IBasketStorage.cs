using OnlineShop.DB.Postgres.Models;

namespace OnlineShop.DB.Postgres.Interface
{
    public interface IBasketStorage
    {
        Basket Add(Product product, string userId);
        void Clear(string userId);
        void Subtract(Guid id, string userId);
        Basket? TryGetByUserId(string userId);
        void Delete(Guid productId, string userId);
        void UpdateQuantity(Guid productId, string userId, int quantity);
        void MergeBaskets(string targetUserId, string sourceUserId);
    }
}
