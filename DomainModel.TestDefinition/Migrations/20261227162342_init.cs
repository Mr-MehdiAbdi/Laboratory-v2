using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DomainModel.TestDefinition.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TestCategory",
                columns: table => new
                {
                    TestCategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestCategoryName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestCategory", x => x.TestCategoryID);
                });

            migrationBuilder.CreateTable(
                name: "TestMethod",
                columns: table => new
                {
                    TestMothodID = table.Column<int>(type: "int", nullable: false),
                    TestMethodName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestMothod", x => x.TestMothodID);
                });

            migrationBuilder.CreateTable(
                name: "TestUnit",
                columns: table => new
                {
                    TestUnitID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestUnitName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestUnit", x => x.TestUnitID);
                });

            migrationBuilder.CreateTable(
                name: "Test",
                columns: table => new
                {
                    TestID = table.Column<int>(type: "int", nullable: false),
                    TestName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TestCurrentAmount = table.Column<int>(type: "int", nullable: false),
                    TestCategoryID = table.Column<int>(type: "int", nullable: false),
                    TestUnitID = table.Column<int>(type: "int", nullable: false),
                    TestDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TestMethodID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Test", x => x.TestID);
                    table.ForeignKey(
                        name: "FK_Test_TestCategory",
                        column: x => x.TestCategoryID,
                        principalTable: "TestCategory",
                        principalColumn: "TestCategoryID");
                    table.ForeignKey(
                        name: "FK_Test_TestMothod",
                        column: x => x.TestMethodID,
                        principalTable: "TestMethod",
                        principalColumn: "TestMothodID");
                    table.ForeignKey(
                        name: "FK_Test_TestUnit",
                        column: x => x.TestUnitID,
                        principalTable: "TestUnit",
                        principalColumn: "TestUnitID");
                });

            migrationBuilder.CreateTable(
                name: "TestPrice",
                columns: table => new
                {
                    TestPriceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                        .Annotation("Relational:DefaultConstraintName", "DF_TestPrice_FromDate"),
                    ToDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    PriceAmount = table.Column<int>(type: "int", nullable: false),
                    TestID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestPrice", x => x.TestPriceID);
                    table.ForeignKey(
                        name: "FK_TestPrice_Test",
                        column: x => x.TestID,
                        principalTable: "Test",
                        principalColumn: "TestID");
                });

            migrationBuilder.CreateTable(
                name: "TestRange",
                columns: table => new
                {
                    TestRangeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestRangeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FromValue = table.Column<double>(type: "float", nullable: true),
                    ToValue = table.Column<double>(type: "float", nullable: true),
                    IsEmergency = table.Column<bool>(type: "bit", nullable: false),
                    TestID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestRange", x => x.TestRangeID);
                    table.ForeignKey(
                        name: "FK_TestRange_Test",
                        column: x => x.TestID,
                        principalTable: "Test",
                        principalColumn: "TestID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Test_TestCategoryID",
                table: "Test",
                column: "TestCategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Test_TestMethodID",
                table: "Test",
                column: "TestMethodID");

            migrationBuilder.CreateIndex(
                name: "IX_Test_TestUnitID",
                table: "Test",
                column: "TestUnitID");

            migrationBuilder.CreateIndex(
                name: "IX_TestPrice_TestID",
                table: "TestPrice",
                column: "TestID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRange_TestID",
                table: "TestRange",
                column: "TestID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TestPrice");

            migrationBuilder.DropTable(
                name: "TestRange");

            migrationBuilder.DropTable(
                name: "Test");

            migrationBuilder.DropTable(
                name: "TestCategory");

            migrationBuilder.DropTable(
                name: "TestMethod");

            migrationBuilder.DropTable(
                name: "TestUnit");
        }
    }
}
