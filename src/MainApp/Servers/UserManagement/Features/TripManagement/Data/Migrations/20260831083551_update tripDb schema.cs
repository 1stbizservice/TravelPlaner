using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.TripManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class updatetripDbschema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MemberRoom_GroupId_RoomId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_GroupId_Id",
                schema: "apptour",
                table: "Trips",
                columns: new[] { "GroupId", "Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tours_GroupId_Id",
                schema: "apptour",
                table: "Tours",
                columns: new[] { "GroupId", "Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_GroupId_Id",
                schema: "apptour",
                table: "Rooms",
                columns: new[] { "GroupId", "Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoom_GroupId_RoomId_GroupMemberId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "GroupId", "RoomId", "GroupMemberId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Trips_GroupId_Id",
                schema: "apptour",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_Tours_GroupId_Id",
                schema: "apptour",
                table: "Tours");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_GroupId_Id",
                schema: "apptour",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_MemberRoom_GroupId_RoomId_GroupMemberId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoom_GroupId_RoomId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "GroupId", "RoomId" });
        }
    }
}
