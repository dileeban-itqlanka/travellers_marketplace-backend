using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITQLankaAPI.Migrations
{
    /// <inheritdoc />
    public partial class BookingTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "BookingTime",
                table: "Bookings",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookingTime",
                table: "Bookings");
        }
    }
}
