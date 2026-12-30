using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DomainModel.Reception.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReceptionHeaders",
                columns: table => new
                {
                    ReceptionHeaderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReceptionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EmployeeReceptorId = table.Column<int>(type: "int", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalAmount = table.Column<int>(type: "int", nullable: false),
                    TotalPaid = table.Column<int>(type: "int", nullable: false),
                    TotalRemained = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceptionHeaders", x => x.ReceptionHeaderId);
                });

            migrationBuilder.CreateTable(
                name: "ReceptionItems",
                columns: table => new
                {
                    ReceptionItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReceptionHeaderId = table.Column<int>(type: "int", nullable: false),
                    TestId = table.Column<int>(type: "int", nullable: false),
                    TestName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    TestAnswerNumber = table.Column<int>(type: "int", nullable: true),
                    TestAnswerIsEmergency = table.Column<bool>(type: "bit", nullable: true),
                    TestAnswerDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceptionItems", x => x.ReceptionItemId);
                    table.ForeignKey(
                        name: "FK_ReceptionItems_ReceptionHeaders_ReceptionHeaderId",
                        column: x => x.ReceptionHeaderId,
                        principalTable: "ReceptionHeaders",
                        principalColumn: "ReceptionHeaderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReceptionItems_ReceptionHeaderId",
                table: "ReceptionItems",
                column: "ReceptionHeaderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReceptionItems");

            migrationBuilder.DropTable(
                name: "ReceptionHeaders");
        }
    }
}
