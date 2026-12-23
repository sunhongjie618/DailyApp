using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DailyApp.WebApi.Migrations
{
    public partial class AddUserEmailSet : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserEmail",
                table: "T_WaitInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserEmail",
                table: "T_WaitInfos");
        }
    }
}
