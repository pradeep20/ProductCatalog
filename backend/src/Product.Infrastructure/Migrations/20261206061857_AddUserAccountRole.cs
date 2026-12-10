using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Product.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261206061857_AddUserAccountRole : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Role",
            table: "UserAccounts",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: false,
            defaultValue: "User");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Role",
            table: "UserAccounts");
    }
}
