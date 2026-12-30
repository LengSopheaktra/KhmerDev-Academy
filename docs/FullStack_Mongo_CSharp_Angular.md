# មេរៀន Full-Stack Local Project៖ MongoDB + C# ASP.NET Core Web API + Angular Frontend (១៥ មេរៀនពេញ)
> គម្រោងអនុវត្តពិតលើម៉ាស៊ីនផ្ទាល់ខ្លួន៖ `C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local`

---

## ផ្នែកទី ១៖ ស្ថាបត្យកម្ម Full-Stack & Local MongoDB Setup (#1–#3)

### មេរៀនទី ១ — រចនាសម្ព័ន្ធគម្រោង Full-Stack ទាំង ៣ ស្រទាប់ (MongoDB + C# API + Angular)

សូមស្វាគមន៍មកកាន់មេរៀនអនុវត្ត **Full-Stack Web Developer ពិតប្រាកដនៅលើម៉ាស៊ីនផ្ទាល់ខ្លួន (Localhost)**!
គម្រោងពេញលេញរបស់យើងនៅក្នុងថត `C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local` ភ្ជាប់បច្ចេកវិទ្យាទាំង ៣ ដែលអ្នកបានរៀនចូលគ្នាជាប្រព័ន្ធ **POS ហាងកាហ្វេ (V.Y-Cafe)**៖

```mermaid
flowchart LR
  A["Angular Frontend (localhost:4200)"] --> B["C# Web API (localhost:5155)"]
  B --> C["MongoDB Local (127.0.0.1:27017 / vy_pos_local)"]
```

| ស្រទាប់ (Layer) | បច្ចេកវិទ្យា | Port លើ Localhost | តួនាទីសំខាន់ |
| :--- | :--- | :--- | :--- |
| **1. Database** | **MongoDB 9.0 + Compass** | `127.0.0.1:27017` | រក្សាទុក Collections (`categories`, `products`, `orders`) |
| **2. Backend API** | **C# .NET 9 ASP.NET Core** | `http://localhost:5155` | ទទួលសំណើ HTTP (`GET/POST/PUT/DELETE`), គណនាលុយ, កាត់ស្តុកក្នុង MongoDB |
| **3. Frontend UI** | **Angular 22 Standalone** | `http://localhost:4200` | បង្ហាញម៉ឺនុយ កន្ត្រកទិញទំនិញ Form បន្ថែមទំនិញ និងបោះវិក្កយបត្រ |

```javascript
// ផែនទី URL ទាំង 3 ស្រទាប់ពេលដំណើរការលើម៉ាស៊ីនផ្ទាល់ខ្លួន (Localhost)
const localArchitecture = {
  mongodbUri: "mongodb://127.0.0.1:27017",
  database: "vy_pos_local",
  csharpBackendApi: "http://localhost:5155/api",
  angularFrontend: "http://localhost:4200"
};

console.log("ប្រព័ន្ធ Full-Stack Local:", localArchitecture);
```

### មេរៀនទី ២ — ផ្ទៀងផ្ទាត់ MongoDB Local Service & បើកមើលទិន្នន័យក្នុង MongoDB Compass

នៅលើកុំព្យូទ័ររបស់អ្នក ម៉ាស៊ីន **MongoDB Server 9.0** កំពុងដំណើរការស្រាប់ជា Windows Service (`Automatic`) នៅលើ Port `27017`!
1. បើកកម្មវិធី **MongoDB Compass** លើ Desktop របស់អ្នក
2. ចុច **New Connection** ➔ បំពេញ `mongodb://127.0.0.1:27017` ➔ ចុច **Connect**
3. ពេល Backend C# ចាប់ផ្តើម Run វានឹងបង្កើត Database ឈ្មោះ **`vy_pos_local`** ព្រមជាមួយ `categories` និង `products` ឱ្យអ្នកមើលឃើញក្នុង Compass ដោយស្វ័យប្រវត្តិ!

```javascript
const compassConnection = {
  uri: "mongodb://127.0.0.1:27017",
  db: "vy_pos_local",
  collections: ["categories", "products", "orders"]
};
console.log("បិទភ្ជាប់ URI នេះក្នុង MongoDB Compass:", compassConnection.uri);
console.log("Collections ទាំង 3:", compassConnection.collections.join(", "));
```

