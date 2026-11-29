using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MerchShopP42.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
     table: "Products",
     columns: new[] { "Name", "Price", "IsAvailable" },
     values: new object[,]
     {
        { "Футболка Basic Black", 599.00m, true },
        { "Футболка Basic White", 599.00m, true },
        { "Футболка Oversize", 799.00m, true },
        { "Худі Classic Black", 1499.00m, true },
        { "Худі Classic Gray", 1499.00m, true },
        { "Худі Oversize", 1799.00m, true },
        { "Набір наліпок (5 шт.)", 149.00m, true },
        { "Наліпка Logo", 49.00m, true },
        { "Наліпка Gaming", 49.00m, true },
        { "Килимок для миші Standard", 299.00m, true },
        { "Килимок для миші XL", 499.00m, true },
        { "Килимок для миші RGB", 899.00m, true }
     });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
