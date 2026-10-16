using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.TripManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeMemberRoomalternateKeytoGroupIdGroupMemberIdRoomId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "AK_MemberRoom_GroupId_GroupMemberId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_MemberRoom_GroupId_GroupMemberId_RoomId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "GroupId", "GroupMemberId", "RoomId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "AK_MemberRoom_GroupId_GroupMemberId_RoomId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_MemberRoom_GroupId_GroupMemberId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "GroupId", "GroupMemberId" });
        }
    }
}
