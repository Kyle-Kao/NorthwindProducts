using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NorthwindProducts.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    QuantityPerUnit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UnitsInStock = table.Column<int>(type: "int", nullable: false),
                    Discontinued = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Beverages", "Soft drinks, coffees, teas, beers, and ales" },
                    { 2, "Condiments", "Sweet and savory sauces, relishes, spreads, and seasonings" },
                    { 3, "Confections", "Desserts, candies, and sweet breads" },
                    { 4, "Dairy Products", "Cheeses" },
                    { 5, "Grains/Cereals", "Breads, crackers, pasta, and cereal" },
                    { 6, "Meat/Poultry", "Prepared meats" },
                    { 7, "Produce", "Dried fruit and bean curd" },
                    { 8, "Seafood", "Seaweed and fish" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CategoryId", "Discontinued", "ProductName", "QuantityPerUnit", "UnitPrice", "UnitsInStock" },
                values: new object[,]
                {
                    { 1, 1, false, "Chai", "10 boxes x 20 bags", 18m, 39 },
                    { 2, 1, false, "Chang", "24 - 12 oz bottles", 19m, 17 },
                    { 3, 2, false, "Aniseed Syrup", "12 - 550 ml bottles", 10m, 13 },
                    { 4, 2, false, "Chef Anton's Cajun Seasoning", "48 - 6 oz jars", 22m, 53 },
                    { 5, 2, true, "Chef Anton's Gumbo Mix", "36 boxes", 21.35m, 0 },
                    { 6, 2, false, "Grandma's Boysenberry Spread", "12 - 8 oz jars", 25m, 120 },
                    { 7, 7, false, "Uncle Bob's Organic Dried Pears", "12 - 1 lb pkgs.", 30m, 15 },
                    { 8, 2, false, "Northwoods Cranberry Sauce", "12 - 12 oz jars", 40m, 6 },
                    { 9, 6, true, "Mishi Kobe Niku", "18 - 500 g pkgs.", 97m, 29 },
                    { 10, 8, false, "Ikura", "12 - 200 ml jars", 31m, 31 },
                    { 11, 4, false, "Queso Cabrales", "1 kg pkg.", 21m, 22 },
                    { 12, 4, false, "Queso Manchego La Pastora", "10 - 500 g pkgs.", 38m, 86 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
