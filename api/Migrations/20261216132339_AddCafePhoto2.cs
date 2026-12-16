using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class AddCafePhoto2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShopVibes_Vibes_VibeId",
                table: "ShopVibes");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddForeignKey(
                name: "FK_ShopVibes_Vibes_VibeId",
                table: "ShopVibes",
                column: "VibeId",
                principalTable: "Vibes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
