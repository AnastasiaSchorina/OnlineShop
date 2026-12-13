using OnlineShop.DB.Postgres.Models;

namespace OnlineShop.DB.Postgres.Interface
{
    public interface IFavoriteStorage
    {
        void Add(Product product, string userId);
        Favorite? GetByUserId(string userId);
        void Remove(Guid productId, string userId);
        void Clear(string userId);
        void MergeFavorite(string targetUserId, string sourceUserId);
    }
}

