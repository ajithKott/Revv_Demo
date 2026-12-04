//using System.Text.Json.Serialization;
//using Rev_Demo.Models;

//namespace Rev_Demo.DTOs;

///// <summary>
///// Represents a single flattened field rule returned from LCUConfiguration.FieldRules.
///// </summary>
//public class LcuFieldRuleDto
//{
//    public string RuleType { get; set; } = string.Empty;

//    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
//    public string? Handler { get; set; }

//    public string? Source { get; set; }

//    public string? Target { get; set; }

//    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
//    public List<string>? Transform { get; set; }

//    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
//    public string? Default { get; set; }

//    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
//    public List<ConditionalCase>? Cases { get; set; }

//    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
//    public RelationalLookup? Lookup { get; set; }

//    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
//    public string? Select { get; set; }

//    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
//    public List<FieldMappingRule>? Mapping { get; set; }
//}


using Rev_Demo.Models;
using Rev_Demo.Request;
using System.Text.Json.Serialization;

namespace Rev_Demo.DTOs;

/// <summary>
/// Represents an individual field mapping inside a rule group's Fields array.
/// </summary>
public class LcuFieldRuleDto
{
    public string? Source { get; set; }
    public string? Target { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<TransformDto>? Transform { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Default { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<ConditionalCase>? Cases { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RelationalLookup? Lookup { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Select { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<FieldMappingRule>? Mapping { get; set; }
}