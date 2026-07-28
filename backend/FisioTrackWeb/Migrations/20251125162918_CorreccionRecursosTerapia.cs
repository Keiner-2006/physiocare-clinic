using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FisioTrackWeb.Migrations
{
    /// <inheritdoc />
    public partial class CorreccionRecursosTerapia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "imageUrl",
                table: "RecursosTerapia",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "imageUrl",
                table: "RecursosTerapia");
        }
    }
}
