using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FisioTrackWeb.Migrations
{
    /// <inheritdoc />
    public partial class InclusionTipoDeSangre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HistorialesEstaticosPacientes_TiposDeSangre_TipoDeSangreId",
                table: "HistorialesEstaticosPacientes");

            migrationBuilder.DropIndex(
                name: "IX_HistorialesEstaticosPacientes_TipoDeSangreId",
                table: "HistorialesEstaticosPacientes");

            migrationBuilder.DropColumn(
                name: "TipoDeSangreId",
                table: "HistorialesEstaticosPacientes");

            migrationBuilder.AddColumn<int>(
                name: "TipoDeSangreId",
                table: "Persona",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Persona_TipoDeSangreId",
                table: "Persona",
                column: "TipoDeSangreId");

            migrationBuilder.AddForeignKey(
                name: "FK_Persona_TiposDeSangre_TipoDeSangreId",
                table: "Persona",
                column: "TipoDeSangreId",
                principalTable: "TiposDeSangre",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Persona_TiposDeSangre_TipoDeSangreId",
                table: "Persona");

            migrationBuilder.DropIndex(
                name: "IX_Persona_TipoDeSangreId",
                table: "Persona");

            migrationBuilder.DropColumn(
                name: "TipoDeSangreId",
                table: "Persona");

            migrationBuilder.AddColumn<int>(
                name: "TipoDeSangreId",
                table: "HistorialesEstaticosPacientes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_HistorialesEstaticosPacientes_TipoDeSangreId",
                table: "HistorialesEstaticosPacientes",
                column: "TipoDeSangreId");

            migrationBuilder.AddForeignKey(
                name: "FK_HistorialesEstaticosPacientes_TiposDeSangre_TipoDeSangreId",
                table: "HistorialesEstaticosPacientes",
                column: "TipoDeSangreId",
                principalTable: "TiposDeSangre",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
