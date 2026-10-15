using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.TripManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class addimageUrltotour : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                schema: "apptour",
                table: "Tours",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                schema: "apptour",
                table: "Tours");
        }
    }
}
