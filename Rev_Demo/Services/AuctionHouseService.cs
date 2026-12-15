using Rev_Demo.DTOs;
using Rev_Demo.Repositories;
using Rev_Demo.Request;
using Rev_Demo.Services.IServices;

namespace Rev_Demo.Services;

public class AuctionHouseService : IAuctionHouseService
{
    private readonly IAuctionHouseRepository _auctionHouseRepository;
    private readonly ILogger<AuctionHouseService> _logger;

    public AuctionHouseService(IAuctionHouseRepository auctionHouseRepository, ILogger<AuctionHouseService> logger)
    {
        _auctionHouseRepository = auctionHouseRepository;
        _logger = logger;
    }


    public async Task<List<string>> GetAuctionHouseNamesAsync()
    {
        _logger.LogInformation("Starting GetAuctionHouseNamesAsync in service layer.");

        try
        {
            var names = await _auctionHouseRepository.GetAuctionHouseNamesAsync();
            if (names == null || names.Count == 0)
            {
                _logger.LogWarning("No Auction House names were found in the repository.");
            }
            else
            {
                _logger.LogInformation("Successfully retrieved {Count} Auction House names from the repository.", names.Count);
            }
            return names;

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, "An error occurred while fetching Auction House names from the repository.");
            throw; // Rethrow the exception to be handled by the controller or higher-level middleware
        }
    }


    public async Task<List<string>> GetLcuRuleTypesByNameAsync(string name)
    {

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Auction House name cannot be null or whitespace.", nameof(name));
        }
        _logger.LogDebug("Starting GetLcuRuleTypesByNameAsync in service layer for '{AuctionHouseName}'.", name);

        try
        {
            var ruleTypes = await _auctionHouseRepository.GetLcuRuleTypesByNameAsync(name);
            _logger.LogDebug("Service layer received {Count} LCU Rule Types for '{AuctionHouseName}'.",
            ruleTypes?.Count ?? 0, name);

            return ruleTypes;

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, "An error occurred while fetching LCU Rule Types for Auction House '{AuctionHouseName}'.", name);
            throw; // Rethrow the exception to be handled by the controller or higher-level middleware
        }
    }


    public async Task<List<LcuRuleGroupResponseDto>> GetLcuFieldRulesByNameAsync(string name, string ruleType = "Map")
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Auction House name cannot be null or whitespace.", nameof(name));
        }

        _logger.LogDebug("Starting GetLcuFieldRulesByNameAsync in service layer for '{AuctionHouseName}' (RuleType: '{RuleType}').",
        name, ruleType);


        try
        {
            var ruleGroups = await _auctionHouseRepository.GetLcuFieldRulesByNameAsync(name, ruleType);

            _logger.LogDebug("Service layer received {GroupCount} LCU rule group(s) for '{AuctionHouseName}' (RuleType: '{RuleType}').",
                ruleGroups?.Count ?? 0, name, ruleType);

            return ruleGroups;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message,
                "Error occurred in AuctionHouseService.GetLcuFieldRulesByNameAsync for '{AuctionHouseName}' (RuleType: '{RuleType}').",
                name, ruleType);
            throw;
        }
    }


    public async Task<bool> AddOrUpdateLcuFieldRulesAsync(string name,string ruleType,List<LcuFieldRuleUpdateDto> fields)
    {
        _logger.LogDebug(
            "Starting AddOrUpdateLcuFieldRulesAsync in service layer for '{AuctionHouseName}' (RuleType: '{RuleType}', FieldCount: {FieldCount}).",
            name, ruleType, fields?.Count ?? 0);

        try
        {
            var isUpdated = await _auctionHouseRepository.AddOrUpdateLcuFieldRulesAsync(name, ruleType, fields);

            _logger.LogDebug(
                "Service layer completed AddOrUpdateLcuFieldRulesAsync for '{AuctionHouseName}' (RuleType: '{RuleType}') with result: {Success}.",
                name, ruleType, isUpdated);

            return isUpdated;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message,
                "Error occurred in AuctionHouseService.AddOrUpdateLcuFieldRulesAsync for '{AuctionHouseName}' (RuleType: '{RuleType}').",
                name, ruleType);
            throw;
        }
    }

    public async Task<bool> DeleteLcuFieldRuleAsync(string name,string ruleType,string source)
    {
        _logger.LogDebug("Starting DeleteLcuFieldRuleAsync in service layer for '{AuctionHouseName}' (RuleType: '{RuleType}', Source: '{Source}').",
        name, ruleType, source);

        try
        {
            var isDeleted = await _auctionHouseRepository.DeleteLcuFieldRuleAsync(name, ruleType, source);

            _logger.LogDebug(
                "Service layer completed DeleteLcuFieldRuleAsync for '{AuctionHouseName}' (RuleType: '{RuleType}', Source: '{Source}') with result: {Success}.",
                name, ruleType, source, isDeleted);

            return isDeleted;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message,
                "Error occurred in AuctionHouseService.DeleteLcuFieldRuleAsync for '{AuctionHouseName}' (RuleType: '{RuleType}', Source: '{Source}').",
                name, ruleType, source);
            throw;
        }
    }


    public async Task<bool> AddOrUpdateFormatArrayMapAsync(string name,string ruleType,List<FormatArrayMapUpdateDto> fields)
    {
        _logger.LogDebug("Starting AddOrUpdateFormatArrayMapAsync in service layer for '{AuctionHouseName}' (RuleType: '{RuleType}', FieldCount: {FieldCount}).",
                         name, ruleType, fields?.Count ?? 0);

        try
        {
            var result = await _auctionHouseRepository.AddOrUpdateFormatArrayMapAsync(name, ruleType, fields);

            _logger.LogDebug(
                "Service layer completed AddOrUpdateFormatArrayMapAsync for '{AuctionHouseName}' (RuleType: '{RuleType}') with result: {Success}.",
                name, ruleType, result);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error occurred in AuctionHouseService.AddOrUpdateFormatArrayMapAsync for '{AuctionHouseName}' (RuleType: '{RuleType}').",
                name, ruleType);

            throw;
        }
    }



    public async Task<bool> DeleteFormatArrayMapParentAsync(string name,string ruleType,string parentSource)
    {
        _logger.LogDebug("Starting DeleteFormatArrayMapParentAsync in service layer for '{AuctionHouseName}' (RuleType: '{RuleType}', ParentSource: '{ParentSource}').",
            name, ruleType, parentSource);

        try
        {
            var result = await _auctionHouseRepository.DeleteFormatArrayMapParentAsync(name, ruleType, parentSource);

            _logger.LogDebug("Service layer completed DeleteFormatArrayMapParentAsync for '{AuctionHouseName}' (ParentSource: '{ParentSource}') with result: {Success}.",
                name, parentSource, result);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error occurred in AuctionHouseService.DeleteFormatArrayMapParentAsync for '{AuctionHouseName}' (RuleType: '{RuleType}', ParentSource: '{ParentSource}').",
                name, ruleType, parentSource);

            throw;
        }
    }


    public async Task<bool> DeleteFormatArrayMapChildAsync(string name,string ruleType,string parentSource,string? mappingSource,string? mappingDefault,string? mappingTarget)
    {
        _logger.LogDebug("Starting DeleteFormatArrayMapChildAsync in service layer for '{AuctionHouseName}' (RuleType: '{RuleType}', ParentSource: '{ParentSource}').",
            name, ruleType, parentSource);

        try
        {
            var result = await _auctionHouseRepository.DeleteFormatArrayMapChildAsync( name,ruleType,parentSource,mappingSource,mappingDefault,mappingTarget);

            _logger.LogDebug(
                "Service layer completed DeleteFormatArrayMapChildAsync for '{AuctionHouseName}' (ParentSource: '{ParentSource}') with result: {Success}.",
                name, parentSource, result);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error occurred in AuctionHouseService.DeleteFormatArrayMapChildAsync for '{AuctionHouseName}' (RuleType: '{RuleType}', ParentSource: '{ParentSource}').",
                name, ruleType, parentSource);

            throw;
        }
    }


}


