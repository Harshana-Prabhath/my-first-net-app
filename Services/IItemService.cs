using my_first_app.DTO;

namespace my_first_app.Services
{
    public interface IItemsService
    {
        Task<UserItemsResponseDto> GetUserItemsAsync(string userId);

        Task<UserProfileDto> GetUserPorfileAsync(string userId);

        Task<ItemDto> GetItembyIdAscync(int itemId, string userId);

        Task<ItemDto> UpdateItemAsync(int itemId, UpdateItemDto updateItemDto, string userId);

        Task<bool> DeleteItemAsync(int itemId, string userId);

        Task<PagedResultDto<ItemDto>> GetUserItemsPagedAsync(string userId, int pageNumber, int pageSize);
    }
}