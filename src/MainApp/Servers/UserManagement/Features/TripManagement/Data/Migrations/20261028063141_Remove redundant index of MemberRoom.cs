using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.TripManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveredundantindexofMemberRoom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MemberRoom_GroupId_RoomId_GroupMemberId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.DropIndex(
                name: "IX_MemberRoom_TripId_GroupMemberId_GroupId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoom_TripId",
                schema: "apptour",
                table: "MemberRoom",
                column: "TripId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MemberRoom_TripId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoom_GroupId_RoomId_GroupMemberId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "GroupId", "RoomId", "GroupMemberId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoom_TripId_GroupMemberId_GroupId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "TripId", "GroupMemberId", "GroupId" });
        }
    }
}
