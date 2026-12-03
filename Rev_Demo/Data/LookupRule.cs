using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class LookupRule
{
    public string Collection { get; set; } = string.Empty;

    public List<LookupMatch> Match { get; set; } = [];
}
