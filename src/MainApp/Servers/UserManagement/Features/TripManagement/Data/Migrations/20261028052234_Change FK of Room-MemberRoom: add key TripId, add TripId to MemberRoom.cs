using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.TripManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeFKofRoomMemberRoomaddkeyTripIdaddTripIdtoMemberRoom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MemberRoom_Rooms_GroupId_RoomId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberRoom_Trips_TripId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_MemberRoom_GroupId_GroupMemberId_RoomId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MemberRoom",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.DropIndex(
                name: "IX_MemberRoom_RoomId_GroupMemberId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.DropIndex(
                name: "IX_MemberRoom_TripId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.AlterColumn<Guid>(
                name: "TripId",
                schema: "apptour",
                table: "MemberRoom",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Rooms_GroupId_Id_TripId",
                schema: "apptour",
                table: "Rooms",
                columns: new[] { "GroupId", "Id", "TripId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_MemberRoom",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "GroupId", "TripId", "GroupMemberId" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoom_GroupId_RoomId_TripId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "GroupId", "RoomId", "TripId" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoom_TripId_GroupMemberId_GroupId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "TripId", "GroupMemberId", "GroupId" });

            migrationBuilder.AddForeignKey(
                name: "FK_MemberRoom_Rooms_GroupId_RoomId_TripId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "GroupId", "RoomId", "TripId" },
                principalSchema: "apptour",
                principalTable: "Rooms",
                principalColumns: new[] { "GroupId", "Id", "TripId" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberRoom_Trips_TripId",
                schema: "apptour",
                table: "MemberRoom",
                column: "TripId",
                principalSchema: "apptour",
                principalTable: "Trips",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MemberRoom_Rooms_GroupId_RoomId_TripId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberRoom_Trips_TripId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Rooms_GroupId_Id_TripId",
                schema: "apptour",
                table: "Rooms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MemberRoom",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.DropIndex(
                name: "IX_MemberRoom_GroupId_RoomId_TripId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.DropIndex(
                name: "IX_MemberRoom_TripId_GroupMemberId_GroupId",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.AlterColumn<Guid>(
                name: "TripId",
                schema: "apptour",
                table: "MemberRoom",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_MemberRoom_GroupId_GroupMemberId_RoomId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "GroupId", "GroupMemberId", "RoomId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_MemberRoom",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "RoomId", "GroupMemberId" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoom_RoomId_GroupMemberId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "RoomId", "GroupMemberId" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoom_TripId",
                schema: "apptour",
                table: "MemberRoom",
                column: "TripId");

            migrationBuilder.AddForeignKey(
                name: "FK_MemberRoom_Rooms_GroupId_RoomId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "GroupId", "RoomId" },
                principalSchema: "apptour",
                principalTable: "Rooms",
                principalColumns: new[] { "GroupId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberRoom_Trips_TripId",
                schema: "apptour",
                table: "MemberRoom",
                column: "TripId",
                principalSchema: "apptour",
                principalTable: "Trips",
                principalColumn: "Id");
        }
    }
}
