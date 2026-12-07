using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cdms_backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Residents",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    note = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Residents", x => x.id);
                    table.CheckConstraint("CK_Residents_Name", "length(trim(name)) > 0");
                });

            migrationBuilder.CreateTable(
                name: "Garments",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    resident_id = table.Column<int>(type: "INTEGER", nullable: false),
                    name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    category = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    note = table.Column<string>(type: "TEXT", nullable: true),
                    photo_filename = table.Column<string>(type: "TEXT", nullable: true),
                    status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Garments", x => x.id);
                    table.CheckConstraint("CK_Garments_Category", "length(trim(category)) > 0");
                    table.CheckConstraint("CK_Garments_Name", "length(trim(name)) > 0");
                    table.CheckConstraint("CK_Garments_Status", "status IN ('stored', 'washing', 'ready', 'missing')");
                    table.ForeignKey(
                        name: "FK_Garments_Residents_resident_id",
                        column: x => x.resident_id,
                        principalTable: "Residents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GarmentEvents",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    garment_id = table.Column<int>(type: "INTEGER", nullable: false),
                    from_status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    to_status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    changed_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarmentEvents", x => x.id);
                    table.CheckConstraint("CK_GarmentEvents_FromStatus", "from_status IS NULL OR from_status IN ('stored', 'washing', 'ready', 'missing')");
                    table.CheckConstraint("CK_GarmentEvents_ToStatus", "to_status IN ('stored', 'washing', 'ready', 'missing')");
                    table.ForeignKey(
                        name: "FK_GarmentEvents_Garments_garment_id",
                        column: x => x.garment_id,
                        principalTable: "Garments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GarmentEvents_garment_id_changed_at",
                table: "GarmentEvents",
                columns: new[] { "garment_id", "changed_at" });

            migrationBuilder.CreateIndex(
                name: "IX_Garments_resident_id",
                table: "Garments",
                column: "resident_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GarmentEvents");

            migrationBuilder.DropTable(
                name: "Garments");

            migrationBuilder.DropTable(
                name: "Residents");
        }
    }
}
