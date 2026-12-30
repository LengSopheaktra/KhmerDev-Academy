using BackendApi.Models;
using BackendApi.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly MongoDbService _mongo;

    public ProductController(MongoDbService mongo)
    {
        _mongo = mongo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? cateId)
    {
        var filter = string.IsNullOrWhiteSpace(cateId)
            ? Builders<Product>.Filter.Empty
            : Builders<Product>.Filter.Eq(p => p.CateId, cateId);

        var data = await _mongo.Products.Find(filter).ToListAsync();
        return Ok(new { success = true, data });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Product req)
    {
        if (string.IsNullOrWhiteSpace(req.Proname) || req.Price <= 0)
            return UnprocessableEntity(new { statusCode = 422, message = "Proname and positive Price are required." });

        req.Id = null;
        await _mongo.Products.InsertOneAsync(req);
        return Created($"/api/product/{req.Id}", new { statusCode = 201, data = req });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] Product req)
    {
        req.Id = id;
        var res = await _mongo.Products.ReplaceOneAsync(p => p.Id == id, req);
        if (res.MatchedCount == 0) return NotFound(new { success = false, message = "Product not found" });
        return Ok(new { success = true, data = req });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var res = await _mongo.Products.DeleteOneAsync(p => p.Id == id);
        if (res.DeletedCount == 0) return NotFound(new { success = false, message = "Product not found" });
        return Ok(new { success = true, message = "Deleted" });
    }
}
