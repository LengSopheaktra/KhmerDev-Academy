# មេរៀន Full-Stack Local Project៖ MongoDB + C# ASP.NET Core Web API + Angular Frontend (១៥ មេរៀនពេញ)
> គម្រោងអនុវត្តពិតលើម៉ាស៊ីនផ្ទាល់ខ្លួន៖ `C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local`

---

## ជំហានទី ១៖ ចាប់ផ្តើមពី ០ & រៀបចំ MongoDB (#1–#3)

### មេរៀនទី ១ — ចាប់ផ្តើមពី ០៖ តើ Angular, C# និង MongoDB ភ្ជាប់គ្នារបៀបណា?

បើអ្នកចេះ **MongoDB**, **C#** និង **Angular** កម្រិតល្មមៗដាច់ដោយឡែកពីគ្នា ហើយឆ្ងល់ថា *«តើគេយកទាំង ៣ ហ្នឹងមកផ្គុំចូលគ្នាជា Web App មួយយ៉ាងដូចម្តេច?»* — មេរៀនទាំង ១៥ នេះនឹងបង្ហាញអ្នកពី **លេខ ០ រហូតដល់ចេញជារូបរាង POS ពេញលេញ**!

សូមស្រមៃប្រៀបធៀបដូច **ហាងកាហ្វេមួយ**៖
- **1. Angular Frontend (`http://localhost:4200`):** គឺជា **តុម៉ឺនុយ និងអេក្រង់គិតលុយ** ដែលភ្ញៀវ/បុគ្គលិកចុចមើល។ (**ចំណាំ៖ Angular មិនអាចភ្ជាប់ទៅ MongoDB ផ្ទាល់បានទេ!** ព្រោះវារត់ក្នុង Browser — បើដាក់ Password DB ក្នុង Angular គេលួចអស់!)
- **2. C# ASP.NET Web API (`http://localhost:5155`):** គឺជា **អ្នកកណ្តាល (ស្ពានភ្ជាប់)**។ Angular ផ្ញើសំណើ HTTP (`GET / POST / DELETE`) មក C# ➔ រួច C# យកទិន្នន័យពី MongoDB ទៅឱ្យ Angular វិញជា **JSON**។
- **3. MongoDB (`mongodb://127.0.0.1:27017`):** គឺជា **ឃ្លាំងស្តុកទិន្នន័យ** (`categories`, `products`, `orders`) នៅខាងក្រោយគេបង្អស់។

```mermaid
flowchart LR
  A["Angular UI (localhost:4200)"] -- "HTTP JSON (fetch / HttpClient)" --> B["C# Web API (localhost:5155)"]
  B -- "MongoDB.Driver (C# Driver)" --> C["MongoDB Local (127.0.0.1:27017)"]
```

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

### មេរៀនទី ២ — រៀបចំ Database ដំបូងក្នុង MongoDB (បង្កើត Collection & ទិន្នន័យគំរូ)

**ជំហានដំបូងគេបង្អស់ (Step 1):** ត្រូវមាន Database និងទិន្នន័យសិន!
នៅលើម៉ាស៊ីនអ្នក បើក **MongoDB Compass** រួចភ្ជាប់ទៅ `mongodb://127.0.0.1:27017`៖
1. បង្កើត Database ឈ្មោះ **`vy_pos_local`**
2. បង្កើត Collections ២ ដំបូងគឺ **`categories`** និង **`products`**
3. បញ្ចូល Document គំរូ ២–៣ មុខ (អ្នកក៏អាចប្រើ `insertMany` ក្នុង mongosh ខាងក្រោមបានដែរ!)។

> [!TIP] ចំណុចសំខាន់សម្រាប់ការភ្ជាប់ជាមួយ C# & Angular
> ត្រូវចាំឈ្មោះ **Field** ឱ្យច្បាស់ (ឧ. `proname`, `price`, `discount`, `cateId`, `stock`) ព្រោះពេលបង្កើត Class ក្នុង C# និង Interface ក្នុង Angular យើងត្រូវប្រើឈ្មោះដូចគ្នា!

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

