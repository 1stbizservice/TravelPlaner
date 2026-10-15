using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.TripManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class changetourschema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "apptour");

            migrationBuilder.CreateTable(
                name: "Tours",
                schema: "apptour",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedBy = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tours", x => x.Id);
                    table.CheckConstraint("CK_Tours_Status", " \"Status\" IN ('Planning','OnGoing','Archived') ");
                });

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
                name: "Trips",
                schema: "apptour",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TourId = table.Column<Guid>(type: "uuid", nullable: false),
                    Location = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    DateFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    DateTo = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedBy = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trips", x => x.Id);
                    table.UniqueConstraint("AK_Trips_Id_TourId", x => new { x.Id, x.TourId });
                    table.CheckConstraint("CK_Trips_DateRange", " \"DateTo\" >= \"DateFrom\" ");
                    table.ForeignKey(
                        name: "FK_Trips_Tours_TourId",
                        column: x => x.TourId,
                        principalSchema: "apptour",
                        principalTable: "Tours",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                schema: "apptour",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TripId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Capacity = table.Column<int>(type: "integer", nullable: false, defaultValue: 2)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.UniqueConstraint("AK_Rooms_Id_TripId", x => new { x.Id, x.TripId });
                    table.CheckConstraint("CK_Rooms_Capacity", " \"Capacity\" > 0 ");
                    table.ForeignKey(
                        name: "FK_Rooms_Trips_TripId",
                        column: x => x.TripId,
                        principalSchema: "apptour",
                        principalTable: "Trips",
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
                    TourId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomId = table.Column<Guid>(type: "uuid", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_TripId_Name",
                schema: "apptour",
                table: "Rooms",
                columns: new[] { "TripId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tours_OwnerId_Status",
                schema: "apptour",
                table: "Tours",
                columns: new[] { "OwnerId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Trips_TourId_DateFrom",
                schema: "apptour",
                table: "Trips",
                columns: new[] { "TourId", "DateFrom" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MemberRoomTrips",
                schema: "apptour");

            migrationBuilder.DropTable(
                name: "Members",
                schema: "apptour");

            migrationBuilder.DropTable(
                name: "Rooms",
                schema: "apptour");

            migrationBuilder.DropTable(
                name: "Trips",
                schema: "apptour");

            migrationBuilder.DropTable(
                name: "Tours",
                schema: "apptour");
        }
    }
}
