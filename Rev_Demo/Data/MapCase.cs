using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class MapCase
{
    public MapCondition? If { get; set; }

    public string? Then { get; set; }

    public string? ThenFrom { get; set; }
}
