using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicaVida.Web.Migrations
{
    /// <inheritdoc />
    public partial class DadosDemonstracao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Pacientes",
                columns: new[] { "Id", "Cpf", "DataNascimento", "Email", "Nome", "Telefone" },
                values: new object[,]
                {
                    { 1, "900.000.001-75", new DateTime(1991, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "marina.oliveira@example.test", "Marina Oliveira", "(11) 90000-0001" },
                    { 2, "900.000.002-56", new DateTime(1984, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "rafael.santos@example.test", "Rafael Santos", "(11) 90000-0002" },
                    { 3, "900.000.003-37", new DateTime(2014, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "bianca.almeida@example.test", "Bianca Almeida", "(11) 90000-0003" },
                    { 4, "900.000.004-18", new DateTime(1978, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "lucas.ferreira@example.test", "Lucas Ferreira", "(11) 90000-0004" },
                    { 5, "900.000.005-07", new DateTime(1997, 6, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "camila.costa@example.test", "Camila Costa", "(11) 90000-0005" }
                });

            migrationBuilder.InsertData(
                table: "Consultas",
                columns: new[] { "Id", "Data", "Horario", "MedicoId", "Observacoes", "PacienteId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 9, 0, 0, 0), 1, "Avaliação clínica anual", 1 },
                    { 2, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 10, 30, 0, 0), 2, "Acompanhamento cardiológico", 2 },
                    { 3, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 13, 0, 0, 0), 3, "Consulta pediátrica de rotina", 3 },
                    { 4, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 14, 0, 0, 0), 4, "Avaliação dermatológica", 4 },
                    { 5, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 9, 30, 0, 0), 1, "Primeira consulta", 5 },
                    { 6, new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 10, 30, 0, 0), 2, "Retorno de acompanhamento", 1 },
                    { 7, new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 11, 0, 0, 0), 3, "Reavaliação", 2 },
                    { 8, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 15, 0, 0, 0), 4, "Retorno dermatológico", 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Consultas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Consultas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Consultas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Consultas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Consultas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Consultas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Consultas",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Consultas",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
