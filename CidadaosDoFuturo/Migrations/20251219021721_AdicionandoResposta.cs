using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CidadaosDoFuturo.Migrations
{
    /// <inheritdoc />
    public partial class AdicionandoResposta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NomeRespondente",
                table: "Solicitacoes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Resposta",
                table: "Solicitacoes",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NomeRespondente",
                table: "Solicitacoes");

            migrationBuilder.DropColumn(
                name: "Resposta",
                table: "Solicitacoes");
        }
    }
}
