using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoCodePlatform.Web.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabaseSchema_AddJsonColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Tables",
                table: "DatabaseSchemas",
                newName: "TablesJson");

            migrationBuilder.RenameColumn(
                name: "Relations",
                table: "DatabaseSchemas",
                newName: "ConnectionsJson");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TablesJson",
                table: "DatabaseSchemas",
                newName: "Tables");

            migrationBuilder.RenameColumn(
                name: "ConnectionsJson",
                table: "DatabaseSchemas",
                newName: "Relations");
        }
    }
}
