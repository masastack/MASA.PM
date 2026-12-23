using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MASA.PM.Infrastructure.EFCore.PostgreSql.Migrations
{
    public partial class addapprepositorybranch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Branch",
                table: "Apps",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "main",
                comment: "Branch");

            migrationBuilder.AddColumn<string>(
                name: "RepositoryUrl",
                table: "Apps",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                comment: "RepositoryUrl");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Branch",
                table: "Apps");

            migrationBuilder.DropColumn(
                name: "RepositoryUrl",
                table: "Apps");
        }
    }
}