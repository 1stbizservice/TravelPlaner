using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.TripManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class altertoursentitiesimplementgroupIddenorm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_Trips_TripId",
                schema: "apptour",
                table: "Rooms");

            migrationBuilder.DropForeignKey(
                name: "FK_Trips_Tours_TourId",
                schema: "apptour",
                table: "Trips");

            migrationBuilder.DropTable(
                name: "MemberRoomTrips",
                schema: "apptour");

            migrationBuilder.DropTable(
                name: "Members",
                schema: "apptour");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Trips_Id_TourId",
                schema: "apptour",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_Trips_TourId_DateFrom",
                schema: "apptour",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_Tours_OwnerId_Status",
                schema: "apptour",
                table: "Tours");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Rooms_Id_TripId",
                schema: "apptour",
                table: "Rooms");

            migrationBuilder.AddColumn<Guid>(
                name: "GroupId",
                schema: "apptour",
                table: "Trips",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "GroupId",
                schema: "apptour",
                table: "Tours",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "GroupId",
                schema: "apptour",
                table: "Rooms",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Trips_GroupId_Id",
                schema: "apptour",
                table: "Trips",
                columns: new[] { "GroupId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Tours_GroupId_Id",
                schema: "apptour",
                table: "Tours",
                columns: new[] { "GroupId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Rooms_GroupId_Id",
                schema: "apptour",
                table: "Rooms",
                columns: new[] { "GroupId", "Id" });

            migrationBuilder.CreateTable(
                name: "MemberRoom",
                schema: "apptour",
                columns: table => new
                {
                    GroupMemberId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomId = table.Column<Guid>(type: "uuid", nullable: false),
                    GroupId = table.Column<Guid>(type: "uuid", nullable: false),
                    TripId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberRoom", x => new { x.RoomId, x.GroupMemberId });
                    table.UniqueConstraint("AK_MemberRoom_GroupId_GroupMemberId", x => new { x.GroupId, x.GroupMemberId });
                    table.ForeignKey(
                        name: "FK_MemberRoom_Rooms_GroupId_RoomId",
                        columns: x => new { x.GroupId, x.RoomId },
                        principalSchema: "apptour",
                        principalTable: "Rooms",
                        principalColumns: new[] { "GroupId", "Id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MemberRoom_Trips_TripId",
                        column: x => x.TripId,
                        principalSchema: "apptour",
                        principalTable: "Trips",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Trips_GroupId_TourId_DateFrom",
                schema: "apptour",
                table: "Trips",
                columns: new[] { "GroupId", "TourId", "DateFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_Tours_GroupId_Id_OwnerId_Status",
                schema: "apptour",
                table: "Tours",
                columns: new[] { "GroupId", "Id", "OwnerId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_GroupId_TripId",
                schema: "apptour",
                table: "Rooms",
                columns: new[] { "GroupId", "TripId" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoom_GroupId_RoomId",
                schema: "apptour",
                table: "MemberRoom",
                columns: new[] { "GroupId", "RoomId" });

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
                name: "FK_Rooms_Trips_GroupId_TripId",
                schema: "apptour",
                table: "Rooms",
                columns: new[] { "GroupId", "TripId" },
                principalSchema: "apptour",
                principalTable: "Trips",
                principalColumns: new[] { "GroupId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_Tours_GroupId_TourId",
                schema: "apptour",
                table: "Trips",
                columns: new[] { "GroupId", "TourId" },
                principalSchema: "apptour",
                principalTable: "Tours",
                principalColumns: new[] { "GroupId", "Id" },
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_Trips_GroupId_TripId",
                schema: "apptour",
                table: "Rooms");

            migrationBuilder.DropForeignKey(
                name: "FK_Trips_Tours_GroupId_TourId",
                schema: "apptour",
                table: "Trips");

            migrationBuilder.DropTable(
                name: "MemberRoom",
                schema: "apptour");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Trips_GroupId_Id",
                schema: "apptour",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_Trips_GroupId_TourId_DateFrom",
                schema: "apptour",
                table: "Trips");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Tours_GroupId_Id",
                schema: "apptour",
                table: "Tours");

            migrationBuilder.DropIndex(
                name: "IX_Tours_GroupId_Id_OwnerId_Status",
                schema: "apptour",
                table: "Tours");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Rooms_GroupId_Id",
                schema: "apptour",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_GroupId_TripId",
                schema: "apptour",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "GroupId",
                schema: "apptour",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "GroupId",
                schema: "apptour",
                table: "Tours");

            migrationBuilder.DropColumn(
                name: "GroupId",
                schema: "apptour",
                table: "Rooms");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Trips_Id_TourId",
                schema: "apptour",
                table: "Trips",
                columns: new[] { "Id", "TourId" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Rooms_Id_TripId",
                schema: "apptour",
                table: "Rooms",
                columns: new[] { "Id", "TripId" });

            migrationBuilder.CreateTable(
                name: "Members",
                schema: "apptour",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TourId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                    table.UniqueConstraint("AK_Members_Id_TourId", x => new { x.Id, x.TourId });
                    table.ForeignKey(
                        name: "FK_Members_Tours_TourId",
                        column: x => x.TourId,
                        principalSchema: "apptour",
                        principalTable: "Tours",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MemberRoomTrips",
                schema: "apptour",
                columns: table => new
                {
                    TripId = table.Column<Guid>(type: "uuid", nullable: false),
                    MemberId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomId = table.Column<Guid>(type: "uuid", nullable: false),
                    TourId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberRoomTrips", x => new { x.TripId, x.MemberId });
                    table.ForeignKey(
                        name: "FK_MemberRoomTrips_Members_MemberId_TourId",
                        columns: x => new { x.MemberId, x.TourId },
                        principalSchema: "apptour",
                        principalTable: "Members",
                        principalColumns: new[] { "Id", "TourId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MemberRoomTrips_Rooms_RoomId_TripId",
                        columns: x => new { x.RoomId, x.TripId },
                        principalSchema: "apptour",
                        principalTable: "Rooms",
                        principalColumns: new[] { "Id", "TripId" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MemberRoomTrips_Trips_TripId_TourId",
                        columns: x => new { x.TripId, x.TourId },
                        principalSchema: "apptour",
                        principalTable: "Trips",
                        principalColumns: new[] { "Id", "TourId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Trips_TourId_DateFrom",
                schema: "apptour",
                table: "Trips",
                columns: new[] { "TourId", "DateFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_Tours_OwnerId_Status",
                schema: "apptour",
                table: "Tours",
                columns: new[] { "OwnerId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoomTrips_MemberId_TourId",
                schema: "apptour",
                table: "MemberRoomTrips",
                columns: new[] { "MemberId", "TourId" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoomTrips_RoomId",
                schema: "apptour",
                table: "MemberRoomTrips",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoomTrips_RoomId_TripId",
                schema: "apptour",
                table: "MemberRoomTrips",
                columns: new[] { "RoomId", "TripId" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoomTrips_TourId_MemberId",
                schema: "apptour",
                table: "MemberRoomTrips",
                columns: new[] { "TourId", "MemberId" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberRoomTrips_TripId_TourId",
                schema: "apptour",
                table: "MemberRoomTrips",
                columns: new[] { "TripId", "TourId" });

            migrationBuilder.CreateIndex(
                name: "IX_Members_TourId_UserId",
                schema: "apptour",
                table: "Members",
                columns: new[] { "TourId", "UserId" },
                unique: true,
                filter: " \"UserId\" IS NOT NULL ");

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_Trips_TripId",
                schema: "apptour",
                table: "Rooms",
                column: "TripId",
                principalSchema: "apptour",
                principalTable: "Trips",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_Tours_TourId",
                schema: "apptour",
                table: "Trips",
                column: "TourId",
                principalSchema: "apptour",
                principalTable: "Tours",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
