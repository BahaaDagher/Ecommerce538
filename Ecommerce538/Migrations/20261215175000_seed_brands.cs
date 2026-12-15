using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce538.Migrations;

/// <inheritdoc />
public partial class _20261215175000_seed_brands : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("insert into Brands (Name, Description, Status) values ('Apple', 'Phasellus sit amet erat. Nulla tempus. Vivamus in felis eu sapien cursus vestibulum.', 1);insert into Brands (Name, Description, Status) values ('Dell', 'Cras non velit nec nisi vulputate nonummy. Maecenas tincidunt lacus at vel.', 1);insert into Brands (Name, Description, Status) values ('Hp', 'Maecenas tristique, est et tempus semper, est quam pharetra magna, ac consequat.', 1);insert into Brands (Name, Description, Status) values ('Oppo', 'Duis bibendum. Morbi non quam nec dui luctus rutrum. Nulla tellus.', 0);insert into Brands (Name, Description, Status) values ('Lenove', 'Quisque porta volutpat erat. Quisque erat eros, viverra eget, congue eget, semper rutrum, nulla. Nunc purus.', 0);");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("delete from Brands");
    }
}
