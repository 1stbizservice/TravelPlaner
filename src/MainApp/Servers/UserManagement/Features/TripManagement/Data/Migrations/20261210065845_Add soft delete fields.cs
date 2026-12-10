using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.TripManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class Addsoftdeletefields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "apptour",
                table: "Trips",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletionId",
                schema: "apptour",
                table: "Trips",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "apptour",
                table: "Tours",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletionId",
                schema: "apptour",
                table: "Tours",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "apptour",
                table: "Rooms",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletionId",
                schema: "apptour",
                table: "Rooms",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "apptour",
                table: "MemberRoom",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletionId",
                schema: "apptour",
                table: "MemberRoom",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "apptour",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "DeletionId",
                schema: "apptour",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "apptour",
                table: "Tours");

            migrationBuilder.DropColumn(
                name: "DeletionId",
                schema: "apptour",
                table: "Tours");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "apptour",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "DeletionId",
                schema: "apptour",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "apptour",
                table: "MemberRoom");

            migrationBuilder.DropColumn(
                name: "DeletionId",
                schema: "apptour",
                table: "MemberRoom");
        }
    }
}
