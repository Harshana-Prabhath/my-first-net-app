using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using my_first_app.Models;

namespace my_first_app.Controllers
{
    public class ItemsController : Controller
    {
        public IActionResult Overview()
        {
            var item = new Item() { Name = "Keyboard" };
            return View(item);
        } 
        [HttpGet("items/edit/{itemNo}")]
        public IActionResult Edit(int itemNo,[FromQuery] Item queryItems)
        {
            return Ok(new { itemNo=itemNo, Id= queryItems.Id, Name=queryItems.Name});
        }
    }
}
