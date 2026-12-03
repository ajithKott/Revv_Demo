using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;


namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class FieldRule
{
    public string Type { get; set; } = string.Empty;

    public string? Handler { get; set; }

    public List<FieldMapping>? Fields { get; set; }
}
