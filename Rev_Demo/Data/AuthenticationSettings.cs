using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class AuthenticationSettings
{
    public string Type { get; set; } = string.Empty;

    public string? Username { get; set; }

    public string? Password { get; set; }

    public string? Key { get; set; }

    public string? Value { get; set; }
}
