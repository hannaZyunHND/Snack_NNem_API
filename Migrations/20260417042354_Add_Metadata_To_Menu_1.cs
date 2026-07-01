using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Snack_NNem_BE.Migrations
{
    /// <inheritdoc />
    public partial class Add_Metadata_To_Menu_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "cfFoodMenuGalleryPositionInMenuPage",
                table: "FAB_FoodMenu",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cfFoodMenuGalleryPositionInMenuPage",
                table: "FAB_FoodMenu");
        }
    }
}
