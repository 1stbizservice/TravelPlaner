using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Features.GroupManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGroupMemberViewSoftDeleteFilter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            const string sql = """
                CREATE OR REPLACE VIEW appgroup."View_AppGroupMembers" AS
                SELECT
                            g."Id" AS "GroupId", g."Name" AS "GroupName", g."OwnerId", g."Description" AS "GroupDescription"
                            , m."Id" AS "MemberId", m."UserId", m."GroupRole", m."Name" AS "MemberName"
                FROM appgroup."Groups" g
                    JOIN appgroup."Members" m ON (g."Id" = m."GroupId")
                    WHERE g."DeletedAt" IS NULL AND m."DeletedAt" IS NULL;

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
