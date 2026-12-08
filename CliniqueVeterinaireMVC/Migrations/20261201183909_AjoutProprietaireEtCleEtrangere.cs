using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CliniqueVeterinaireMVC.Migrations
{
    /// <inheritdoc />
    public partial class AjoutProprietaireEtCleEtrangere : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProprietaireId",
                table: "Animaux",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Proprietaires",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proprietaires", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Animaux",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProprietaireId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Animaux",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProprietaireId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Animaux",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProprietaireId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Animaux",
                keyColumn: "Id",
                keyValue: 4,
                column: "ProprietaireId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Animaux",
                keyColumn: "Id",
                keyValue: 5,
                column: "ProprietaireId",
                value: 4);

            migrationBuilder.InsertData(
                table: "Proprietaires",
                columns: new[] { "Id", "Nom" },
                values: new object[,]
                {
                    { 1, "Marie Thériault" },
                    { 2, "Jean-Paul Robichaud" },
                    { 3, "Sophie Landry" },
                    { 4, "Marc Doucet" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Animaux_ProprietaireId",
                table: "Animaux",
                column: "ProprietaireId");

            migrationBuilder.AddForeignKey(
                name: "FK_Animaux_Proprietaires_ProprietaireId",
                table: "Animaux",
                column: "ProprietaireId",
                principalTable: "Proprietaires",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animaux_Proprietaires_ProprietaireId",
                table: "Animaux");

            migrationBuilder.DropTable(
                name: "Proprietaires");

            migrationBuilder.DropIndex(
                name: "IX_Animaux_ProprietaireId",
                table: "Animaux");

            migrationBuilder.DropColumn(
                name: "ProprietaireId",
                table: "Animaux");
        }
    }
}
