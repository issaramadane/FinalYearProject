using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalYearProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentToBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CardBrand",
                table: "ExhibitionBoothBookings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CardLast4",
                table: "ExhibitionBoothBookings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaidAt",
                table: "ExhibitionBoothBookings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentStatus",
                table: "ExhibitionBoothBookings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CardBrand",
                table: "ExhibitionBoothBookings");

            migrationBuilder.DropColumn(
                name: "CardLast4",
                table: "ExhibitionBoothBookings");

            migrationBuilder.DropColumn(
                name: "PaidAt",
                table: "ExhibitionBoothBookings");

            migrationBuilder.DropColumn(
                name: "PaymentStatus",
                table: "ExhibitionBoothBookings");
        }
    }
}