### មេរៀនទី ៣ — តេស្ត Query MongoDB (Filter តាមប្រភេទ & កាត់ស្តុក $inc) មុនសរសេរ C#

មុននឹងបង្កើត API ក្នុង C# អ្នកគួរយល់ Query ទាំង ២ ដែល C# នឹងប្រើញឹកញាប់បំផុតលើ MongoDB៖
1. **ច្រោះទំនិញតាមប្រភេទ (`find({ cateId: ... })`):** ពេលភ្ញៀវចុចប៊ូតុង *Frappe* លើ Angular
2. **កាត់ស្តុកដោយសុវត្ថិភាព (`$inc: { stock: -qty }`):** ពេលភ្ញៀវគិតលុយ Checkout ទិញ 2 កែវ។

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

## ជំហានទី ២៖ បង្កើត C# Backend ភ្ជាប់ MongoDB ពី ០ (#4–#8)

### មេរៀនទី ៤ — បង្កើត Project C# Web API ថ្មីពី ០ & ដំឡើង MongoDB.Driver

ឥឡូវមកផ្នែក **Backend C#** វិញ! បើក Terminal ក្នុង Folder គម្រោងរបស់អ្នក រួចវាយតាមលំដាប់៖
```powershell
mkdir FullStack_POS
cd FullStack_POS
dotnet new webapi -n BackendApi --no-https --use-controllers
cd BackendApi
dotnet add package MongoDB.Driver
```
បន្ទាប់មក បើកឯកសារ `BackendApi/appsettings.json` ហើយដាក់ Connection String MongoDB ចូល៖
```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://127.0.0.1:27017",
    "DatabaseName": "vy_pos_local"
  }
}
```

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

### មេរៀនទី ៥ — សរសេរ C# Model Class តំណាង Document ក្នុង MongoDB ([BsonId])

