using Rev_Demo.DTOs;
using Rev_Demo.Repositories;
using Rev_Demo.Request;
using Rev_Demo.Services.IServices;

namespace Rev_Demo.Services;

public class AuctionHouseService : IAuctionHouseService
{
    private readonly IAuctionHouseRepository _auctionHouseRepository;

    public AuctionHouseService(IAuctionHouseRepository auctionHouseRepository)
    {
        _auctionHouseRepository = auctionHouseRepository;
    }


    public async Task<List<LcuRuleGroupResponseDto>> GetLcuFieldRulesByNameAsync(string name, string ruleType = "Map")
    {
        return await _auctionHouseRepository.GetLcuFieldRulesByNameAsync(name, ruleType);
    }


    public async Task<bool> AddOrUpdateLcuFieldRulesAsync(string name,string ruleType,List<LcuFieldRuleUpdateDto> fields)
    {
        return await _auctionHouseRepository.AddOrUpdateLcuFieldRulesAsync(name, ruleType, fields);
    }

    public async Task<bool> DeleteLcuFieldRuleAsync(string name,string ruleType,string source)
    {
        return await _auctionHouseRepository.DeleteLcuFieldRuleAsync(name, ruleType, source);
    }

    public async Task<List<string>> GetAuctionHouseNamesAsync()
    {
        return await _auctionHouseRepository.GetAuctionHouseNamesAsync();
    }

    public async Task<List<string>> GetLcuRuleTypesByNameAsync(string name)
    {
        return await _auctionHouseRepository.GetLcuRuleTypesByNameAsync(name);
    }
}


