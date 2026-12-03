using Rev_Demo.DTOs;

namespace Rev_Demo.Services.IServices
{
    public interface IAuctionHouseService
    {
        Task<LcuConfigurationResponseDto?> GetLcuConfigurationByIdAsync(string id);
        Task<LcuConfigurationResponseDto?> GetLcuConfigurationByNameAsync(string name);
        Task<List<LcuConfigurationResponseDto>> GetAllAuctionHousesAsync();
    }
}
