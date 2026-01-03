using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CentroEstetico.Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class AjustesModelo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmpleadoId",
                table: "Citas",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "Citas",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_EmpleadoId",
                table: "Citas",
                column: "EmpleadoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Citas_Empleados_EmpleadoId",
                table: "Citas",
                column: "EmpleadoId",
                principalTable: "Empleados",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Citas_Empleados_EmpleadoId",
                table: "Citas");

            migrationBuilder.DropIndex(
                name: "IX_Citas_EmpleadoId",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "EmpleadoId",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Citas");
        }
    }
}
