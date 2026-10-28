
using System.Text.Json.Serialization;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Tp.Contracts.Group;
[JsonConverter(typeof(JsonStringEnumConverter<AppMemberRole>))]
public enum AppMemberRole
{
    PRIMARY=0, PARTICIPANT=1
}

