using Rev_Demo.DTOs;
using Rev_Demo.Models;
using Rev_Demo.Repositories;
using Rev_Demo.Services.IServices;

namespace Rev_Demo.Services
{
    public class AuctionHouseService : IAuctionHouseService
    {

        private readonly IAuctionHouseRepository _auctionHouseRepositroy;

        public AuctionHouseService(IAuctionHouseRepository auctionHouseRepositroy)
        {
            _auctionHouseRepositroy = auctionHouseRepositroy;
        }

        public async Task<LcuConfigurationResponseDto?> GetLcuConfigurationByIdAsync(string id)
        {
            var document = await _auctionHouseRepositroy.GetLcuConfigurationByIdAsync(id);
            return document is null ? null : MapToDto(document);
        }

        public async Task<LcuConfigurationResponseDto?> GetLcuConfigurationByNameAsync(string name)
        {
            var document = await _auctionHouseRepositroy.GetLcuConfigurationByNameAsync(name);
            return document is null ? null : MapToDto(document);
        }

        public async Task<List<LcuConfigurationResponseDto>> GetAllAuctionHousesAsync()
        {
            var documents = await _auctionHouseRepositroy.GetAllAuctionHousesSummaryAsync();
            return documents.Select(MapToDto).ToList();
        }

        private static LcuConfigurationResponseDto MapToDto(AuctionHouseDocument doc)
        {
            return new LcuConfigurationResponseDto
            {
                AuctionHouseId = doc.Id ?? string.Empty,
                Name = doc.Name,
                Category = doc.Category,
                IsActive = doc.IsActive,
                LcuConfiguration = doc.LcuConfiguration
            };
        }
    }
}
