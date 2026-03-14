using System.Formats.Asn1;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using my_first_app.Data;
using my_first_app.DTO;

namespace my_first_app.Services
{
    public class ItemService : IItemsService
    {
        private readonly MyAppContext _context;
        private readonly UserManager <IdentityUser> _userManager;

        public ItemService(MyAppContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<UserItemsResponseDto> GetUserItemsAsync(string userId)
        {
            try
            {
                var items = await _context.Items.Where(i => i.UserId == userId).OrderByDescending(i => i.CreatedAt).Select(i => new ItemDto
                {
                    Id=i.Id,
                    Name=i.Name,
                    Price=i.Price,
                    CreatedAt=i.CreatedAt
                }).ToListAsync();

                return new UserItemsResponseDto
                {
                    IsSuccess = true,
                    Message = "Items retrieved successfully.",
                    Items = items
                };
            }
            catch (Exception ex)
            {
                return new UserItemsResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error occurred while retrieving items: {ex.Message}"
                };
            }
        }
    
       
        public async Task<UserProfileDto> GetUserPorfileAsync(string userId)
        {
            var  user = await _userManager.FindByIdAsync(userId);

            if(user == null) return null;

            return new UserProfileDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                
            };
            
        }
    
        public async Task<ItemDto> GetItembyIdAscync(int itemId, string userId)
        {

            var item = await _context.Items.Where(i => i.Id == itemId && i.UserId == userId).Select(i => new ItemDto
            {
                Id = i.Id,
                Name = i.Name,
                Price = i.Price,
                CreatedAt = i.CreatedAt
            }).FirstOrDefaultAsync();

            return item;
        }

        public async Task<ItemDto> UpdateItemAsync(int itemId, UpdateItemDto updateItemDto, string userId)
        {
            var item = await _context.Items.FirstOrDefaultAsync(i => i.Id == itemId && i.UserId == userId);
            if (item == null) return null;

            item.Name = updateItemDto.Name;
            item.Price = updateItemDto.Price;

            await _context.SaveChangesAsync();

            return new ItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Price = item.Price,
                CreatedAt = item.CreatedAt,
            };


        }
    
        public async Task<bool> DeleteItemAsync(int itemId, string userId)
        {

            var item = await _context.Items.FirstOrDefaultAsync(i => i.Id == itemId && i.UserId == userId);
            if( item == null) return false;

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
            return true;
            
        }

        public async Task<PagedResultDto<ItemDto>> GetUserItemsPagedAsync(string userId, int pageNumber, int pageSize)
        {

            var query = _context.Items.Where(i => i.UserId == userId).OrderByDescending(i => i.CreatedAt);

            var totalCount = await query.CountAsync();

            var skipAmount = (pageNumber - 1 ) * pageSize;

            var items = await query.Skip(skipAmount).Take(pageSize).Select(i => new ItemDto
            {
                Id = i.Id,
                Name = i.Name,
                Price = i.Price,
                CreatedAt = i.CreatedAt,
            }).ToListAsync();

            return new PagedResultDto<ItemDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            
        }
    }
}