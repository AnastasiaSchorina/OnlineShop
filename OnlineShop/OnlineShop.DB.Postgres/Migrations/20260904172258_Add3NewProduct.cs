using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineShop.DB.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class Add3NewProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CompareId", "Cost", "Description", "Discount", "FavoriteId", "HasDiscount", "Name", "PhotoProduct" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000002"), null, 3850.0m, "Удобная и функциональная куртка софтшелл от Outventure — отличное дополнение вашей походной экипировки. Подходит для температуры до +5 °С. Важно: восприятие температуры индивидуально и зависит от активности и погодных условий.", 0, null, false, "Куртка софтшелл мембранная женская Outventure", "/img/Product/2/vetr.jpg" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), null, 5250.0m, "Вдохновленные уличным стилем кеды PUMA Carina — идеальный выбор на каждый день. Многослойный верх, напоминающий архивные баскетбольные модели, позволяет интересно комбинировать цвета, что привнесет разнообразие в твой гардероб.", 0, null, false, "Кеды женские PUMA Carina 3.0", "/img/Product/3/kedy.jpg" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), null, 1050.0m, "Майка Demix с необычной спинкой отлично подойдет тем, кто увлекается йогой.", 0, null, false, "Майка женская Demix", "/img/Product/4/maika.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000004"));
        }
    }
}
