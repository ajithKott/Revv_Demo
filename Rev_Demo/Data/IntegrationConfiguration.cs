using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class IntegrationConfiguration
{
    public string? Uri { get; set; }

    public string? Protocol { get; set; }

    public string? Method { get; set; }

    public string? ContentType { get; set; }

    public string? ActiveVersion { get; set; }

    public string? ActiveDataType { get; set; }

    public AuthenticationSettings? Authentication { get; set; }

    public List<SchemaDefinition>? RequestSchemas { get; set; }

    public List<SchemaDefinition>? ResponseSchemas { get; set; }

    public List<FieldRule>? FieldRules { get; set; }

    public List<FieldRule>? ResponseRules { get; set; }
}
