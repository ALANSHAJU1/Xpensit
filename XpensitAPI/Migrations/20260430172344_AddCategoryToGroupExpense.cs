using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace XpensitAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryToGroupExpense : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "GroupExpenses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "GroupExpenses");
        }
    }
}
