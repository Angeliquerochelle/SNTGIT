using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SCC_SNAP_Track.Migrations
{
    /// <inheritdoc />
    public partial class AddLookupTablesAndProfileForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Program",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "DeanProfiles");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "CoordinatorProfiles");

            migrationBuilder.AddColumn<string>(
                name: "GenderId",
                table: "SupervisorProfiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcademicYearId",
                table: "StudentProfiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GenderId",
                table: "StudentProfiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProgramId",
                table: "StudentProfiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentId",
                table: "DeanProfiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GenderId",
                table: "DeanProfiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentId",
                table: "CoordinatorProfiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GenderId",
                table: "CoordinatorProfiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GenderId",
                table: "AdminProfiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AcademicYears",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StartYear = table.Column<short>(type: "smallint", nullable: true),
                    EndYear = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicYears", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Genders",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Programs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Programs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorProfiles_GenderId",
                table: "SupervisorProfiles",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentProfiles_AcademicYearId",
                table: "StudentProfiles",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentProfiles_GenderId",
                table: "StudentProfiles",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentProfiles_ProgramId",
                table: "StudentProfiles",
                column: "ProgramId");

            migrationBuilder.CreateIndex(
                name: "IX_DeanProfiles_DepartmentId",
                table: "DeanProfiles",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_DeanProfiles_GenderId",
                table: "DeanProfiles",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_CoordinatorProfiles_DepartmentId",
                table: "CoordinatorProfiles",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CoordinatorProfiles_GenderId",
                table: "CoordinatorProfiles",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_AdminProfiles_GenderId",
                table: "AdminProfiles",
                column: "GenderId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdminProfiles_Genders_GenderId",
                table: "AdminProfiles",
                column: "GenderId",
                principalTable: "Genders",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_CoordinatorProfiles_Departments_DepartmentId",
                table: "CoordinatorProfiles",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_CoordinatorProfiles_Genders_GenderId",
                table: "CoordinatorProfiles",
                column: "GenderId",
                principalTable: "Genders",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_DeanProfiles_Departments_DepartmentId",
                table: "DeanProfiles",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_DeanProfiles_Genders_GenderId",
                table: "DeanProfiles",
                column: "GenderId",
                principalTable: "Genders",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentProfiles_AcademicYears_AcademicYearId",
                table: "StudentProfiles",
                column: "AcademicYearId",
                principalTable: "AcademicYears",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentProfiles_Genders_GenderId",
                table: "StudentProfiles",
                column: "GenderId",
                principalTable: "Genders",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentProfiles_Programs_ProgramId",
                table: "StudentProfiles",
                column: "ProgramId",
                principalTable: "Programs",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_SupervisorProfiles_Genders_GenderId",
                table: "SupervisorProfiles",
                column: "GenderId",
                principalTable: "Genders",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdminProfiles_Genders_GenderId",
                table: "AdminProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_CoordinatorProfiles_Departments_DepartmentId",
                table: "CoordinatorProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_CoordinatorProfiles_Genders_GenderId",
                table: "CoordinatorProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_DeanProfiles_Departments_DepartmentId",
                table: "DeanProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_DeanProfiles_Genders_GenderId",
                table: "DeanProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentProfiles_AcademicYears_AcademicYearId",
                table: "StudentProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentProfiles_Genders_GenderId",
                table: "StudentProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentProfiles_Programs_ProgramId",
                table: "StudentProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_SupervisorProfiles_Genders_GenderId",
                table: "SupervisorProfiles");

            migrationBuilder.DropTable(
                name: "AcademicYears");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Genders");

            migrationBuilder.DropTable(
                name: "Programs");

            migrationBuilder.DropIndex(
                name: "IX_SupervisorProfiles_GenderId",
                table: "SupervisorProfiles");

            migrationBuilder.DropIndex(
                name: "IX_StudentProfiles_AcademicYearId",
                table: "StudentProfiles");

            migrationBuilder.DropIndex(
                name: "IX_StudentProfiles_GenderId",
                table: "StudentProfiles");

            migrationBuilder.DropIndex(
                name: "IX_StudentProfiles_ProgramId",
                table: "StudentProfiles");

            migrationBuilder.DropIndex(
                name: "IX_DeanProfiles_DepartmentId",
                table: "DeanProfiles");

            migrationBuilder.DropIndex(
                name: "IX_DeanProfiles_GenderId",
                table: "DeanProfiles");

            migrationBuilder.DropIndex(
                name: "IX_CoordinatorProfiles_DepartmentId",
                table: "CoordinatorProfiles");

            migrationBuilder.DropIndex(
                name: "IX_CoordinatorProfiles_GenderId",
                table: "CoordinatorProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AdminProfiles_GenderId",
                table: "AdminProfiles");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "SupervisorProfiles");

            migrationBuilder.DropColumn(
                name: "AcademicYearId",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "ProgramId",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "DeanProfiles");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "DeanProfiles");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "CoordinatorProfiles");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "CoordinatorProfiles");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "AdminProfiles");

            migrationBuilder.AddColumn<string>(
                name: "Program",
                table: "StudentProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "DeanProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "CoordinatorProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
