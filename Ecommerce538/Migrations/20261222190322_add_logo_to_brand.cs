using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce538.Migrations;

/// <inheritdoc />
public partial class _20261222190322_add_logo_to_brand : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Logo",
            table: "Brands",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Logo",
            table: "Brands");
    }
}
