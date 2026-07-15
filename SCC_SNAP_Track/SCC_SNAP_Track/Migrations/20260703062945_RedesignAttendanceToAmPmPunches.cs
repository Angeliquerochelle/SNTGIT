using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SCC_SNAP_Track.Migrations
{
    /// <inheritdoc />
    public partial class RedesignAttendanceToAmPmPunches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsWithinGeofence",
                table: "AttendanceRecords");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "AttendanceRecords");

            migrationBuilder.RenameColumn(
                name: "TimeOutLongitude",
                table: "AttendanceRecords",
                newName: "PmTimeOutLongitude");

            migrationBuilder.RenameColumn(
                name: "TimeOutLatitude",
                table: "AttendanceRecords",
                newName: "PmTimeOutLatitude");

            migrationBuilder.RenameColumn(
                name: "TimeOutImageType",
                table: "AttendanceRecords",
                newName: "PmTimeOutImageType");

            migrationBuilder.RenameColumn(
                name: "TimeOutImageBase64",
                table: "AttendanceRecords",
                newName: "PmTimeOutImageBase64");

            migrationBuilder.RenameColumn(
                name: "TimeOut",
                table: "AttendanceRecords",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "TimeInLongitude",
                table: "AttendanceRecords",
                newName: "PmTimeInLongitude");

            migrationBuilder.RenameColumn(
                name: "TimeInLatitude",
                table: "AttendanceRecords",
                newName: "PmTimeInLatitude");

            migrationBuilder.RenameColumn(
                name: "TimeInImageType",
                table: "AttendanceRecords",
                newName: "PmTimeInImageType");

            migrationBuilder.RenameColumn(
                name: "TimeInImageBase64",
                table: "AttendanceRecords",
                newName: "PmTimeInImageBase64");

            migrationBuilder.RenameColumn(
                name: "TimeIn",
                table: "AttendanceRecords",
                newName: "PmTimeOut");

            migrationBuilder.RenameColumn(
                name: "RejectionReason",
                table: "AttendanceRecords",
                newName: "AmTimeOutImageType");

            migrationBuilder.RenameColumn(
                name: "ApprovedByUserId",
                table: "AttendanceRecords",
                newName: "AmTimeOutImageBase64");

            migrationBuilder.RenameColumn(
                name: "ApprovedAt",
                table: "AttendanceRecords",
                newName: "PmTimeIn");

            migrationBuilder.AddColumn<DateTime>(
                name: "AmTimeIn",
                table: "AttendanceRecords",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AmTimeInImageBase64",
                table: "AttendanceRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AmTimeInImageType",
                table: "AttendanceRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "AmTimeInLatitude",
                table: "AttendanceRecords",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "AmTimeInLongitude",
                table: "AttendanceRecords",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AmTimeOut",
                table: "AttendanceRecords",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "AmTimeOutLatitude",
                table: "AttendanceRecords",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "AmTimeOutLongitude",
                table: "AttendanceRecords",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AmTimeIn",
                table: "AttendanceRecords");

            migrationBuilder.DropColumn(
                name: "AmTimeInImageBase64",
                table: "AttendanceRecords");

            migrationBuilder.DropColumn(
                name: "AmTimeInImageType",
                table: "AttendanceRecords");

            migrationBuilder.DropColumn(
                name: "AmTimeInLatitude",
                table: "AttendanceRecords");

            migrationBuilder.DropColumn(
                name: "AmTimeInLongitude",
                table: "AttendanceRecords");

            migrationBuilder.DropColumn(
                name: "AmTimeOut",
                table: "AttendanceRecords");

            migrationBuilder.DropColumn(
                name: "AmTimeOutLatitude",
                table: "AttendanceRecords");

            migrationBuilder.DropColumn(
                name: "AmTimeOutLongitude",
                table: "AttendanceRecords");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "AttendanceRecords",
                newName: "TimeOut");

            migrationBuilder.RenameColumn(
                name: "PmTimeOutLongitude",
                table: "AttendanceRecords",
                newName: "TimeOutLongitude");

            migrationBuilder.RenameColumn(
                name: "PmTimeOutLatitude",
                table: "AttendanceRecords",
                newName: "TimeOutLatitude");

            migrationBuilder.RenameColumn(
                name: "PmTimeOutImageType",
                table: "AttendanceRecords",
                newName: "TimeOutImageType");

            migrationBuilder.RenameColumn(
                name: "PmTimeOutImageBase64",
                table: "AttendanceRecords",
                newName: "TimeOutImageBase64");

            migrationBuilder.RenameColumn(
                name: "PmTimeOut",
                table: "AttendanceRecords",
                newName: "TimeIn");

            migrationBuilder.RenameColumn(
                name: "PmTimeInLongitude",
                table: "AttendanceRecords",
                newName: "TimeInLongitude");

            migrationBuilder.RenameColumn(
                name: "PmTimeInLatitude",
                table: "AttendanceRecords",
                newName: "TimeInLatitude");

            migrationBuilder.RenameColumn(
                name: "PmTimeInImageType",
                table: "AttendanceRecords",
                newName: "TimeInImageType");

            migrationBuilder.RenameColumn(
                name: "PmTimeInImageBase64",
                table: "AttendanceRecords",
                newName: "TimeInImageBase64");

            migrationBuilder.RenameColumn(
                name: "PmTimeIn",
                table: "AttendanceRecords",
                newName: "ApprovedAt");

            migrationBuilder.RenameColumn(
                name: "AmTimeOutImageType",
                table: "AttendanceRecords",
                newName: "RejectionReason");

            migrationBuilder.RenameColumn(
                name: "AmTimeOutImageBase64",
                table: "AttendanceRecords",
                newName: "ApprovedByUserId");

            migrationBuilder.AddColumn<bool>(
                name: "IsWithinGeofence",
                table: "AttendanceRecords",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "AttendanceRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
