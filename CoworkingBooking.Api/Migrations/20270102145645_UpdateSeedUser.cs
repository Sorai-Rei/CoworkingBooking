using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoworkingBooking.Api.Migrations;

/// <inheritdoc />
public partial class _20270102145645_UpdateSeedUser : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Users",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "Email", "Name" },
            values: new object[] { "jankowalski@gmail.com", "Jan Kowalski" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Users",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "Email", "Name" },
            values: new object[] { "bro@gmail.com", "Bro" });
    }
}
