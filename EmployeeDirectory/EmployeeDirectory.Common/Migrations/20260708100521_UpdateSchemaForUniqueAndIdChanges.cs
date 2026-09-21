using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeDirectory.Common.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSchemaForUniqueAndIdChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProjectID",
                table: "Projects",
                newName: "ProjectId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Locations_Departments",
                newName: "LocationDepartmentId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Employees_Roles",
                newName: "EmployeeRoleId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Employees_Projects",
                newName: "EmployeeProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_RoleName",
                table: "Roles",
                column: "RoleName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Locations_LocationName",
                table: "Locations",
                column: "LocationName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_EmployeeNumber",
                table: "Employees",
                column: "EmployeeNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_DepartmentName",
                table: "Departments",
                column: "DepartmentName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Roles_RoleName",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Locations_LocationName",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Employees_EmployeeNumber",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Departments_DepartmentName",
                table: "Departments");

            migrationBuilder.RenameColumn(
                name: "ProjectId",
                table: "Projects",
                newName: "ProjectID");

            migrationBuilder.RenameColumn(
                name: "LocationDepartmentId",
                table: "Locations_Departments",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "EmployeeRoleId",
                table: "Employees_Roles",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "EmployeeProjectId",
                table: "Employees_Projects",
                newName: "Id");
        }
    }
}
