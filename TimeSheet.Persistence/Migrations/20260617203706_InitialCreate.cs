using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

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
                name: "Wochenstunden",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GueltigVon = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    GueltigBis = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    MontagStunden = table.Column<double>(type: "REAL", nullable: false),
                    DienstagStunden = table.Column<double>(type: "REAL", nullable: false),
                    MittwochStunden = table.Column<double>(type: "REAL", nullable: false),
                    DonnerstagStunden = table.Column<double>(type: "REAL", nullable: false),
                    FreitagStunden = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wochenstunden", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tage");

            migrationBuilder.DropTable(
                name: "Wochenstunden");
        }
    }
}
