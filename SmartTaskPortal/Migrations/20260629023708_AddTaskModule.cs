using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartTaskPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedUserId",
                table: "TaskItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignedUserId",
                table: "TaskItems",
                type: "TEXT",
                nullable: true);
        }
    }
}
