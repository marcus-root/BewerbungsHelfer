using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BewerbungsHelfer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "Unternehmen",
            //    columns: table => new
            //    {
            //        UnternehmenId = table.Column<int>(type: "INTEGER", nullable: false)
            //            .Annotation("Sqlite:Autoincrement", true),
            //        Name = table.Column<string>(type: "TEXT", nullable: false),
            //        AnsprechpartnerId = table.Column<string>(type: "TEXT", nullable: true),
            //        Straße = table.Column<string>(type: "TEXT", nullable: false),
            //        Hausnummer = table.Column<string>(type: "TEXT", nullable: false),
            //        PLZ = table.Column<string>(type: "TEXT", nullable: false),
            //        Ort = table.Column<string>(type: "TEXT", nullable: false),
            //        Homepage = table.Column<string>(type: "TEXT", nullable: false),
            //        Anzeige = table.Column<string>(type: "TEXT", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Unternehmen", x => x.UnternehmenId);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Ansprechpartner",
            //    columns: table => new
            //    {
            //        AnsprechpartnerId = table.Column<int>(type: "INTEGER", nullable: false)
            //            .Annotation("Sqlite:Autoincrement", true),
            //        Vorname = table.Column<string>(type: "TEXT", nullable: false),
            //        Nachname = table.Column<string>(type: "TEXT", nullable: false),
            //        EMail = table.Column<string>(type: "TEXT", nullable: false),
            //        UnternehmenId = table.Column<int>(type: "INTEGER", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Ansprechpartner", x => x.AnsprechpartnerId);
            //        table.ForeignKey(
            //            name: "FK_Ansprechpartner_Unternehmen_UnternehmenId",
            //            column: x => x.UnternehmenId,
            //            principalTable: "Unternehmen",
            //            principalColumn: "UnternehmenId");
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Bewerbungen",
            //    columns: table => new
            //    {
            //        BewerbungId = table.Column<int>(type: "INTEGER", nullable: false)
            //            .Annotation("Sqlite:Autoincrement", true),
            //        UnternehmenId = table.Column<int>(type: "INTEGER", nullable: false),
            //        BeworbenAm = table.Column<DateOnly>(type: "TEXT", nullable: true),
            //        AntwortErhaltenAm = table.Column<DateOnly>(type: "TEXT", nullable: true),
            //        Absage = table.Column<bool>(type: "INTEGER", nullable: false),
            //        Notizen = table.Column<string>(type: "TEXT", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Bewerbungen", x => x.BewerbungId);
            //        table.ForeignKey(
            //            name: "FK_Bewerbungen_Unternehmen_UnternehmenId",
            //            column: x => x.UnternehmenId,
            //            principalTable: "Unternehmen",
            //            principalColumn: "UnternehmenId",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "IX_Ansprechpartner_UnternehmenId",
            //    table: "Ansprechpartner",
            //    column: "UnternehmenId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Bewerbungen_UnternehmenId",
            //    table: "Bewerbungen",
            //    column: "UnternehmenId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ansprechpartner");

            migrationBuilder.DropTable(
                name: "Bewerbungen");

            migrationBuilder.DropTable(
                name: "Unternehmen");
        }
    }
}
