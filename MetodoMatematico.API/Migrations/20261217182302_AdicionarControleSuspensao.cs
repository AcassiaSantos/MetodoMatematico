using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MetodoMatematico.API.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarControleSuspensao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Monitores",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAlteracaoStatus",
                table: "Monitores",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoSuspensao",
                table: "Monitores",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Alunos",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAlteracaoStatus",
                table: "Alunos",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoSuspensao",
                table: "Alunos",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Monitores");

            migrationBuilder.DropColumn(
                name: "DataAlteracaoStatus",
                table: "Monitores");

            migrationBuilder.DropColumn(
                name: "MotivoSuspensao",
                table: "Monitores");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Alunos");

            migrationBuilder.DropColumn(
                name: "DataAlteracaoStatus",
                table: "Alunos");

            migrationBuilder.DropColumn(
                name: "MotivoSuspensao",
                table: "Alunos");
        }
    }
}
