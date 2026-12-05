using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaBancarioApi.Migrations
{
    /// <inheritdoc />
    public partial class RelacionamentoContaUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GerenteId",
                table: "Contas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Liga as contas que já existiam ao administrador, para a chave estrangeira abaixo não falhar.
            migrationBuilder.Sql("UPDATE Contas SET GerenteId = (SELECT MIN(Id) FROM Usuarios WHERE Perfil = 'Administrador') WHERE GerenteId = 0;");

            migrationBuilder.CreateIndex(
                name: "IX_Contas_GerenteId",
                table: "Contas",
                column: "GerenteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contas_Usuarios_GerenteId",
                table: "Contas",
                column: "GerenteId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contas_Usuarios_GerenteId",
                table: "Contas");

            migrationBuilder.DropIndex(
                name: "IX_Contas_GerenteId",
                table: "Contas");

            migrationBuilder.DropColumn(
                name: "GerenteId",
                table: "Contas");
        }
    }
}
