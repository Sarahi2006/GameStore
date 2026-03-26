using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Appweb2.Migrations
{
    /// <inheritdoc />
    public partial class ImagenJuego2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagenUrl",
                table: "VideoJuegos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagenUrl",
                table: "VideoJuegos");
        }
    }
}
