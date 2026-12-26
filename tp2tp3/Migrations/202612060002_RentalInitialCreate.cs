using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using CinemaApp.Data;
using Pomelo.EntityFrameworkCore.MySql.Metadata;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace CinemaApp.Migrations;

[DbContext(typeof(RentalDbContext))]
[Migration("202612060002_RentalInitialCreate")]
public partial class RentalInitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable("MembershipTypes", table => new {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
            Name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
            DiscountPercent = table.Column<int>(type: "int", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_MembershipTypes", x => x.Id)).Annotation("MySql:CharSet", "utf8mb4");
        migrationBuilder.CreateTable("Customers", table => new {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
            Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
            Email = table.Column<string>(type: "longtext", nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
            MembershipTypeId = table.Column<int>(type: "int", nullable: false)
        }, constraints: table => {
            table.PrimaryKey("PK_Customers", x => x.Id);
            table.ForeignKey("FK_Customers_MembershipTypes_MembershipTypeId", x => x.MembershipTypeId, "MembershipTypes", "Id", onDelete: ReferentialAction.Restrict);
        }).Annotation("MySql:CharSet", "utf8mb4");
        migrationBuilder.CreateTable("Rentals", table => new {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
            MovieId = table.Column<int>(type: "int", nullable: false),
            CustomerId = table.Column<int>(type: "int", nullable: false),
            RentedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
        }, constraints: table => {
            table.PrimaryKey("PK_Rentals", x => x.Id);
            table.ForeignKey("FK_Rentals_Customers_CustomerId", x => x.CustomerId, "Customers", "Id", onDelete: ReferentialAction.Cascade);
        }).Annotation("MySql:CharSet", "utf8mb4");
        migrationBuilder.CreateIndex("IX_Customers_MembershipTypeId", "Customers", "MembershipTypeId");
        migrationBuilder.CreateIndex("IX_Rentals_CustomerId", "Rentals", "CustomerId");
        migrationBuilder.InsertData("MembershipTypes", new[] { "Id", "Name", "DiscountPercent" }, new object[,] {
            { 1, "Standard", 0 }, { 2, "Premium", 10 }, { 3, "Gold", 20 }
        });
        migrationBuilder.InsertData("Customers", new[] { "Id", "Name", "Email", "MembershipTypeId" }, new object[,] {
            { 1, "Amal Ben Salah", "amal@example.com", 2 }, { 2, "Youssef Trabelsi", "youssef@example.com", 1 }
        });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Rentals");
        migrationBuilder.DropTable("Customers");
        migrationBuilder.DropTable("MembershipTypes");
    }
}
