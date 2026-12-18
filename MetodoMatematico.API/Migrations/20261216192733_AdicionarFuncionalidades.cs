using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace MetodoMatematico.API.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarFuncionalidades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Conteudos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Titulo = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Texto = table.Column<string>(type: "longtext", nullable: false),
                    Materia = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Assunto = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    DataPublicacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Publicado = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    MonitorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conteudos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conteudos_Monitores_MonitorId",
                        column: x => x.MonitorId,
                        principalTable: "Monitores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Duvidas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Pergunta = table.Column<string>(type: "longtext", nullable: false),
                    DataEnvio = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Respondida = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AlunoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Duvidas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Duvidas_Alunos_AlunoId",
                        column: x => x.AlunoId,
                        principalTable: "Alunos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ResultadosJogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Pontuacao = table.Column<int>(type: "int", nullable: false),
                    Acertos = table.Column<int>(type: "int", nullable: false),
                    Erros = table.Column<int>(type: "int", nullable: false),
                    Nivel = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    DataPartida = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    AlunoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultadosJogo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResultadosJogo_Alunos_AlunoId",
                        column: x => x.AlunoId,
                        principalTable: "Alunos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Simulados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Titulo = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Descricao = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    Materia = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    TempoMinutos = table.Column<int>(type: "int", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Publicado = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    MonitorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Simulados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Simulados_Monitores_MonitorId",
                        column: x => x.MonitorId,
                        principalTable: "Monitores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "VideoAulas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Titulo = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    UrlVideo = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    Materia = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Assunto = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    DataPublicacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Publicado = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    MonitorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoAulas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VideoAulas_Monitores_MonitorId",
                        column: x => x.MonitorId,
                        principalTable: "Monitores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RespostasDuvida",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Texto = table.Column<string>(type: "longtext", nullable: false),
                    DataResposta = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DuvidaId = table.Column<int>(type: "int", nullable: false),
                    MonitorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RespostasDuvida", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RespostasDuvida_Duvidas_DuvidaId",
                        column: x => x.DuvidaId,
                        principalTable: "Duvidas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RespostasDuvida_Monitores_MonitorId",
                        column: x => x.MonitorId,
                        principalTable: "Monitores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Questoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Enunciado = table.Column<string>(type: "longtext", nullable: false),
                    Dificuldade = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    SimuladoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questoes_Simulados_SimuladoId",
                        column: x => x.SimuladoId,
                        principalTable: "Simulados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TentativasSimulado",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Acertos = table.Column<int>(type: "int", nullable: false),
                    Erros = table.Column<int>(type: "int", nullable: false),
                    Pontuacao = table.Column<double>(type: "double", nullable: false),
                    DataRealizacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    TempoGastoSegundos = table.Column<int>(type: "int", nullable: false),
                    AlunoId = table.Column<int>(type: "int", nullable: false),
                    SimuladoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TentativasSimulado", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TentativasSimulado_Alunos_AlunoId",
                        column: x => x.AlunoId,
                        principalTable: "Alunos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TentativasSimulado_Simulados_SimuladoId",
                        column: x => x.SimuladoId,
                        principalTable: "Simulados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Alternativas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Texto = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    Correta = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    QuestaoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alternativas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Alternativas_Questoes_QuestaoId",
                        column: x => x.QuestaoId,
                        principalTable: "Questoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Alternativas_QuestaoId",
                table: "Alternativas",
                column: "QuestaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Conteudos_MonitorId",
                table: "Conteudos",
                column: "MonitorId");

            migrationBuilder.CreateIndex(
                name: "IX_Duvidas_AlunoId",
                table: "Duvidas",
                column: "AlunoId");

            migrationBuilder.CreateIndex(
                name: "IX_Questoes_SimuladoId",
                table: "Questoes",
                column: "SimuladoId");

            migrationBuilder.CreateIndex(
                name: "IX_RespostasDuvida_DuvidaId",
                table: "RespostasDuvida",
                column: "DuvidaId");

            migrationBuilder.CreateIndex(
                name: "IX_RespostasDuvida_MonitorId",
                table: "RespostasDuvida",
                column: "MonitorId");

            migrationBuilder.CreateIndex(
                name: "IX_ResultadosJogo_AlunoId",
                table: "ResultadosJogo",
                column: "AlunoId");

            migrationBuilder.CreateIndex(
                name: "IX_Simulados_MonitorId",
                table: "Simulados",
                column: "MonitorId");

            migrationBuilder.CreateIndex(
                name: "IX_TentativasSimulado_AlunoId",
                table: "TentativasSimulado",
                column: "AlunoId");

            migrationBuilder.CreateIndex(
                name: "IX_TentativasSimulado_SimuladoId",
                table: "TentativasSimulado",
                column: "SimuladoId");

            migrationBuilder.CreateIndex(
                name: "IX_VideoAulas_MonitorId",
                table: "VideoAulas",
                column: "MonitorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alternativas");

            migrationBuilder.DropTable(
                name: "Conteudos");

            migrationBuilder.DropTable(
                name: "RespostasDuvida");

            migrationBuilder.DropTable(
                name: "ResultadosJogo");

            migrationBuilder.DropTable(
                name: "TentativasSimulado");

            migrationBuilder.DropTable(
                name: "VideoAulas");

            migrationBuilder.DropTable(
                name: "Questoes");

            migrationBuilder.DropTable(
                name: "Duvidas");

            migrationBuilder.DropTable(
                name: "Simulados");
        }
    }
}
