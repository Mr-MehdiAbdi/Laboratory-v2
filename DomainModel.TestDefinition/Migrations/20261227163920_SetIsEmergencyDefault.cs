using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DomainModel.TestDefinition.Migrations
{
    /// <inheritdoc />
    public partial class SetIsEmergencyDefault : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsEmergency",
                table: "TestRange",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit")
                .Annotation("Relational:DefaultConstraintName", "DF_TestRange_IsEmergency");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsEmergency",
                table: "TestRange",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false)
                .OldAnnotation("Relational:DefaultConstraintName", "DF_TestRange_IsEmergency");
        }
    }
}
