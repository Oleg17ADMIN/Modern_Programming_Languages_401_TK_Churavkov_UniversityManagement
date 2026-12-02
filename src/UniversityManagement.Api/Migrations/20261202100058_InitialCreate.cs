using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UniversityManagement.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Enrollments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CourseId = table.Column<Guid>(type: "TEXT", nullable: false),
                    StudentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    StudentName = table.Column<string>(type: "TEXT", nullable: false),
                    StudentEmail = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    FinalGrade = table.Column<double>(type: "REAL", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enrollments_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "MATH-101", "Вища математика" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "CS-401", "Сучасні мови програмування" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "DB-301", "Бази даних" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "PHYS-201", "Фізика" }
                });

            migrationBuilder.InsertData(
                table: "Enrollments",
                columns: new[] { "Id", "CourseId", "FinalGrade", "Status", "StudentEmail", "StudentId", "StudentName" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111"), null, "Active", "shevchenko@example.com", new Guid("bbbbbbbb-0000-0000-0000-000000000001"), "Шевченко Андрій" },
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111111"), 92.0, "Completed", "kovalenko@example.com", new Guid("bbbbbbbb-0000-0000-0000-000000000002"), "Коваленко Марія" },
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111111"), 55.0, "Failed", "bondarenko@example.com", new Guid("bbbbbbbb-0000-0000-0000-000000000003"), "Бондаренко Олексій" },
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000004"), new Guid("22222222-2222-2222-2222-222222222222"), null, "Active", "tkachenko@example.com", new Guid("bbbbbbbb-0000-0000-0000-000000000004"), "Ткаченко Софія" },
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000005"), new Guid("22222222-2222-2222-2222-222222222222"), 88.0, "Completed", "melnyk@example.com", new Guid("bbbbbbbb-0000-0000-0000-000000000005"), "Мельник Анна" },
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000006"), new Guid("33333333-3333-3333-3333-333333333333"), null, "Cancelled", "moroz@example.com", new Guid("bbbbbbbb-0000-0000-0000-000000000006"), "Мороз Назар" },
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000007"), new Guid("44444444-4444-4444-4444-444444444444"), 74.0, "Completed", "boyko@example.com", new Guid("bbbbbbbb-0000-0000-0000-000000000007"), "Бойко Ігор" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_CourseId_StudentId",
                table: "Enrollments",
                columns: new[] { "CourseId", "StudentId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Enrollments");

            migrationBuilder.DropTable(
                name: "Courses");
        }
    }
}
