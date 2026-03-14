using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using my_first_app.DTO;
using my_first_app.Models;
using my_first_app.Services;

namespace my_first_app.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IItemsService _itemService;

        public ItemsController(IItemsService itemsService)
        {
            _itemService = itemsService;
        }

        [HttpGet("my-items")]
        public async Task<IActionResult> GetMyItems()
        {
            var userId   = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if(userId == null) return Unauthorized();

            var result = await _itemService.GetUserItemsAsync(userId);

            return Ok(result);
        }


        [HttpGet("profile-data")]
        public async Task<IActionResult> GetProfileData()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null) return Unauthorized();

            var result = await _itemService.GetUserPorfileAsync(userId);

            return Ok(result);
            
        }
    
        [HttpGet("{id}")]
        public async Task<IActionResult> GetItemById(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null) return Unauthorized();

            var item = await _itemService.GetItembyIdAscync(id, userId);
            if (item == null)
            {
                return NotFound(new { message = "Item not found or you do not have access to it." });
            }

            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateItem(int id, [FromBody] UpdateItemDto updateItemDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if(userId == null) return Unauthorized();

            var result = await _itemService.UpdateItemAsync(id, updateItemDto, userId);

            if (result == null)
            {
                return NotFound(new { message = "Item not found or you do not have access to it." });
            }

            return Ok(result);
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteItem(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if(userId == null) return Unauthorized();

            var result = await _itemService.DeleteItemAsync(id, userId);
            if (!result)
            {
                return NotFound(new { message = "Item not found or you do not have access to it." });
            }

            return Ok(new { message = "Item deleted successfully." });
        

        }



        [HttpGet("paged-items")]
        public async Task<IActionResult> GetPagedItems(int pageNumber = 1, int pageSize = 10) 
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null) return Unauthorized();

            var result = await _itemService.GetUserItemsPagedAsync(userId, pageNumber, pageSize);
            return Ok(result);
        }
    }
    
}
