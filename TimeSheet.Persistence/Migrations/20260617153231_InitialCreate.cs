using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TimeSheet.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tage",
                columns: table => new
                {
                    Datum = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    KvStunden = table.Column<double>(type: "REAL", nullable: false),
                    NkvStunden = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tage", x => x.Datum);
                });

            migrationBuilder.CreateTable(
                name: "Wochenzeiten",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Wochentag = table.Column<string>(type: "TEXT", nullable: false),
                    GueltigVon = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    GueltigBis = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    Sollstunden = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wochenzeiten", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tage",
                columns: new[] { "Datum", "KvStunden", "NkvStunden", "Status" },
                values: new object[] { new DateOnly(2026, 6, 1), 8.0, 0.0, "Arbeit" });

            migrationBuilder.InsertData(
                table: "Wochenzeiten",
                columns: new[] { "Id", "GueltigBis", "GueltigVon", "Sollstunden", "Wochentag" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 5, 31), new DateOnly(2025, 1, 1), 6.0, "Mo" },
                    { 2, new DateOnly(2026, 5, 31), new DateOnly(2025, 1, 1), 6.0, "Di" },
                    { 3, new DateOnly(2026, 5, 31), new DateOnly(2025, 1, 1), 7.0, "Mi" },
                    { 4, new DateOnly(2026, 5, 31), new DateOnly(2025, 1, 1), 7.0, "Do" },
                    { 5, new DateOnly(2026, 5, 31), new DateOnly(2025, 1, 1), 6.0, "Fr" },
                    { 6, null, new DateOnly(2026, 6, 1), 8.0, "Mo" },
                    { 7, null, new DateOnly(2026, 6, 1), 6.0, "Di" },
                    { 8, null, new DateOnly(2026, 6, 1), 8.0, "Mi" },
                    { 9, null, new DateOnly(2026, 6, 1), 8.0, "Do" },
                    { 10, null, new DateOnly(2026, 6, 1), 6.0, "Fr" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tage");

            migrationBuilder.DropTable(
                name: "Wochenzeiten");
        }
    }
}
