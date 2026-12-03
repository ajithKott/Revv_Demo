using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class LcuConfiguration
{
    public string? Uri { get; set; }

    public List<SchemaDefinition>? Schema { get; set; }

    public List<FieldRule>? FieldRules { get; set; }

    public List<FieldRule>? ResponseRules { get; set; }

    public EventValidationRule? EventValidationRule { get; set; }

    public string? ActiveVersion { get; set; }

    public string? TimeZone { get; set; }
}
