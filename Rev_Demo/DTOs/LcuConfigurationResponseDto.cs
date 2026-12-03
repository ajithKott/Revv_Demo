using Rev_Demo.Models;

namespace Rev_Demo.DTOs
{
    public class LcuConfigurationResponseDto
    {
        public string AuctionHouseId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public LcuConfiguration? LcuConfiguration { get; set; }

        public List<LcuFieldRuleDto> FieldRules { get; set; } = new();
    }
}
