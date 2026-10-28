
using System.Text.Json.Serialization;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Tp.Contracts.Group;
[JsonConverter(typeof(JsonStringEnumConverter<AppMemberRole>))]
public enum AppMemberRole
{
    PRIMARY=1, PARTICIPANT=0
}

