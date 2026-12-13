using Microsoft.EntityFrameworkCore;
using OnlineShop.DB.Postgres;
using OnlineShop.DB.Postgres.Interface;
using OnlineShop.DB.Postgres.Models;

namespace OnlineShop.Db.Storages
{

    public class FavoriteDBStorage : IFavoriteStorage
    {
        private readonly DatabaseContext databaseContext;

        public FavoriteDBStorage(DatabaseContext databaseContext)
        {
            this.databaseContext = databaseContext;
        }

        public void Add(Product product, string userId)
        {
            var favorite = GetByUserId(userId);

            if (favorite == null)
            {
                favorite = new Favorite()
                {
                    UserId = userId,
                    Items = [product]
                };

                databaseContext.Favorites.Add(favorite);
            }
            else
            {
                var existingFavorite = favorite.Items.FirstOrDefault(item => item.Id == product.Id);

                if (existingFavorite == null)
                {
                    favorite.Items.Add(product);
                }
                else
                {
                    return;
                }
            }
            databaseContext.SaveChanges();  // Сохраняем изменения в БД        
        }


        public Favorite? GetByUserId(string userId)
        {
            return databaseContext.Favorites.Include(x => x.Items).ThenInclude(x=>x.Images).FirstOrDefault(x => x.UserId == userId);       
        }

      
        public void Remove(Guid productId, string userId)
        {
            var favorite = GetByUserId(userId);

            var favoriteProduct = favorite?.Items.FirstOrDefault(x => x.Id == productId);

            if (favoriteProduct != null)
                favorite?.Items.Remove(favoriteProduct);
            databaseContext.SaveChanges();
        }

       
        public void Clear(string userId)
        {
            var favorite = GetByUserId(userId);

            if (favorite != null)
            {
                databaseContext.Favorites.Remove(favorite);
                databaseContext.SaveChanges();
            }
        }
                     
        public void MergeFavorite(string targetUserId, string sourceUserId)
        {
            var targetFavorite = GetByUserId(targetUserId);
            var sourceFavorite = GetByUserId(sourceUserId);

            if (sourceFavorite == null)
                return;

            if (targetFavorite == null)
                sourceFavorite.UserId = targetUserId;
            else 
            {
                foreach (var sourceItem in sourceFavorite.Items)
                {
                    var targetItem = targetFavorite.Items.FirstOrDefault(x => x.Id == sourceItem.Id);

                    if (targetItem == null)                   
                        targetFavorite.Items.Add(sourceItem);
                }
                Clear(sourceUserId);
            }
            databaseContext.SaveChanges();
        }
    }
}
