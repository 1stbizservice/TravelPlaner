using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.GroupManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class adddefaultvaluePARTICIPANTforGroupMemver : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "GroupRole",
                schema: "appgroup",
                table: "Members",
                type: "integer",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "integer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "GroupRole",
                schema: "appgroup",
                table: "Members",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 1);
        }
    }
}
