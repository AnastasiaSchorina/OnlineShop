using Microsoft.EntityFrameworkCore;
using OnlineShop.DB.Postgres;
using OnlineShop.DB.Postgres.Interface;
using OnlineShop.DB.Postgres.Models;


namespace OnlineShop.Db.Storages
{
    public class ProductsDBStorage : IProductsStorage
    {
        private readonly DatabaseContext databaseContext;    

        private readonly List<Product> _productsCompare = new List<Product>();

        /* private readonly List<List<string>> _photoProduct = new List<List<string>>
         {
            new List<string> { "cross.jpg", "cross1.jpg", "cross2.jpg", "cross3.jpg", "cross4.jpg", "cross5.jpg", "cross6.jpg" },
            new List<string> { "vetr.jpg", "vetr1.jpg", "vetr2.jpg", "vetr3.jpg", "vetr4.jpg" },
            new List<string> { "kedy.jpg", "kedy1.jpg", "kedy2.jpg", "kedy3.jpg", "kedy4.jpg" },
            new List<string> { "maika.jpg", "maika1.jpg", "maika2.jpg", "maika3.jpg" },
            new List<string> { "Maika.jpg", "Maika1.jpg", "Maika2.jpg", "Maika3.jpg" },
            new List<string> { "short.jpg", "short1.jpg", "short2.jpg", "short3.jpg" },
            new List<string> { "sandaly.jpg", "sandaly1.jpg", "sandaly2.jpg", "sandaly3.jpg" },
            new List<string> { "top.jpg", "top1.jpg", "top2.jpg"}
         };*/

        public ProductsDBStorage(DatabaseContext databaseContext)
        {
            this.databaseContext = databaseContext;
        }
   
        public List<Product> GetAll() => databaseContext.Products.Include(x => x.Images).ToList();

        public Product? GetById(Guid id)
        {
           return databaseContext.Products.Include(x=>x.Images).FirstOrDefault(item => item.Id == id);         
        }

        public void Delete(Guid id)
        {
            var product = GetById(id);
            if (product != null)
                databaseContext.Products.Remove(product);
            databaseContext.SaveChanges();
        }

        public void Add(Product product)
        {
            databaseContext.Products.Add(product);          
            databaseContext.SaveChanges();
        }
        public void Update(Product product)
        {
            var existingProduct = GetById(product.Id);

            if (existingProduct == null)
                return;

            existingProduct.Name = product.Name;
            existingProduct.Cost = product.Cost;
            existingProduct.HasDiscount = product.HasDiscount;
            existingProduct.Discount = product.Discount;
            existingProduct.Description = product.Description;
            existingProduct.Images = product.Images;

            databaseContext.SaveChanges();
        }

        public List<Product> Search(string query)
        {
            if(string.IsNullOrEmpty(query))
                return new List<Product>();
      
            return databaseContext.Products.Include(x => x.Images)
                .Where(item => item.Name.ToLower().Contains(query.ToLower()))
                .ToList();
        }

        public List<Product> Compare(Product? product)
        {
            if (product != null)
                _productsCompare.Add(product);

            return _productsCompare;
        }

        public void DeleteCompareProduct(Guid id)
        {
            var product = GetById(id);
            if (product != null)
                _productsCompare.Remove(product);
        }
    }
}
