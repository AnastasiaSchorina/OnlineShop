using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineShop.DB.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddFourNewProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Cost", "Description", "Discount", "HasDiscount", "Name", "PhotoProduct" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000005"), 599.0m, "Базовая майка GSD — идеальный выбор для лета в городе. Модель с лаконичным дизайном поможет создать практичный образ в спортивном стиле.", 0, false, "Майка женская GSD", "/img/Product/5/Maika.jpg" },
                    { new Guid("00000000-0000-0000-0000-000000000006"), 1000.0m, "Шорты Northland из вискозы подойдут и для прогулок по городским улицам, и для захватывающих путешествий.", 0, false, "Шорты женские Northland", "/img/Product/6/short.jpg" },
                    { new Guid("00000000-0000-0000-0000-000000000007"), 7774.0m, "Сандалии Free Life by Relaxshoe изготовлены из натуральной кожи, которая обеспечивает долгую службу и комфорт. Анатомическая пробково-латексная основа обеспечивает идеальную амортизацию и распределение нагрузки на стопу.", 0, false, "Сандалии женские Free Life by Relaxshoe", "/img/Product/7/sandaly.jpg" },
                    { new Guid("00000000-0000-0000-0000-000000000008"), 2897.0m, "Спортивный топ-бра с чашечками из двойного плотного материала премиального качества бифлекс. Состав: 82% нейлон, 18% спандекс. Подходит для тренировок в зале и на свежем воздухе. Хорошо поддерживает грудь. Плотная эластичная ткань отводит лишнюю влагу и быстро сохнет.", 0, false, "Топ бра женский спортивный с чашечками BARKA", "/img/Product/8/top.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000008"));
        }
    }
}
