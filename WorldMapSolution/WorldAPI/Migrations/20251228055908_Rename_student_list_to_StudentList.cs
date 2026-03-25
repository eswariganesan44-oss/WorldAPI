using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorldAPI.Migrations
{
    /// <inheritdoc />
    public partial class Rename_student_list_to_StudentList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_student_list",
                table: "student_list");

            migrationBuilder.RenameTable(
                name: "student_list",
                newName: "StudentList");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentList",
                table: "StudentList",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentList",
                table: "StudentList");

            migrationBuilder.RenameTable(
                name: "StudentList",
                newName: "student_list");

            migrationBuilder.AddPrimaryKey(
                name: "PK_student_list",
                table: "student_list",
                column: "Id");
        }
    }
}
