using BackendApi.Models;
using MongoDB.Driver;

namespace BackendApi.Services;

public class MongoDbService
{
    public IMongoCollection<Category> Categories { get; }
    public IMongoCollection<Product> Products { get; }
    public IMongoCollection<Order> Orders { get; }

    public MongoDbService(IConfiguration config)
    {
        var conn = config["MongoDbSettings:ConnectionString"] ?? "mongodb://127.0.0.1:27017";
        var dbName = config["MongoDbSettings:DatabaseName"] ?? "vy_pos_local";

        var client = new MongoClient(conn);
        var database = client.GetDatabase(dbName);

        Categories = database.GetCollection<Category>("categories");
        Products = database.GetCollection<Product>("products");
        Orders = database.GetCollection<Order>("orders");
    }

    public async Task SeedDefaultDataAsync()
    {
        if (await Categories.CountDocumentsAsync(_ => true) > 0) return;

        var c1 = new Category { Catename = "Coffee", Cateremark = "កាហ្វេក្តៅ & ត្រជាក់", Catecode = "Pheaktra", Userid = 1 };
        var c2 = new Category { Catename = "Frappe", Cateremark = "ភេសជ្ជៈក្រឡុក", Catecode = "Pheaktra", Userid = 1 };
        var c3 = new Category { Catename = "Bakery", Cateremark = "នំប៉័ង & ខេក", Catecode = "Pheaktra", Userid = 1 };

        await Categories.InsertManyAsync(new[] { c1, c2, c3 });

        await Products.InsertManyAsync(new[]
        {
            new Product
            {
                CateId = c2.Id!, Proname = "Oreo Frappe", Price = 4.20m, Discount = 10m, Stock = 30,
                Photo = "https://images.unsplash.com/photo-1541658016709-82535e94bc69?w=600&h=600&fit=crop&q=80"
            },
            new Product
            {
                CateId = c1.Id!, Proname = "Iced Latte", Price = 2.50m, Discount = 0m, Stock = 45,
                Photo = "https://images.unsplash.com/photo-1517701550927-30cf4ba1dba5?w=600&h=600&fit=crop&q=80"
            },
            new Product
            {
                CateId = c1.Id!, Proname = "Iced Americano", Price = 2.00m, Discount = 0m, Stock = 50,
                Photo = "https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?w=600&h=600&fit=crop&q=80"
            },
            new Product
            {
                CateId = c2.Id!, Proname = "Matcha Cream Frappe", Price = 3.80m, Discount = 5m, Stock = 25,
                Photo = "https://images.unsplash.com/photo-1536256263959-770b48d82b0a?w=600&h=600&fit=crop&q=80"
            },
            new Product
            {
                CateId = c3.Id!, Proname = "Butter Croissant", Price = 1.90m, Discount = 0m, Stock = 20,
                Photo = "https://images.unsplash.com/photo-1555507036-ab1f4038808a?w=600&h=600&fit=crop&q=80"
            }
        });
    }
}
