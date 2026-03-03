using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainArch.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Sku = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PictureUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedAt", "IsActive", "Name", "PictureUrl", "Price", "Quantity", "Sku", "UpdatedAt" },
                values: new object[] { new Guid("19161969-b0c1-4867-8854-b5a65de211f7"), new DateTime(2026, 3, 3, 16, 16, 42, 594, DateTimeKind.Local).AddTicks(7406), true, "Product 1", "https://files.magic-eg.net/file?path=%2Fhome%2Fapiuser%2Fapps%2FKing-Story%2FStories%2FBoys%2FName-and-the-Moon-Kings%2FHead_swap%2Fcropped_0110b135a6c647809be4572eaf79bd9e_character%2Fslide_01_try1.jpg", 100m, 1, "sku-1", null });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Sku",
                table: "Products",
                column: "Sku",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
