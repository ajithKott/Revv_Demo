using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class EventFieldRequirement
{
    public string EventCode { get; set; } = string.Empty;

    public List<string> RequiredFields { get; set; } = [];
}
