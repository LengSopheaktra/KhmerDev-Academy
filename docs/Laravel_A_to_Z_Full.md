# មេរៀន Laravel 12 Full Course A–Z ជាភាសាខ្មែរ (៣០ មេរៀនពេញ)
> បកប្រែ និងពន្យល់លម្អិតពី **TheCodeholic — Laravel 12 in 11 hours** (`https://www.youtube.com/watch?v=0M84Nk7iWkA`) + **API Resources, Sanctum Auth, DB::transaction & VPS Deploy**

---

## ផ្នែកទី ១៖ មូលដ្ឋាន Laravel 12, Routing, Controllers & Blade (#1–#15)

### មេរៀនទី ១ — ស្គាល់ Laravel 12 MVC Architecture & ការបង្កើត Project

**Laravel 12** គឺជា PHP Framework លេខ ១ សម្រាប់បង្កើត Web App, REST API និង POS/E-Commerce យ៉ាងរហ័ស ដោយប្រើរចនាសម្ព័ន្ធ **MVC (Model–View–Controller)**៖
- **Model (`app/Models`)** ➔ ទាក់ទង Database (Eloquent ORM)
- **View (`resources/views`)** ➔ បង្ហាញ HTML ជាមួយ **Blade Engine**
- **Controller (`app/Http/Controllers`)** ➔ ទទួល Request និងគ្រប់គ្រង Logic។

ដំឡើង Project ថ្មី៖ `composer create-project laravel/laravel my-pos && php artisan serve`។

```php
artisan("make:model Product -m");
artisan("make:controller ProductController");
console.log("Laravel 12 MVC Ready -> http://127.0.0.1:8000");
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
$ php artisan make:model Product -m
INFO  Model & Migration created successfully.
$ php artisan make:controller ProductController
INFO  Controller created successfully.
Laravel 12 MVC Ready -> http://127.0.0.1:8000
```

### មេរៀនទី ២ — រចនាសម្ព័ន្ធ Folders របស់ Laravel & Artisan CLI (`php artisan`)

ស្គាល់ Folders សំខាន់ៗក្នុង Laravel៖
- `routes/web.php` & `routes/api.php` — កំណត់ URL ទាំងអស់
- `app/Models/` & `app/Http/Controllers/` — កូដ PHP Backend
- `database/migrations/` — បង្កើត Tables តាមកូដ
- `.env` — កំណត់ Password MySQL/PostgreSQL និង `APP_KEY`។

```php
artisan("route:list");
console.log("Folders: routes/, app/Models/, database/migrations/, resources/views/");
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
$ php artisan route:list
GET|HEAD  api/products ... ProductController@index
POST      api/products ... ProductController@store
Folders: routes/, app/Models/, database/migrations/, resources/views/
```

### មេរៀនទី ៣ — Laravel Routing (`Route::get`, `Route::post`, Route Parameters & Named Routes)

ក្នុង `routes/web.php` ឬ `routes/api.php` យើងកំណត់ផ្លូវ URL ដោយ **`Route::get()`**, **`Route::post()`**：
```php-ref
Route::get('/products/{id}', fn($id) => "Product #$id")->whereNumber('id')->name('products.show');
```

```php
Route.get("/api/health", () => response().json({ ok: true, framework: "Laravel 12" }));
Route.get("/api/products", () => response().json({ count: Product.all().length, data: Product.all() }));

Route.dispatch("GET", "/api/health");
Route.dispatch("GET", "/api/products");
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
[GET /api/health] -> {"status":200,"json":{"ok":true,"framework":"Laravel 12"}}
[GET /api/products] -> {"status":200,"json":{"count":4,"data":[{"id":1,"category_id":2,"name":"Oreo Frappe","price":4.2,"stock":30,"published":true},{"id":2,"category_id":1,"name":"Iced Latte","price":2.5,"stock":50,"published":true},{"id":3,"category_id":2,"name":"Matcha Cream","price":3.8,"stock":18,"published":true},{"id":4,"category_id":1,"name":"Espresso","price":1.8,"stock":40,"published":false}]}}
```

