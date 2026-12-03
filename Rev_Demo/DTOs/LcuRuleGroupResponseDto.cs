using System.Text.Json.Serialization;

namespace Rev_Demo.DTOs
{
    /// <summary>
    /// Groups field rules under a single top-level Type (e.g., "Map") so Type is not repeated on every field.
    /// </summary>
    public class LcuRuleGroupResponseDto
    {
        public string Type { get; set; } = string.Empty;

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Handler { get; set; }

        public List<LcuFieldRuleDto> Fields { get; set; } = new();
    }
}
