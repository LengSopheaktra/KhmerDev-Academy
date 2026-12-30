using BackendApi.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Register MongoDB Singleton Service
builder.Services.AddSingleton<MongoDbService>();

// 2. Allow Local Angular App (http://localhost:4200) via CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularLocal", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Seed starter coffee/frappe/bakery documents into local MongoDB if empty
using (var scope = app.Services.CreateScope())
{
    var mongo = scope.ServiceProvider.GetRequiredService<MongoDbService>();
    await mongo.SeedDefaultDataAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAngularLocal");
app.UseAuthorization();
app.MapControllers();

app.Run("http://localhost:5155");
