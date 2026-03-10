using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProgrammeTracker.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffRolesAndAuthFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NotificationLogs_DeliverablesId",
                table: "NotificationLogs");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Staff",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MustChangePassword",
                table: "Staff",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Staff",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "SentDate",
                table: "NotificationLogs",
                type: "datetime2",
                nullable: false,
                computedColumnSql: "CONVERT(date, [SentAt])",
                stored: true);

            migrationBuilder.CreateTable(
                name: "StaffRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StaffRoleLinks",
                columns: table => new
                {
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    StaffRoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffRoleLinks", x => new { x.StaffId, x.StaffRoleId });
                    table.ForeignKey(
                        name: "FK_StaffRoleLinks_StaffRoles_StaffRoleId",
                        column: x => x.StaffRoleId,
                        principalTable: "StaffRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StaffRoleLinks_Staff_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NotificationLogs_DeliverablesId_SentDate",
                table: "NotificationLogs",
                columns: new[] { "DeliverablesId", "SentDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StaffRoleLinks_StaffRoleId",
                table: "StaffRoleLinks",
                column: "StaffRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_StaffRoles_Name",
                table: "StaffRoles",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StaffRoleLinks");

            migrationBuilder.DropTable(
                name: "StaffRoles");

            migrationBuilder.DropIndex(
                name: "IX_NotificationLogs_DeliverablesId_SentDate",
                table: "NotificationLogs");

            migrationBuilder.DropColumn(
                name: "SentDate",
                table: "NotificationLogs");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Staff");

            migrationBuilder.DropColumn(
                name: "MustChangePassword",
                table: "Staff");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Staff");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationLogs_DeliverablesId",
                table: "NotificationLogs",
                column: "DeliverablesId");
        }
    }
}