### មេរៀនទី ៣ — ការបង្កើតគម្រោង Backend C# Web API និងដំឡើង MongoDB.Driver

របៀបបង្កើតគម្រោង Backend C# ASP.NET Core Web API ដោយប្រើ Terminal៖
```powershell
dotnet new webapi -n BackendApi --no-https --use-controllers
cd BackendApi
dotnet add package MongoDB.Driver
```
រួចកំណត់ Connection String ក្នុង `appsettings.json`:
```json
"MongoDbSettings": {
  "ConnectionString": "mongodb://127.0.0.1:27017",
  "DatabaseName": "vy_pos_local"
}
```

```javascript
const backendSetup = {
  framework: ".NET 9 ASP.NET Core Web API",
  nugetPackage: "MongoDB.Driver 3.14.2",
  configFile: "BackendApi/appsettings.json"
};
console.log("Backend Project Setup:", backendSetup);
```

---

## ផ្នែកទី ២៖ សរសេរ C# Backend API ភ្ជាប់ MongoDB (#4–#8)

### មេរៀនទី ៤ — សរសេរ C# Models តំណាងឱ្យ MongoDB Documents (Models/PosModels.cs)

ដើម្បីឱ្យ C# និយាយជាមួយ MongoDB Document បាន យើងបង្កើត Class `Category`, `Product`, និង `Order` ដោយដាក់ `[BsonId]` និង `[BsonRepresentation(BsonType.ObjectId)]` នៅលើ `Id` ដើម្បីឱ្យ MongoDB បម្លែង `ObjectId` ទៅជា `string` ស្អាតសម្រាប់ Angular!

```csharp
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
```

```javascript
// ទម្រង់ JSON ដែល C# Backend បញ្ជូនចេញពី MongoDB ទៅឱ្យ Angular
const sampleProductFromCSharp = {
  id: "6771a206f9a10c4b11223344",
  cateId: "6771a200f9a10c4b11220001",
  proname: "Oreo Frappe",
  price: 4.20,
  discount: 10,
  stock: 30
};
console.log("JSON Product DTO ពី C# ទៅ Angular:", sampleProductFromCSharp);
```

### មេរៀនទី ៥ — បង្កើត MongoDbService & Seed ទិន្នន័យដើមស្វ័យប្រវត្តិ (Services/MongoDbService.cs)

`MongoDbService` តភ្ជាប់ទៅ `MongoClient("mongodb://127.0.0.1:27017")` ហើយទាញ Collections ទាំង ៣ (`categories`, `products`, `orders`) ទុកប្រើរួមគ្នា។ ពេលបើក Backend លើកដំបូង បើ MongoDB នៅទទេ `SeedDefaultDataAsync()` នឹងបញ្ចូលទិន្នន័យគំរូ `Coffee`, `Frappe`, `Bakery`, និងភេសជ្ជៈ ៥ មុខឱ្យដោយស្វ័យប្រវត្តិ!

```csharp
var client = new MongoClient(conn);
var database = client.GetDatabase("vy_pos_local");
Categories = database.GetCollection<Category>("categories");
Products   = database.GetCollection<Product>("products");
Orders     = database.GetCollection<Order>("orders");
```

```javascript
const seededMenu = [
  { proname: "Oreo Frappe", cate: "Frappe", price: 4.20, discount: 10 },
  { proname: "Iced Latte", cate: "Coffee", price: 2.50, discount: 0 },
  { proname: "Iced Americano", cate: "Coffee", price: 2.00, discount: 0 },
  { proname: "Matcha Cream Frappe", cate: "Frappe", price: 3.80, discount: 5 },
  { proname: "Butter Croissant", cate: "Bakery", price: 1.90, discount: 0 }
];
console.log("ទិន្នន័យ Seed ដើមក្នុង vy_pos_local:", seededMenu.length, "មុខ");
```

### មេរៀនទី ៦ — បង្កើត CategoryController & ProductController (GET, POST, PUT, DELETE)

