using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoworkingBooking.Api.Migrations;

/// <inheritdoc />
public partial class _20270102182008_AddBookingTotalPrice : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "TotalPrice",
            table: "Bookings",
            type: "TEXT",
            nullable: false,
            defaultValue: 0m);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "TotalPrice",
            table: "Bookings");
    }
}
