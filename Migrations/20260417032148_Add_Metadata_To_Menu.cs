using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Snack_NNem_BE.Migrations
{
    /// <inheritdoc />
    public partial class Add_Metadata_To_Menu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "cfFoodMenuGroup",
                table: "FAB_FoodMenu",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cfFoodMenuPosition",
                table: "FAB_FoodMenu",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cfFoodMenuGroup",
                table: "FAB_FoodMenu");

            migrationBuilder.DropColumn(
                name: "cfFoodMenuPosition",
                table: "FAB_FoodMenu");
        }
    }
}
