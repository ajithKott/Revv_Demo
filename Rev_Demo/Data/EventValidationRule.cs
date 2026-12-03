using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class EventValidationRule
{
    public string Type { get; set; } = string.Empty;

    public string? EventSourcePath { get; set; }

    public string? EventCodeField { get; set; }

    public List<EventFieldRequirement>? Fields { get; set; }
}
