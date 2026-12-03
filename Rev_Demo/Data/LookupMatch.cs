using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class LookupMatch
{
    public string Source { get; set; } = string.Empty;

    public string DbField { get; set; } = string.Empty;
}
