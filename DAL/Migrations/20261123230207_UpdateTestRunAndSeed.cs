using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTestRunAndSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestRuns_TestSuites_TestSuiteId",
                table: "TestRuns");

            migrationBuilder.DropColumn(
                name: "TestRunId",
                table: "TestRuns");

            migrationBuilder.AlterColumn<int>(
                name: "TestSuiteId",
                table: "TestRuns",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "TestRuns",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "TestSuitesId",
                table: "TestRuns",
                type: "int",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "Role", "UserName" },
                values: new object[,]
                {
                    { 10, "admin@qa.com", "admin", "Admin QA" },
                    { 11, "lead@qa.com", "qa lead", "Tester Lead" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestRuns_TestSuitesId",
                table: "TestRuns",
                column: "TestSuitesId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestRuns_TestSuites_TestSuiteId",
                table: "TestRuns",
                column: "TestSuiteId",
                principalTable: "TestSuites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TestRuns_TestSuites_TestSuitesId",
                table: "TestRuns",
                column: "TestSuitesId",
                principalTable: "TestSuites",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestRuns_TestSuites_TestSuiteId",
                table: "TestRuns");

            migrationBuilder.DropForeignKey(
                name: "FK_TestRuns_TestSuites_TestSuitesId",
                table: "TestRuns");

            migrationBuilder.DropIndex(
                name: "IX_TestRuns_TestSuitesId",
                table: "TestRuns");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DropColumn(
                name: "TestSuitesId",
                table: "TestRuns");

            migrationBuilder.AlterColumn<int>(
                name: "TestSuiteId",
                table: "TestRuns",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "TestRuns",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<int>(
                name: "TestRunId",
                table: "TestRuns",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_TestRuns_TestSuites_TestSuiteId",
                table: "TestRuns",
                column: "TestSuiteId",
                principalTable: "TestSuites",
                principalColumn: "Id");
        }
    }
}
