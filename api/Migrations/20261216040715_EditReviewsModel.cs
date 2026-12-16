using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class EditReviewsModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DrinkReviews_Users_UserId1",
                table: "DrinkReviews");

            migrationBuilder.DropForeignKey(
                name: "FK_ShopReviews_Users_UserId1",
                table: "ShopReviews");

            migrationBuilder.DropIndex(
                name: "IX_ShopReviews_UserId1",
                table: "ShopReviews");

            migrationBuilder.DropIndex(
                name: "IX_DrinkReviews_UserId1",
                table: "DrinkReviews");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "ShopReviews");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "DrinkReviews");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "ShopReviews",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "DrinkReviews",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShopReviews_UserId",
                table: "ShopReviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DrinkReviews_UserId",
                table: "DrinkReviews",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DrinkReviews_Users_UserId",
                table: "DrinkReviews",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ShopReviews_Users_UserId",
                table: "ShopReviews",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DrinkReviews_Users_UserId",
                table: "DrinkReviews");

            migrationBuilder.DropForeignKey(
                name: "FK_ShopReviews_Users_UserId",
                table: "ShopReviews");

            migrationBuilder.DropIndex(
                name: "IX_ShopReviews_UserId",
                table: "ShopReviews");

            migrationBuilder.DropIndex(
                name: "IX_DrinkReviews_UserId",
                table: "DrinkReviews");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "ShopReviews",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                table: "ShopReviews",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "DrinkReviews",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                table: "DrinkReviews",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShopReviews_UserId1",
                table: "ShopReviews",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_DrinkReviews_UserId1",
                table: "DrinkReviews",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_DrinkReviews_Users_UserId1",
                table: "DrinkReviews",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ShopReviews_Users_UserId1",
                table: "ShopReviews",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
