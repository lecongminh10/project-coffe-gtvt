using BaiTapLon.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BaiTapLon.Migrations;

[DbContext(typeof(CoffeeShopDbContext))]
[Migration("20261208000000_FixProductImagePaths")]
public partial class FixProductImagePaths : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE `Products` SET `ImageUrl` = REPLACE(`ImageUrl`, '.jpg', '.svg') WHERE `ImageUrl` LIKE '/images/products/%.jpg'");
        migrationBuilder.Sql("UPDATE `News` SET `ImageUrl` = REPLACE(`ImageUrl`, '.jpg', '.svg') WHERE `ImageUrl` LIKE '/images/products/%.jpg'");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE `Products` SET `ImageUrl` = REPLACE(`ImageUrl`, '.svg', '.jpg') WHERE `ImageUrl` LIKE '/images/products/%.svg'");
        migrationBuilder.Sql("UPDATE `News` SET `ImageUrl` = REPLACE(`ImageUrl`, '.svg', '.jpg') WHERE `ImageUrl` LIKE '/images/products/%.svg'");
    }
}