### មេរៀនទី ៤ — Route Groups (`prefix`, `middleware`) & Fallback 404

ដើម្បីកុំឱ្យសរសេរ `/api/v1/` ដដែលៗ គេប្រើ **`Route::prefix('v1')->group(...)`** ហើយដាក់ `Route::fallback(...)` សម្រាប់ទំព័រ 404។

```php
Route.get("/api/v1/categories", () => Category.all());
Route.dispatch("GET", "/api/v1/categories");
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
[GET /api/v1/categories] -> [{"id":1,"name":"Coffee","slug":"coffee"},{"id":2,"name":"Frappe","slug":"frappe"}]
```

### មេរៀនទី ៥ — Controllers & Resource Controllers (`php artisan make:controller --resource`)

**Controller** ជួយបំបែក Logic ចេញពី `routes/web.php` ឱ្យស្អាត៖
- `index()` (បង្ហាញទាំងអស់), `show($id)` (១ ធាតុ), `store(Request $req)` (រក្សាទុក), `update()`, `destroy()`!

```php
const ProductController = {
  index: () => response().json({ data: Product.all() }),
  show: (id) => response().json({ data: Product.find(id) })
};
Route.get("/products", () => ProductController.index());
Route.get("/products/1", () => ProductController.show(1));

Route.dispatch("GET", "/products");
Route.dispatch("GET", "/products/1");
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
[GET /products] -> {"status":200,"json":{"data":[{"id":1,"category_id":2,"name":"Oreo Frappe","price":4.2,"stock":30,"published":true},{"id":2,"category_id":1,"name":"Iced Latte","price":2.5,"stock":50,"published":true},{"id":3,"category_id":2,"name":"Matcha Cream","price":3.8,"stock":18,"published":true},{"id":4,"category_id":1,"name":"Espresso","price":1.8,"stock":40,"published":false}]}}
[GET /products/1] -> {"status":200,"json":{"data":{"id":1,"category_id":2,"name":"Oreo Frappe","price":4.2,"stock":30,"published":true}}}
```

### មេរៀនទី ៦ — Blade Views (`return view('home')`) & ការបញ្ជូនទិន្នន័យចូល View

Controller បញ្ជូនទិន្នន័យទៅ File `resources/views/pos/index.blade.php` តាម `view('pos.index', ['shop' => 'Khmer Café'])`។

```php
console.log(view("pos.index", { shop: "KhmerDev Café", currency: "USD" }));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
[Blade View: resources/views/pos/index.blade.php] data={"shop":"KhmerDev Café","currency":"USD"}
```

### មេរៀនទី ៧ — បង្ហាញទិន្នន័យក្នុង Blade (`{{ $name }}` XSS Safe vs `{!! $html !!}`)

ក្នុង Blade ត្រូវប្រើ **`{{ $var }}`** ជានិច្ច ព្រោះ Laravel បំលែង HTML Special Characters ដោយស្វ័យប្រវត្តិដើម្បី **ការពារ XSS Attack**!

```php
const html = bladeRender("<h1>Welcome to {{ $shop }}! Total items: {{ $count }}</h1>", {
  shop: "KhmerDev Shop",
  count: 12
});
console.log("Rendered Blade:", html);
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Rendered Blade: <h1>Welcome to KhmerDev Shop! Total items: 12</h1>
```

### មេរៀនទី ៨ — Blade Directives (`@if`, `@foreach`, `@forelse`, `@csrf`)

Blade មាន Directives ងាយសរសេរ៖ `@if ... @endif`, `@foreach ($products as $p) ... @endforeach`, និង **`@csrf`** (ត្រូវដាក់ក្នុងគ្រប់ `<form method="POST">` ដើម្បីការពារ CSRF Attack!)។

```php
const tpl = `<ul>@foreach ($products as $p)<li>{{ $p->name }}: ${{ $p->price }}</li>@endforeach</ul>@if ($open)<span>OPEN</span>@endif`;
console.log(bladeRender(tpl, { products: Product.all().slice(0, 2), open: true }));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
<ul><li>Oreo Frappe: $4.2</li><li>Iced Latte: $2.5</li></ul><span>OPEN</span>
```

