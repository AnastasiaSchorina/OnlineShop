using Microsoft.EntityFrameworkCore;
using OnlineShop.DB.Postgres;
using OnlineShop.DB.Postgres.Interface;
using OnlineShop.DB.Postgres.Models;

namespace OnlineShop.Db.Storages
{

    public class CompareDBStorage : ICompareStorage
    {
        private readonly DatabaseContext databaseContext;

        public CompareDBStorage(DatabaseContext databaseContext)
        {
            this.databaseContext = databaseContext;
        }

        public Compare? GetByUserId(string userId)
        {
            return databaseContext.Compares.Include(x => x.Items).ThenInclude(x=>x.Images).FirstOrDefault(x => x.UserId == userId);          
        }

        public void Add(Product product, string userId)
        {
            var compare = GetByUserId(userId);

            if (compare == null)
            {
                compare = new Compare()
                {
                    UserId = userId,
                    Items = [product]
                };

                databaseContext.Compares.Add(compare);
            }
            else
            {
                var existingCompare = compare.Items.FirstOrDefault(item => item.Id == product.Id);

                if (existingCompare == null)
                {
                    compare.Items.Add(product);
                }
                else
                {
                    return;
                }
            }
            databaseContext.SaveChanges();  // Сохраняем изменения в БД    
        }

        public void Delete(Guid productId, string userId)
        {
            var compare = GetByUserId(userId);

            var compareProduct = compare?.Items.FirstOrDefault(x => x.Id == productId);

            if (compareProduct != null)
                compare?.Items.Remove(compareProduct);
            databaseContext.SaveChanges();
        }


        public void Clear(string userId)
        {
            var compare = GetByUserId(userId);

            if (compare != null)
            {
                databaseContext.Compares.Remove(compare);
                databaseContext.SaveChanges();
            }
        }

        public void MergeCompare(string targetUserId, string sourceUserId)
        {
            var targetCompare = GetByUserId(targetUserId);
            var sourceCompare = GetByUserId(sourceUserId);

            if (sourceCompare == null)
                return;

            if (targetCompare == null)
                sourceCompare.UserId = targetUserId;
            else
            {
                foreach (var sourceItem in sourceCompare.Items)
                {
                    var targetItem = targetCompare.Items.FirstOrDefault(x => x.Id == sourceItem.Id);

                    if (targetItem == null)
                        targetCompare.Items.Add(sourceItem);
                }
                Clear(sourceUserId);
            }
            databaseContext.SaveChanges();
        }
    }
}
