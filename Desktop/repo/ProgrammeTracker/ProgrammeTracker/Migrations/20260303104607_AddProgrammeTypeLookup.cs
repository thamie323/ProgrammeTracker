using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProgrammeTracker.Migrations
{
    /// <inheritdoc />
    public partial class AddProgrammeTypeLookup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProgrammeDetailTypeName",
                table: "Projects");

            migrationBuilder.AddColumn<int>(
                name: "ProgrammeTypeId",
                table: "Projects",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ProgrammeTypes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ProgrammeTypeId",
                table: "Projects",
                column: "ProgrammeTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_ProgrammeTypes_ProgrammeTypeId",
                table: "Projects",
                column: "ProgrammeTypeId",
                principalTable: "ProgrammeTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projects_ProgrammeTypes_ProgrammeTypeId",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Projects_ProgrammeTypeId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ProgrammeTypeId",
                table: "Projects");

            migrationBuilder.AddColumn<string>(
                name: "ProgrammeDetailTypeName",
                table: "Projects",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ProgrammeTypes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }
    }
}