### មេរៀនទី ៩ — Template Inheritance (`@extends('layouts.app')`, `@yield`, `@section`)

ជំនួសការ Copy Header & Footer គ្រប់ទំព័រ គេបង្កើត `layouts/app.blade.php` មាន **`@yield('content')`** ហើយទំព័រកូនប្រើ **`@extends('layouts.app')`**!

```php
const masterLayout = `<header>KhmerDev Nav</header><main>{{ $content }}</main><footer>© 2026</footer>`;
console.log(bladeRender(masterLayout, { content: "Home Page Content" }));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
<header>KhmerDev Nav</header><main>Home Page Content</main><footer>© 2026</footer>
```

### មេរៀនទី ១០ — Blade Components (`<x-product-card :item="$p" />` & `{{ $slot }}`)

**Blade Components** ដូច React Components ដែរ! បង្កើត `resources/views/components/card.blade.php` រួចហៅ `<x-card title="Oreo">...</x-card>`។

```php
const cardComponent = `<div class="card"><h3>{{ $title }}</h3><div>{{ $slot }}</div></div>`;
console.log(bladeRender(cardComponent, { title: "Oreo Frappe", slot: "Price: $4.20" }));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
<div class="card"><h3>Oreo Frappe</h3><div>Price: $4.20</div></div>
```

### មេរៀនទី ១១ — ⭐ Mini Project ១៖ បង្កើតទំព័រ Car/Product Showcase Routes + Views

ផ្គុំ Route + Controller + Blade View + Component ដើម្បីបង្កើតទំព័រ Home, Catalog និង Login!

```php
Route.get("/", () => view("home", { featured: Product.where("published", true).get() }));
Route.dispatch("GET", "/");
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
[GET /] -> [Blade View: resources/views/home.blade.php] data={"featured":[{"id":1,"category_id":2,"name":"Oreo Frappe","price":4.2,"stock":30,"published":true},{"id":2,"category_id":1,"name":"Iced Latte","price":2.5,"stock":50,"published":true},{"id":3,"category_id":2,"name":"Matcha Cream","price":3.8,"stock":18,"published":true}]}
```

### មេរៀនទី ១២ — ភ្ជាប់ Database ក្នុង `.env` (MySQL / SQLite / PostgreSQL)

ក្នុង Laravel 12 SQLite ដើរស្រាប់ៗ ឬកែ `.env` ទៅ MySQL (`DB_CONNECTION=mysql`, `DB_DATABASE=vy_pos`, `DB_USERNAME=root`)។

```php
const envDbConfig = { DB_CONNECTION: "mysql", DB_HOST: "127.0.0.1", DB_PORT: 3306, DB_DATABASE: "khmer_pos" };
console.log("Laravel .env DB Config:", envDbConfig);
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Laravel .env DB Config: {"DB_CONNECTION":"mysql","DB_HOST":"127.0.0.1","DB_PORT":3306,"DB_DATABASE":"khmer_pos"}
```

### មេរៀនទី ១៣ — Database Migrations (`Schema::create`, `foreignId()->constrained()`)

**Migrations** គឺជា Version Control សម្រាប់ Tables ក្នុង Database! បង្កើត Table `products` ភ្ជាប់ `categories` ដោយ `$table->foreignId('category_id')->constrained()->cascadeOnDelete();` រួច Run `php artisan migrate`!

```php
artisan("migrate");
console.log("Schema::create('products') -> id, category_id (FK), name, price, stock, timestamps");
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
$ php artisan migrate
INFO  Running migrations: 0001_create_products_table ... DONE
Schema::create('products') -> id, category_id (FK), name, price, stock, timestamps
```

### មេរៀនទី ១៤ — **Eloquent ORM Basics** (`all`, `find`, `create`, `$fillable`)

