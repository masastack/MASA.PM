using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MASA.PM.Infrastructure.EFCore.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class appsourceandprojectrepository : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 项目：源码仓库 + 分支（存量项目分支默认 main）
            migrationBuilder.AddColumn<string>(
                name: "Branch",
                table: "Projects",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "main",
                comment: "Branch");

            migrationBuilder.AddColumn<string>(
                name: "RepositoryUrl",
                table: "Projects",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                comment: "RepositoryUrl");

            // 应用：源码中的项目名称 + 环境
            migrationBuilder.AddColumn<string>(
                name: "SourceEnvironment",
                table: "Apps",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                comment: "SourceEnvironment");

            migrationBuilder.AddColumn<string>(
                name: "SourceProjectName",
                table: "Apps",
                type: "varchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                comment: "SourceProjectName");

            // 应用分支：空表示“未配置，使用所属项目的分支”。
            // 上一个迁移曾给存量应用写入 main，这里统一还原为空（等价于继承项目分支，项目默认 main）。
            migrationBuilder.Sql("UPDATE \"Apps\" SET \"Branch\" = '' WHERE \"Branch\" = 'main';");

            migrationBuilder.AlterColumn<string>(
                name: "Branch",
                table: "Apps",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                comment: "Branch",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100,
                oldDefaultValue: "main",
                oldComment: "Branch");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Branch",
                table: "Apps",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "main",
                comment: "Branch",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100,
                oldDefaultValue: "",
                oldComment: "Branch");

            migrationBuilder.Sql("UPDATE \"Apps\" SET \"Branch\" = 'main' WHERE \"Branch\" = '';");

            migrationBuilder.DropColumn(
                name: "Branch",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "RepositoryUrl",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "SourceEnvironment",
                table: "Apps");

            migrationBuilder.DropColumn(
                name: "SourceProjectName",
                table: "Apps");
        }
    }
}