using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.GroupManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddsoftdeletefieldsforGroupandGroupMember : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "appgroup",
                table: "Members",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletionId",
                schema: "appgroup",
                table: "Members",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "appgroup",
                table: "Groups",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletionId",
                schema: "appgroup",
                table: "Groups",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "appgroup",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "DeletionId",
                schema: "appgroup",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "appgroup",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "DeletionId",
                schema: "appgroup",
                table: "Groups");
        }
    }
}
