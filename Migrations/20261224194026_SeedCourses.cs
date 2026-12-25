using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FlashaApiDemo.Migrations;

/// <inheritdoc />
public partial class _20261224194026_SeedCourses : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Courses",
            columns: table => new
            {
                CourseId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Coursename = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                DurationHours = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Courses", x => x.CourseId);
            });

        migrationBuilder.InsertData(
            table: "Courses",
            columns: new[] { "CourseId", "Coursename", "DurationHours" },
            values: new object[,]
            {
                { 1, "C#", 30 },
                { 2, "ASP.NET Core", 40 },
                { 3, "SQL Server", 25 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Courses");
    }
}
