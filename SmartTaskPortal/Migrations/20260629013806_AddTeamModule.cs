using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartTaskPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddTeamModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedUserId",
                table: "Teams");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignedUserId",
                table: "Teams",
                type: "TEXT",
                nullable: true);
        }
    }
}
