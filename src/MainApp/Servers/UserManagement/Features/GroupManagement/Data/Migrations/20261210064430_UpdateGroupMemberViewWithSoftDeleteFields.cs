using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.GroupManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGroupMemberViewWithSoftDeleteFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            const string sql = """
                            CREATE OR REPLACE VIEW appgroup."View_AppGroupMembers" AS
                            SELECT
                                        g."Id" AS "GroupId", g."Name" AS "GroupName", g."OwnerId", g."Description" AS "GroupDescription"
                                        , m."Id" AS "MemberId", m."UserId", m."GroupRole", m."Name" AS "MemberName", m."DeletedAt" AS "MemberDeletedAt", m."DeletionId" AS "MemberDeletionId",  g."DeletedAt" AS "GroupDeletedAt", g."DeletionId" AS "GroupDeletionId"
                            FROM appgroup."Groups" g
                                JOIN appgroup."Members" m ON (g."Id" = m."GroupId");

                        """;
            migrationBuilder.Sql(sql);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""drop view appgroup."View_AppGroupMembers";""");
        }
    }
}
