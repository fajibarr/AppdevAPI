using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class modelUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Branch",
                table: "CoffeeShops",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<TimeOnly>(
                name: "ClosingHour",
                table: "CoffeeShops",
                type: "TEXT",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));

            migrationBuilder.AddColumn<decimal>(
                name: "DistanceKm",
                table: "CoffeeShops",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "CoffeeShops",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Quotes",
                table: "CoffeeShops",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReviewCount",
                table: "CoffeeShops",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Branch",
                table: "CoffeeShops");

            migrationBuilder.DropColumn(
                name: "ClosingHour",
                table: "CoffeeShops");

            migrationBuilder.DropColumn(
                name: "DistanceKm",
                table: "CoffeeShops");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "CoffeeShops");

            migrationBuilder.DropColumn(
                name: "Quotes",
                table: "CoffeeShops");

            migrationBuilder.DropColumn(
                name: "ReviewCount",
                table: "CoffeeShops");
        }
    }
}
