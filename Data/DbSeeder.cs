using Bogus;
using Microsoft.AspNetCore.Identity;
using my_first_app.Models;

namespace my_first_app.Data
{
    public static class DbSeeder
    {
        public static async Task SeedDataAsync(MyAppContext context, UserManager<IdentityUser> userManager)
        {
            // 1. Check if we already have items. If yes, exit early.
            if (context.Items.Any()) return;

            // 2. Try to find your existing user
            var email = "keshan@gmail.com";
            var existingUser = await userManager.FindByEmailAsync(email);

            // 3. Fallback just in case the user got deleted
            if (existingUser == null)
            {
                existingUser = new IdentityUser { UserName = "Keshan", Email = email };
                var result = await userManager.CreateAsync(existingUser, "Keshan@123");
                
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Failed to create seed user: {errors}");
                }
            }

            // 4. Use BOGUS to generate 5,000 fake items
            var itemFaker = new Faker<Item>()
                .RuleFor(i => i.Name, f => f.Commerce.ProductName())
                .RuleFor(i => i.Price, f => decimal.Parse(f.Commerce.Price(5.00m, 1000.00m)))
                .RuleFor(i => i.CreatedAt, f => f.Date.Past(2))
                .RuleFor(i => i.UserId, f => existingUser.Id); // Uses the verified DB ID!

            var fakeItems = itemFaker.Generate(5000); 

            // 5. The Bulk Insert
            await context.Items.AddRangeAsync(fakeItems);
            await context.SaveChangesAsync();
        }
    }
}