using OnlineShop.DB.Postgres.Models;

namespace OnlineShop.DB.Postgres.Interface
{
    public interface ICompareStorage
    {
        void Delete(Guid productId, string userId);
        void Clear(string userId);
        Compare? GetByUserId(string userId);
        void Add(Product product, string userId);
        void MergeCompare(string targetUserId, string sourceUserId);
    }
}

