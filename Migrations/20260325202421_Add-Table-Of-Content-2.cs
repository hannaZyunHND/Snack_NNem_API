using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Snack_NNem_BE.Migrations
{
    /// <inheritdoc />
    public partial class AddTableOfContent2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TableOfContent",
                table: "CATE_ProductCategory_Translator",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TableOfContent",
                table: "CATE_PostCategory_Translator",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TableOfContent",
                table: "CATE_ProductCategory_Translator");

            migrationBuilder.DropColumn(
                name: "TableOfContent",
                table: "CATE_PostCategory_Translator");
        }
    }
}
