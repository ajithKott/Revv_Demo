using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class MapCondition
{
    public string? Equals { get; set; }

    public List<string>? In { get; set; }
}
