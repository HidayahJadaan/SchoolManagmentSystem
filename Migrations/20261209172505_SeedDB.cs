using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SchoolManagmentSystem.Migrations
{
    /// <inheritdoc />
    public partial class SeedDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grades_Assignments_AssignmentId",
                table: "Grades");

            migrationBuilder.InsertData(
                table: "Clsrooms",
                columns: new[] { "Id", "Capacity", "RoomNumber" },
                values: new object[,]
                {
                    { 1, 25, "Room-101" },
                    { 2, 35, "Room-202" }
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Computer Engineering" },
                    { 2, "Computer Science" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Age", "City", "Class", "DOB", "Email", "FatherName", "MotherName", "Phone", "StudentName" },
                values: new object[,]
                {
                    { 1, "26", "Amman", "Full Stack Web Development", new DateTime(2000, 9, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "hedaia@school.com", "Khalil", "Jameela", "0797677693", "Hedaia Khalil" },
                    { 2, "16", "Irbid", "10th Grade", new DateTime(2010, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "omar@school.com", "Zaid Mahmoud", "Noor Sami", "0792222222", "Omar Zaid" }
                });

            migrationBuilder.InsertData(
                table: "StudentProfiles",
                columns: new[] { "Id", "Address", "StudentId" },
                values: new object[,]
                {
                    { 1, "Amman - Khalda", 1 },
                    { 2, "Irbid - University St", 2 }
                });

            migrationBuilder.InsertData(
                table: "Teachers",
                columns: new[] { "Id", "DepartmentId", "Email", "Name" },
                values: new object[,]
                {
                    { 1, 1, "oday@school.com", "Oday Fararjeh" },
                    { 2, 2, "emad@school.com", "Emad Atieh" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "ClassroomId", "DepartmentId", "TeacherId", "Title" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, ".NET 10 Web API" },
                    { 2, 2, 2, 2, "Calculus I" }
                });

            migrationBuilder.InsertData(
                table: "Assignments",
                columns: new[] { "Id", "CourseId", "DueDate", "Title" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Build School Web API" },
                    { 2, 2, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sheet 1" }
                });

            migrationBuilder.InsertData(
                table: "Enrollments",
                columns: new[] { "Id", "CourseId", "EnrolledDate", "StudentId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, 2, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 3, 1, new DateTime(2026, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 }
                });

            migrationBuilder.InsertData(
                table: "Exams",
                columns: new[] { "Id", "CourseId", "ExamDate", "Title", "TotalMarks" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "First Months Exam - Web API", 50m },
                    { 2, 2, new DateTime(2027, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Final Exam - Calculus", 100m }
                });

            migrationBuilder.InsertData(
                table: "attendences",
                columns: new[] { "Id", "CourseId", "Date", "IsPresent", "StudentId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1 },
                    { 2, 1, new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2 }
                });

            migrationBuilder.InsertData(
                table: "Grades",
                columns: new[] { "Id", "AssignmentId", "Score", "StudentId" },
                values: new object[,]
                {
                    { 1, 1, 98.5m, 1 },
                    { 2, 1, 89.0m, 2 }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Grades_Assignments_AssignmentId",
                table: "Grades",
                column: "AssignmentId",
                principalTable: "Assignments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grades_Assignments_AssignmentId",
                table: "Grades");

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Exams",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Exams",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "StudentProfiles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "StudentProfiles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "attendences",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "attendences",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Clsrooms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Clsrooms",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.AddForeignKey(
                name: "FK_Grades_Assignments_AssignmentId",
                table: "Grades",
                column: "AssignmentId",
                principalTable: "Assignments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
