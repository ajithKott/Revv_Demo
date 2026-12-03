using Rev_Demo.DTOs;

namespace Rev_Demo.Services.IServices
{
    public interface IAuctionHouseService
    {
        //Task<LcuConfigurationResponseDto?> GetLcuConfigurationByIdAsync(string id, string ruleType = "Map");
        //Task<LcuConfigurationResponseDto?> GetLcuConfigurationByNameAsync(string name, string ruleType = "Map");
        //Task<List<LcuConfigurationResponseDto>> GetAllAuctionHousesAsync();

        ///// <summary>
        ///// Returns flattened FieldRules filtered by ruleType.
        ///// Defaults to "Map" when no ruleType is specified; pass "ALL" to retrieve every rule type.
        ///// </summary>
        //Task<List<LcuFieldRuleDto>?> GetLcuFieldRulesAsync(string id, string ruleType = "Map");

        Task<List<LcuFieldRuleDto>?> GetLcuFieldRulesByNameAsync(string name, string ruleType = "Map");
    }
}
