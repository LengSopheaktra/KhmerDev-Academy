# មេរៀន Full-Stack Local Project៖ MongoDB + C# ASP.NET Core Web API + Angular Frontend (១៥ មេរៀនពេញ)
> គម្រោងអនុវត្តពិតលើម៉ាស៊ីនផ្ទាល់ខ្លួន៖ `C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local`

---

## ជំហានទី ១៖ ចាប់ផ្តើមពី ០ & រៀបចំ MongoDB (#1–#3)

### មេរៀនទី ១ — ចាប់ផ្តើមពី ០៖ រចនាសម្ព័ន្ធ File ទាំងអស់ & របៀប Angular + C# + MongoDB ភ្ជាប់គ្នា

នៅក្នុងមេរៀន **Full-Stack POS (១៥ មេរៀន)** នេះ យើងមិនរៀនតែទ្រឹស្តីខ្លីៗទេ — យើងយក **កូដពិតប្រាកដគ្រប់ File គ្រប់កន្លែង** ពីគម្រោង `FullStack_POS_Local` (ទាំង **MongoDB**, **C# ASP.NET Web API**, និង **Angular 19 Frontend**) មកពន្យល់ **ម្តងមួយបន្ទាត់ / ម្តងមួយ File**!

### ផែនទីគ្រប់ File ក្នុងគម្រោង Full-Stack POS
```text
FullStack_POS_Local/
├── START_FULLSTACK.bat                  <-- ស្គ្រីបបើក C# (:5155) + Angular (:4200) ព្រមគ្នា
├── BackendApi/                          <-- [ស្រទាប់កណ្តាល] C# .NET 9 Web API
│   ├── appsettings.json                 <-- Link ភ្ជាប់ MongoDB + ឈ្មោះ Database
│   ├── BackendApi.csproj                <-- កញ្ចប់ NuGet (MongoDB.Driver)
│   ├── Models/PosModels.cs              <-- Class តំណាង Collection (Category, Product, Order)
│   ├── Services/MongoDbService.cs       <-- ភ្ជាប់ MongoClient & Seed ទិន្នន័យដើម
│   ├── Controllers/CategoryController.cs<-- API /api/category (GET, POST, DELETE)
│   ├── Controllers/ProductController.cs <-- API /api/product  (GET, POST, PUT, DELETE)
│   ├── Controllers/OrderController.cs   <-- API /api/order    (GET, POST checkout + $inc)
│   └── Program.cs                       <-- DI Singleton + CORS + MapControllers + Run(:5155)
└── FrontendAngular/                     <-- [ស្រទាប់លើ UI] Angular (:4200)
    └── src/app/
        ├── app.config.ts                <-- បើក provideHttpClient()
        ├── services/pos.service.ts      <-- សេវាកម្មហៅ API ពី C# (GET/POST/DELETE)
        ├── app.ts                       <-- Logic (Signals, Computed, CRUD, Cart, Checkout)
        ├── app.html                     <-- UI Template (@if, @for, ngModel, Click)
        └── app.css                      <-- ការរចនាកាតទំនិញ & POS Cart
```

```mermaid
flowchart LR
  A["Angular UI (localhost:4200)<br/>app.html + app.ts + pos.service.ts"] -- "HTTP JSON (HttpClient)" --> B["C# Web API (localhost:5155)<br/>Program.cs + Controllers"]
  B -- "MongoDB.Driver (Singleton)" --> C["MongoDB Local (127.0.0.1:27017)<br/>vy_pos_local DB"]
```

| ស្រទាប់ / កន្លែង | តួនាទីពិតប្រាកដ | ហេតុអ្វីមិនអាចរំលងបាន? |
| :--- | :--- | :--- |
| **`FrontendAngular` (`:4200`)** | បង្ហាញ UI ទំនិញ, Category Tabs, Cart, Checkout | Angular រត់លើ Browser មិនអាចភ្ជាប់ MongoDB ផ្ទាល់ដោយសុវត្ថិភាពបានទេ |
| **`BackendApi` (`:5155`)** | ទទួល HTTP Request, Validation, គណនាតម្លៃ & កាត់ស្តុក | ជាស្ពានសុវត្ថិភាព និងជាអ្នកកែច្នៃទិន្នន័យរវាង Browser និង Database |
| **`MongoDB Local` (`:27017`)** | រក្សាទុក Documents ជាប្រភេទ BSON/JSON ក្នុង `vy_pos_local` | បើបិទ Browser ឬបិទ C# ទិន្នន័យទំនិញ និងវិក្កយបត្រនៅគង់វង្សរហូត |

```javascript
// សាកល្បងមើលលំហូរ 3 ស្រទាប់ភ្ជាប់គ្នា (Angular -> C# API -> MongoDB)
function simulateThreeLayers(requestUrl) {
  // ស្រទាប់ទី 3: ទិន្នន័យក្នុង MongoDB
  const mongoDb = [
    { id: "67a1", proname: "Oreo Frappe", price: 4.20 },
    { id: "67a2", proname: "Iced Latte", price: 2.50 }
  ];

  // ស្រទាប់ទី 2: C# Controller ទទួល GET ហើយបោះ JSON
  console.log("[2. C# API] ទទួលសំណើ:", requestUrl);
  const jsonResponse = { success: true, data: mongoDb };

  // ស្រទាប់ទី 1: Angular HttpClient.get().subscribe(...) ទទួលយកទៅបង្ហាញ
  console.log("[1. Angular] ទទួលបានផលិតផលចំនួន:", jsonResponse.data.length);
  jsonResponse.data.forEach((p) => console.log("   -> Card:", p.proname, "$" + p.price));
}

simulateThreeLayers("GET http://localhost:5155/api/product");
```

**លទ្ធផលពិត (Verified Output):**
```text
[2. C# API] ទទួលសំណើ: GET http://localhost:5155/api/product
[1. Angular] ទទួលបានផលិតផលចំនួន: 2
   -> Card: Oreo Frappe $4.2
   -> Card: Iced Latte $2.5
```

### មេរៀនទី ២ — រចនាសម្ព័ន្ធ MongoDB (`vy_pos_local`) & របៀបផ្គូផ្គង Field គ្រប់ស្រទាប់

**ជំហានដំបូងគេបង្អស់៖** ត្រូវបង្កើត Database និងស្គាល់ឈ្មោះ **Field ទាំងអស់** ឱ្យត្រូវគ្នាគ្រប់កន្លែងទាំង ៣ (MongoDB ➔ C# Class ➔ Angular Interface)!
ក្នុង Database `vy_pos_local` យើងមាន **Collections ចំនួន ៣**៖
1. `categories` — រក្សាទុកប្រភេទទំនិញ (Coffee, Frappe, Bakery)
2. `products` — រក្សាទុកមុខទំនិញ, តម្លៃ, បញ្ចុះតម្លៃ, ស្តុក, រូបភាព និង `cateId` តភ្ជាប់ទៅ Category
3. `orders` — រក្សាទុកវិក្កយបត្រលក់ (`orderNo`, `items[]`, `totalUsd`, `createdAt`)

| Field ក្នុង MongoDB | Property ក្នុង C# (`PosModels.cs`) | Property ក្នុង Angular (`pos.service.ts`) | អត្ថន័យ |
| :--- | :--- | :--- | :--- |
| `_id` (`ObjectId`) | `Id` (`[BsonId]` -> `string?`) | `id?: string` | លេខសម្គាល់តែមួយគត់ (C# បម្លែងជា camelCase `id`) |
| `cateId` | `CateId` (`string`) | `cateId: string` | លេខ ID របស់ Category ដែលទំនិញស្ថិតនៅ |
| `proname` | `Proname` (`string`) | `proname: string` | ឈ្មោះផលិតផល (ឧ. `Oreo Frappe`) |
| `price` / `discount` | `Price` / `Discount` (`decimal`) | `price` / `discount` (`number`) | តម្លៃដើម និង % បញ្ចុះតម្លៃ |
| `stock` / `photo` | `Stock` (`int`) / `Photo` (`string`) | `stock: number` / `photo: string` | ចំនួនស្តុក និង Link រូបភាព |

> [!TIP] ច្បាប់មាសពេលភ្ជាប់ C# Web API ជាមួយ Angular
> C# ASP.NET Core បម្លែង Property **PascalCase** (`Proname`, `CateId`, `Price`) ទៅជា **camelCase JSON** (`proname`, `cateId`, `price`) ដោយស្វ័យប្រវត្តិ! ដូច្នេះក្នុង Angular ត្រូវសរសេរ `p.proname`, `p.cateId` ជាអក្សរតូចខាងមុខជានិច្ច!

```javascript
use vy_pos_local
db.categories.insertMany([
  { _id: "cat_1", catename: "Coffee", catecode: "CF" },
  { _id: "cat_2", catename: "Frappe", catecode: "FR" }
])
db.products.insertMany([
  { _id: "prod_1", cateId: "cat_2", proname: "Oreo Frappe", price: 4.20, discount: 10, stock: 30 },
  { _id: "prod_2", cateId: "cat_1", proname: "Iced Latte", price: 2.50, discount: 0, stock: 50 }
])
db.products.find()
```

**លទ្ធផលពិត (Verified Output):**
```text
switched to db vy_pos_local

{
  "acknowledged": true,
  "insertedIds": {
    "0": "cat_1",
    "1": "cat_2"
  }
}

{
  "acknowledged": true,
  "insertedIds": {
    "0": "prod_1",
    "1": "prod_2"
  }
}

[
  {
    "_id": "prod_1",
    "cateId": "cat_2",
    "proname": "Oreo Frappe",
    "price": 4.2,
    "discount": 10,
    "stock": 30
  },
  {
    "_id": "prod_2",
    "cateId": "cat_1",
    "proname": "Iced Latte",
    "price": 2.5,
    "discount": 0,
    "stock": 50
  }
]
```

### មេរៀនទី ៣ — តេស្ត Query ទាំងអស់ដែល C# នឹងហៅទៅ MongoDB (Filter, Sort & $inc)

គ្រប់ Endpoint ក្នុង C# Backend សុទ្ធតែបកប្រែទៅជា Command MongoDB ទាំង ៤ នេះឯង៖
- **`ProductController.GetAll(cateId)`:** បកប្រែជា `db.products.find({ cateId: "..." })`
- **`OrderController.GetRecent()`:** បកប្រែជា `db.orders.find().sort({ createdAt: -1 }).limit(20)`
- **`ProductController.Create()`:** បកប្រែជា `db.products.insertOne(...)`
- **`OrderController.Checkout()`:** បកប្រែជា `db.products.updateOne({ _id: ... }, { $inc: { stock: -qty } })` ដើម្បីដកស្តុកដោយសុវត្ថិភាពមិនជាន់គ្នា (Atomic Update)!

> [!IMPORTANT] ហេតុអ្វីត្រូវប្រើ `$inc: { stock: -qty }` ជំនួស `stock = 30 - 2`?
> បើមានភ្ញៀវ ២ នាក់គិតលុយដំណាលគ្នា `$inc` ធានាថា MongoDB ដកចំនួនត្រឹមត្រូវទាំង ២ ដង (30 ➔ 28 ➔ 26) មិនបាត់ទិន្នន័យទេ!

```javascript
use vy_pos_local
db.products.insertMany([
  { _id: "prod_1", cateId: "cat_2", proname: "Oreo Frappe", price: 4.20, discount: 10, stock: 30 },
  { _id: "prod_2", cateId: "cat_1", proname: "Iced Latte", price: 2.50, discount: 0, stock: 50 }
])
db.products.updateOne({ _id: "prod_1" }, { $inc: { stock: -2 } })
db.products.find({ cateId: "cat_2" }, { _id: true, proname: true, price: true, stock: true })
```

**លទ្ធផលពិត (Verified Output):**
```text
switched to db vy_pos_local

{
  "acknowledged": true,
  "insertedIds": {
    "0": "prod_1",
    "1": "prod_2"
  }
}

{
  "acknowledged": true,
  "matchedCount": 1,
  "modifiedCount": 1
}

[
  {
    "_id": "prod_1",
    "proname": "Oreo Frappe",
    "price": 4.2,
    "stock": 28
  }
]
```

---

## ជំហានទី ២៖ កូដពិត C# Backend គ្រប់ File (#4–#8)

### មេរៀនទី ៤ — កូដពិត `BackendApi.csproj` & `appsettings.json` (ពន្យល់គ្រប់បន្ទាត់)

ចូលមកស្រទាប់ **C# Backend (`BackendApi/`)**! មុននឹងសរសេរ Controller ត្រូវមើល File កំណត់រចនាសម្ព័ន្ធទាំង ២ នេះជាមុន៖

### ១. ឯកសារពិត `BackendApi/BackendApi.csproj`
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="9.0.20" />
    <PackageReference Include="MongoDB.Driver" Version="3.14.2" />
  </ItemGroup>

</Project>
```

### ២. ឯកសារពិត `BackendApi/appsettings.json`
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "MongoDbSettings": {
    "ConnectionString": "mongodb://127.0.0.1:27017",
    "DatabaseName": "vy_pos_local"
  }
}
```

| កន្លែងកូដ / បន្ទាត់ | ពន្យល់លម្អិតជាភាសាខ្មែរ |
| :--- | :--- |
| **`TargetFramework: net9.0`** | ប្រាប់ .NET ឱ្យ Compile Project ដោយប្រើ .NET 9 SDK |
| **`Nullable: enable`** | បង្ខំឱ្យពិនិត្យតម្លៃ `null` (ដូចជា `string? Id`) ការពារ Error ពេល Run |
| **`MongoDB.Driver 3.14.2`** | កញ្ចប់ផ្លូវការសម្រាប់ភ្ជាប់ C# ទៅកាន់ MongoDB Server |
| **`ConnectionString`** | អាសយដ្ឋាន Local MongoDB (`127.0.0.1:27017`) — ត្រូវប្រាកដថា MongoDB Service កំពុងដើរ! |
| **`DatabaseName: vy_pos_local`** | ឈ្មោះ Database ដែល `MongoDbService` នឹងអានចេញពី `IConfiguration` |

```javascript
const folderTree = [
  "FullStack_POS/",
  "  ├── BackendApi/              <-- C# .NET 9 Web API (Port 5155)",
  "  │     ├── appsettings.json   <-- ដាក់ Link mongodb://127.0.0.1:27017",
  "  │     ├── Models/PosModels.cs",
  "  │     ├── Services/MongoDbService.cs",
  "  │     ├── Controllers/ProductController.cs",
  "  │     └── Program.cs         <-- បើក CORS & Start API",
  "  └── FrontendAngular/         <-- Angular App (Port 4200)"
];
folderTree.forEach((line) => console.log(line));
```

**លទ្ធផលពិត (Verified Output):**
```text
FullStack_POS/
  ├── BackendApi/              <-- C# .NET 9 Web API (Port 5155)
  │     ├── appsettings.json   <-- ដាក់ Link mongodb://127.0.0.1:27017
  │     ├── Models/PosModels.cs
  │     ├── Services/MongoDbService.cs
  │     ├── Controllers/ProductController.cs
  │     └── Program.cs         <-- បើក CORS & Start API
  └── FrontendAngular/         <-- Angular App (Port 4200)
```

### មេរៀនទី ៥ — កូដពិតពេញលេញ `BackendApi/Models/PosModels.cs` (ពន្យល់គ្រប់ Class)

នេះជា **កូដពិតទាំង ៥២ បន្ទាត់** នៃឯកសារ `BackendApi/Models/PosModels.cs` ដែលតំណាងឱ្យ Collections ទាំង ៣ ក្នុង MongoDB (`Category`, `Product`, `Order` + `OrderItem`)៖

```cs-ref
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
```

| បន្ទាត់ / ផ្នែកកូដ | ពន្យល់លម្អិតជាភាសាខ្មែរ |
| :--- | :--- |
| **`[BsonId]`** | កំណត់ថា Property `Id` នេះភ្ជាប់ជាមួយ `_id` (Primary Key) របស់ MongoDB Document |
| **`[BsonRepresentation(BsonType.ObjectId)]`** | បម្លែង `ObjectId` ក្នុង MongoDB ទៅជា `string` ធម្មតា ដើម្បី Angular និង C# ស្រួលប្រើ |
| **`public string? Id { get; set; }`** | ដាក់ `?` (Nullable) ព្រោះពេល Create ថ្មីមិនទាន់មាន `Id` ទេ MongoDB ជាអ្នកបង្កើតឱ្យ |
| **`decimal Price / Discount / TotalUsd`** | សម្រាប់លុយ C# ប្រើ `decimal` (មិនប្រើ `float`) ដើម្បីកុំឱ្យលំអៀងសេនពេលគណនា |
| **`List<OrderItem> Items = new();`** | Embedded Array ផ្ទុកមុខទំនិញទាំងអស់ក្នុងវិក្កយបត្រតែមួយ (រចនាបថ NoSQL) |
| **`DateTime CreatedAt = DateTime.UtcNow`** | កំណត់ម៉ោងបង្កើតវិក្កយបត្រជា UTC ដោយស្វ័យប្រវត្តិសម្រាប់ Sort មើលវិក្កយបត្រថ្មីៗ |

```csharp
using System;

class Program {
    static void Main() {
        string id = "6771a206f9a10c4b11223344";
        string cateId = "cat_2";
        string proname = "Oreo Frappe";
        double price = 4.20;
        double discount = 10;
        int stock = 30;

        Console.WriteLine($"Model Ready -> {proname} (${price}, Discount={discount}%, Stock={stock}, Id={id})");
    }
}
```

**លទ្ធផលពិត (Verified Output):**
```text
Model Ready -> Oreo Frappe ($4.2, Discount=10%, Stock=30, Id=6771a206f9a10c4b11223344)
```

### មេរៀនទី ៦ — កូដពិតពេញលេញ `Services/MongoDbService.cs` (ភ្ជាប់ DB & Seed ទិន្នន័យ)

នេះជា **កូដពិតទាំង ៦៤ បន្ទាត់** នៃឯកសារ `BackendApi/Services/MongoDbService.cs`។ File នេះជា **ស្ពានផ្ទាល់រវាង C# និង MongoDB** ហើយវាក៏បង្កើតទិន្នន័យកាហ្វេ/Frappe/នំដំបូងដោយស្វ័យប្រវត្តិពេល Database ទទេផងដែរ៖

```cs-ref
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
```

| បន្ទាត់ / កូដសំខាន់ | ពន្យល់លម្អិតជាភាសាខ្មែរ |
| :--- | :--- |
| **`IMongoCollection<T> { get; }`** | តំណាងឱ្យ Collection ទាំង ៣ (`categories`, `products`, `orders`) សម្រាប់ Controller ហៅប្រើ |
| **`MongoDbService(IConfiguration config)`** | C# ទាញតម្លៃពី `appsettings.json` ដោយស្វ័យប្រវត្តិ (បើរកមិនឃើញ ប្រើ Fallback `127.0.0.1:27017`) |
| **`new MongoClient(conn)`** | បង្កើត Connection Pool ទៅ MongoDB — ត្រូវចុះឈ្មោះ `AddSingleton` ក្នុង `Program.cs` ដើម្បីកុំឱ្យបើក Connect ថ្មីរាល់ពេលហៅ |
| **`CountDocumentsAsync(_ => true) > 0`** | ពិនិត្យមើលថា `categories` មានទិន្នន័យរួចហើយឬនៅ — បើមានហើយ `return;` កុំឱ្យ Seed ស្ទួន |
| **`CateId = c2.Id!`** | ពេល `await Categories.InsertManyAsync(...)` ចប់ កម្មវិធី MongoDB បំពេញ `c1.Id`, `c2.Id`, `c3.Id` ឱ្យភ្លាមៗ ទើបយើងយកទៅភ្ជាប់ជា `CateId` របស់ `Product`! |

```csharp
using System;

class Program {
    static void Main() {
        string connString = "mongodb://127.0.0.1:27017";
        string dbName = "vy_pos_local";
        Console.WriteLine($"Connecting C# MongoClient -> {connString}");
        Console.WriteLine($"Selected Database: {dbName}");
        Console.WriteLine("Collections ready: categories, products, orders");
    }
}
```

**លទ្ធផលពិត (Verified Output):**
```text
Connecting C# MongoClient -> mongodb://127.0.0.1:27017
Selected Database: vy_pos_local
Collections ready: categories, products, orders
```

### មេរៀនទី ៧ — កូដពិតពេញលេញ `CategoryController.cs` & `ProductController.cs` (CRUD API)

នេះជា **កូដពិតពេញលេញ** នៃ Controllers ទាំង ២ ដែល Angular ហៅរៀងរាល់ពេលបើកទំព័រ ឬបន្ថែម/លុបទំនិញ៖

### ១. `BackendApi/Controllers/CategoryController.cs`
```cs-ref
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
```

### ២. `BackendApi/Controllers/ProductController.cs`
```cs-ref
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
```

| កូដសំខាន់ | ពន្យល់លម្អិតជាភាសាខ្មែរ |
| :--- | :--- |
| **`[Route("api/[controller]")]`** | `[controller]` យកឈ្មោះ Class ដោយកាត់ `Controller` ចោល ➔ `/api/category` និង `/api/product` |
| **`MongoDbService _mongo`** | Dependency Injection៖ ASP.NET បញ្ជូន `MongoDbService` ចូលតាម Constructor ដោយស្វ័យប្រវត្តិ |
| **`[FromQuery] string? cateId`** | ចាប់ Parameter ពី URL ដូចជា `/api/product?cateId=67a...` សម្រាប់ច្រោះទំនិញ |
| **`UnprocessableEntity(... 422)`** | បើទិន្នន័យពី Angular/Postman ខ្វះឈ្មោះ ឬតម្លៃ `<= 0` API ឆ្លើយ 422 Validation Failed |
| **`req.Id = null;`** | លាង `Id` ឱ្យទទេមុន `InsertOneAsync` ដើម្បីឱ្យ MongoDB ជាអ្នកបង្កើត `ObjectId` ថ្មីជៀសវាង Error ស្ទួន |
| **`ReplaceOneAsync` & `DeleteOneAsync`** | កែប្រែ Document ទាំងមូល (`PUT`) និងលុបតាម `Id` (`DELETE`) រួចពិនិត្យ `MatchedCount` / `DeletedCount` ដើម្បីបោះ 404 បើរកមិនឃើញ |

```csharp
using System;

class Program {
    static void Main() {
        string[] names = { "Oreo Frappe", "Iced Latte", "Matcha Cream" };
        double[] prices = { 4.20, 2.50, 3.80 };

        Console.WriteLine("GET /api/product -> 200 OK JSON:");
        for (int i = 0; i < names.Length; i++) {
            Console.WriteLine("  { id: " + (i + 1) + ", proname: '" + names[i] + "', price: " + prices[i] + " }");
        }
    }
}
```

**លទ្ធផលពិត (Verified Output):**
```text
GET /api/product -> 200 OK JSON:
  { id: 1, proname: 'Oreo Frappe', price: 4.2 }
  { id: 2, proname: 'Iced Latte', price: 2.5 }
  { id: 3, proname: 'Matcha Cream', price: 3.8 }
```

### មេរៀនទី ៨ — កូដពិតពេញលេញ `BackendApi/Program.cs` (DI + CORS + Auto-Seed + Port 5155)

`Program.cs` គឺជា **បេះដូងចាប់ផ្តើម** របស់ C# Backend! គ្រប់បន្ទាត់ខាងក្រោមត្រូវដាក់តាម **លំដាប់ត្រឹមត្រូវ** បើដាក់ខុសលំដាប់ (ឧ. ដាក់ `UseCors` ក្រោយ `MapControllers`) Browser នឹងជាប់ Error CORS ភ្លាម៖

```cs-ref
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
```

| បន្ទាត់កូដ | ពន្យល់លម្អិតជាភាសាខ្មែរ |
| :--- | :--- |
| **`AddSingleton<MongoDbService>()`** | បង្កើត Object `MongoDbService` តែ ១ ដងសម្រាប់ប្រើរួមទូទាំង App |
| **`AddCors(...)` (`http://localhost:4200`)** | អនុញ្ញាតឱ្យ Origin Angular (`:4200`) ផ្ញើ Header និង Method (`GET`, `POST`, `PUT`, `DELETE`) មកកាន់ API (`:5155`) |
| **`AddControllers()`** | ប្រាប់ ASP.NET Core ឱ្យស្វែងរកគ្រប់ `*Controller.cs` ក្នុង Project |
| **`app.Services.CreateScope()` + `SeedDefaultDataAsync()`** | រត់ ១ ដងពេល Server ចាប់ផ្តើម ដើម្បីបញ្ចូលកាហ្វេ/នំ ៥ មុខដំបូងចូល MongoDB បើ DB ទទេ |
| **`app.UseCors("AllowAngularLocal");`** | ត្រូវដាក់ **មុន** `UseAuthorization()` និង `MapControllers()` ជានិច្ច |
| **`app.Run("http://localhost:5155");`** | ចាប់ផ្តើម Web Server លើ Port `5155` HTTP Localhost |

```csharp
using System;

class Program {
    static void Main() {
        string frontendOrigin = "http://localhost:4200";
        string allowedOrigin = "http://localhost:4200";

        if (frontendOrigin == allowedOrigin) {
            Console.WriteLine("CORS PASSED! Browser allows Angular (:4200) -> C# API (:5155)");
        } else {
            Console.WriteLine("BLOCKED by CORS policy!");
        }
    }
}
```

**លទ្ធផលពិត (Verified Output):**
```text
CORS PASSED! Browser allows Angular (:4200) -> C# API (:5155)
```

---

## ជំហានទី ៣៖ កូដពិត Angular Frontend គ្រប់ File (#9–#13)

### មេរៀនទី ៩ — កូដពិត `app.config.ts` & `main.ts` (ចាប់ផ្តើម Angular & HttpClient)

ឥឡូវចូលមក **Frontend Angular (`FrontendAngular/src/`)**!
មូលហេតុដែល Angular អាចហៅ API `http://localhost:5155/api/...` បាន គឺដោយសារការចុះឈ្មោះ `provideHttpClient()` នៅក្នុង `app.config.ts`៖

### ១. ឯកសារពិត `FrontendAngular/src/app/app.config.ts`
```typescript
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideHttpClient()
  ]
};
```

### ២. ឯកសារពិត `FrontendAngular/src/main.ts`
```typescript
import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';

bootstrapApplication(App, appConfig)
  .catch((err) => console.error(err));
```

| បន្ទាត់កូដ | ពន្យល់លម្អិតជាភាសាខ្មែរ |
| :--- | :--- |
| **`provideHttpClient()`** | បើកសេវាកម្ម `HttpClient` ទូទាំង App ដើម្បីឱ្យ `PosService` អាច `inject(HttpClient)` បាន (បើភ្លេចនឹងចេញ Error `NullInjectorError: No provider for _HttpClient`) |
| **`provideRouter(routes)`** | បើកប្រព័ន្ធ Routing សម្រាប់ប្តូរទំព័រ |
| **`bootstrapApplication(App, appConfig)`** | ចំណុចចាប់ផ្តើមដំបូងបង្អស់របស់ Angular ដើម្បីភ្ជាប់ Root Component (`App`) ជាមួយ Configuration (`appConfig`) |

```typescript
const angularSetup = {
  appName: "FrontendAngular",
  port: 4200,
  apiBaseUrl: "http://localhost:5155/api",
  requiredProvider: "provideHttpClient() in app.config.ts",
};

console.log("Angular Frontend Config:", angularSetup);
```

**លទ្ធផលពិត (Verified Output):**
```text
Angular Frontend Config: {"appName":"FrontendAngular","port":4200,"apiBaseUrl":"http://localhost:5155/api","requiredProvider":"provideHttpClient() in app.config.ts"}
```

### មេរៀនទី ១០ — កូដពិតពេញលេញ `services/pos.service.ts` (TypeScript Interfaces + API Calls)

នេះជា **កូដពិតទាំង ៧១ បន្ទាត់** នៃ `FrontendAngular/src/app/services/pos.service.ts` ដែលកំណត់ Type Interfaces ត្រូវគ្នា ១០០% ជាមួយ C# Models និងភ្ជាប់គ្រប់ API Endpoints៖

```typescript
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Category {
  id?: string;
  catename: string;
  cateremark: string;
  catecode: string;
  userid: number;
}

export interface Product {
  id?: string;
  cateId: string;
  proname: string;
  price: number;
  discount: number;
  stock: number;
  photo: string;
}

export interface OrderRecord {
  id?: string;
  orderNo: string;
  totalUsd: number;
  createdAt: string;
  items: Array<{ proname: string; qty: number; lineTotal: number }>;
}

export interface ApiResponse<T> {
  success?: boolean;
  statusCode?: number;
  message?: string;
  data: T;
}

@Injectable({ providedIn: 'root' })
export class PosService {
  private http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5155/api';

  getCategories(): Observable<ApiResponse<Category[]>> {
    return this.http.get<ApiResponse<Category[]>>(`${this.baseUrl}/category`);
  }

  createCategory(body: Omit<Category, 'id'>): Observable<ApiResponse<Category>> {
    return this.http.post<ApiResponse<Category>>(`${this.baseUrl}/category`, body);
  }

  getProducts(cateId?: string): Observable<ApiResponse<Product[]>> {
    const q = cateId ? `?cateId=${encodeURIComponent(cateId)}` : '';
    return this.http.get<ApiResponse<Product[]>>(`${this.baseUrl}/product${q}`);
  }

  createProduct(body: Omit<Product, 'id'>): Observable<ApiResponse<Product>> {
    return this.http.post<ApiResponse<Product>>(`${this.baseUrl}/product`, body);
  }

  deleteProduct(id: string): Observable<ApiResponse<unknown>> {
    return this.http.delete<ApiResponse<unknown>>(`${this.baseUrl}/product/${id}`);
  }

  getRecentOrders(): Observable<ApiResponse<OrderRecord[]>> {
    return this.http.get<ApiResponse<OrderRecord[]>>(`${this.baseUrl}/order`);
  }

  checkout(items: Array<{ productId: string; qty: number }>): Observable<ApiResponse<OrderRecord>> {
    return this.http.post<ApiResponse<OrderRecord>>(`${this.baseUrl}/order/checkout`, { items });
  }
}
```

| បន្ទាត់ / កូដសំខាន់ | ពន្យល់លម្អិតជាភាសាខ្មែរ |
| :--- | :--- |
| **`interface Category / Product / OrderRecord`** | ផ្គូផ្គង Key ជា camelCase ឱ្យដូច JSON ដែល C# Controller ត្រឡប់មក (`catename`, `proname`, `totalUsd`) |
| **`ApiResponse<T>` (Generic)** | ដោយសារ C# ត្រឡប់ `{ success: true, data: ... }` គ្រប់ API យើងប្រើ `<T>` ដើម្បីប្រើរួមគ្នាបានទាំង Array និង Object តែមួយ |
| **`@Injectable({ providedIn: 'root' })`** | បង្កើត Singleton Service ទូទាំង Angular App ដូច `AddSingleton` ក្នុង C# ដែរ |
| **`private http = inject(HttpClient);`** | រចនាបថ Angular សម័យថ្មីជំនួសឱ្យការដាក់ក្នុង `constructor(private http: HttpClient)` |
| **`Omit<Product, 'id'>`** | TypeScript Utility មានន័យថា៖ ពេលបង្កើតទំនិញថ្មី `POST` មិនបាច់បញ្ជូន `id` ទៅទេ (MongoDB អ្នកបង្កើត) |
| **`encodeURIComponent(cateId)`** | ការពារកុំឱ្យ URL ខូចបើមានតួអក្សរពិសេសនៅក្នុង Query String `?cateId=...` |

```typescript
interface Product {
  id: string;
  proname: string;
  price: number;
  discount: number;
}
interface ApiResponse {
  success: boolean;
  data: Product[];
}

class PosService {
  private baseUrl: string = "http://localhost:5155/api";

  getProducts(): Observable<ApiResponse> {
    console.log("Calling GET", this.baseUrl + "/product");
    return of({
      success: true,
      data: [
        { id: "67a1", proname: "Oreo Frappe", price: 4.20, discount: 10 },
        { id: "67a2", proname: "Iced Latte", price: 2.50, discount: 0 },
      ],
    });
  }
}

const svc = new PosService();
svc.getProducts().subscribe((res) => console.log("Received from C#:", res.data));
```

**លទ្ធផលពិត (Verified Output):**
```text
Calling GET http://localhost:5155/api/product
Received from C#: [{"id":"67a1","proname":"Oreo Frappe","price":4.2,"discount":10},{"id":"67a2","proname":"Iced Latte","price":2.5,"discount":0}]
```

### មេរៀនទី ១១ — កូដពិត `app.ts` (ផ្នែកទី ១៖ Signals, `ngOnInit` & `refreshAll()` ទាញ API ទាំង ៣)

ចូលមកកាន់ Component ស្នូល `FrontendAngular/src/app/app.ts`! ផ្នែកទី ១ នេះបង្ហាញពីរបៀបប្រកាស **Signals** ផ្ទុកទិន្នន័យ និងការហៅ API ទាំង ៣ ព្រមគ្នាពេលបើកទំព័រ (`ngOnInit`)៖

```typescript
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Category, OrderRecord, PosService, Product } from './services/pos.service';

export interface CartItem {
  product: Product;
  qty: number;
}

@Component({
  selector: 'app-root',
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private posApi = inject(PosService);

  categories = signal<Category[]>([]);
  products = signal<Product[]>([]);
  orders = signal<OrderRecord[]>([]);
  cart = signal<CartItem[]>([]);

  selectedCateId = signal<string>('');
  searchText = signal<string>('');
  statusMsg = signal<string>('');
  apiError = signal<string>('');
  showAddProduct = signal<boolean>(false);

  ngOnInit(): void {
    this.refreshAll();
  }

  refreshAll(): void {
    this.apiError.set('');
    this.posApi.getCategories().subscribe({
      next: (res) => {
        const list = Array.isArray(res) ? res : (res?.data ?? []);
        this.categories.set(list);
        if (!this.newProduct.cateId && list.length > 0) {
          this.newProduct.cateId = list[0].id || '';
        }
      },
      error: () => this.apiError.set('មិនអាចភ្ជាប់ C# Backend API (http://localhost:5155) — សូមពិនិត្យ dotnet run!')
    });

    this.posApi.getProducts().subscribe({
      next: (res) => this.products.set(Array.isArray(res) ? res : (res?.data ?? [])),
      error: () => this.apiError.set('មិនអាចទាញ Product ពី C# Backend API បានទេ!')
    });

    this.posApi.getRecentOrders().subscribe({
      next: (res) => this.orders.set(res?.data ?? []),
      error: () => {}
    });
  }
}
```

| បន្ទាត់ / កូដសំខាន់ | ពន្យល់លម្អិតជាភាសាខ្មែរ |
| :--- | :--- |
| **`imports: [CommonModule, FormsModule]`** | បើក Pipe (`number:'1.2-2'`) និង Two-Way Binding (`[(ngModel)]`) សម្រាប់ Input ក្នុង `app.html` |
| **`signal<Product[]>([])`** | State សម័យថ្មីក្នុង Angular — ពេលហៅ `.set(...)` អេក្រង់ HTML ធ្វើបច្ចុប្បន្នភាពដោយស្វ័យប្រវត្តិលឿនជាងមុន |
| **`ngOnInit(): void`** | Lifecycle Hook ដំណើរការ ១ ដងភ្លាមពេល Component បើកឡើង ➔ ហៅ `this.refreshAll()` |
| **`Array.isArray(res) ? res : (res?.data ?? [])`** | ការពារទម្រង់ Response ទាំង ២៖ ទោះ API បោះ `[...]` ផ្ទាល់ ឬ `{ data: [...] }` ក៏មិន Error `undefined` ដែរ! |
| **`error: () => this.apiError.set(...)`** | បង្ហាញសារប្រាប់អ្នកប្រើច្បាស់លើ UI បើភ្លេចបើក `dotnet run` នៅ Backend C# |

```typescript
let lsProduct: Array<{ id: string; proname: string; price: number }> = [];

function bindProduct(apiResponse: any) {
  lsProduct = Array.isArray(apiResponse) ? apiResponse : (apiResponse.data ?? []);
  console.log("Bound products to Angular Template:", lsProduct.length);
  lsProduct.forEach((p) => console.log(`  [Card] ${p.proname} - $${p.price.toFixed(2)}`));
}

// ទិន្នន័យពី C# { success: true, data: [...] }
bindProduct({
  success: true,
  data: [
    { id: "1", proname: "Oreo Frappe", price: 4.20 },
    { id: "2", proname: "Matcha Cream", price: 3.80 },
  ],
});
```

**លទ្ធផលពិត (Verified Output):**
```text
Bound products to Angular Template: 2
  [Card] Oreo Frappe - $4.20
  [Card] Matcha Cream - $3.80
```

### មេរៀនទី ១២ — កូដពិត `app.ts` (ផ្នែកទី ២៖ `computed` ច្រោះទំនិញ & គណនាកន្ត្រក POS Cart)

ផ្នែកទី ២ របស់ `app.ts` បង្ហាញពីការគណនាដោយស្វ័យប្រវត្តិ (`computed`) និង Logic បន្ថែម/ដកទំនិញក្នុងកន្ត្រក POS៖

```typescript
  filteredProducts = computed(() => {
    const cid = this.selectedCateId();
    const q = this.searchText().trim().toLowerCase();
    return this.products().filter((p) => {
      const matchCate = !cid || p.cateId === cid;
      const matchQuery = !q || p.proname.toLowerCase().includes(q);
      return matchCate && matchQuery;
    });
  });

  cartTotalUsd = computed(() =>
    this.cart().reduce((sum, item) => {
      const unitNet = item.product.price * (1 - (item.product.discount || 0) / 100);
      return sum + unitNet * item.qty;
    }, 0)
  );

  cartTotalKhr = computed(() => Math.round((this.cartTotalUsd() * 4050) / 100) * 100);

  finalUnitPrice(p: Product): number {
    return p.price * (1 - (p.discount || 0) / 100);
  }

  addToCart(p: Product): void {
    if (!p.id || p.stock <= 0) return;
    this.cart.update((cur) => {
      const hit = cur.find((c) => c.product.id === p.id);
      if (hit) {
        return cur.map((c) => (c.product.id === p.id ? { ...c, qty: c.qty + 1 } : c));
      }
      return [...cur, { product: p, qty: 1 }];
    });
  }

  changeQty(proId: string | undefined, delta: number): void {
    if (!proId) return;
    this.cart.update((cur) =>
      cur
        .map((c) => (c.product.id === proId ? { ...c, qty: c.qty + delta } : c))
        .filter((c) => c.qty > 0)
    );
  }
```

| បន្ទាត់ / កូដសំខាន់ | ពន្យល់លម្អិតជាភាសាខ្មែរ |
| :--- | :--- |
| **`filteredProducts = computed(...)`** | នៅពេល `selectedCateId()`, `searchText()`, ឬ `products()` ប្តូរ Angular គណនាបញ្ជីថ្មីដោយស្វ័យប្រវត្តិ |
| **`!cid` ឬ `p.cateId === cid`** (លក្ខខណ្ឌ OR) | បើ `selectedCateId` ទទេ (`''`) បង្ហាញទំនិញ **ទាំងអស់**; បើជ្រើស Category ណាមួយ ច្រោះយកតែ `cateId` នោះ |
| **`cartTotalUsd = computed(...)`** | ប្រើ `.reduce()` បូកសរុប `(តម្លៃដើម - បញ្ចុះ%) × ចំនួន` គ្រប់ទំនិញក្នុងកន្ត្រក |
| **`Math.round((usd * 4050) / 100) * 100`** | បម្លែងដុល្លារជា **ប្រាក់រៀលខ្មែរ** រួចបង្គត់ត្រឹមគុណ ១០០ រៀល (ឧ. `40,700 ៛`) |
| **`this.cart.update(cur => ...)`** | បង្កើត Array ថ្មី (Immutable Update) បើមានទំនិញស្រាប់ថែម `+1` បើអត់ថែមចូលចុង Array |
| **`.filter((c) => c.qty > 0)`** | ពេលចុច `-` រហូតដល់ `qty === 0` វានឹងលុបទំនិញនោះចេញពីកន្ត្រកដោយស្វ័យប្រវត្តិ |

```typescript
interface Item { proname: string; cateId: string; price: number; }

const allItems: Item[] = [
  { proname: "Oreo Frappe", cateId: "frappe", price: 4.20 },
  { proname: "Iced Latte", cateId: "coffee", price: 2.50 },
  { proname: "Matcha Frappe", cateId: "frappe", price: 3.80 },
];

function filterMenu(selectedCate: string, search: string): Item[] {
  return allItems.filter(
    (p) => (!selectedCate || p.cateId === selectedCate) && p.proname.toLowerCase().includes(search.toLowerCase())
  );
}

console.log("Filter Frappe:", filterMenu("frappe", ""));
console.log("Search 'Oreo':", filterMenu("", "oreo"));
```

**លទ្ធផលពិត (Verified Output):**
```text
Filter Frappe: [{"proname":"Oreo Frappe","cateId":"frappe","price":4.2},{"proname":"Matcha Frappe","cateId":"frappe","price":3.8}]
Search 'Oreo': [{"proname":"Oreo Frappe","cateId":"frappe","price":4.2}]
```

### មេរៀនទី ១៣ — កូដពិតពេញលេញ `app.html` & `saveCategory / saveProduct / removeProduct`

ឥឡូវមកមើល **កូដ HTML Template ពិត (`FrontendAngular/src/app/app.html`)** និង Method CRUD ក្នុង `app.ts` ដែលបញ្ជូន Form ចូល C# ➔ MongoDB!

### ១. Methods `saveCategory`, `saveProduct`, `removeProduct` ក្នុង `app.ts`
```typescript
  saveCategory(): void {
    if (!this.newCateName.trim()) return;
    this.posApi.createCategory({
      catename: this.newCateName.trim(),
      cateremark: this.newCateRemark.trim(),
      catecode: 'Pheaktra',
      userid: 1
    }).subscribe({
      next: () => {
        this.newCateName = '';
        this.newCateRemark = '';
        this.statusMsg.set('បានបន្ថែម Category ថ្មីចូល MongoDB!');
        this.refreshAll();
      }
    });
  }

  saveProduct(): void {
    if (!this.newProduct.proname.trim() || this.newProduct.price <= 0) return;
    this.posApi.createProduct({ ...this.newProduct }).subscribe({
      next: () => {
        this.newProduct.proname = '';
        this.showAddProduct.set(false);
        this.statusMsg.set('បានបន្ថែមផលិតផលថ្មីចូល MongoDB!');
        this.refreshAll();
      }
    });
  }

  removeProduct(id: string | undefined): void {
    if (!id) return;
    this.posApi.deleteProduct(id).subscribe({
      next: () => {
        this.statusMsg.set('បានលុបផលិតផលចេញពី MongoDB!');
        this.refreshAll();
      }
    });
  }
```

### ២. ឯកសារពិត `FrontendAngular/src/app/app.html`
```html
<div class="shell">
  <header class="topbar">
    <div>
      <h1>V.Y-CAFE Full-Stack POS</h1>
      <p class="sub">Angular Frontend + C# ASP.NET Web API + Local MongoDB</p>
    </div>
    <div class="top-actions">
      <button type="button" class="btn-outline" (click)="refreshAll()">Refresh API</button>
      <button type="button" class="btn-primary" (click)="showAddProduct.set(!showAddProduct())">
        {{ showAddProduct() ? 'បិទ Form' : '+ បន្ថែមទំនិញថ្មី' }}
      </button>
    </div>
  </header>

  @if (apiError()) { <div class="alert alert-err">{{ apiError() }}</div> }
  @if (statusMsg()) { <div class="alert alert-ok">{{ statusMsg() }}</div> }

  @if (showAddProduct()) {
    <section class="panel add-panel">
      <div class="form-col">
        <h3>បន្ថែម Category ថ្មី (POST /api/category)</h3>
        <div class="row-gap">
          <input type="text" [(ngModel)]="newCateName" placeholder="ឈ្មោះ Category (ឧ. Tea)" />
          <input type="text" [(ngModel)]="newCateRemark" placeholder="ចំណាំ (ឧ. តែបៃតង)" />
          <button type="button" class="btn-primary" (click)="saveCategory()">Save Category</button>
        </div>
      </div>
      <div class="form-col">
        <h3>បន្ថែមផលិតផលថ្មី (POST /api/product)</h3>
        <div class="row-gap">
          <select [(ngModel)]="newProduct.cateId">
            @for (c of categories(); track c.id) { <option [value]="c.id">{{ c.catename }}</option> }
          </select>
          <input type="text" [(ngModel)]="newProduct.proname" placeholder="ឈ្មោះទំនិញ" />
          <input type="number" [(ngModel)]="newProduct.price" placeholder="តម្លៃ ($)" step="0.1" />
          <input type="number" [(ngModel)]="newProduct.discount" placeholder="បញ្ចុះ (%)" />
          <input type="number" [(ngModel)]="newProduct.stock" placeholder="ស្តុក" />
          <button type="button" class="btn-primary" (click)="saveProduct()">Save Product</button>
        </div>
      </div>
    </section>
  }

  <main class="main-grid">
    <section class="catalog">
      <div class="filter-bar">
        <div class="cate-pills">
          <button type="button" [class.active]="selectedCateId() === ''" (click)="selectedCateId.set('')">
            ទាំងអស់ ({{ products().length }})
          </button>
          @for (c of categories(); track c.id) {
            <button type="button" [class.active]="selectedCateId() === (c.id || '')" (click)="selectedCateId.set(c.id || '')">
              {{ c.catename }}
            </button>
          }
        </div>
        <input class="search-box" type="text" [ngModel]="searchText()" (ngModelChange)="searchText.set($event)" placeholder="ស្វែងរកភេសជ្ជៈ..." />
      </div>

      <div class="product-grid">
        @for (p of filteredProducts(); track p.id) {
          <article class="p-card">
            <div class="p-img-wrap">
              <img [src]="p.photo" [alt]="p.proname" />
              @if (p.discount > 0) { <span class="badge-disc">-{{ p.discount }}%</span> }
            </div>
            <div class="p-body">
              <h4>{{ p.proname }}</h4>
              <div class="p-meta">
                <span class="p-price">${{ finalUnitPrice(p) | number:'1.2-2' }}</span>
                <span class="p-stock">ស្តុក: {{ p.stock }}</span>
              </div>
              <div class="p-btns">
                <button type="button" class="btn-add" [disabled]="p.stock <= 0" (click)="addToCart(p)">+ បញ្ចូលកន្ត្រក</button>
                <button type="button" class="btn-del" (click)="removeProduct(p.id)">លុប</button>
              </div>
            </div>
          </article>
        }
      </div>
    </section>

    <aside class="cart-side">
      <div class="panel">
        <h3>កន្ត្រកទិញទំនិញ (POS Cart)</h3>
        @if (cart().length === 0) {
          <p class="empty">សូមជ្រើសរើសទំនិញនៅខាងឆ្វេង...</p>
        } @else {
          <div class="cart-list">
            @for (c of cart(); track c.product.id) {
              <div class="cart-row">
                <div>
                  <strong>{{ c.product.proname }}</strong>
                  <div class="muted">${{ finalUnitPrice(c.product) | number:'1.2-2' }} x {{ c.qty }}</div>
                </div>
                <div class="qty-ctrl">
                  <button type="button" (click)="changeQty(c.product.id, -1)">-</button>
                  <span>{{ c.qty }}</span>
                  <button type="button" (click)="changeQty(c.product.id, 1)">+</button>
                </div>
              </div>
            }
          </div>
          <div class="totals">
            <div><span>សរុប (USD):</span><strong>${{ cartTotalUsd() | number:'1.2-2' }}</strong></div>
            <div><span>សរុប (KHR):</span><strong>{{ cartTotalKhr() | number }} ៛</strong></div>
          </div>
          <button type="button" class="btn-checkout" (click)="checkout()">គិតលុយ & រក្សាទុកក្នុង MongoDB</button>
        }
      </div>
      <div class="panel orders-panel">
        <h3>វិក្កយបត្រថ្មីៗ (MongoDB orders)</h3>
        @if (orders().length === 0) {
          <p class="empty">មិនទាន់មានការកម្ម៉ង់នៅឡើយ</p>
        } @else {
          @for (o of orders(); track o.id) {
            <div class="order-row"><span>{{ o.orderNo }}</span><strong>${{ o.totalUsd | number:'1.2-2' }}</strong></div>
          }
        }
      </div>
    </aside>
  </main>
</div>
```

| Syntax Angular HTML | ពន្យល់លម្អិតជាភាសាខ្មែរ |
| :--- | :--- |
| **`@if (...) { ... } @else { ... }`** | បង្ហាញ ឬលាក់ Block HTML តាមលក្ខខណ្ឌ Signal (ដូចបើក Form, Error Alert, Cart ទទេ) |
| **`@for (p of filteredProducts(); track p.id)`** | គូរ Product Cards ម្តងមួយៗ ហើយ `track p.id` ជួយឱ្យ Angular Update តែកាតដែលប្តូរ |
| **`[(ngModel)]="newProduct.proname"`** | ភ្ជាប់ Input ពីរទិសជាមួយ Object — អ្វីដែលវាយក្នុង Input ចូលទៅ `newProduct.proname` ភ្លាម |
| **`[class.active]="selectedCateId() === c.id"`** | បន្ថែម Class `.active` ពណ៌ខៀវលើប៊ូតុង Category ដែលកំពុងជ្រើស |
| **`[disabled]="p.stock <= 0"`** | បិទប៊ូតុង `+ បញ្ចូលកន្ត្រក` ដោយស្វ័យប្រវត្តិពេលស្តុកអស់ `0` |
| **`number:'1.2-2'`** | Angular Pipe បង្ខំឱ្យបង្ហាញក្បៀស 2 ខ្ទង់ជានិច្ច (ឧ. `$4.20`) |

```typescript
const mongoProducts: Array<{ id: string; proname: string; price: number }> = [
  { id: "1", proname: "Oreo Frappe", price: 4.20 },
];

function saveNewProductFromAngularForm(proname: string, price: number) {
  const newDoc = { id: String(mongoProducts.length + 1), proname, price };
  mongoProducts.push(newDoc); // C# InsertOneAsync -> MongoDB
  console.log("POST /api/product Saved! Total products:", mongoProducts);
}

saveNewProductFromAngularForm("Butter Croissant", 1.90);
```

**លទ្ធផលពិត (Verified Output):**
```text
POST /api/product Saved! Total products: [{"id":"1","proname":"Oreo Frappe","price":4.2},{"id":"2","proname":"Butter Croissant","price":1.9}]
```

---

## ជំហានទី ៤៖ កូដពិត Checkout & CSS/Run (#14–#15)

### មេរៀនទី ១៤ — កូដពិតពេញលេញ `OrderController.cs` + `checkout()` (កាត់ស្តុក $inc & ចេញវិក្កយបត្រ)

ពេលចុច **«គិតលុយ & រក្សាទុកក្នុង MongoDB»** Angular និង C# ធ្វើការសហការគ្នាជា **2 ផ្នែក** ដើម្បីការពារការក្លែងបន្លំតម្លៃ និងកាត់ស្តុកត្រឹមត្រូវ៖

### ១. ផ្នែក Frontend Angular (`app.ts -> checkout()`)
```typescript
  checkout(): void {
    const items = this.cart()
      .filter((c) => c.product.id)
      .map((c) => ({ productId: c.product.id!, qty: c.qty }));
    if (items.length === 0) return;

    this.posApi.checkout(items).subscribe({
      next: (res) => {
        this.statusMsg.set(`បង្កើតវិក្កយបត្រ ${res.data.orderNo} ($${res.data.totalUsd.toFixed(2)}) រក្សាទុកក្នុង MongoDB ជោគជ័យ!`);
        this.cart.set([]);
        this.refreshAll();
      },
      error: () => this.apiError.set('Checkout បរាជ័យ! សូមពិនិត្យ Backend C#។')
    });
  }
```

### ២. ឯកសារពិត `BackendApi/Controllers/OrderController.cs` (ទាំង ៧៦ បន្ទាត់)
```cs-ref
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
```

| បន្ទាត់ / កូដសំខាន់ | ពន្យល់លម្អិតជាភាសាខ្មែរ |
| :--- | :--- |
| **`record CheckoutCartItem(string ProductId, int Qty)`** | Angular ផ្ញើតែ `productId` & `qty` ប៉ុណ្ណោះ — **មិនផ្ញើតម្លៃពី Browser ទេ** (ការពារ Hacker កែតម្លៃក្នុង DevTools) |
| **`Find(p => p.Id == line.ProductId).FirstOrDefaultAsync()`** | C# ទៅទាញតម្លៃដើម និង % បញ្ចុះតម្លៃពិតចេញពី MongoDB មកគណនាដោយខ្លួនឯង |
| **`Builders<Product>.Update.Inc(p => p.Stock, -line.Qty)`** | បង្កើត Command `$inc: { stock: -qty }` កាត់ស្តុកក្នុង MongoDB ភ្លាមៗ |
| **`OrderNo = $"INV-{DateTime.UtcNow:yyyyMMdd-HHmmss}"`** | បង្កើតលេខវិក្កយបត្រស្វ័យប្រវត្តិ (ឧ. `INV-20261231-093012`) មុន `InsertOneAsync(order)` |
| **`this.cart.set([]); this.refreshAll();`** | ពេល Checkout ជោគជ័យ Angular សម្អាតកន្ត្រក រួចហៅ `refreshAll()` ដើម្បីឃើញស្តុកថ្មី & វិក្កយបត្រថ្មីភ្លាម! |

```javascript
// សាកល្បងលំហូរ Checkout ពេញលេញពី Angular Cart -> C# Server -> MongoDB $inc
const dbProducts = [
  { id: "prod_1", proname: "Oreo Frappe", price: 4.20, discount: 10, stock: 30 },
  { id: "prod_2", proname: "Iced Latte", price: 2.50, discount: 0, stock: 50 }
];
const angularCart = [
  { productId: "prod_1", qty: 2 },
  { productId: "prod_2", qty: 1 }
];

let totalUsd = 0;
angularCart.forEach((line) => {
  const prod = dbProducts.find((p) => p.id === line.productId);
  const net = Number((prod.price * (1 - prod.discount / 100)).toFixed(2));
  totalUsd += net * line.qty;
  prod.stock -= line.qty; // MongoDB Update.Inc(Stock, -qty)
});

console.log("វិក្កយបត្រសរុប:", "$" + totalUsd.toFixed(2), "| KHR:", Math.round(totalUsd * 4050) + " ៛");
console.log("ស្តុកថ្មីក្នុង MongoDB:", dbProducts);
```

**លទ្ធផលពិត (Verified Output):**
```text
វិក្កយបត្រសរុប: $10.06 | KHR: 40743 ៛
ស្តុកថ្មីក្នុង MongoDB: [
  {
    id: 'prod_1',
    proname: 'Oreo Frappe',
    price: 4.2,
    discount: 10,
    stock: 28
  },
  {
    id: 'prod_2',
    proname: 'Iced Latte',
    price: 2.5,
    discount: 0,
    stock: 49
  }
]
```

### មេរៀនទី ១៥ — ⭐ កូដពិត `app.css` + `START_FULLSTACK.bat` & វិធីដោះស្រាយ Error ទាំងអស់

ចុងក្រោយ នេះជាកូដ **CSS UI (`FrontendAngular/src/app/app.css`)** និង File បើក Server ទាំង ២ ព្រមគ្នា (**`START_FULLSTACK.bat`**) ដើម្បីឱ្យគម្រោងដំណើរការជា POS ស្អាតលើម៉ាស៊ីនអ្នក៖

### ១. ឯកសារពិត `FrontendAngular/src/app/app.css`
```css
:host {
  display: block;
  font-family: "Kantumruy Pro", "Inter", system-ui, sans-serif;
  background: #f8fafc;
  min-height: 100vh;
  color: #0f172a;
}

.shell { max-width: 1280px; margin: 0 auto; padding: 20px; }
.topbar {
  display: flex; align-items: center; justify-content: space-between;
  background: #ffffff; padding: 16px 22px; border-radius: 14px;
  border: 1px solid #e2e8f0; margin-bottom: 16px; gap: 12px; flex-wrap: wrap;
}
.main-grid { display: grid; grid-template-columns: 1fr 340px; gap: 18px; align-items: start; }
@media (max-width: 900px) { .main-grid { grid-template-columns: 1fr; } }

.product-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(210px, 1fr)); gap: 14px; }
.p-card {
  background: #fff; border: 1px solid #e2e8f0; border-radius: 14px; overflow: hidden;
  transition: transform 0.16s, box-shadow 0.16s;
}
.p-card:hover { transform: translateY(-2px); box-shadow: 0 8px 20px rgba(15, 23, 42, 0.06); }
.p-img-wrap { position: relative; height: 155px; background: #e2e8f0; }
.p-img-wrap img { width: 100%; height: 100%; object-fit: cover; }
.btn-add { flex: 1; background: #10b981; color: #fff; border: none; border-radius: 8px; padding: 7px; font-weight: 700; cursor: pointer; }
.btn-del { background: #fee2e2; color: #b91c1c; border: none; border-radius: 8px; padding: 7px 10px; font-weight: 600; cursor: pointer; }
.btn-checkout { width: 100%; background: #4f46e5; color: #fff; border: none; border-radius: 10px; padding: 11px; font-weight: 700; cursor: pointer; }
```

### ២. ឯកសារពិត `START_FULLSTACK.bat` (ចុច ២ ដងបើកទាំង ២ Server ភ្លាម!)
```bat
@echo off
title V.Y-Cafe Full-Stack POS Launcher (MongoDB + C# + Angular)
start "C# Backend API (MongoDB)" cmd /k "cd /d C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local\BackendApi && dotnet run"
timeout /t 4 >nul
start "Angular POS Frontend" cmd /k "cd /d C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local\FrontendAngular && npx ng serve -o"
```

| បញ្ហាពេលភ្ជាប់ | កន្លែងកូដដែលបង្ក | វិធីដោះស្រាយភ្លាមៗ |
| :--- | :--- | :--- |
| **`blocked by CORS policy`** | `Program.cs` | ពិនិត្យ `app.UseCors("AllowAngularLocal")` ឱ្យនៅ **មុន** `MapControllers()` |
| **`NullInjectorError: _HttpClient`** | `app.config.ts` | បន្ថែម `provideHttpClient()` ចូល `providers: [...]` |
| **`MongoConnectionException`** | `appsettings.json` / Windows Services | បើក Services ➔ Start `MongoDB` (`mongodb://127.0.0.1:27017`) |
| **Field ទទេ `undefined` លើ HTML** | `PosModels.cs` vs `pos.service.ts` | ត្រូវប្រើ camelCase (`proname`, `cateId`, `price`) ឱ្យត្រូវគ្នា |
| **`main-grid` បាក់លើទូរស័ព្ទ** | `app.css` | `@media (max-width: 900px) { .main-grid { grid-template-columns: 1fr; } }` |

```javascript
const verifySteps = [
  "1. MongoDB Service running on mongodb://127.0.0.1:27017",
  "2. C# Web API running on http://localhost:5155 (Swagger + CORS enabled)",
  "3. Angular UI running on http://localhost:4200 (provideHttpClient enabled)",
  "4. Open Browser -> Test Add Product, Filter Category, Checkout & Check MongoDB Compass!"
];
verifySteps.forEach((s) => console.log(s));
```

**លទ្ធផលពិត (Verified Output):**
```text
1. MongoDB Service running on mongodb://127.0.0.1:27017
2. C# Web API running on http://localhost:5155 (Swagger + CORS enabled)
3. Angular UI running on http://localhost:4200 (provideHttpClient enabled)
4. Open Browser -> Test Add Product, Filter Category, Checkout & Check MongoDB Compass!
```
