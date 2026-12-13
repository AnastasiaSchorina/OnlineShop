using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShop.DB.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class Add1NewProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CompareId", "Cost", "Description", "Discount", "FavoriteId", "HasDiscount", "Name", "PhotoProduct" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000001"), null, 999.0m, "Мужские кеды из экокожи и текстиля. Дышащие для лета. Модель идет строго в размер. Колодка стандартной полноты G(7) — подойдет большинству мужчин. Прочная шнуровка обеспечивает надежную фиксацию и комфорт для любого подъема стопы. Усиленный задник надежно фиксирует голеностоп.", 0, null, false, "Кеды basvello", "/img/Product/1/cross.jpg" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"));
        }
    }
}
