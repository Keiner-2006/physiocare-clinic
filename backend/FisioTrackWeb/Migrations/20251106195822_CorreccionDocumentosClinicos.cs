using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FisioTrackWeb.Migrations
{
    /// <inheritdoc />
    public partial class CorreccionDocumentosClinicos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentosClinicosPacientes_TipoDocumentoPersonas_TipoDocumentoPersonaId",
                table: "DocumentosClinicosPacientes");

            migrationBuilder.DropColumn(
                name: "NumeroDocumento",
                table: "DocumentosClinicosPacientes");

            migrationBuilder.RenameColumn(
                name: "TipoDocumentoPersonaId",
                table: "DocumentosClinicosPacientes",
                newName: "TipoDocumentoClinico");

            migrationBuilder.RenameIndex(
                name: "IX_DocumentosClinicosPacientes_TipoDocumentoPersonaId",
                table: "DocumentosClinicosPacientes",
                newName: "IX_DocumentosClinicosPacientes_TipoDocumentoClinico");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentosClinicosPacientes_TiposDocumentosClinicos_TipoDocumentoClinico",
                table: "DocumentosClinicosPacientes",
                column: "TipoDocumentoClinico",
                principalTable: "TiposDocumentosClinicos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentosClinicosPacientes_TiposDocumentosClinicos_TipoDocumentoClinico",
                table: "DocumentosClinicosPacientes");

            migrationBuilder.RenameColumn(
                name: "TipoDocumentoClinico",
                table: "DocumentosClinicosPacientes",
                newName: "TipoDocumentoPersonaId");

            migrationBuilder.RenameIndex(
                name: "IX_DocumentosClinicosPacientes_TipoDocumentoClinico",
                table: "DocumentosClinicosPacientes",
                newName: "IX_DocumentosClinicosPacientes_TipoDocumentoPersonaId");

            migrationBuilder.AddColumn<string>(
                name: "NumeroDocumento",
                table: "DocumentosClinicosPacientes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentosClinicosPacientes_TipoDocumentoPersonas_TipoDocumentoPersonaId",
                table: "DocumentosClinicosPacientes",
                column: "TipoDocumentoPersonaId",
                principalTable: "TipoDocumentoPersonas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