**Eloquent ORM** តំណាង ១ Table ដោយ ១ Model Class (`Product`) ដើម្បី Query ដោយមិនបាច់សរសេរ SQL វែង! (កំណត់ `protected $fillable = ['name', 'price', 'stock', 'category_id'];` ការពារ Mass Assignment!)

```php
console.log("All products:", Product.all().length);
const added = Product.create({ category_id: 1, name: "Butter Croissant", price: 1.90, stock: 25, published: true });
console.log("Product::create() ->", added);
console.log("Product::find(1) ->", Product.find(1));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
All products: 4
Product::create() -> {"id":5,"category_id":1,"name":"Butter Croissant","price":1.9,"stock":25,"published":true}
Product::find(1) -> {"id":1,"category_id":2,"name":"Oreo Frappe","price":4.2,"stock":30,"published":true}
```

### មេរៀនទី ១៥ — **Eloquent Relationships** (`hasMany`, `belongsTo` & Eager Loading `with()`)

ទំនាក់ទំនង Table ក្នុង Laravel ងាយបំផុត៖
- `Category`: `return $this->hasMany(Product::class);`
- `Product`: `return $this->belongsTo(Category::class);`
ប្រើ **`Product::with('category')->get()`** ដើម្បីជៀសវាងបញ្ហា **N+1 Query Problem**!

```php
const eagerProducts = Product.with("category").limit(2).get();
console.log("Eager Loaded with('category'):", eagerProducts);
const cat = Category.find(2);
console.log("Category Frappe products:", cat.products.map((p) => p.name));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Eager Loaded with('category'): [{"id":1,"category_id":2,"name":"Oreo Frappe","price":4.2,"stock":30,"published":true,"category":{"id":2,"name":"Frappe","slug":"frappe"}},{"id":2,"category_id":1,"name":"Iced Latte","price":2.5,"stock":50,"published":true,"category":{"id":1,"name":"Coffee","slug":"coffee"}}]
Category Frappe products: ["Oreo Frappe","Matcha Cream"]
```

---

## ផ្នែកទី ២៖ Eloquent Query Pro, Validation, Sanctum API & Deploy (#16–#30)

### មេរៀនទី ១៦ — Model Factories (`fake()->name()`) បង្កើតទិន្នន័យសាកល្បងរាប់រយ

**Factory** ជួយបង្កើតទិន្នន័យក្លែងក្លាយស្អាតៗ (ដូចជា Product 50 មុខ) ក្នុង ១ វិនាទី៖ `Product::factory(50)->create()`!

```php
function fakeProduct(idx) {
  return { id: 10 + idx, name: "Item #" + idx, price: Number((1.5 + idx * 0.8).toFixed(2)) };
}
console.log("Factory generated 3 items:", [1, 2, 3].map(fakeProduct));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Factory generated 3 items: [{"id":11,"name":"Item #1","price":2.3},{"id":12,"name":"Item #2","price":3.1},{"id":13,"name":"Item #3","price":3.9}]
```

### មេរៀនទី ១៧ — Database Seeders (`php artisan db:seed`) បញ្ចូលទិន្នន័យដំបូង

ប្រើ `DatabaseSeeder` ដើម្បីបញ្ចូល Admin Account, Categories មូលដ្ឋាន និងទិន្នន័យគំរូពេលដំឡើង Project លើ Server ថ្មី (`php artisan migrate --seed`)!

```php
artisan("db:seed");
console.log("Seeded Categories:", Category.all());
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
$ php artisan db:seed
INFO  Seeding database with ProductFactory (10 records) ... DONE
Seeded Categories: [{"id":1,"name":"Coffee","slug":"coffee"},{"id":2,"name":"Frappe","slug":"frappe"}]
```

### មេរៀនទី ១៨ — បញ្ជូនទិន្នន័យពី Database ទៅកាន់ Blade Website

ក្នុង Controller យើងទាញ `Product::with('category')->where('published', true)->get()` រួចបញ្ជូនទៅ Blade `@foreach`!

```php
const pub = Product.with("category").where("published", true).get();
console.log(bladeRender("Published Items: @foreach ($items as $i)[{{ $i->name }}] @endforeach", { items: pub }));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Published Items: [Oreo Frappe] [Iced Latte] [Matcha Cream]
```

