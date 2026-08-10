using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Migrations
{
    /// <inheritdoc />
    public partial class changeGrouptiertoUserTier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppGroupsMembers_AppGroupMember_MembersId",
                schema: "appgroup",
                table: "AppGroupsMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_AppGroupsMembers_AppGroup_GroupsId",
                schema: "appgroup",
                table: "AppGroupsMembers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppGroupMember",
                schema: "appgroup",
                table: "AppGroupMember");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppGroup",
                schema: "appgroup",
                table: "AppGroup");

            migrationBuilder.RenameTable(
                name: "AppGroupMember",
                schema: "appgroup",
                newName: "Members",
                newSchema: "appgroup");

            migrationBuilder.RenameTable(
                name: "AppGroup",
                schema: "appgroup",
                newName: "Groups",
                newSchema: "appgroup");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Members",
                schema: "appgroup",
                table: "Members",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Groups",
                schema: "appgroup",
                table: "Groups",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppGroupsMembers_Groups_GroupsId",
                schema: "appgroup",
                table: "AppGroupsMembers",
                column: "GroupsId",
                principalSchema: "appgroup",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppGroupsMembers_Members_MembersId",
                schema: "appgroup",
                table: "AppGroupsMembers",
                column: "MembersId",
                principalSchema: "appgroup",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppGroupsMembers_Groups_GroupsId",
                schema: "appgroup",
                table: "AppGroupsMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_AppGroupsMembers_Members_MembersId",
                schema: "appgroup",
                table: "AppGroupsMembers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Members",
                schema: "appgroup",
                table: "Members");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Groups",
                schema: "appgroup",
                table: "Groups");

            migrationBuilder.RenameTable(
                name: "Members",
                schema: "appgroup",
                newName: "AppGroupMember",
                newSchema: "appgroup");

            migrationBuilder.RenameTable(
                name: "Groups",
                schema: "appgroup",
                newName: "AppGroup",
                newSchema: "appgroup");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppGroupMember",
                schema: "appgroup",
                table: "AppGroupMember",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppGroup",
                schema: "appgroup",
                table: "AppGroup",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppGroupsMembers_AppGroupMember_MembersId",
                schema: "appgroup",
                table: "AppGroupsMembers",
                column: "MembersId",
                principalSchema: "appgroup",
                principalTable: "AppGroupMember",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppGroupsMembers_AppGroup_GroupsId",
                schema: "appgroup",
                table: "AppGroupsMembers",
                column: "GroupsId",
                principalSchema: "appgroup",
                principalTable: "AppGroup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