នៅក្នុង MongoDB គ្រប់ Document មាន `_id` ជាប្រភេទ `ObjectId("6771a20...")`។ ដើម្បីឱ្យ C# អាន `_id` មកជា `string Id` ធម្មតា ហើយបោះជា JSON ឱ្យ **Angular** ស្រួលប្រើ យើងដាក់ Attribute ២ បន្ទាត់ពីលើ `Id`៖
```cs-ref
[BsonId]
[BsonRepresentation(BsonType.ObjectId)]
public string? Id { get; set; }
```
*(សូមបង្កើត File `Models/PosModels.cs` ដូចកូដគំរូខាងក្រោម — ចុច Run ដើម្បីមើល Object C# បង្កើតទំនិញ!)*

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

### មេរៀនទី ៦ — សរសេរ `MongoDbService.cs` ភ្ជាប់ C# ទៅ MongoDB ពិតប្រាកដ

បង្កើត `Services/MongoDbService.cs` ដើម្បីភ្ជាប់ `MongoClient` ទៅ `vy_pos_local` តែ ១ ដងគត់ (Singleton)៖
```cs-ref
public class MongoDbService {
    public IMongoCollection<Product> Products { get; }
    public IMongoCollection<Category> Categories { get; }

    public MongoDbService(IConfiguration config) {
        var client = new MongoClient(config["MongoDbSettings:ConnectionString"]);
        var db = client.GetDatabase(config["MongoDbSettings:DatabaseName"]);
        Categories = db.GetCollection<Category>("categories");
        Products   = db.GetCollection<Product>("products");
    }
}
```
រួចចុះឈ្មោះក្នុង `Program.cs` ដោយ `builder.Services.AddSingleton<MongoDbService>();`!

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

### មេរៀនទី ៧ — សរសេរ `ProductController.cs` (GET & POST API ឱ្យ Angular ហៅ)

ក្នុង `Controllers/ProductController.cs` យើងទទួល `MongoDbService` តាម Constructor (Dependency Injection) ហើយបង្កើត Route `[Route("api/[controller]")]` (ក្លាយជា `/api/product`)៖
```cs-ref
[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase {
    private readonly MongoDbService _db;
    public ProductController(MongoDbService db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() {
        var list = await _db.Products.Find(_ => true).ToListAsync();
        return Ok(new { success = true, data = list });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Product item) {
        await _db.Products.InsertOneAsync(item);
        return Created("", new { success = true, data = item });
    }
}
```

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

### មេរៀនទី ៨ — បើក CORS ក្នុង `Program.cs` (ដោះស្រាយ Error ពេល Angular ហៅ C#)

**សំខាន់ណាស់!** Angular រត់លើ Port **`4200`** ចំណែក C# API រត់លើ Port **`5155`**។ Browser មិនអនុញ្ញាតឱ្យ Port ខុសគ្នាហៅ API គ្នាទេ (**CORS Block Error**) លុះត្រាតែ C# បើកសិទ្ធិក្នុង `Program.cs`:
```cs-ref
builder.Services.AddCors(opt => {
    opt.AddPolicy("AllowAngularLocal", p =>
        p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod());
});
// ...
app.UseCors("AllowAngularLocal");
app.MapControllers();
app.Run("http://localhost:5155");
```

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

## ជំហានទី ៣៖ បង្កើត Angular Frontend ពី ០ ភ្ជាប់ C# API (#9–#13)

### មេរៀនទី ៩ — បង្កើត Angular Project ថ្មី (`ng new`) & បើក `provideHttpClient()`

ឥឡូវមកផ្នែក **Frontend Angular**! បើក Terminal ចេញពី `FullStack_POS`:
```powershell
npx @angular/cli new FrontendAngular --standalone
cd FrontendAngular
npx ng generate service services/pos
```
ជំហានដំបូងត្រូវបើក `src/app/app.config.ts` រួចថែម **`provideHttpClient()`** (បើភ្លេច Angular មិនអាចហៅ C# API បានទេ!)៖
```typescript
import { provideHttpClient } from '@angular/common/http';

export const appConfig: ApplicationConfig = {
  providers: [provideRouter(routes), provideHttpClient()]
};
```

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

### មេរៀនទី ១០ — សរសេរ `PosService` ក្នុង Angular (ហៅ API ពី C# តាម HttpClient)

បើក `src/app/services/pos.service.ts` ហើយសរសេរ Service សម្រាប់ហៅ URL របស់ C# Backend៖
```typescript
@Injectable({ providedIn: 'root' })
export class PosService {
  private http = inject(HttpClient);
  private url = 'http://localhost:5155/api';

  getProducts() {
    return this.http.get<any>(`${this.url}/product`);
  }
  createProduct(data: any) {
    return this.http.post<any>(`${this.url}/product`, data);
  }
}
```
សាក Run មើលការហៅ Observable `PosService` ខាងក្រោម៖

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

### មេរៀនទី ១១ — បង្ហាញទិន្នន័យ C# API លើ Angular UI (`ngOnInit` + `subscribe` + `@for`)

នៅក្នុង Component របស់ Angular (`app.ts` ឬ `pos.ts`) យើងហៅ `getProducts().subscribe(...)` ពេលបើកទំព័រ `ngOnInit()`។
> [!TIP] គន្លឹះងាយយល់ (ដូចកូដក្នុងថ្នាក់រៀន!)
> ពេល API ឆ្លើយមក ជួនកាលជា Array ផ្ទាល់ `[...]` ជួនកាលជា `{ data: [...] }` ដូច្នេះសរសេរ៖
> `this.lsProduct = Array.isArray(data) ? data : (data.data ?? []);`
> រួចក្នុង HTML ប្រើ `@for (p of lsProduct; track p.id) { ... }` ដើម្បីគូរ Product Cards!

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

### មេរៀនទី ១២ — ធ្វើ Category Filter & Search លើ Angular Frontend

ពេល User ចុចលើប៊ូតុង **Category (Coffee / Frappe)** ឬវាយឈ្មោះក្នុងប្រអប់ **Search** យើងច្រោះបញ្ជី `lsProduct` ដោយ `.filter(...)` ភ្លាមៗយ៉ាងរលូន!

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

### មេរៀនទី ១៣ — បន្ថែម & លុបទំនិញពី Angular Form ទៅ C# ➔ MongoDB (`POST` & `DELETE`)

នៅពេលអ្នកបំពេញ Form បន្ថែមទំនិញថ្មីក្នុង Angular រួចចុច **Save**：
1. Angular ហៅ `this.posService.createProduct(form).subscribe(...)`
2. វាបាញ់ HTTP `POST` ទៅ C# `/api/product`
3. C# ហៅ `InsertOneAsync(item)` ចូល MongoDB
4. ពេលជោគជ័យ Angular ហៅ `bindProduct()` ម្តងទៀត ➔ ទំនិញថ្មីលោតឡើងលើអេក្រង់ភ្លាម!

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

## ជំហានទី ៤៖ POS Checkout & Run គម្រោងទាំងមូល (#14–#15)

### មេរៀនទី ១៤ — គិតលុយ POS Cart & Checkout កាត់ស្តុក `$inc` (Angular ➔ C# ➔ MongoDB)

នេះជាលំហូរពេញលេញពេលភ្ញៀវទិញភេសជ្ជៈ៖
1. Angular រក្សាកន្ត្រក `cart` (បន្ថែម/បន្ថយ `qty`)
2. ចុច **Checkout** ➔ Angular ផ្ញើតែ `[{ productId, qty }]` ទៅ `POST http://localhost:5155/api/order/checkout`
3. C# ទាញតម្លៃពិតពី MongoDB, គណនាសរុប + បញ្ចុះតម្លៃ, កាត់ស្តុកដោយ **`$inc: { stock: -qty }`**, និងរក្សាទុកវិក្កយបត្រចូល Collection `orders`!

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

### មេរៀនទី ១៥ — ⭐ របៀប Run Project ទាំងមូលលើម៉ាស៊ីន & ដោះស្រាយ Error ពេលតភ្ជាប់

គម្រោងពេញលេញរបស់យើងមានរួចស្រេចនៅ `C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local`!
ដើម្បីដំណើរការពីដើមដល់ចប់ សូមបើក **Terminal ២ ផ្ទាំង**៖
1. **Terminal 1 (C# Backend + MongoDB):**
   ```powershell
   cd "C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local\BackendApi"
   dotnet run
   ```
   *(ត្រូវឃើញ `Now listening on: http://localhost:5155`)*
2. **Terminal 2 (Angular Frontend):**
   ```powershell
   cd "C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local\FrontendAngular"
   npx ng serve -o
   ```
   *(បើក `http://localhost:4200` ភ្លាម!)*

| បញ្ហាពេលភ្ជាប់ | មូលហេតុពិត | វិធីដោះស្រាយភ្លាមៗ |
| :--- | :--- | :--- |
| **`blocked by CORS policy`** | C# មិនទាន់បើកឱ្យ `localhost:4200` ចូល | ពិនិត្យ `app.UseCors("AllowAngularLocal")` ក្នុង `Program.cs` |
| **`NullInjectorError: _HttpClient`** | ភ្លេចបើក `HttpClient` ក្នុង Angular | បន្ថែម `provideHttpClient()` ក្នុង `app.config.ts` |
| **`MongoConnectionException`** | MongoDB Service មិនទាន់ដើរ | បើក Services ➔ Start `MongoDB` (`127.0.0.1:27017`) |
| **Field ទទេ `undefined` លើ Angular** | ឈ្មោះ Key JSON ខុសគ្នារវាង C# និង TS | C# បម្លែងជា camelCase (`proname`, `cateId`, `price`) ត្រូវដាក់ TS ឱ្យដូច! |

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
