using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UMS.Migrations;

/// <inheritdoc />
public partial class _20270101105223_universityFirstMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "departments",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_departments", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "courses",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                department_id = table.Column<int>(type: "INTEGER", nullable: false),
                created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_courses", x => x.id);
                table.ForeignKey(
                    name: "fk_courses_departments_department_id",
                    column: x => x.department_id,
                    principalTable: "departments",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "students",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                department_id = table.Column<int>(type: "INTEGER", nullable: false),
                created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_students", x => x.id);
                table.ForeignKey(
                    name: "fk_students_departments_department_id",
                    column: x => x.department_id,
                    principalTable: "departments",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "enrollments",
            columns: table => new
            {
                student_id = table.Column<int>(type: "INTEGER", nullable: false),
                course_id = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_enrollments", x => new { x.student_id, x.course_id });
                table.ForeignKey(
                    name: "fk_enrollments_courses_course_id",
                    column: x => x.course_id,
                    principalTable: "courses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_enrollments_students_student_id",
                    column: x => x.student_id,
                    principalTable: "students",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "student_profiles",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                student_id = table.Column<int>(type: "INTEGER", nullable: false),
                address = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                phone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_student_profiles", x => x.id);
                table.ForeignKey(
                    name: "fk_student_profiles_students_student_id",
                    column: x => x.student_id,
                    principalTable: "students",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_courses_department_id",
            table: "courses",
            column: "department_id");

        migrationBuilder.CreateIndex(
            name: "ix_enrollments_course_id",
            table: "enrollments",
            column: "course_id");

        migrationBuilder.CreateIndex(
            name: "ix_student_profiles_student_id",
            table: "student_profiles",
            column: "student_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_students_department_id",
            table: "students",
            column: "department_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "enrollments");

        migrationBuilder.DropTable(
            name: "student_profiles");

        migrationBuilder.DropTable(
            name: "courses");

        migrationBuilder.DropTable(
            name: "students");

        migrationBuilder.DropTable(
            name: "departments");
    }
}
