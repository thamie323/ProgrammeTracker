using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProgrammeTracker.Migrations
{
    /// <inheritdoc />
    public partial class AddProgrammeDeliverables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DeliverableTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NotifyDaysBefore = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliverableTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProgrammeDeliverableLinks",
                columns: table => new
                {
                    ProgrammeId = table.Column<int>(type: "int", nullable: false),
                    DeliverableTemplateId = table.Column<int>(type: "int", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    DueAfterDays = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProgrammeDeliverableLinks", x => new { x.ProgrammeId, x.DeliverableTemplateId });
                    table.ForeignKey(
                        name: "FK_ProgrammeDeliverableLinks_DeliverableTemplates_DeliverableTemplateId",
                        column: x => x.DeliverableTemplateId,
                        principalTable: "DeliverableTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProgrammeDeliverableLinks_Programmes_ProgrammeId",
                        column: x => x.ProgrammeId,
                        principalTable: "Programmes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProgrammeDeliverableLinks_DeliverableTemplateId",
                table: "ProgrammeDeliverableLinks",
                column: "DeliverableTemplateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProgrammeDeliverableLinks");

            migrationBuilder.DropTable(
                name: "DeliverableTemplates");
        }
    }
}
