using OnlineShop.Models;
using OnlineShop.Implementations.HashPasswordService;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace OnlineShop.Data;


// генерация первых значений чтобы бд не была пустая
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, ILogger logger, IConfiguration config)
    {
        if (!await db.Users.AnyAsync())
        {
            var users = new List<User>
            {
                new()
                {
                    UserName = "admin_12ad",
                    Email = "admin@shop.com",
                    HashPassword = await HashPasswordServ.PasswordHashAsync(config["Seed:AdminPassword"]!
                            ?? throw new InvalidOperationException("Seed:AdminPassword не задан в appsettings")),
                    FirstName = "Админ",
                    SurName = "Админов",
                    MiddleName = "Админович",
                    Role = Roles.Admin
                },

                new()
                {
                    UserName = "testuser",
                    Email = "test@shop.com",
                    HashPassword = await HashPasswordServ.PasswordHashAsync("secretOneTwoFree"),
                    FirstName = "Иван",
                    SurName = "Иванов",
                    MiddleName = "Иванович",
                    Role = Roles.User
                },

                new()
                {
                    UserName = "vasya",
                    Email = "vasya@shop.com",
                    HashPassword = await HashPasswordServ.PasswordHashAsync("swtw_4124"),
                    FirstName = "Василий",
                    SurName = "Петров",
                    MiddleName = "Петрович",
                    Role = Roles.User
                }
            };

            db.Users.AddRange(users);
            await db.SaveChangesAsync();
            logger.LogInformation($"Seed: добавлено {users.Count} пользователей");
        }


        if (!await db.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new() { Name = "Электроника", Slug = "elektronika" },
                new() { Name = "Смартфоны", Slug = "smartfony" },
                new() { Name = "Ноутбуки", Slug = "noutbuki" }
            };

            db.Categories.AddRange(categories);
            await db.SaveChangesAsync();

            var elektronika = categories[0];
            var smartfony = categories[1];
            var noutbuki = categories[2];

            smartfony.ParrentId = elektronika.Id;
            noutbuki.ParrentId = elektronika.Id;
            await db.SaveChangesAsync();

            logger.LogInformation($"Seed: добавлено {categories.Count} категорий");
        }


        if (!await db.Products.AnyAsync())
        {
            var smartfony = await db.Categories.FirstAsync(c => c.Slug == "smartfony");
            var noutbuki = await db.Categories.FirstAsync(c => c.Slug == "noutbuki");

            var products = new List<Product>
            {
                new()
                {
                    Name = "iPhone 15",
                    Description = "Смартфон Apple, 128 ГБ",
                    Price = 99990.00m,
                    Stock = 10,
                    CategoryId = smartfony.Id,
                    ImageUrl = "https://avatars.mds.yandex.net/i?id=b4128057a01eedb1e455d8e5c4491e5db0fb4b5f-5285824-images-thumbs&n=13",
                    IsActive = true
                },

                new()
                {
                    Name = "Samsung Galaxy S24",
                    Description = "Смартфон Samsung, 256 ГБ",
                    Price = 89990.00m,
                    Stock = 5,
                    CategoryId = smartfony.Id,
                    ImageUrl = "https://avatars.mds.yandex.net/i?id=7fa349ac26a6b7b0fc97c945e12aec87418ecc57-16452570-images-thumbs&n=13",
                    IsActive = true
                },
                new()
                {
                    Name = "MacBook Pro 14",
                    Description = "Ноутбук Apple, M3 Pro",
                    Price = 249990.00m,
                    Stock = 3,
                    CategoryId = noutbuki.Id,
                    ImageUrl = "https://avatars.mds.yandex.net/i?id=a83c93c67e429e8f2f89e589a78fd2113794b1a9-5849956-images-thumbs&n=13",
                    IsActive = true
                }
            };

            db.Products.AddRange(products);
            await db.SaveChangesAsync();
            logger.LogInformation("Seed: добавлено {Count} товаров", products.Count);
        }
    }
}