យើងបង្កើត Endpoints ស្តង់ដារដែល **Angular** និង **Postman** អាចហៅប្រើបានភ្លាម៖
- **`GET /api/category`** ➔ ទាញប្រភេទទំនិញទាំងអស់ពី MongoDB
- **`POST /api/category`** ➔ បន្ថែម Category ថ្មី (បើទទេ Return `422 Validation failed`)
- **`GET /api/product?cateId=...`** ➔ ទាញផលិតផលទាំងអស់ ឬច្រោះតាម `cateId`
- **`POST /api/product`**, **`PUT /api/product/{id}`**, **`DELETE /api/product/{id}`**!

```javascript
const apiEndpoints = [
  "GET    http://localhost:5155/api/category",
  "POST   http://localhost:5155/api/category",
  "GET    http://localhost:5155/api/product",
  "POST   http://localhost:5155/api/product",
  "DELETE http://localhost:5155/api/product/{id}"
];
apiEndpoints.forEach((ep) => console.log(ep));
```

### មេរៀនទី ៧ — OrderController & Atomic Stock ($inc)៖ គណនាវិក្កយបត្រ និងកាត់ស្តុកក្នុង MongoDB

ពេលអតិថិជនចុច **Checkout (បង់ប្រាក់)** នៅលើ Angular៖
1. Frontend បញ្ជូនតែ `[{ productId, qty }]` ទៅ `POST /api/order/checkout` (**ហាមជឿតម្លៃដែលផ្ញើពី Frontend ដាច់ខាត — Backend C# ត្រូវទាញតម្លៃពិតពី MongoDB មកគណនាដោយខ្លួនឯងដើម្បីសុវត្ថិភាព!**)
2. C# កាត់ស្តុកក្នុង MongoDB ដោយប្រើ **`Builders<Product>.Update.Inc(p => p.Stock, -line.Qty)`**
3. រក្សាទុកវិក្កយបត្រចូល Collection `orders`!

```javascript
// ដំណើរការគណនាវិក្កយបត្រប្រកបដោយសុវត្ថិភាពនៅខាង C# Server
function serverCheckout(dbProducts, cartReq) {
  let grandTotal = 0;
  for (const item of cartReq) {
    const p = dbProducts.find((x) => x.id === item.productId);
    if (!p) continue;
    const unitNet = Number((p.price * (1 - p.discount / 100)).toFixed(2));
    grandTotal += unitNet * item.qty;
    p.stock -= item.qty; // Atomic $inc: -qty ក្នុង MongoDB
  }
  return { orderNo: "INV-20261229-001", totalUsd: Number(grandTotal.toFixed(2)), remainingDb: dbProducts };
}

const mockDb = [{ id: "56", proname: "Oreo Frappe", price: 4.20, discount: 10, stock: 30 }];
console.log("លទ្ធផល Checkout:", serverCheckout(mockDb, [{ productId: "56", qty: 2 }]));
```

### មេរៀនទី ៨ — ការបើក CORS ក្នុង Program.cs ដើម្បីឱ្យ Angular (Port 4200) ហៅ C# API (Port 5155) បាន!

**ចំណុចដែលសិស្ស Full-Stack ជាប់គាំងញឹកញាប់បំផុត៖** ពេល Angular នៅ `localhost:4200` ហៅទៅ C# API នៅ `localhost:5155` Browser នឹងបិទលោត Error **`blocked by CORS policy`** ប្រសិនបើ C# មិនទាន់បើកសិទ្ធិឱ្យ `localhost:4200`!
ដូច្នេះក្នុង `Program.cs` យើងត្រូវបន្ថែម៖
```csharp
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAngularLocal", policy =>
        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod());
});
...
app.UseCors("AllowAngularLocal");
app.Run("http://localhost:5155");
```

```javascript
const corsHeaders = {
  "Access-Control-Allow-Origin": "http://localhost:4200",
  "Access-Control-Allow-Methods": "GET, POST, PUT, DELETE",
  "Access-Control-Allow-Headers": "Content-Type, Authorization"
};
console.log("CORS Headers ដែល C# Backend អនុញ្ញាតឱ្យ Angular:", corsHeaders);
```

---

## ផ្នែកទី ៣៖ សរសេរ Angular Frontend ភ្ជាប់ទៅ C# API (#9–#13)

### មេរៀនទី ៩ — បង្កើត Angular App & បើក provideHttpClient() ក្នុង app.config.ts

នៅក្នុង Angular Standalone Project (`FrontendAngular/src/app/app.config.ts`) យើងត្រូវបន្ថែម **`provideHttpClient()`** ចូល `providers` ទើប `PosService` អាចហៅ `http://localhost:5155/api/...` បាន (ប្រសិនបើភ្លេច នឹងលោត Error `NullInjectorError: No provider for _HttpClient`)!

```javascript
const appConfigProviders = [
  "provideBrowserGlobalErrorListeners()",
  "provideRouter(routes)",
  "provideHttpClient() // សំខាន់បំផុតសម្រាប់ហៅ API!"
];
console.log("app.config.ts providers:", appConfigProviders);
```

### មេរៀនទី ១០ — សរសេរ Angular Models & PosService (@Injectable + Observable)

បង្កើត `src/app/services/pos.service.ts` ប្រើ `@Injectable({ providedIn: 'root' })` និង `inject(HttpClient)` ដើម្បីទាក់ទងគ្រប់ Endpoints របស់ C# Backend៖
- `getCategories()` ➔ `GET http://localhost:5155/api/category`
- `createCategory(body)` ➔ `POST http://localhost:5155/api/category`
- `getProducts(cateId?)` ➔ `GET http://localhost:5155/api/product`
- `checkout(items)` ➔ `POST http://localhost:5155/api/order/checkout`!

```javascript
// គំរូ PosService ក្នុង Angular Frontend
const BASE_URL = "http://localhost:5155/api";
const serviceMethods = [
  `getCategories() -> GET  ${BASE_URL}/category`,
  `getProducts()   -> GET  ${BASE_URL}/product`,
  `createProduct() -> POST ${BASE_URL}/product`,
  `checkout()      -> POST ${BASE_URL}/order/checkout`
];
serviceMethods.forEach((m) => console.log(m));
```

### មេរៀនទី ១១ — បង្ហាញ Category Pills & Product Cards ក្នុង Angular (Signals + @for)

នៅក្នុង `App` Component (`src/app/app.ts`) ពេលបើកទំព័រ `ngOnInit()` វាហៅ `loadCategories()` និង `loadProducts()` ពី C# Backend រួចប្រើ **`computed()` Signal** ច្រោះផលិតផលតាម Category ដែលអ្នកប្រើចុច និងប្រអប់ស្វែងរក (Search) ភ្លាមៗ!

```javascript
const products = [
  { id: "1", cateId: "c2", proname: "Oreo Frappe", price: 4.20, discount: 10 },
  { id: "2", cateId: "c1", proname: "Iced Latte", price: 2.50, discount: 0 }
];
const selectedCate = "c2";
const filtered = products.filter((p) => !selectedCate || p.cateId === selectedCate);
console.log("ផលិតផលក្រោយចុច Filter Frappe:", filtered);
```

### មេរៀនទី ១២ — ប្រព័ន្ធកន្ត្រកទិញទំនិញ Cart & គណនាលុយ Checkout ទៅកាន់ C# + MongoDB

ពេលចុចលើ Product Card៖
1. បន្ថែមចូល `cart` Signal (បើមានក្នុងកន្ត្រកស្រាប់ បូក `qty + 1`, អាចចុច `+ / -` ឬលុបបាន)
2. ចុចប៊ូតុង **«គិតលុយ & រក្សាទុក (Checkout)»** ➔ បាញ់ `POST /api/order/checkout` ទៅ C# ➔ C# កាត់ស្តុកក្នុង MongoDB និងបង្កើតវិក្កយបត្រ `INV-...` រក្សាទុកក្នុង `orders` Collection!

```javascript
let cart = [{ id: "1", proname: "Oreo Frappe", price: 4.20, discount: 10, qty: 2 }];
const total = cart.reduce((sum, x) => sum + x.price * (1 - x.discount / 100) * x.qty, 0);
console.log(`កន្ត្រក POS សរុប: $${total.toFixed(2)} (${(Math.round(total * 4050 / 100) * 100).toLocaleString()} ៛)`);
```

### មេរៀនទី ១៣ — បន្ថែម & លុបទំនិញថ្មីពី Angular Form ទៅ MongoDB (Create / Delete Product)

នៅផ្នែកខាងលើនៃ Angular App មានប៊ូតុង **«+ បន្ថែមផលិតផលថ្មី»** និង **«+ បន្ថែម Category»**៖ ពេលវាយឈ្មោះ តម្លៃ រើសប្រភេទ រួចចុច Save វានឹងបាញ់ `POST` ទៅ C# រក្សាទុកក្នុង **MongoDB ពិតប្រាកដ** — ទោះអ្នកចុច Refresh (`F5`) ក៏ទំនិញថ្មីនោះនៅតែមានជានិច្ច!

```javascript
const newProductForm = {
  cateId: "c1",
  proname: "Caramel Macchiato",
  price: 3.40,
  discount: 0,
  stock: 25
};
console.log("Payload បាញ់ POST ទៅ http://localhost:5155/api/product:", newProductForm);
```

---

## ផ្នែកទី ៤៖ របៀប Run Project ទាំងមូលលើ Localhost & តេស្ត End-to-End (#14–#15)

### មេរៀនទី ១៤ — របៀបបើក Run Full-Stack Project ទាំងមូលលើកុំព្យូទ័រអ្នក (Step-by-Step)

ដើម្បីបើកដំណើរការប្រព័ន្ធ Full-Stack ពិតប្រាកដនៅក្នុងថត `C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local`៖

**ជំហានទី ១ — បើក Terminal ទី ១ (Run Backend C# + MongoDB)៖**
```powershell
cd "C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local\BackendApi"
dotnet run
```
*(រង់ចាំឃើញពាក្យ `Now listening on: http://localhost:5155`)*

**ជំហានទី ២ — បើក Terminal ទី ២ (Run Frontend Angular)៖**
```powershell
cd "C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local\FrontendAngular"
npx ng serve -o
```
*(វានឹងបើក Browser ទៅ **`http://localhost:4200`** ដោយស្វ័យប្រវត្តិ ហើយទាញទិន្នន័យពិតពី C# + MongoDB!)*

```javascript
console.log("Terminal 1 (C# Backend)  : dotnet run  -> http://localhost:5155/api/product");
console.log("Terminal 2 (Angular UI)  : ng serve -o -> http://localhost:4200");
console.log("MongoDB Compass          : mongodb://127.0.0.1:27017 -> database: vy_pos_local");
```

### មេរៀនទី ១៥ — ⭐ Full-Stack Checklist & Error Troubleshooting (ពេលជួបបញ្ហា)

សង្ខេបវិធីដោះស្រាយបញ្ហាដែលឧស្សាហ៍ជួបពេល Run Full-Stack Local៖
1. **Angular មិនចេញទិន្នន័យ / Network Error៖** ពិនិត្យថា Terminal ទី ១ (`dotnet run`) កំពុង Run នៅ `http://localhost:5155` និង Windows Service `MongoDB` កំពុង `Running`។
2. **CORS Error ក្រហមក្នុង Console (F12)៖** ត្រូវប្រាកដថាបើក Angular តាម `http://localhost:4200` (ត្រូវគ្នានឹង `WithOrigins("http://localhost:4200")` ក្នុង `Program.cs`)។
3. **ចង់បញ្ចូល/មើលទិន្នន័យផ្ទាល់៖** បើក **MongoDB Compass** ➔ `vy_pos_local` ➔ មើល Collections `categories`, `products`, និង `orders` ដែលទើប Checkout!

```javascript
const checklist = [
  "[1] MongoDB Service 9.0 Running on 127.0.0.1:27017",
  "[2] C# Backend compiled & listening on http://localhost:5155",
  "[3] Angular Frontend built & served on http://localhost:4200",
  "[4] CORS AllowAngularLocal enabled in Program.cs"
];
checklist.forEach((c) => console.log(c));
```
