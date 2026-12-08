using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CliniqueVeterinaireMVC.Migrations
{
    /// <inheritdoc />
    public partial class CreationTableAnimaux : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Animaux",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NumeroDossier = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Suivi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    DateNaissance = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Animaux", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Animaux",
                columns: new[] { "Id", "Age", "DateNaissance", "Nom", "NumeroDossier", "Suivi" },
                values: new object[,]
                {
                    { 1, 5, new DateTime(2021, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Max", "DOS-0001", "Régulier" },
                    { 2, 1, new DateTime(2025, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Luna", "DOS-0002", "Nouveau" },
                    { 3, 9, new DateTime(2017, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rocky", "DOS-0003", "En traitement" },
                    { 4, 14, new DateTime(2012, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mimi", "DOS-0004", "Inactif" },
                    { 5, 3, new DateTime(2023, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Caramel", "DOS-0005", "Régulier" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Animaux");
        }
    }
}
