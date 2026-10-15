using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.GroupManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class removegroupsofgroupMembernow1member1group : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppGroupsMembers",
                schema: "appgroup");

            migrationBuilder.DropColumn(
                name: "TourId",
                schema: "appgroup",
                table: "Groups");

            migrationBuilder.AddColumn<Guid>(
                name: "GroupId",
                schema: "appgroup",
                table: "Members",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Members_GroupId",
                schema: "appgroup",
                table: "Members",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Groups_GroupId",
                schema: "appgroup",
                table: "Members",
                column: "GroupId",
                principalSchema: "appgroup",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Members_Groups_GroupId",
                schema: "appgroup",
                table: "Members");

            migrationBuilder.DropIndex(
                name: "IX_Members_GroupId",
                schema: "appgroup",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "GroupId",
                schema: "appgroup",
                table: "Members");

            migrationBuilder.AddColumn<Guid>(
                name: "TourId",
                schema: "appgroup",
                table: "Groups",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "AppGroupsMembers",
                schema: "appgroup",
                columns: table => new
                {
                    GroupsId = table.Column<Guid>(type: "uuid", nullable: false),
                    MembersId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppGroupsMembers", x => new { x.GroupsId, x.MembersId });
                    table.ForeignKey(
                        name: "FK_AppGroupsMembers_Groups_GroupsId",
                        column: x => x.GroupsId,
                        principalSchema: "appgroup",
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppGroupsMembers_Members_MembersId",
                        column: x => x.MembersId,
                        principalSchema: "appgroup",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppGroupsMembers_MembersId",
                schema: "appgroup",
                table: "AppGroupsMembers",
                column: "MembersId");
        }
    }
}
