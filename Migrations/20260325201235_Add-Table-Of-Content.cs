using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Snack_NNem_BE.Migrations
{
    /// <inheritdoc />
    public partial class AddTableOfContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TableOfContent",
                table: "PRO_Product_Translator",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TableOfContent",
                table: "POST_Post_Translator",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TableOfContent",
                table: "PRO_Product_Translator");

            migrationBuilder.DropColumn(
                name: "TableOfContent",
                table: "POST_Post_Translator");
        }
    }
}
