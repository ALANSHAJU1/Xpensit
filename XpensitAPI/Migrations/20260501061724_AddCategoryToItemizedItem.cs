using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace XpensitAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryToItemizedItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "ItemizedItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "ItemizedItems");
        }
    }
}
