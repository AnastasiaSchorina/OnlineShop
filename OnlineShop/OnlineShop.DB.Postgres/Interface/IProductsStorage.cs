using OnlineShop.DB.Postgres.Models;

namespace OnlineShop.DB.Postgres.Interface
{
    public interface IProductsStorage
    {
        List<Product> GetAll();
        Product? GetById(Guid id);
        void Delete(Guid id);
        void Add(Product product);
        void Update(Product product);
        List<Product>Search(string query);
        List<Product> Compare(Product? product);
        void DeleteCompareProduct(Guid id);     
    }
}
