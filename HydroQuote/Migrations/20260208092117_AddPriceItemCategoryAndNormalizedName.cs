using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HydroQuote.Migrations
{
    /// <inheritdoc />
    public partial class AddPriceItemCategoryAndNormalizedName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "PriceItems",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NormalizedName",
                table: "PriceItems",
                type: "TEXT",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_PriceItems_Type_NormalizedName",
                table: "PriceItems",
                columns: new[] { "Type", "NormalizedName" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PriceItems_Type_NormalizedName",
                table: "PriceItems");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "PriceItems");

            migrationBuilder.DropColumn(
                name: "NormalizedName",
                table: "PriceItems");
        }
    }
}
