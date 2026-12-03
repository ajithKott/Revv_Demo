using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class ReasonCode
{
    public string Code { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
