using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SCC_SNAP_Track.Migrations
{
    /// <inheritdoc />
    public partial class AddDailyTimeRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DailyTimeRecordId",
                table: "AttendanceRecords",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DailyTimeRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentProfileId = table.Column<int>(type: "int", nullable: false),
                    PeriodStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PeriodEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalHours = table.Column<double>(type: "float", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeneratedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyTimeRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyTimeRecords_AspNetUsers_GeneratedByUserId",
                        column: x => x.GeneratedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DailyTimeRecords_StudentProfiles_StudentProfileId",
                        column: x => x.StudentProfileId,
                        principalTable: "StudentProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRecords_DailyTimeRecordId",
                table: "AttendanceRecords",
                column: "DailyTimeRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyTimeRecords_GeneratedByUserId",
                table: "DailyTimeRecords",
                column: "GeneratedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyTimeRecords_StudentProfileId",
                table: "DailyTimeRecords",
                column: "StudentProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceRecords_DailyTimeRecords_DailyTimeRecordId",
                table: "AttendanceRecords",
                column: "DailyTimeRecordId",
                principalTable: "DailyTimeRecords",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceRecords_DailyTimeRecords_DailyTimeRecordId",
                table: "AttendanceRecords");

            migrationBuilder.DropTable(
                name: "DailyTimeRecords");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceRecords_DailyTimeRecordId",
                table: "AttendanceRecords");

            migrationBuilder.DropColumn(
                name: "DailyTimeRecordId",
                table: "AttendanceRecords");
        }
    }
}
