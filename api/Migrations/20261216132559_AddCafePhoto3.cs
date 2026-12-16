using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class AddCafePhoto3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShopVibes_Vibe_VibeId",
                table: "ShopVibes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Vibe",
                table: "Vibe");

            migrationBuilder.RenameTable(
                name: "Vibe",
                newName: "Vibes");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Vibes",
                table: "Vibes",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "CafePhoto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Url = table.Column<string>(type: "TEXT", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    CoffeeShopId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafePhoto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CafePhoto_CoffeeShops_CoffeeShopId",
                        column: x => x.CoffeeShopId,
                        principalTable: "CoffeeShops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CafePhoto_CoffeeShopId",
                table: "CafePhoto",
                column: "CoffeeShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_ShopVibes_Vibes_VibeId",
                table: "ShopVibes",
                column: "VibeId",
                principalTable: "Vibes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShopVibes_Vibes_VibeId",
                table: "ShopVibes");

            migrationBuilder.DropTable(
                name: "CafePhoto");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Vibes",
                table: "Vibes");

            migrationBuilder.RenameTable(
                name: "Vibes",
                newName: "Vibe");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Vibe",
                table: "Vibe",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ShopVibes_Vibe_VibeId",
                table: "ShopVibes",
                column: "VibeId",
                principalTable: "Vibe",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
