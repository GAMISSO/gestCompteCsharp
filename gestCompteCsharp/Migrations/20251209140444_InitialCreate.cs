using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace gestCompteCsharp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Comptes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NumeroCompte = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Titulaire = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Solde = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Statut = table.Column<int>(type: "int", nullable: false),
                    DateDeblocage = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comptes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Code = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DateTransaction = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Typetransac = table.Column<int>(type: "int", nullable: false),
                    Montant = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    SoldeApresTransaction = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    Descrption = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CompteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transactions_Comptes_CompteId",
                        column: x => x.CompteId,
                        principalTable: "Comptes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Comptes",
                columns: new[] { "Id", "DateCreation", "DateDeblocage", "NumeroCompte", "Solde", "Statut", "Titulaire", "Type" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "C00123456", 1250000m, 1, "Amadou Diallo", 0 },
                    { 2, new DateTime(2023, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "C00123457", 300000m, 0, "Awa Ndiaye", 1 },
                    { 3, new DateTime(2023, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "C00123458", 750000m, 2, "Mamadou Ba", 0 },
                    { 4, new DateTime(2023, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "C00123459", 450000m, 0, "Fatou Sarr", 1 }
                });

            migrationBuilder.InsertData(
                table: "Transactions",
                columns: new[] { "Id", "Code", "CompteId", "DateTransaction", "Descrption", "Montant", "SoldeApresTransaction", "Typetransac" },
                values: new object[,]
                {
                    { 1, "T00123", 1, new DateTime(2023, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt mensuel", 250000m, 1250000m, 0 },
                    { 2, "T00122", 1, new DateTime(2023, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement salaire", 500000m, 1000000m, 0 },
                    { 3, "T00121", 1, new DateTime(2023, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait guichet", -100000m, 500000m, 1 },
                    { 4, "T00120", 1, new DateTime(2023, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement loyer", -150000m, 600000m, 1 },
                    { 5, "T00119", 1, new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt initial", 750000m, 750000m, 0 },
                    { 6, "T00234", 2, new DateTime(2023, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt initial", 300000m, 300000m, 0 },
                    { 7, "T00345", 3, new DateTime(2023, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt initial", 750000m, 750000m, 0 },
                    { 8, "T00456", 4, new DateTime(2023, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt initial", 450000m, 450000m, 0 },
                    { 9, "T00124", 1, new DateTime(2023, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrait distributeur", -50000m, 1200000m, 1 },
                    { 10, "T00125", 1, new DateTime(2023, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dépôt espèces", 200000m, 1400000m, 0 },
                    { 11, "T00126", 1, new DateTime(2023, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paiement carte", -75000m, 1325000m, 1 },
                    { 12, "T00127", 1, new DateTime(2023, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Virement ami", 100000m, 1425000m, 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CompteId",
                table: "Transactions",
                column: "CompteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "Comptes");
        }
    }
}
