using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DB.Postgres.Models;

namespace OnlineShop.DB.Postgres
{
    public class DatabaseContext : IdentityDbContext<User>
    {
        //Доступ к таблицам
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Basket> Baskets { get; set; } = null!;
        public DbSet<BasketItem> BasketItems { get; set; } = null!;
        public DbSet<Favorite> Favorites { get; set; } = null!;
        public DbSet<Compare> Compares { get; set; } = null!; 
        public DbSet<DeliveryUser> DeliveryUsers { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<Image> Images { get; set; } = null!;
        public DatabaseContext(DbContextOptions<DatabaseContext> options): base(options)
        {
           
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Image>()
                .HasOne(x=>x.Product)
                .WithMany(x=>x.Images)
                .HasForeignKey(x=>x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                    Name = "Кеды basvello",
                    Cost = 999.0M,
                    HasDiscount = false,
                    Discount = 0,
                    Description = "Мужские кеды из экокожи и текстиля. Дышащие для лета. " +
              "Модель идет строго в размер. Колодка стандартной полноты G(7) — подойдет большинству мужчин. " +
              "Прочная шнуровка обеспечивает надежную фиксацию и комфорт для любого подъема стопы. Усиленный задник " +
              "надежно фиксирует голеностоп."
                },
                new Product
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                    Name = "Куртка софтшелл мембранная женская Outventure",
                    Cost = 3850.0M,
                    HasDiscount = false,
                    Discount = 0,
                    Description = "Удобная и функциональная куртка софтшелл от Outventure — отличное дополнение вашей походной " +
              "экипировки. Подходит для температуры до +5 °С. " +
              "Важно: восприятие температуры индивидуально и зависит от активности и погодных условий."
                },
                new Product
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                    Name = "Кеды женские PUMA Carina 3.0",
                    Cost = 5250.0M,
                    HasDiscount = false,
                    Discount = 0,
                    Description = "Вдохновленные уличным стилем кеды PUMA Carina — идеальный выбор на каждый день. Многослойный верх, " +
              "напоминающий архивные баскетбольные модели, позволяет интересно " +
              "комбинировать цвета, что привнесет разнообразие в твой гардероб."
                },
                new Product
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000004"),
                    Name = "Майка женская Demix",
                    Cost = 1050.0M,
                    HasDiscount = false,
                    Discount = 0,
                    Description = "Майка Demix с необычной спинкой отлично подойдет тем, " +
              "кто увлекается йогой."
                },
                 new Product
                 {
                     Id = Guid.Parse("00000000-0000-0000-0000-000000000005"),
                     Name = "Майка женская GSD",
                     Cost = 599.0M,
                     HasDiscount = false,
                     Discount = 0,
                     Description = "Базовая майка GSD — идеальный выбор для лета в городе. Модель с лаконичным дизайном поможет создать практичный образ " +
              "в спортивном стиле."
                 },
                 new Product
                 {
                     Id = Guid.Parse("00000000-0000-0000-0000-000000000006"),
                     Name = "Шорты женские Northland",
                     Cost = 1000.0M,
                     HasDiscount = false,
                     Discount = 0,
                     Description = "Шорты Northland из вискозы подойдут и для прогулок по городским " +
              "улицам, и для захватывающих путешествий."
                 },
                 new Product
                 {
                     Id = Guid.Parse("00000000-0000-0000-0000-000000000007"),
                     Name = "Сандалии женские Free Life by Relaxshoe",
                     Cost = 7774.0M,
                     HasDiscount = false,
                     Discount = 0,
                     Description = "Сандалии Free Life by Relaxshoe изготовлены из " +
              "натуральной кожи, которая обеспечивает долгую службу и комфорт. " +
              "Анатомическая пробково-латексная основа обеспечивает идеальную амортизацию и распределение нагрузки на стопу."
                 },
                 new Product
                 {
                     Id = Guid.Parse("00000000-0000-0000-0000-000000000008"),
                     Name = "Топ бра женский спортивный с чашечками BARKA",
                     Cost = 2897.0M,
                     HasDiscount = false,
                     Discount = 0,
                     Description = "Спортивный топ-бра с чашечками из двойного " +
              "плотного материала премиального качества бифлекс. Состав: 82% нейлон, 18% спандекс. Подходит для тренировок " +
              "в зале и на свежем воздухе. Хорошо поддерживает грудь. Плотная эластичная ткань отводит лишнюю влагу и " +
              "быстро сохнет."
                 }
                );


            modelBuilder.Entity<Image>().HasData(
               new Image
               {
                   Id = Guid.Parse("00000000-0000-0000-0000-000000000011"),
                   ProductId= Guid.Parse("00000000-0000-0000-0000-000000000001"),
                   Url = "/img/Products/2026-12-06_02-03-01-cross.jpg",
                   SortOrder = 1
               },
               new Image
               {
                   Id = Guid.Parse("00000000-0000-0000-0000-000000000022"),
                   ProductId = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                   Url = "/img/Products/2026-12-06_02-03-01-vetr.jpg",
                   SortOrder = 1
               },
               new Image
               {
                   Id = Guid.Parse("00000000-0000-0000-0000-000000000033"),
                   ProductId = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                   Url = "/img/Products/2026-12-06_02-03-01-kedy.jpg",
                   SortOrder = 1
               },
               new Image
               {
                   Id = Guid.Parse("00000000-0000-0000-0000-000000000044"),
                   ProductId = Guid.Parse("00000000-0000-0000-0000-000000000004"),
                   Url = "/img/Products/2026-12-06_02-03-01-maika.jpg",
                   SortOrder = 1
               },
                new Image
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000055"),
                    ProductId = Guid.Parse("00000000-0000-0000-0000-000000000005"),
                    Url = "/img/Products/2026-12-06_02-03-01-Maika_1.jpg",
                    SortOrder = 1
                },
                new Image
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000066"),
                    ProductId = Guid.Parse("00000000-0000-0000-0000-000000000006"),
                    Url = "/img/Products/2026-12-06_02-03-01-short.jpg",
                    SortOrder = 1
                },
                new Image
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000077"),
                    ProductId = Guid.Parse("00000000-0000-0000-0000-000000000007"),
                    Url = "/img/Products/2026-12-06_02-03-01-sandaly.jpg",
                    SortOrder = 1
                },
                new Image
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000088"),
                    ProductId = Guid.Parse("00000000-0000-0000-0000-000000000008"),
                    Url = "/img/Products/2026-12-06_02-03-01-top.jpg",
                    SortOrder =1
                }
               );
        }
    }
}

