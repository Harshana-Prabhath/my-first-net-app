using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace my_first_app.Models
{
    public class Item
    {
        public int Id { get; set;  }
        public string Name { get; set; }

        [Precision(18, 2)]
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }

        public string UserId { get; set; }
        public IdentityUser User { get; set; }

    }
}
