using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ChangeX.DAL.Database;
using ChangeX.DAL.Entities;

namespace ChangeX.BLL.Seeding
{
    // Creates the first admin account when the database has no admin yet,
    // so a fresh install can log in. Runs once and does nothing after that.
    public static class AdminSeeder
    {
        public static async Task SeedAsync(ApplicationContext db, IConfiguration config)
        {
            if (await db.Users.AnyAsync(u => u.SystemRole))
                return;

            var email = config["SeedAdmin:Email"] ?? "admin@changeflow.com";
            var password = config["SeedAdmin:Password"] ?? "Admin@123";

            // Every user belongs to a client, so the admin gets an internal one.
            var company = new Client
            {
                ID = Guid.NewGuid(),
                Name = "ChangeFlow",
                Email = email,
                ContactInfo = "-",
                Description = "Internal company account"
            };

            var admin = new User
            {
                ID = Guid.NewGuid(),
                Name = "Admin",
                Email = email,
                PhoneNumber = "0000000000",
                SystemRole = true,
                ClientID = company.ID
            };
            admin.Password = new PasswordHasher<User>().HashPassword(admin, password);

            db.Clients.Add(company);
            db.Users.Add(admin);
            await db.SaveChangesAsync();
        }
    }
}
