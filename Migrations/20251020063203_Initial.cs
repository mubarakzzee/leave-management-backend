using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Leave_Management.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpNo = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeaveRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    LeaveType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DecisionAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Department", "EmpNo", "FullName", "IsActive", "Role" },
                values: new object[,]
                {
                    { 1, "HR", "EMP000001", "Employee 1", true, "HR Exec" },
                    { 2, "Finance", "EMP000002", "Employee 2", true, "Analyst" },
                    { 3, "Sales", "EMP000003", "Employee 3", true, "AE" },
                    { 4, "Engineering", "EMP000004", "Employee 4", true, "SDE" },
                    { 5, "HR", "EMP000005", "Employee 5", true, "HR Exec" },
                    { 6, "Finance", "EMP000006", "Employee 6", true, "Analyst" },
                    { 7, "Sales", "EMP000007", "Employee 7", true, "AE" },
                    { 8, "Engineering", "EMP000008", "Employee 8", true, "SDE" },
                    { 9, "HR", "EMP000009", "Employee 9", true, "HR Exec" },
                    { 10, "Finance", "EMP000010", "Employee 10", true, "Analyst" },
                    { 11, "Sales", "EMP000011", "Employee 11", true, "AE" },
                    { 12, "Engineering", "EMP000012", "Employee 12", true, "SDE" },
                    { 13, "HR", "EMP000013", "Employee 13", true, "HR Exec" },
                    { 14, "Finance", "EMP000014", "Employee 14", true, "Analyst" },
                    { 15, "Sales", "EMP000015", "Employee 15", true, "AE" },
                    { 16, "Engineering", "EMP000016", "Employee 16", true, "SDE" },
                    { 17, "HR", "EMP000017", "Employee 17", true, "HR Exec" },
                    { 18, "Finance", "EMP000018", "Employee 18", true, "Analyst" },
                    { 19, "Sales", "EMP000019", "Employee 19", true, "AE" },
                    { 20, "Engineering", "EMP000020", "Employee 20", true, "SDE" },
                    { 21, "HR", "EMP000021", "Employee 21", true, "HR Exec" },
                    { 22, "Finance", "EMP000022", "Employee 22", true, "Analyst" },
                    { 23, "Sales", "EMP000023", "Employee 23", true, "AE" },
                    { 24, "Engineering", "EMP000024", "Employee 24", true, "SDE" },
                    { 25, "HR", "EMP000025", "Employee 25", true, "HR Exec" },
                    { 26, "Finance", "EMP000026", "Employee 26", true, "Analyst" },
                    { 27, "Sales", "EMP000027", "Employee 27", true, "AE" },
                    { 28, "Engineering", "EMP000028", "Employee 28", true, "SDE" },
                    { 29, "HR", "EMP000029", "Employee 29", true, "HR Exec" },
                    { 30, "Finance", "EMP000030", "Employee 30", true, "Analyst" },
                    { 31, "Sales", "EMP000031", "Employee 31", true, "AE" },
                    { 32, "Engineering", "EMP000032", "Employee 32", true, "SDE" },
                    { 33, "HR", "EMP000033", "Employee 33", true, "HR Exec" },
                    { 34, "Finance", "EMP000034", "Employee 34", true, "Analyst" },
                    { 35, "Sales", "EMP000035", "Employee 35", true, "AE" },
                    { 36, "Engineering", "EMP000036", "Employee 36", true, "SDE" },
                    { 37, "HR", "EMP000037", "Employee 37", true, "HR Exec" },
                    { 38, "Finance", "EMP000038", "Employee 38", true, "Analyst" },
                    { 39, "Sales", "EMP000039", "Employee 39", true, "AE" },
                    { 40, "Engineering", "EMP000040", "Employee 40", true, "SDE" },
                    { 41, "HR", "EMP000041", "Employee 41", true, "HR Exec" },
                    { 42, "Finance", "EMP000042", "Employee 42", true, "Analyst" },
                    { 43, "Sales", "EMP000043", "Employee 43", true, "AE" },
                    { 44, "Engineering", "EMP000044", "Employee 44", true, "SDE" },
                    { 45, "HR", "EMP000045", "Employee 45", true, "HR Exec" },
                    { 46, "Finance", "EMP000046", "Employee 46", true, "Analyst" },
                    { 47, "Sales", "EMP000047", "Employee 47", true, "AE" },
                    { 48, "Engineering", "EMP000048", "Employee 48", true, "SDE" },
                    { 49, "HR", "EMP000049", "Employee 49", true, "HR Exec" },
                    { 50, "Finance", "EMP000050", "Employee 50", true, "Analyst" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Department",
                table: "Employees",
                column: "Department");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_EmpNo",
                table: "Employees",
                column: "EmpNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_EmployeeId_Status",
                table: "LeaveRequests",
                columns: new[] { "EmployeeId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_StartDate_EndDate",
                table: "LeaveRequests",
                columns: new[] { "StartDate", "EndDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaveRequests");

            migrationBuilder.DropTable(
                name: "Employees");
        }
    }
}
