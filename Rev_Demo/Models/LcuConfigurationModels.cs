using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace Rev_Demo.Models;

/// <summary>
/// Represents the full Life Cycle Updates (LCU) configuration block inside an Auction House document.
/// </summary>
[BsonIgnoreExtraElements]
public class LcuConfiguration
{
    [BsonElement("Uri")]
    public string Uri { get; set; } = string.Empty;

    [BsonElement("Schema")]
    public List<SchemaDefinition> Schema { get; set; } = new();

    [BsonElement("FieldRules")]
    [JsonIgnore]
    public List<RuleGroup> FieldRules { get; set; } = new();

    [BsonElement("ResponseRules")]
    public List<RuleGroup> ResponseRules { get; set; } = new();

    [BsonElement("EventValidationRule")]
    public EventValidationRule? EventValidationRule { get; set; }

    [BsonElement("ActiveVersion")]
    public string ActiveVersion { get; set; } = string.Empty;

    [BsonElement("TimeZone")]
    public string TimeZone { get; set; } = string.Empty;
}

/// <summary>
/// Represents a JSON or XSD schema file entry in LCUConfiguration.Schema.
/// </summary>
[BsonIgnoreExtraElements]
public class SchemaDefinition
{
    [BsonElement("Path")]
    public string Path { get; set; } = string.Empty;

    [BsonElement("Version")]
    public string Version { get; set; } = string.Empty;

    [BsonElement("DataType")]
    public string DataType { get; set; } = string.Empty;
}

/// <summary>
/// Groups mapping rules by execution type:
/// "Map", "ConditionalMap", "RelationalMap", "FormatArrayMap", "CustomMap", or "ReasonMap".
/// </summary>
[BsonIgnoreExtraElements]
public class RuleGroup
{
    [BsonElement("Type")]
    public string Type { get; set; } = string.Empty;

    // Populated when Type == "CustomMap" (e.g., "IaaCustomMapHandler")
    [BsonElement("Handler")]
    public string? Handler { get; set; }

    [BsonElement("Fields")]
    public List<FieldMappingRule> Fields { get; set; } = new();
}

/// <summary>
/// Unified mapping rule supporting all rule types across FieldRules and ResponseRules.
/// </summary>
[BsonIgnoreExtraElements]
public class FieldMappingRule
{
    [BsonElement("Source")]
    public string? Source { get; set; }

    [BsonElement("Target")]
    public string? Target { get; set; }

    [BsonElement("Transform")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? Transform { get; set; }

    [BsonElement("Default")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Default { get; set; }

    [BsonElement("Cases")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<ConditionalCase>? Cases { get; set; }

    [BsonElement("Lookup")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RelationalLookup? Lookup { get; set; }

    [BsonElement("Select")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Select { get; set; }

    [BsonElement("Mapping")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<FieldMappingRule>? Mapping { get; set; }

    [BsonElement("CodeTarget")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CodeTarget { get; set; }

    [BsonElement("DescriptionTarget")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DescriptionTarget { get; set; }

    [BsonElement("Mappings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, ReasonDetail>? Mappings { get; set; }

    [BsonElement("DefaultReason")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ReasonDetail? DefaultReason { get; set; }
}

/// <summary>
/// Represents a single If/Then branch inside a ConditionalMap rule.
/// </summary>
[BsonIgnoreExtraElements]
public class ConditionalCase
{
    [BsonElement("If")]
    public ConditionExpression? If { get; set; }

    // Literal output value (e.g., "Dropoff", "true", or null)
    [BsonElement("Then")]
    public string? Then { get; set; }

    // Dynamic field reference used in ResponseRules (e.g., "RejectReasonCode")
    [BsonElement("ThenFrom")]
    public string? ThenFrom { get; set; }
}

/// <summary>
/// Evaluates either exact match ("Equals") or set membership ("In").
/// </summary>
[BsonIgnoreExtraElements]
public class ConditionExpression
{
    [BsonElement("Equals")]
    public string? EqualsValue { get; set; }

    [BsonElement("In")]
    public List<string>? In { get; set; }
}

/// <summary>
/// Defines a lookup query against another MongoDB collection during RelationalMap execution.
/// </summary>
[BsonIgnoreExtraElements]
public class RelationalLookup
{
    [BsonElement("Collection")]
    public string Collection { get; set; } = string.Empty;

    [BsonElement("Match")]
    public List<LookupMatchCondition> Match { get; set; } = new();
}

[BsonIgnoreExtraElements]
public class LookupMatchCondition
{
    [BsonElement("Source")]
    public string Source { get; set; } = string.Empty;

    [BsonElement("DbField")]
    public string DbField { get; set; } = string.Empty;
}

/// <summary>
/// Error code and description pair used in ReasonMap.
/// </summary>
[BsonIgnoreExtraElements]
public class ReasonDetail
{
    [BsonElement("Code")]
    public string Code { get; set; } = string.Empty;

    [BsonElement("Description")]
    public string Description { get; set; } = string.Empty;
}

/// <summary>
/// Defines required incoming fields per LCU event code (e.g., ASGN, SAL4, HDRQ).
/// </summary>
[BsonIgnoreExtraElements]
public class EventValidationRule
{
    [BsonElement("Type")]
    public string Type { get; set; } = string.Empty;

    [BsonElement("EventSourcePath")]
    public string EventSourcePath { get; set; } = string.Empty;

    [BsonElement("EventCodeField")]
    public string EventCodeField { get; set; } = string.Empty;

    [BsonElement("Fields")]
    public List<EventRequiredFieldRule> Fields { get; set; } = new();
}

[BsonIgnoreExtraElements]
public class EventRequiredFieldRule
{
    [BsonElement("EventCode")]
    public string EventCode { get; set; } = string.Empty;

    [BsonElement("RequiredFields")]
    public List<string> RequiredFields { get; set; } = new();
}