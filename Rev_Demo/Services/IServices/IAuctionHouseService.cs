using Rev_Demo.DTOs;
using Rev_Demo.Request;

namespace Rev_Demo.Services.IServices
{
    public interface IAuctionHouseService
    {


        Task<List<LcuRuleGroupResponseDto>> GetLcuFieldRulesByNameAsync(string name, string ruleType = "Map");

        Task<bool> AddOrUpdateLcuFieldRulesAsync(string name,string ruleType,List<LcuFieldRuleUpdateDto> fields);

        Task<bool> DeleteLcuFieldRuleAsync(string name,string ruleType,string source);
        Task<List<string>> GetAuctionHouseNamesAsync();

        Task<List<string>> GetLcuRuleTypesByNameAsync(string name);

        Task<bool> AddOrUpdateFormatArrayMapAsync(string name,string ruleType,List<FormatArrayMapUpdateDto> fields);

        Task<bool> DeleteFormatArrayMapParentAsync(string name,string ruleType,string parentSource);

        Task<bool> DeleteFormatArrayMapChildAsync(string name, string ruleType,string parentSource,string? mappingSource,string? mappingDefault,string? mappingTarget);


    }
}