### មេរៀនទី ១៩ — Eloquent `where()`, `orderBy()` & Search Filter

ប្រើ Chain Queries យ៉ាងខ្លីស្អាត៖ `Product::where('price', '>=', 2.5)->where('name', 'like', '%Frappe%')->orderBy('price', 'desc')->get()`!

```php
const res = Product.where("price", ">=", 2.5).orderBy("price", "desc").get();
console.log("Filtered >= $2.50 (DESC):", res);
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Filtered >= $2.50 (DESC): [{"id":1,"category_id":2,"name":"Oreo Frappe","price":4.2,"stock":30,"published":true},{"id":3,"category_id":2,"name":"Matcha Cream","price":3.8,"stock":18,"published":true},{"id":2,"category_id":1,"name":"Iced Latte","price":2.5,"stock":50,"published":true}]
```

### មេរៀនទី ២០ — Data Pagination (`->paginate(10)` & `{{ $items->links() }}`)

កុំប្រើ `->all()` បើមានទិន្នន័យរាប់ម៉ឺនជួរ! ប្រើ **`->paginate(2)`** ដើម្បីចែកទំព័រស្វ័យប្រវត្តិ (Page 1, Page 2, Total, Last Page)។

```php
const page1 = Product.where("published", true).paginate(2, 1);
console.log("Page 1 JSON:", page1);
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Page 1 JSON: {"data":[{"id":1,"category_id":2,"name":"Oreo Frappe","price":4.2,"stock":30,"published":true},{"id":2,"category_id":1,"name":"Iced Latte","price":2.5,"stock":50,"published":true}],"total":3,"per_page":2,"current_page":1,"last_page":2}
```

### មេរៀនទី ២១ — Requests, Form Validation (`$request->validate`) & JSON Responses

មុន Save ចូល Database Laravel ផ្ទៀងផ្ទាត់ទិន្នន័យដោយ `$request->validate(['name' => 'required|min:2', 'price' => 'required|numeric|min:0.1'])`! បើខុស Laravel ឆ្លើយ **422 Validation Failed** ដោយស្វ័យប្រវត្តិ។

```php
Route.post("/api/products", (req) => {
  if (!req.body.name || req.body.price <= 0) return response().json({ statusCode: 422, message: "Validation failed" }, 422);
  const item = Product.create(req.body);
  return response().json({ success: true, data: item }, 201);
});

Route.dispatch("POST", "/api/products", { name: "", price: 0 });
Route.dispatch("POST", "/api/products", { category_id: 2, name: "Mango Smoothie", price: 3.20, stock: 20, published: true });
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
[POST /api/products] -> {"status":422,"json":{"statusCode":422,"message":"Validation failed"}}
[POST /api/products] -> {"status":201,"json":{"success":true,"data":{"id":5,"category_id":2,"name":"Mango Smoothie","price":3.2,"stock":20,"published":true}}}
```

### មេរៀនទី ២២ — **FormRequest Class** (`StoreProductRequest`) កាត់បន្ថយ Code ក្នុង Controller

ដើម្បីឱ្យ Controller ស្អាត (`Thin Controllers`) គេបង្កើត `php artisan make:request StoreProductRequest` ដាក់ Rules `rules()` ដាច់ដោយឡែក!

```php
function authorizeAndValidate(input) {
  const rules = { name: (v) => String(v || "").length >= 2, price: (v) => Number(v) > 0 };
  return rules.name(input.name) && rules.price(input.price);
}
console.log("FormRequest valid:", authorizeAndValidate({ name: "Latte", price: 2.5 }));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
FormRequest valid: true
```

### មេរៀនទី ២៣ — **Laravel API Resources** (`ProductResource`) រៀបចំ JSON Schema ស្អាតឱ្យ Angular/React

**API Resource** ជួយបំប្លែង Database Columns ទៅជា JSON ស្អាតៗ (លាក់ `password`, Format តម្លៃ, បន្ថែម `category_name`) មុនផ្ញើទៅ Angular ឬ React!

