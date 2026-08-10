using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class addconstraintforrefreshToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReplacedBy",
                schema: "appuser",
                table: "RefreshTokens");

            migrationBuilder.AddColumn<int>(
                name: "RevokedReason",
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
                name: "RevokedReason",
                schema: "appuser",
                table: "RefreshTokens");

            migrationBuilder.AddColumn<string>(
                name: "ReplacedBy",
                schema: "appuser",
                table: "RefreshTokens",
                type: "text",
                nullable: true);
        }
    }
}
