using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class AddCafePhoto5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CafePhoto_CoffeeShops_CoffeeShopId",
                table: "CafePhoto");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CafePhoto",
                table: "CafePhoto");

            migrationBuilder.RenameTable(
                name: "CafePhoto",
                newName: "CafePhotos");

            migrationBuilder.RenameIndex(
                name: "IX_CafePhoto_CoffeeShopId",
                table: "CafePhotos",
                newName: "IX_CafePhotos_CoffeeShopId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CafePhotos",
                table: "CafePhotos",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CafePhotos_CoffeeShops_CoffeeShopId",
                table: "CafePhotos",
                column: "CoffeeShopId",
                principalTable: "CoffeeShops",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CafePhotos_CoffeeShops_CoffeeShopId",
                table: "CafePhotos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CafePhotos",
                table: "CafePhotos");

            migrationBuilder.RenameTable(
                name: "CafePhotos",
                newName: "CafePhoto");

            migrationBuilder.RenameIndex(
                name: "IX_CafePhotos_CoffeeShopId",
                table: "CafePhoto",
                newName: "IX_CafePhoto_CoffeeShopId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CafePhoto",
                table: "CafePhoto",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CafePhoto_CoffeeShops_CoffeeShopId",
                table: "CafePhoto",
                column: "CoffeeShopId",
                principalTable: "CoffeeShops",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