```php
function toProductResource(p) {
  return { id: p.id, proname: p.name, priceUsd: "$" + p.price.toFixed(2), category: p.category ? p.category.name : null };
}
console.log("API Resource Output:", Product.with("category").limit(2).get().map(toProductResource));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
API Resource Output: [{"id":1,"proname":"Oreo Frappe","priceUsd":"$4.20","category":"Frappe"},{"id":2,"proname":"Iced Latte","priceUsd":"$2.50","category":"Coffee"}]
```

### មេរៀនទី ២៤ — **Laravel Middleware** (Auth, Role Guard, CORS & Rate Limiting)

**Middleware** គឺជាទ្វារត្រួតពិនិត្យ Request មុនពេលចូលដល់ Controller៖
- `auth:sanctum` — ពិនិត្យ Bearer Token
- `throttle:60,1` — ការពារ Spam / Brute-force (60 requests/នាទី)
- `config/cors.php` — បើក CORS ឱ្យ Angular (`:4200`) និង React (`:5173`)!

```php
function roleMiddleware(user, requiredRole) {
  if (!user) return "401 Unauthenticated";
  if (user.role !== requiredRole) return "403 Forbidden";
  return "200 Next() -> Controller";
}
console.log("Cashier -> Admin route:", roleMiddleware({ role: "cashier" }, "admin"));
console.log("Admin -> Admin route:", roleMiddleware({ role: "admin" }, "admin"));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Cashier -> Admin route: 403 Forbidden
Admin -> Admin route: 200 Next() -> Controller
```

### មេរៀនទី ២៥ — **Laravel Sanctum** API Authentication (Login & Issue Bearer Token)

**Laravel Sanctum** បង្កើត Personal Access Token ឱ្យ Mobile App (Flutter) ឬ SPA (Angular/React) ដោយ៖
`$token = $user->createToken('pos-app')->plainTextToken;`!

```php
function sanctumLogin(email, pass) {
  if (email === "admin@khmer.dev" && pass === "secret123") {
    return { token: "1|sanctum_pos_9f8a7b6c5d", token_type: "Bearer" };
  }
  return { message: "Invalid credentials" };
}
console.log("Sanctum Login:", sanctumLogin("admin@khmer.dev", "secret123"));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Sanctum Login: {"token":"1|sanctum_pos_9f8a7b6c5d","token_type":"Bearer"}
```

### មេរៀនទី ២៦ — File Uploads (`Storage::disk('public')`) & Image Preview

រក្សាទុករូបភាពផលិតផលដោយ `$path = $request->file('image')->store('products', 'public');` រួចបង្កើត Link ដោយ `php artisan storage:link`!

```php
function simulateImageUpload(filename) {
  const storedPath = "products/" + Date.now() + "_" + filename;
  return { storedPath, publicUrl: "https://api.shop.kh/storage/" + storedPath };
}
console.log("Uploaded:", simulateImageUpload("oreo-frappe.jpg"));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Uploaded: {"storedPath":"products/1798615095117_oreo-frappe.jpg","publicUrl":"https://api.shop.kh/storage/products/1798615095117_oreo-frappe.jpg"}
```

### មេរៀនទី ២៧ — DB Transactions (`DB::transaction`) សម្រាប់ POS Checkout កាត់ស្តុកសុវត្ថិភាព

ពេល Checkout POS ត្រូវបង្កើត `Order` + កាត់ស្តុក `decrement('stock', $qty)` ក្នុង **`DB::transaction(...)`** ជានិច្ច — បើជំហានណាមួយ Error វា Rollback វិញទាំងអស់!

```php
function checkoutTransaction(productId, qty) {
  const p = Product.find(productId);
  if (!p || p.stock < qty) return "ROLLBACK: Insufficient stock";
  p.stock -= qty;
  return { status: "COMMITTED", orderTotal: Number((p.price * qty).toFixed(2)), remainingStock: p.stock };
}
console.log("Checkout 2x Oreo Frappe:", checkoutTransaction(1, 2));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Checkout 2x Oreo Frappe: {"status":"COMMITTED","orderTotal":8.4,"remainingStock":28}
```

