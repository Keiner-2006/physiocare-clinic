using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FisioTrackWeb.Migrations
{
    /// <inheritdoc />
    public partial class NuevaTablaTerapiaEspecialidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TerapiaEspecialidad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoTerapiaId = table.Column<int>(type: "int", nullable: false),
                    EspecialidadId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TerapiaEspecialidad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TerapiaEspecialidad_Especialidades_EspecialidadId",
                        column: x => x.EspecialidadId,
                        principalTable: "Especialidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TerapiaEspecialidad_TiposTerapia_TipoTerapiaId",
                        column: x => x.TipoTerapiaId,
                        principalTable: "TiposTerapia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TerapiaEspecialidad_EspecialidadId",
                table: "TerapiaEspecialidad",
                column: "EspecialidadId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapiaEspecialidad_TipoTerapiaId",
                table: "TerapiaEspecialidad",
                column: "TipoTerapiaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TerapiaEspecialidad");
        }
    }
}
