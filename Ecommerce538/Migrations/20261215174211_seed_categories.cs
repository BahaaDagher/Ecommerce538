using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce538.Migrations;

/// <inheritdoc />
public partial class _20261215174211_seed_categories : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("insert into Categories (Name, Description, Status) values ('Mobiles', 'Curabitur in libero ut massa volutpat convallis. Morbi odio odio, elementum eu, interdum eu,.', 1);insert into Categories (Name, Description, Status) values ('Laptops', 'Pellentesque at nulla. Suspendisse potenti. Cras in purus eu magna vulputate luctus.', 0);insert into Categories (Name, Description, Status) values ('Taplets', 'Maecenas tristique, est et tempus semper, est quam pharetra magna, ac consequat metus sapien ut nunc..', 0);insert into Categories (Name, Description, Status) values ('Cameras', 'Quisque porta volutpat erat. Quisque erat eros, viverra eget, congue eget, semper rutrum, nulla. Nunc purus.', 1);insert into Categories (Name, Description, Status) values ('Accessories', 'Phasellus in felis. Donec semper sapien a libero. Nam dui.', 0);");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("delete from Categories");
    }
}
