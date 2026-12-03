using Rev_Demo.DTOs;
using Rev_Demo.Models;

namespace Rev_Demo.Repositories;

public interface IAuctionHouseRepository
{


    Task<List<LcuRuleGroupResponseDto>> GetLcuFieldRulesByNameAsync(string name, string ruleType = "Map");

}