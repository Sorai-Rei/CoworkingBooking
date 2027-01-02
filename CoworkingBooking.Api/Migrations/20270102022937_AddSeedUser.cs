using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoworkingBooking.Api.Migrations;

/// <inheritdoc />
public partial class _20270102022937_AddSeedUser : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Users",
            columns: new[] { "Id", "Email", "Name" },
            values: new object[] { 1, "bro@gmail.com", "Bro" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Users",
            keyColumn: "Id",
            keyValue: 1);
    }
}
