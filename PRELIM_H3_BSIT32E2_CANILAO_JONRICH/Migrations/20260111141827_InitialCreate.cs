using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PRELIM_H3_BSIT32E2_CANILAO_JONRICH.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tanker",
                columns: table => new
                {
                    tanker_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    plate_number = table.Column<string>(type: "TEXT", nullable: false),
                    status = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tanker", x => x.tanker_id);
                });

            migrationBuilder.CreateTable(
                name: "compartment",
                columns: table => new
                {
                    compartment_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    tanker_id = table.Column<int>(type: "INTEGER", nullable: false),
                    compartment_code = table.Column<string>(type: "TEXT", nullable: false),
                    capacity_liters = table.Column<double>(type: "REAL", nullable: false),
                    fuel_type = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compartment", x => x.compartment_id);
                    table.ForeignKey(
                        name: "FK_compartment_tanker_tanker_id",
                        column: x => x.tanker_id,
                        principalTable: "tanker",
                        principalColumn: "tanker_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_compartment_tanker_id",
                table: "compartment",
                column: "tanker_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "compartment");

            migrationBuilder.DropTable(
                name: "tanker");
        }
    }
}