### មេរៀនទី ២៨ — Queues, Jobs & Caching (`Cache::remember`) បង្កើនល្បឿន API 10x

ប្រើ `Cache::remember('menu_items', 300, fn() => ...)` ដើម្បីរក្សាម៉ឺនុយក្នុង Redis ៥ នាទី និង `SendReceiptJob::dispatch($order)` សម្រាប់ផ្ញើ Email/Telegram នៅ Background!

```php
const redisCache = {};
function cacheRemember(key, loader) {
  if (redisCache[key]) return { hit: true, data: redisCache[key] };
  redisCache[key] = loader();
  return { hit: false, data: redisCache[key] };
}
console.log("Call 1 (DB):", cacheRemember("menu", () => Product.all().length));
console.log("Call 2 (Cache HIT):", cacheRemember("menu", () => Product.all().length));
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Call 1 (DB): {"hit":false,"data":4}
Call 2 (Cache HIT): {"hit":true,"data":4}
```

### មេរៀនទី ២៩ — Deploy Laravel ឡើង Production VPS Server (Nginx, PHP-FPM, SSL & `.env`)

ជំហាន Deploy Laravel លើ Linux VPS (Ubuntu + Nginx + SSL)：
1. Set `APP_ENV=production`, `APP_DEBUG=false`
2. Run `composer install --no-dev --optimize-autoloader`
3. Cache Config/Routes: `php artisan config:cache && php artisan route:cache && php artisan view:cache`
4. Point Nginx root ទៅ Folder **`public/`** (មិនមែន Root Folder ទេ ដើម្បីការពារ `.env`!)។

```php
const prodChecklist = ["APP_DEBUG=false", "Nginx root -> /var/www/app/public", "php artisan config:cache", "php artisan route:cache", "SSL Certbot HTTPS"];
console.log("Laravel Production Checklist:", prodChecklist);
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
Laravel Production Checklist: ["APP_DEBUG=false","Nginx root -> /var/www/app/public","php artisan config:cache","php artisan route:cache","SSL Certbot HTTPS"]
```

### មេរៀនទី ៣០ — ⭐ Capstone Project៖ Laravel 12 REST API + Sanctum + Eloquent POS Backend

**អបអរសាទរ! អ្នកបានចេះ Laravel 12 ពី 0 ដល់ Production API!**
ខាងក្រោមជា Mini Capstone POS API ដែលបង្រួបបង្រួម Route, Validation, Eloquent Relationship និង JSON Resource!

```php
Route.get("/api/pos/menu", () => {
  const items = Product.with("category").where("published", true).get();
  return response().json({ success: true, items });
});
Route.post("/api/pos/checkout", (req) => {
  const p = Product.find(req.body.product_id);
  const total = Number((p.price * req.body.qty).toFixed(2));
  return response().json({ receipt: "INV-2026-01", item: p.name, totalUsd: total, khr: Math.round(total * 4050) }, 201);
});

Route.dispatch("GET", "/api/pos/menu");
Route.dispatch("POST", "/api/pos/checkout", { product_id: 1, qty: 2 });
```

**លទ្ធផលពិត (Laravel Runtime):**
```text
[GET /api/pos/menu] -> {"status":200,"json":{"success":true,"items":[{"id":1,"category_id":2,"name":"Oreo Frappe","price":4.2,"stock":30,"published":true,"category":{"id":2,"name":"Frappe","slug":"frappe"}},{"id":2,"category_id":1,"name":"Iced Latte","price":2.5,"stock":50,"published":true,"category":{"id":1,"name":"Coffee","slug":"coffee"}},{"id":3,"category_id":2,"name":"Matcha Cream","price":3.8,"stock":18,"published":true,"category":{"id":2,"name":"Frappe","slug":"frappe"}}]}}
[POST /api/pos/checkout] -> {"status":201,"json":{"receipt":"INV-2026-01","item":"Oreo Frappe","totalUsd":8.4,"khr":34020}}
```
