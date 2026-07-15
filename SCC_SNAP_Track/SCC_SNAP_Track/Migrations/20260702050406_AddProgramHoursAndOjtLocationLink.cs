using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SCC_SNAP_Track.Migrations
{
    /// <inheritdoc />
    public partial class AddProgramHoursAndOjtLocationLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalRequests_AttendanceRecords_AttendanceRecordId",
                table: "ApprovalRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalRequests_StudentProfiles_StudentProfileId",
                table: "ApprovalRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_Evaluations_AspNetUsers_EvaluatedById",
                table: "Evaluations");

            migrationBuilder.DropForeignKey(
                name: "FK_Programs_Departments_DepartmentId",
                table: "Programs");

            migrationBuilder.DropForeignKey(
                name: "FK_Reports_AspNetUsers_GeneratedById",
                table: "Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentProfiles_OjtLocations_OjtLocationId",
                table: "StudentProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Reports_GeneratedById",
                table: "Reports");

            migrationBuilder.DropIndex(
                name: "IX_Evaluations_EvaluatedById",
                table: "Evaluations");

            migrationBuilder.DropColumn(
                name: "GeneratedById",
                table: "Reports");

            migrationBuilder.DropColumn(
                name: "EvaluatedById",
                table: "Evaluations");

            migrationBuilder.AlterColumn<string>(
                name: "GeneratedByUserId",
                table: "Reports",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "RequiredHours",
                table: "Programs",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EvaluatedByUserId",
                table: "Evaluations",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "DefaultRequiredHours",
                table: "Departments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DailyTimeRecordId",
                table: "ApprovalRequests",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reports_GeneratedByUserId",
                table: "Reports",
                column: "GeneratedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluations_EvaluatedByUserId",
                table: "Evaluations",
                column: "EvaluatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalRequests_DailyTimeRecordId",
                table: "ApprovalRequests",
                column: "DailyTimeRecordId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalRequests_AttendanceRecords_AttendanceRecordId",
                table: "ApprovalRequests",
                column: "AttendanceRecordId",
                principalTable: "AttendanceRecords",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalRequests_DailyTimeRecords_DailyTimeRecordId",
                table: "ApprovalRequests",
                column: "DailyTimeRecordId",
                principalTable: "DailyTimeRecords",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalRequests_StudentProfiles_StudentProfileId",
                table: "ApprovalRequests",
                column: "StudentProfileId",
                principalTable: "StudentProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Evaluations_AspNetUsers_EvaluatedByUserId",
                table: "Evaluations",
                column: "EvaluatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Programs_Departments_DepartmentId",
                table: "Programs",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Reports_AspNetUsers_GeneratedByUserId",
                table: "Reports",
                column: "GeneratedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentProfiles_OjtLocations_OjtLocationId",
                table: "StudentProfiles",
                column: "OjtLocationId",
                principalTable: "OjtLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalRequests_AttendanceRecords_AttendanceRecordId",
                table: "ApprovalRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalRequests_DailyTimeRecords_DailyTimeRecordId",
                table: "ApprovalRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalRequests_StudentProfiles_StudentProfileId",
                table: "ApprovalRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_Evaluations_AspNetUsers_EvaluatedByUserId",
                table: "Evaluations");

            migrationBuilder.DropForeignKey(
                name: "FK_Programs_Departments_DepartmentId",
                table: "Programs");

            migrationBuilder.DropForeignKey(
                name: "FK_Reports_AspNetUsers_GeneratedByUserId",
                table: "Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentProfiles_OjtLocations_OjtLocationId",
                table: "StudentProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Reports_GeneratedByUserId",
                table: "Reports");

            migrationBuilder.DropIndex(
                name: "IX_Evaluations_EvaluatedByUserId",
                table: "Evaluations");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalRequests_DailyTimeRecordId",
                table: "ApprovalRequests");

            migrationBuilder.DropColumn(
                name: "RequiredHours",
                table: "Programs");

            migrationBuilder.DropColumn(
                name: "DefaultRequiredHours",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "DailyTimeRecordId",
                table: "ApprovalRequests");

            migrationBuilder.AlterColumn<string>(
                name: "GeneratedByUserId",
                table: "Reports",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "GeneratedById",
                table: "Reports",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EvaluatedByUserId",
                table: "Evaluations",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "EvaluatedById",
                table: "Evaluations",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reports_GeneratedById",
                table: "Reports",
                column: "GeneratedById");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluations_EvaluatedById",
                table: "Evaluations",
                column: "EvaluatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalRequests_AttendanceRecords_AttendanceRecordId",
                table: "ApprovalRequests",
                column: "AttendanceRecordId",
                principalTable: "AttendanceRecords",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalRequests_StudentProfiles_StudentProfileId",
                table: "ApprovalRequests",
                column: "StudentProfileId",
                principalTable: "StudentProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Evaluations_AspNetUsers_EvaluatedById",
                table: "Evaluations",
                column: "EvaluatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Programs_Departments_DepartmentId",
                table: "Programs",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reports_AspNetUsers_GeneratedById",
                table: "Reports",
                column: "GeneratedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentProfiles_OjtLocations_OjtLocationId",
                table: "StudentProfiles",
                column: "OjtLocationId",
                principalTable: "OjtLocations",
                principalColumn: "Id");
        }
    }
}
