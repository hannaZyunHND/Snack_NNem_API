using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Snack_NNem_BE.Migrations
{
    /// <inheritdoc />
    public partial class Change_CONF_Gallery_Spell : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "pathGalerryArray",
                table: "CONF_WebsiteConfig_Translator",
                newName: "pathGalleryArray");

            migrationBuilder.RenameColumn(
                name: "pathGalerryArray",
                table: "CONF_WebsiteConfig",
                newName: "pathGalleryArray");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "pathGalleryArray",
                table: "CONF_WebsiteConfig_Translator",
                newName: "pathGalerryArray");

            migrationBuilder.RenameColumn(
                name: "pathGalleryArray",
                table: "CONF_WebsiteConfig",
                newName: "pathGalerryArray");
        }
    }
}
