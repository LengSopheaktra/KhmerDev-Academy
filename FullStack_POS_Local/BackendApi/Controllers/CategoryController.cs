using BackendApi.Models;
using BackendApi.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly MongoDbService _mongo;

    public CategoryController(MongoDbService mongo)
    {
        _mongo = mongo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _mongo.Categories.Find(_ => true).ToListAsync();
        return Ok(new { success = true, data });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Category req)
    {
        if (string.IsNullOrWhiteSpace(req.Catename))
            return UnprocessableEntity(new { statusCode = 422, message = "Validation failed.", error = "The catename field is required." });

        req.Id = null;
        await _mongo.Categories.InsertOneAsync(req);
        return Created($"/api/category/{req.Id}", new { statusCode = 201, message = "Created", data = req });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var res = await _mongo.Categories.DeleteOneAsync(c => c.Id == id);
        if (res.DeletedCount == 0) return NotFound(new { success = false, message = "Category not found" });
        return Ok(new { success = true, message = "Deleted" });
    }
}
