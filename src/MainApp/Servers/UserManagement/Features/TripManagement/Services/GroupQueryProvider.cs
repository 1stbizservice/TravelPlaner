using Dapper;
using Npgsql;
using Tp.GroupManagement.GroupScoped;

namespace Tp.TripManagement.Services;

public class SqlViewGroupQueryProvider(string connectionString, string schema, string viewName) : IGSQueryProvider
{
    public async Task<IEnumerable<UserGroupMember>> GetGroupMembers(Guid GroupId, int UserId, CancellationToken ct)
    {
        // \"GroupDeletedAt\", \"GroupDeletionId\"
        var prams = new Dictionary<string, Guid>() {["GroupId"]=GroupId};
        var res = await GetCmd<UserGroupMember>("\"MemberId\", \"GroupId\", \"UserId\", \"MemberName\", \"GroupRole\",  (\"OwnerId\" =  \"UserId\") AS \"IsOwner\" ", ct,UserId, prams);

        return res;
        //public record AppGroupMemberDto(Guid MemberId, Guid GroupId, int UserId, string MemberName, AppMemberRole GroupRole );

    }

    public async Task<IEnumerable<UserGroup>> GetGroups(int UserId, CancellationToken ct)
    {
        //, \"MemberDeletedAt\", \"MemberDeletionId\"
        return await GetCmd<UserGroup>("\"GroupId\" , \"OwnerId\", \"GroupName\", \"GroupDescription\" ",ct, UserId, default   );
    }

    private async Task<IEnumerable<DTO>> GetCmd<DTO>(string fields, CancellationToken ct, int UserId, Dictionary<string, Guid>? keyIds=null)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var sql = $"SELECT {fields} FROM {schema}.\"{viewName}\" where \"UserId\" = @UserId ";

        var parameters = new DynamicParameters();
        parameters.Add("UserId", UserId);

        if (keyIds is not null)
        {
            foreach(var key in keyIds.Keys)
        {
            sql += $" and \"{key}\"=@{key}";
            parameters.Add(key, keyIds[key]);
        }
        }

        var cmd =  new CommandDefinition(sql, parameters: parameters, cancellationToken: ct);

        return await conn.QueryAsync<DTO>(cmd);

    }
}