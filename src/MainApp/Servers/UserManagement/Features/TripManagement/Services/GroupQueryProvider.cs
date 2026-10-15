using Dapper;
using Microsoft.Data.SqlClient;
using Npgsql;
using Tp.GroupManagement.Service;

namespace Tp.TripManagement.Services;

public class SqlViewGroupQueryProvider(string connectionString, string schema, string viewName) : IGroupQueryProvider
{
    public async Task<IEnumerable<AppGroupMemberDto>> GetGroupMembers(Guid GroupId, int UserId, CancellationToken ct)
    {
        var prams = new Dictionary<string, Guid>() {["GroupId"]=GroupId};
        var res = await GetCmd<AppGroupMemberDto>("\"MemberId\", \"GroupId\", \"UserId\", \"MemberName\", \"GroupRole\"  ", ct, prams, UserId);
        return res;
        //public record AppGroupMemberDto(Guid MemberId, Guid GroupId, int UserId, string MemberName, AppMemberRole GroupRole );

    }

    public async Task<IEnumerable<AppGroupDto>> GetGroups(int UserId, CancellationToken ct)
    {
        return await GetCmd<AppGroupDto>("\"GroupId\" , \"OwnerId\", \"GroupName\", \"GroupDescription\"",ct, default,  UserId );
    }

    private async Task<IEnumerable<DTO>> GetCmd<DTO>(string fields, CancellationToken ct, Dictionary<string, Guid>? keyIds=null,   int? UserId = null)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var sql = $"SELECT {fields} FROM {schema}.\"{viewName}\" where 1=1 ";
        // if (UserId is not null)
        // {
        //     sql += $" and \"UserId\" = {UserId}";
        // }
        var parameters = new DynamicParameters();

        if (keyIds is not null)
        {
            foreach(var key in keyIds.Keys)
        {
            sql += $" and \"{key}\"=@{key}";
            parameters.Add(key, keyIds[key]);
            Console.WriteLine(keyIds[key]);
        }
        }
        Console.WriteLine(sql);


        var cmd =  new CommandDefinition(sql, parameters: parameters, cancellationToken: ct);

        return await conn.QueryAsync<DTO>(cmd);

    }
}