using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using my_first_app.Models;

namespace my_first_app.Data
{
    public class MyAppContext : IdentityDbContext<IdentityUser>
    {
        public MyAppContext(DbContextOptions<MyAppContext>options) : base(options)
        {
        }

        public DbSet<Item> Items { get; set; }
    }
}
