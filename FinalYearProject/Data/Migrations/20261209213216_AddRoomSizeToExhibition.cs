using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalYearProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRoomSizeToExhibition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "RoomHeight",
                table: "Exhibitions",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "RoomLength",
                table: "Exhibitions",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "RoomWidth",
                table: "Exhibitions",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RoomHeight",
                table: "Exhibitions");

            migrationBuilder.DropColumn(
                name: "RoomLength",
                table: "Exhibitions");

            migrationBuilder.DropColumn(
                name: "RoomWidth",
                table: "Exhibitions");
        }
    }
}
