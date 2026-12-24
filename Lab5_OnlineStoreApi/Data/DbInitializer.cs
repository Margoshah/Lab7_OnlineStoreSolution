using System.Security.Cryptography;
using System.Text;
using Lab5_OnlineStoreApi.Models;

namespace Lab5_OnlineStoreApi.Data;

public static class DbInitializer
{
    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    public static void Seed(StoreDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Categories.Any())
            return;

        var electronics = new Category { Name = "Электроника", Description = "Ноутбуки, смартфоны и гаджеты" };
        var peripherals = new Category { Name = "Периферия", Description = "Клавиатуры, мыши, мониторы" };
        var books = new Category { Name = "Книги по IT", Description = "Программирование и архитектура ПО" };
        db.Categories.AddRange(electronics, peripherals, books);

        var laptop = new Product { Title = "Ноутбук Ultrabook 15", Price = 2499.90m, StockQuantity = 10, Category = electronics };
        var phone = new Product { Title = "Смартфон Nova X", Price = 1299.00m, StockQuantity = 25, Category = electronics };
        var mouse = new Product { Title = "Беспроводная мышь Pro", Price = 89.50m, StockQuantity = 50, Category = peripherals };
        var keyboard = new Product { Title = "Механическая клавиатура RGB", Price = 195.00m, StockQuantity = 30, Category = peripherals };
        var book = new Product { Title = "CLR via C#", Price = 75.00m, StockQuantity = 15, Category = books };
        db.Products.AddRange(laptop, phone, mouse, keyboard, book);

        var admin = new Customer
        {
            FullName = "Администратор Системы",
            Email = "admin@store.by",
            PasswordHash = HashPassword("Admin123!"),
            Role = "Admin",
            Profile = new CustomerProfile
            {
                Phone = "+375 29 000-00-01",
                ShippingAddress = "г. Минск, ул. Платонова, д. 39",
                LoyaltyLevel = "VIP"
            }
        };

        var client = new Customer
        {
            FullName = "Иванов Алексей Сергеевич",
            Email = "client@store.by",
            PasswordHash = HashPassword("Client123!"),
            Role = "Client",
            Profile = new CustomerProfile
            {
                Phone = "+375 29 111-22-33",
                ShippingAddress = "г. Минск, пр-т Независимости, д. 62",
                LoyaltyLevel = "Gold"
            }
        };

        db.Customers.AddRange(admin, client);

        db.Orders.Add(new Order
        {
            Customer = client,
            Status = "Paid",
            OrderDate = DateTime.UtcNow.AddDays(-1),
            OrderItems = new List<OrderItem>
            {
                new() { Product = laptop, Quantity = 1, UnitPrice = laptop.Price },
                new() { Product = mouse, Quantity = 2, UnitPrice = mouse.Price }
            }
        });

        db.SaveChanges();
    }
}
