using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace UserManagement.Migrations
{
    /// <inheritdoc />
    public partial class newgroupentities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "appgroup");

            migrationBuilder.CreateTable(
                name: "AppGroup",
                schema: "appgroup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OwnerId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Tier = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedBy = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppGroup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppGroupMember",
                schema: "appgroup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: true),
                    InvitedEmail = table.Column<string>(type: "text", nullable: false),
                    GroupRole = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppGroupMember", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppGroupsMembers",
                schema: "appgroup",
                columns: table => new
                {
                    GroupsId = table.Column<int>(type: "integer", nullable: false),
                    MembersId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppGroupsMembers", x => new { x.GroupsId, x.MembersId });
                    table.ForeignKey(
                        name: "FK_AppGroupsMembers_AppGroupMember_MembersId",
                        column: x => x.MembersId,
                        principalSchema: "appgroup",
                        principalTable: "AppGroupMember",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppGroupsMembers_AppGroup_GroupsId",
                        column: x => x.GroupsId,
                        principalSchema: "appgroup",
                        principalTable: "AppGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppGroupsMembers_MembersId",
                schema: "appgroup",
                table: "AppGroupsMembers",
                column: "MembersId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppGroupsMembers",
                schema: "appgroup");

            migrationBuilder.DropTable(
                name: "AppGroupMember",
                schema: "appgroup");

            migrationBuilder.DropTable(
                name: "AppGroup",
                schema: "appgroup");
        }
    }
}
