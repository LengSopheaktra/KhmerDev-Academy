using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BackendApi.Models;

public class Category
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Catename { get; set; } = string.Empty;
    public string Cateremark { get; set; } = string.Empty;
    public string Catecode { get; set; } = "Pheaktra";
    public int Userid { get; set; } = 1;
}

public class Product
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string CateId { get; set; } = string.Empty;
    public string Proname { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Discount { get; set; } = 0;
    public int Stock { get; set; } = 50;
    public string Photo { get; set; } = string.Empty;
}

public class OrderItem
{
    public string ProductId { get; set; } = string.Empty;
    public string Proname { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public int Qty { get; set; }
    public decimal LineTotal { get; set; }
}

public class Order
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string OrderNo { get; set; } = string.Empty;
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalUsd { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
