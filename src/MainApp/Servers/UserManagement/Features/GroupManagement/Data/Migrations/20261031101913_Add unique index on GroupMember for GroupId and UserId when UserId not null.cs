using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.GroupManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdduniqueindexonGroupMemberforGroupIdandUserIdwhenUserIdnotnull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Members_UserId_GroupId",
                schema: "appgroup",
                table: "Members",
                columns: new[] { "UserId", "GroupId" },
                unique: true,
                filter: " \"UserId\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Members_UserId_GroupId",
                schema: "appgroup",
                table: "Members");
        }
    }
}
