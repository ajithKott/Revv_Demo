using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class FieldMapping
{
    public string? Source { get; set; }

    public string? Target { get; set; }

    public string? CurrentType { get; set; }

    public string? NewType { get; set; }

    public List<string>? Transform { get; set; }

    public List<MapCase>? Cases { get; set; }

    public string? Default { get; set; }

    public LookupRule? Lookup { get; set; }

    public string? Select { get; set; }

    public List<FieldMapping>? Mapping { get; set; }

    public string? CodeTarget { get; set; }

    public string? DescriptionTarget { get; set; }

    public Dictionary<string, ReasonCode>? Mappings { get; set; }

    public ReasonCode? DefaultReason { get; set; }
}
