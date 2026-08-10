using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.UserManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class adddevicetypetorefreshToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeviceType",
                schema: "appuser",
                table: "RefreshTokens",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeviceType",
                schema: "appuser",
                table: "RefreshTokens");
        }
    }
}
