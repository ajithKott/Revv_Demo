using Rev_Demo.DTOs;

namespace Rev_Demo.Services.IServices
{
    public interface IAuctionHouseService
    {
        

        Task<List<LcuRuleGroupResponseDto>> GetLcuFieldRulesByNameAsync(string name, string ruleType = "Map");
    }
}
