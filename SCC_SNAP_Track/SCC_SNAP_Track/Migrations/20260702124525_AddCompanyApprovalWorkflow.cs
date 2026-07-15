using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SCC_SNAP_Track.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyApprovalWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAt",
                table: "Companies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewedByUserId",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Approved");

            migrationBuilder.AddColumn<string>(
                name: "SubmittedByUserId",
                table: "Companies",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Companies_SubmittedByUserId",
                table: "Companies",
                column: "SubmittedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_AspNetUsers_SubmittedByUserId",
                table: "Companies",
                column: "SubmittedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_AspNetUsers_SubmittedByUserId",
                table: "Companies");

            migrationBuilder.DropIndex(
                name: "IX_Companies_SubmittedByUserId",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "ReviewedAt",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "ReviewedByUserId",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "SubmittedByUserId",
                table: "Companies");
        }
    }
}
