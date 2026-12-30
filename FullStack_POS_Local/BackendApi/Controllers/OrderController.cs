using BackendApi.Models;
using BackendApi.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace BackendApi.Controllers;

public record CheckoutCartItem(string ProductId, int Qty);
public record CheckoutRequest(List<CheckoutCartItem> Items);

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly MongoDbService _mongo;

    public OrderController(MongoDbService mongo)
    {
        _mongo = mongo;
    }

    [HttpGet]
    public async Task<IActionResult> GetRecent()
    {
        var data = await _mongo.Orders.Find(_ => true)
            .SortByDescending(o => o.CreatedAt)
            .Limit(20)
            .ToListAsync();
        return Ok(new { success = true, data });
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest req)
    {
        if (req.Items == null || req.Items.Count == 0)
            return BadRequest(new { success = false, message = "Cart is empty." });

        var orderItems = new List<OrderItem>();
        decimal grandTotal = 0;

        foreach (var line in req.Items)
        {
            var prod = await _mongo.Products.Find(p => p.Id == line.ProductId).FirstOrDefaultAsync();
            if (prod == null || line.Qty <= 0) continue;

            var unitNet = Math.Round(prod.Price * (1 - prod.Discount / 100m), 2);
            var lineTotal = unitNet * line.Qty;
            grandTotal += lineTotal;

            orderItems.Add(new OrderItem
            {
                ProductId = prod.Id!,
                Proname = prod.Proname,
                UnitPrice = prod.Price,
                Discount = prod.Discount,
                Qty = line.Qty,
                LineTotal = lineTotal
            });

            // Atomic stock decrement in MongoDB ($inc)
            var stockUpdate = Builders<Product>.Update.Inc(p => p.Stock, -line.Qty);
            await _mongo.Products.UpdateOneAsync(p => p.Id == prod.Id, stockUpdate);
        }

        var order = new Order
        {
            OrderNo = $"INV-{DateTime.UtcNow:yyyyMMdd-HHmmss}",
            Items = orderItems,
            TotalUsd = Math.Round(grandTotal, 2),
            CreatedAt = DateTime.UtcNow
        };

        await _mongo.Orders.InsertOneAsync(order);
        return Created($"/api/order/{order.Id}", new { success = true, data = order });
    }
}
