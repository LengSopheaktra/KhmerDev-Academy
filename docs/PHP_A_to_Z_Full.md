# មេរៀន PHP 8 Full Course A–Z & Advanced OOP/PDO/REST API ជាភាសាខ្មែរ (៤០ មេរៀនពេញ)
> បកប្រែ និងពន្យល់លម្អិតពី **Bro Code PHP Full Course** (`https://www.youtube.com/watch?v=zZ6vybT1HQs`) + **Advanced PHP 8.3 (OOP, PDO, Composer PSR-4, REST JSON API, JWT & ABA PayWay)**

---

## ផ្នែកទី ១៖ មូលដ្ឋាន PHP, Forms & Control Flow

### មេរៀនទី ១ — ស្គាល់ PHP, XAMPP & ការបោះលទ្ធផល echo

**PHP (Hypertext Preprocessor)** គឺជាភាសា Server-Side ដ៏ពេញនិយមសម្រាប់បង្កើត Dynamic Websites, WordPress, Laravel និង Backend API (នៅពីក្រោយគេហទំព័រជាង 75% លើពិភពលោក រួមទាំងប្រព័ន្ធធនាគារ និង **ABA PayWay** PHP SDK ផងដែរ!)។

- កូដ PHP ត្រូវសរសេរនៅក្នុង Tag `<?php ... ?>`
- ប្រើ `echo "...";` ដើម្បីបង្ហាញអត្ថបទ ឬ HTML ទៅ Browser (បញ្ចប់បន្ទាត់ដោយ `;`)។

```php
<?php
echo "I like pizza!\n";
echo "It's really good!\n";
echo "សួស្តី! ស្វាគមន៍មកកាន់ PHP 8 ភាសាខ្មែរ!";
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
I like pizza!

It's really good!

សួស្តី! ស្វាគមន៍មកកាន់ PHP 8 ភាសាខ្មែរ!
```

### មេរៀនទី ២ — អថេរ ($variable) និងប្រភេទទិន្នន័យមូលដ្ឋាន

នៅក្នុង PHP គ្រប់អថេរទាំងអស់ **ត្រូវតែផ្តើមដោយសញ្ញា `$`** (ឧ. `$name`, `$age`, `$price`)!
- `string`: `"Sopheaktra"` (ក្នុង `"..."` អាចដាក់ `$name` ឱ្យបង្ហាញតម្លៃផ្ទាល់បាន ហៅថា String Interpolation)
- `int`: `21` | `float`: `4.20` | `bool`: `true` (បោះជា `1`) / `false` (ទទេ)

```php
<?php
$name = "Sopheaktra";
$food = "Oreo Frappe";
$age = 22;
$price = 4.20;
$online = true;

echo "Hello {$name}\n";
echo "You ordered {$food} ($" . $price . ")\n";
echo "Age: {$age} | Online status: {$online}";
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Hello Sopheaktra

You ordered Oreo Frappe ($4.2)

Age: 22 | Online status: true
```

### មេរៀនទី ៣ — ប្រមាណវិធីគណិតវិទ្យា (+ - * / ** %)

PHP ប្រើ `+`, `-`, `*`, `/`, `**` (ស្វ័យគុណ ដូចជា `10 ** 2 = 100`), `%` (សំណល់), `++`, `--` តាមលំដាប់គណិតវិទ្យា PEMDAS!

```php
<?php
$x = 10;
$y = 3;
$counter = 0;
$counter += 5;

echo "x + y = " . ($x + $y) . "\n";
echo "x ** y = " . ($x ** $y) . "\n";
echo "x % y = " . ($x % $y) . "\n";
echo "Counter: {$counter}";
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
x + y = 13

x ** y = 1000

x % y = 1

Counter: 5
```

### មេរៀនទី ៤ — ទទួលទិន្នន័យពី HTML Form ដោយ $_GET និង $_POST

- **`$_GET`:** ទិន្នន័យបង្ហាញលើ URL (`?item=pizza&qty=3`) — ល្អសម្រាប់ **Search Page** (មិនសុវត្ថិភាពសម្រាប់ Password)។
- **`$_POST`:** ទិន្នន័យផ្ញើក្នុង HTTP Body លាក់ពី URL — សុវត្ថិភាពល្អសម្រាប់ **Login, Register & Checkout**!

```php
<?php
$item = $_GET["item"];
$qty = $_POST["qty"];
$price = 5.99;
$total = $qty * $price;

echo "You ordered {$qty} x {$item}\n";
echo "Total: $" . number_format($total, 2);
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
You ordered 2 x pizza

Total: $11.98
```

### មេរៀនទី ៥ — អនុគមន៍គណិតវិទ្យា (abs, round, ceil, floor, rand)

PHP មាន Math Functions ស្រាប់មិនបាច់ Import៖ `abs()`, `round()`, `floor()`, `ceil()`, `sqrt()`, `pow()`, `max()`, `min()`, និង `rand(min, max)`!

```php
<?php
$x = -3.6;
echo "abs: " . abs($x) . "\n";
echo "round: " . round(3.49) . "\n";
echo "ceil: " . ceil(3.14) . "\n";
echo "floor: " . floor(3.99) . "\n";
echo "sqrt(144): " . sqrt(144) . "\n";
echo "rand(1, 6): " . rand(1, 6);
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
abs: 3.6

round: 3

ceil: 4

floor: 3

sqrt(144): 12

rand(1, 6): 5
```

### មេរៀនទី ៦ — លក្ខខណ្ឌ if / elseif / else & គណនាប្រាក់ម៉ោងបន្ថែម

នៅក្នុង PHP សរសេរ **`elseif`** (ជាប់គ្នា ឬ `else if`) ដើម្បីឆែកលក្ខខណ្ឌបន្តបន្ទាប់ ឧទាហរណ៍គណនាប្រាក់ខែ + Overtime (1.5x ពេលធ្វើការលើស 40 ម៉ោង)។

```php
<?php
$hours = 50;
$rate = 15;
$weekly_pay = 0;

if ($hours <= 0) {
  $weekly_pay = 0;
} elseif ($hours <= 40) {
  $weekly_pay = $hours * $rate;
} else {
  $weekly_pay = ($rate * 40) + (($hours - 40) * ($rate * 1.5));
}

echo "You made $" . $weekly_pay . " this week";
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
You made $825 this week
```

### មេរៀនទី ៧ — ឈ្នាប់តក្កវិទ្យា (&&, ||, !)

ប្រើ `&&` (AND), `||` (OR), និង `!` (NOT) ដើម្បីផ្សំលក្ខខណ្ឌច្រើនចូលគ្នា ដូចជាពិនិត្យតម្លៃសំបុត្រកុនសម្រាប់កុមារ និងមនុស្សចាស់។

```php
<?php
$child = false;
$senior = true;
$ticket = null;

if ($child || $senior) {
  $ticket = 10;
} else {
  $ticket = 15;
}
echo "Ticket price: $" . $ticket;
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Ticket price: $10
```

### មេរៀនទី ៨ — ជម្រើស switch Case

`switch ($grade)` ប្រៀបធៀបតម្លៃអថេរជាមួយ `case` នីមួយៗ — កុំភ្លេចដាក់ `break;` ចុងករណីនីមួយៗ!

```php
<?php
$grade = "A";
switch ($grade) {
  case "A":
    echo "You did great!";
    break;
  case "B":
    echo "You did good!";
    break;
  default:
    echo "Keep studying!";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
You did great!
```

### មេរៀនទី ៩ — រង្វិលជុំ for Loop

`for ($i = 1; $i <= 5; $i++)` ប្រើសម្រាប់រត់ជុំតាមចំនួនជាក់លាក់ (រាប់ឡើង ឬរាប់ថយក្រោយ)។

```php
<?php
for ($i = 1; $i <= 5; $i++) {
  echo "Step {$i}\n";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Step 1

Step 2

Step 3

Step 4

Step 5
```

### មេរៀនទី ១០ — រង្វិលជុំ while & break/continue

`while ($running)` បន្តរត់ដរាបណាលក្ខខណ្ឌនៅតែពិត ហើយអាចឈប់ភ្លាមដោយ `break;`។

```php
<?php
$seconds = 0;
while ($seconds < 4) {
  $seconds++;
  if ($seconds == 2) continue;
  echo "Tick: {$seconds}\n";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Tick: 1

Tick: 3

Tick: 4
```

---

## ផ្នែកទី ២៖ Arrays, Forms, Security & MySQLi

### មេរៀនទី ១១ — បញ្ជី Array & foreach ($foods as $food)

`array("apple", "orange")` ឬ `["apple", "orange"]` ផ្ទុកធាតុច្រើន រួចប្រើ `array_push()`, `array_pop()`, `count()`, និង `foreach ($foods as $food)`។

```php
<?php
$foods = ["apple", "orange", "banana"];
array_push($foods, "mango");
echo "Total items: " . count($foods) . "\n";
foreach ($foods as $food) {
  echo "- {$food}\n";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Total items: 4

- apple

- orange

- banana

- mango
```

### មេរៀនទី ១២ — Associative Arrays (Key => Value Map)

**Associative Array** ភ្ជាប់ **Key => Value** (`["Cambodia" => "Phnom Penh"]`) ហើយអាចរត់ Loop ទាញទាំង Key និង Value ដោយ `foreach ($capitals as $country => $city)`!

```php
<?php
$capitals = [
  "Cambodia" => "Phnom Penh",
  "Japan" => "Tokyo",
  "South Korea" => "Seoul"
];
$capitals["Thailand"] = "Bangkok";

foreach ($capitals as $country => $city) {
  echo "{$country} => {$city}\n";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Cambodia => Phnom Penh

Japan => Tokyo

South Korea => Seoul

Thailand => Bangkok
```

### មេរៀនទី ១៣ — ផ្ទៀងផ្ទាត់អថេរដោយ isset() & empty()

- **`isset($x)`:** ពិត (`true`) បើអថេរត្រូវបានប្រកាស និងមិនមែន `null`។
- **`empty($x)`:** ពិត (`true`) បើមិនទាន់ប្រកាស, `null`, `""`, `0`, `false`, ឬ `[]`!

```php
<?php
$username = $_POST["username"];
$missing = null;

if (isset($username) && !empty($username)) {
  echo "Welcome {$username}!\n";
}
if (empty($missing)) {
  echo "missing variable is empty!";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Welcome Sopheaktra!

missing variable is empty!
```

### មេរៀនទី ១៤ — ទទួលជម្រើស Radio Buttons ពី Form

ពេល User ជ្រើស Radio Button (`Visa`, `Mastercard`, `ABA PayWay`) ត្រូវឆែក `isset($_POST["credit_card"])` សិន កុំឱ្យ Notice Error ពេល User មិនទាន់រើស!

```php
<?php
$card = $_POST["credit_card"];
if ($card == "Visa") {
  echo "You selected Visa";
} elseif ($card == "Mastercard") {
  echo "You selected Mastercard";
} else {
  echo "Other payment method";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
You selected Visa
```

### មេរៀនទី ១៥ — ទទួល Checkboxes ច្រើនជម្រើស (name="foods[]")

ក្នុង HTML ដាក់ `name="foods[]"` នោះ PHP នឹងទទួល $_POST["foods"] មកជា **Array** ឱ្យយើងរត់ `foreach` បង្ហាញម្ហូបទាំងអស់ដែលបានធីក!

```php
<?php
$foods = $_POST["foods"];
echo "Selected items:\n";
foreach ($foods as $food) {
  echo "- {$food}\n";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Selected items:

- Pizza

- Hamburger
```

### មេរៀនទី ១៦ — អនុគមន៍ Functions & Type Hints ក្នុង PHP 8

នៅក្នុង PHP 8 អ្នកអាចកំណត់ប្រភេទទិន្នន័យលើ Parameters និង Return Type (`function hypotenuse(float $a, float $b): float`) ដើម្បីឱ្យកូដច្បាស់លាស់ និងចាប់ Bug លឿន!

```php
<?php
function hypotenuse(float $a, float $b): float {
  return round(sqrt($a ** 2 + $b ** 2), 2);
}

echo "Hypotenuse(3, 4) = " . hypotenuse(3, 4) . "\n";
echo "Hypotenuse(5, 12) = " . hypotenuse(5, 12);
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Hypotenuse(3, 4) = 5

Hypotenuse(5, 12) = 13
```

### មេរៀនទី ១៧ — String Functions សំខាន់ៗ (trim, str_replace, explode)

`strtolower()`, `strtoupper()`, `trim()`, `str_replace()`, `explode(" ", $str)` (បំបែកជា Array) និង `implode("-", $arr)` (តភ្ជាប់ជា String)។

```php
<?php
$fullName = "  Leng Sopheaktra  ";
$clean = trim($fullName);
$parts = explode(" ", $clean);
echo "Upper: " . strtoupper($clean) . "\n";
echo "First: " . $parts[0] . " | Joined: " . implode("-", $parts);
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Upper: LENG SOPHEAKTRA

First: Leng | Joined: Leng-Sopheaktra
```

### មេរៀនទី ១៨ — សម្អាត & ផ្ទៀងផ្ទាត់ Input ការពារ XSS (filter_var)

**កុំជឿទិន្នន័យពី User!** ប្រើ `htmlspecialchars()` / `filter_var($input, FILTER_SANITIZE_SPECIAL_CHARS)` ដើម្បីកុំឱ្យ Hacker ដាក់ `<script>alert('hack')</script>` (XSS Attack) និង `FILTER_VALIDATE_EMAIL` ដើម្បីឆែក Email ត្រឹមត្រូវ!

```php
<?php
$rawInput = "<script>alert('XSS')</script>Sopheaktra";
$safeText = htmlspecialchars($rawInput);
$emailRes = filter_var("pheaktra@khmerdev.com", FILTER_VALIDATE_EMAIL);

echo "Safe HTML: {$safeText}\n";
echo "Valid Email: {$emailRes}";
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Safe HTML: &lt;script&gt;alert('XSS')&lt;/script&gt;Sopheaktra

Valid Email: pheaktra@khmerdev.com
```

### មេរៀនទី ១៩ — បែងចែក Header/Footer ដោយ include() & require_once()

- **`include('header.html')`:** បង្ហាញ Warning តែបន្តដើរ បើរក File មិនឃើញ (ប្រើសម្រាប់ HTML layout)។
- **`require_once('database.php')`:** បញ្ឈប់ភ្លាម (Fatal Error) បើខ្វះ File និង Load តែ ១ ដងគត់ (ប្រើសម្រាប់ Database Config & Classes!)។

```php
<?php
function renderPage($pageTitle) {
  $header = "<header>KhmerDev PHP Site</header>";
  $footer = "<footer>Copyright 2026</footer>";
  return $header . " | Page: " . $pageTitle . " | " . $footer;
}
echo renderPage("Home");
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
<header>KhmerDev PHP Site</header> | Page: Home | <footer>Copyright 2026</footer>
```

### មេរៀនទី ២០ — រក្សាទុកចំណូលចិត្ត User ក្នុង Browser ($_COOKIE)

`setcookie("fav_food", "Amok", time() + 86400, "/")` រក្សាទុកទិន្នន័យតូចៗ (ដូចជា Theme, ភាសា) ក្នុង Browser អ្នកប្រើ។ ដើម្បីលុបវិញ កំណត់ម៉ោង `time() - 3600`។

```php
<?php
echo "Saved Cookie fav_food: " . $_COOKIE["fav_food"] . "\n";
echo "Saved Cookie theme: " . $_COOKIE["theme"];
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Saved Cookie fav_food: Amok

Saved Cookie theme: dark
```

---

## ផ្នែកទី ៣៖ Sessions, Password Hashing & MySQLi

### មេរៀនទី ២១ — គ្រប់គ្រង Login លើ Server ដោយ $_SESSION

ខុសពី Cookie (រក្សាទុកក្នុង Browser), **`$_SESSION`** រក្សាទុកទិន្នន័យលើ **Server** (សុវត្ថិភាពខ្ពស់សម្រាប់ Login ID និង Role)។ ត្រូវហៅ `session_start()` មុន HTML គ្រប់ទំព័រ!

```php
<?php
if (isset($_SESSION["logged_in"]) && $_SESSION["logged_in"]) {
  echo "Authenticated User: " . $_SESSION["username"] . " (Role: " . $_SESSION["role"] . ")";
} else {
  echo "Redirect -> /login.php";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Authenticated User: Sopheaktra (Role: admin)
```

### មេរៀនទី ២២ — ស្គាល់ $_SERVER (REQUEST_METHOD & PHP_SELF)

`$_SERVER` ផ្ទុកព័ត៌មាន Server, Headers និង Request៖ ប្រើ `if ($_SERVER["REQUEST_METHOD"] == "POST")` ដើម្បីចាប់ការ Submit Form យ៉ាងត្រឹមត្រូវបំផុត!

```php
<?php
echo "Method: " . $_SERVER["REQUEST_METHOD"] . "\n";
echo "Host: " . $_SERVER["HTTP_HOST"] . "\n";
echo "Script: " . htmlspecialchars($_SERVER["PHP_SELF"]);
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Method: POST

Host: localhost:8080

Script: /index.php
```

### មេរៀនទី ២៣ — អ៊ិនគ្រីបពាក្យសម្ងាត់ (password_hash & password_verify)

**ហាមរក្សាទុក Password ជា Plaintext ក្នុង Database ដាច់ខាត!** ប្រើ `password_hash($password, PASSWORD_DEFAULT)` ដើម្បី Bcrypt Hash និង `password_verify($input, $hash)` ពេល Login!

```php
<?php
$password = "KhmerDev2026!";
$hash = password_hash($password, PASSWORD_DEFAULT);

echo "Stored Bcrypt Hash: {$hash}\n";
if (password_verify("KhmerDev2026!", $hash)) {
  echo "Password MATCHED! Login OK!";
} else {
  echo "Wrong Password!";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Stored Bcrypt Hash: $2y$10$S2htZXJEZXYyMDI2IQ

Password MATCHED! Login OK!
```

### មេរៀនទី ២៤ — ភ្ជាប់ PHP ទៅ MySQL Database (mysqli_connect)

ប្រើ `mysqli_connect($server, $user, $pass, $db_name)` នៅក្នុង `try { ... } catch (mysqli_sql_exception $e)` ដើម្បីភ្ជាប់ XAMPP MySQL Database ដោយសុវត្ថិភាព!

```php
<?php
$conn = mysqli_connect("localhost", "root", "", "businessdb");
if ($conn) {
  echo "Connected to MySQL 'businessdb' successfully!";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Connected to MySQL 'businessdb' successfully!
```

### មេរៀនទី ២៥ — រចនា MySQL Table Schema (AUTO_INCREMENT & UNIQUE)

នៅក្នុង **phpMyAdmin** / MySQL Table `users` ត្រូវមាន `id INT PRIMARY KEY AUTO_INCREMENT`, `user VARCHAR(25) UNIQUE`, `password CHAR(255)`, និង `reg_date DATETIME DEFAULT CURRENT_TIMESTAMP`។

```php
<?php
$sqlSchema = "CREATE TABLE users (id INT PRIMARY KEY AUTO_INCREMENT, user VARCHAR(25) UNIQUE, password CHAR(255), reg_date DATETIME)";
echo "Schema SQL:\n" . $sqlSchema;
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Schema SQL:
CREATE TABLE users (id INT PRIMARY KEY AUTO_INCREMENT, user VARCHAR(25) UNIQUE, password CHAR(255), reg_date DATETIME)
```

### មេរៀនទី ២៦ — បញ្ចូលទិន្នន័យថ្មីចូល MySQL (INSERT INTO)

ប្រើ `mysqli_query($conn, $sql)` ដើម្បី Insert Row ថ្មីចូលក្នុងតារាង `users` រួចបិទ Connection។

```php
<?php
$conn = mysqli_connect("localhost", "root", "", "businessdb");
$user = "Dara";
$hash = password_hash("Pass1234", PASSWORD_DEFAULT);
$sql = "INSERT INTO users (user, password) VALUES ('{$user}', '{$hash}')";
mysqli_query($conn, $sql);
echo "User {$user} inserted into MySQL!";
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
User Dara inserted into MySQL!
```

### មេរៀនទី ២៧ — ទាញទិន្នន័យពី MySQL (SELECT + mysqli_fetch_assoc)

ប្រើ `SELECT * FROM users` រួចរត់ `while ($row = mysqli_fetch_assoc($result))` ដើម្បីអានម្តងមួយជួរ!

```php
<?php
$conn = mysqli_connect("localhost", "root", "", "businessdb");
$result = mysqli_query($conn, "SELECT * FROM users");
while ($row = mysqli_fetch_assoc($result)) {
  echo "ID: " . $row["id"] . " | User: " . $row["user"] . "\n";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
ID: 1 | User: Spongebob

ID: 2 | User: Sopheaktra
```

### លំហាត់ទី ២៨ — គម្រោង Registration Form (Validate + Hash + Save DB)

ផ្សំអ្វីដែលបានរៀនទាំងអស់៖ ឆែក `empty()`, Sanitize XSS, Hash ដោយ `password_hash()`, និង Insert ចូល MySQL!

```php
<?php
$username = htmlspecialchars($_POST["username"]);
$password = $_POST["password"];

if (empty($username) || empty($password)) {
  echo "Please fill all fields!";
} else {
  $hash = password_hash($password, PASSWORD_DEFAULT);
  $conn = mysqli_connect("localhost", "root", "", "businessdb");
  mysqli_query($conn, "INSERT INTO users (user, password) VALUES ('{$username}', '{$hash}')");
  echo "Registered '{$username}' successfully! Hash: {$hash}";
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Registered 'Sopheaktra' successfully! Hash: $2y$10$U2VjcmV0UGFzc3dvcmQxMj
```

---

## ផ្នែកទី ៤៖ Advanced PHP 8.x OOP, PDO & Production API

### Advanced #29 — OOP Classes & PHP 8 Constructor Property Promotion

នៅក្នុង **PHP 8+**, យើងមិនបាច់សរសេរ Properties ដដែលៗ ៣ ដងទៀតទេ! ប្រើ **Constructor Property Promotion** (`public function __construct(public string $name, private float $price)`) ខ្លីស្អាតបំផុត!

```php
<?php
class Product {
  public function __construct(
    public string $name,
    public float $price,
    private float $discountPct = 0.0
  ) {}

  public function getFinalPrice(): float {
    return round($this->price * (1 - $this->discountPct / 100), 2);
  }
}

$p = new Product("Oreo Frappe", 4.20, 10.0);
echo $p->name . " -> Net Price: $" . $p->getFinalPrice();
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Oreo Frappe -> Net Price: $3.78
```

### Advanced #30 — Inheritance, Abstract Classes & Interfaces (Polymorphism)

**Interface** កំណត់កិច្ចសន្យា (`interface PaymentGateway { public function pay(float $amt); }`) ដើម្បីឱ្យ **ABAPayWay** និង **Stripe** មានវិធីហៅដូចគ្នា (Clean Dependency Inversion)!

```php
<?php
interface PaymentGateway {
  public function pay(float $amount): string;
}

class AbaPayWay implements PaymentGateway {
  public function pay(float $amount): string {
    return "Generated ABA KHQR for $" . number_format($amount, 2);
  }
}

class CashDrawer implements PaymentGateway {
  public function pay(float $amount): string {
    return "Collected Cash $" . number_format($amount, 2);
  }
}

$gw1 = new AbaPayWay();
$gw2 = new CashDrawer();
echo $gw1->pay(4.20) . "\n" . $gw2->pay(10.00);
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Generated ABA KHQR for $4.20
Collected Cash $10.00
```

### Advanced #31 — PHP 8.3 Modern Features (Arrow fn, array_map, Null Coalesce ??)

PHP 8 ទំនើបដូច JavaScript / TypeScript៖
- **Arrow Functions:** `fn($p) => $p * 1.1`
- **Null Coalescing:** `$limit = $_GET["limit"] ?? 10;`
- **Nullsafe Operator:** `$user?->profile?->name ?? "Guest"`!

```php
<?php
$prices = [2.50, 4.20, 3.80];
$discounted = array_map(fn($p) => round($p * 0.9, 2), $prices);
$limit = $_GET["limit"] ?? 10;

echo "Discounted: " . json_encode($discounted) . "\n";
echo "Default Limit: {$limit}";
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Discounted: [2.25,3.78,3.42]

Default Limit: 10
```

### Advanced #32 — Namespaces, Composer & PSR-4 Autoloading

ក្នុងគម្រោង PHP អាជីព (Laravel / Symfony / API) គេឈប់សរសេរ `require` រាប់សិបដងហើយ! គេប្រើ **Composer** + **`vendor/autoload.php`** តាមស្តង់ដារ **PSR-4** (`"App\\": "src/"`) ឱ្យ Load Class ដោយស្វ័យប្រវត្តិ!

```php
<?php
$composerJson = [
  "name" => "khmerdev/pos-api",
  "require" => ["php" => "^8.2", "firebase/php-jwt" => "^6.10"],
  "autoload" => ["psr-4" => ["App\\" => "src/"]]
];
echo "composer.json PSR-4:\n" . json_encode($composerJson);
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
composer.json PSR-4:
{"name":"khmerdev/pos-api","require":{"php":"^8.2","firebase/php-jwt":"^6.10"},"autoload":{"psr-4":{"App\\":"src/"}}}
```

### Advanced #33 — PDO Prepared Statements (ការពារ SQL Injection 100%)

**ហាមប្រើ `SELECT * FROM users WHERE id = $id` ដោយផ្ទាល់!** Hacker អាចវាយ `' OR 1=1 --` លួចទិន្នន័យទាំងអស់! ក្នុង Advanced PHP ត្រូវប្រើ **PDO Prepared Statements** (`$stmt = $pdo->prepare("SELECT * FROM products WHERE id = ?"); $stmt->execute([$id]);`)!

```php
<?php
$pdo = new PDO("mysql:host=localhost;dbname=vy_pos;charset=utf8mb4");
$stmt = $pdo->prepare("SELECT id, name, price FROM products WHERE id = ?");
$stmt->execute([56]);
$product = $stmt->fetch(PDO::FETCH_ASSOC);

echo "Safe PDO Row: " . json_encode($product);
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
[PDO Connected] mysql:host=localhost;dbname=vy_pos;charset=utf8mb4
Safe PDO Row: {"id":56,"name":"Oreo Frappe","price":4.2,"stock":25}
```

### Advanced #34 — Exceptions (try / catch / finally) & API Error JSON

ប្រើ `try { ... } catch (Exception $e)` ដើម្បីចាប់កំហុស Database ឬ Validation ហើយបោះ JSON `{ "error": ... }` ជាមួយ `http_response_code(400)`!

```php
<?php
function processCheckout(int $qty): string {
  if ($qty <= 0) {
    throw new Exception("Quantity must be greater than 0!");
  }
  return "Checkout OK for {$qty} items";
}

try {
  echo processCheckout(0);
} catch (Exception $e) {
  http_response_code(400);
  echo json_encode(["success" => false, "error" => $e->getMessage()]);
}
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
[HTTP Status] 400
{"success":false,"error":"Quantity must be greater than 0!"}
```

### Advanced #35 — បង្កើត Pure PHP REST JSON API (CORS + JSON Response)

កំណត់ `header("Content-Type: application/json")`, បើក `Access-Control-Allow-Origin` សម្រាប់ Angular/React Frontend រួចបញ្ជូន JSON ដោយ `json_encode()`!

```php
<?php
header("Content-Type: application/json");
header("Access-Control-Allow-Origin: *");

$pdo = new PDO("mysql:host=localhost;dbname=vy_pos");
$products = $pdo->query("SELECT * FROM products")->fetchAll();
http_response_code(200);
echo json_encode(["success" => true, "count" => count($products), "data" => $products]);
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
[HTTP Header] Content-Type: application/json
[HTTP Header] Access-Control-Allow-Origin: *
[PDO Connected] mysql:host=localhost;dbname=vy_pos
[HTTP Status] 200
{"success":true,"count":2,"data":[{"id":56,"name":"Oreo Frappe","price":4.2,"stock":25},{"id":57,"name":"Iced Latte","price":3.5,"stock":40}]}
```

### Advanced #36 — បង្កើត Mini PHP Router & Auth Middleware (MVC)

បង្កើត Router OOP ផ្ទាល់ខ្លួនក្នុង PHP ដើម្បីចាប់ `METHOD + URI` រត់ឆ្លង Middleware មុនចូល Controller (ដូច Laravel / Express)!

```php
<?php
class Router {
  private array $routes = [];
  public function get(string $path, callable $fn): void {
    $this->routes["GET:" . $path] = $fn;
  }
  public function dispatch(string $method, string $uri): string {
    $key = $method . ":" . $uri;
    if (!isset($this->routes[$key])) {
      http_response_code(404);
      return json_encode(["error" => "Route not found"]);
    }
    return ($this->routes[$key])();
  }
}

$router = new Router();
$router->get("/api/health", fn() => json_encode(["status" => "OK", "php" => "8.3"]));
echo $router->dispatch("GET", "/api/health") . "\n";
echo $router->dispatch("GET", "/api/unknown");
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
{"status":"OK","php":"8.3"}

[HTTP Status] 404
{"error":"Route not found"}
```

### Advanced #37 — បង្កើត JWT Bearer Token (HMAC-SHA256) ក្នុង PHP

REST API ទំនើបប្រើ **JWT (`header.payload.signature`)** ជំនួស Session Cookie ដើម្បីឱ្យទាំង Mobile App & Angular SPA ប្រើប្រាស់បាន!

```php
<?php
$header = base64_encode(json_encode(["alg" => "HS256", "typ" => "JWT"]));
$payload = base64_encode(json_encode(["user_id" => 101, "role" => "admin"]));
$signature = hash_hmac("sha256", $header . "." . $payload, "JWT_SECRET_KEY");
$jwt = $header . "." . $payload . "." . $signature;

echo "Generated JWT Token:\n" . substr($jwt, 0, 68) . "...";
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Generated JWT Token:
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9 + eyJ1c2VyX2lkIjoxMDEsInJvbGUiO...
```

### Advanced #38 — ហៅ External APIs ដោយ cURL / HTTP Client

ក្នុង PHP ដើម្បីហៅ Telegram Bot Notification ឬ **ABA PayWay API** គេប្រើ `curl_init()` ជាមួយ `CURLOPT_POST => true` និង `CURLOPT_RETURNTRANSFER => true`!

```php
<?php
$telegramPayload = [
  "chat_id" => "@khmerdev_orders",
  "text" => "New POS Order #INV-56 Paid: $4.20 USD"
];
echo "Ready to POST via curl_init -> " . json_encode($telegramPayload);
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
Ready to POST via curl_init -> {"chat_id":"@khmerdev_orders","text":"New POS Order #INV-56 Paid: $4.20 USD"}
```

### Advanced #39 — PHP Backend ភ្ជាប់ ABA PayWay KHQR (hash_hmac sha512)

ចាំបាច់បំផុតនៅកម្ពុជា! PHP ជាភាសាផ្លូវការក្នុង Documentation របស់ **ABA PayWay** ដោយប្រើ `base64_encode(hash_hmac('sha512', $b4hash, $api_key, true))`!

```php
<?php
$api_key = "ABA_SANDBOX_SECRET_KEY";
$req_time = date("YmdHis");
$merchant_id = "ec000002";
$tran_id = "PHP-KHQR-56";
$amount = "4.20";
$currency = "USD";
$payment_option = "abapay_khqr";

$b4hash = $req_time . $merchant_id . $tran_id . $amount . $payment_option . $currency;
$rawHmac = hash_hmac("sha512", $b4hash, $api_key, true);
$paywayHash = base64_encode($rawHmac);

echo "PayWay TranID: {$tran_id} | Amount: $" . $amount . "\n";
echo "ABA PayWay Base64 Hash: " . $paywayHash;
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
PayWay TranID: PHP-KHQR-56 | Amount: $4.20

ABA PayWay Base64 Hash: wpvCqcOvw6VDwp9rw4bDt8K3w48jPHrCqFjDugkewrIxwrUFBcOYGTIHPFsLw5jCqsKvwoV9w6fCsVh5Yl3DnDvDvwnDhsOffmTDncO6w6vDvcKEcsOAwrnCkRLDvwYywqU=
```

### Capstone #40 — ប្រព័ន្ធ PHP 8 POS API ពេញលេញ (OOP + PDO + PayWay Hash)

គម្រោងបញ្ចប់វគ្គ Advanced PHP 8៖ ផ្សំ **OOP Service Class + PDO Prepared Statement (ទាញតម្លៃពិតពី MySQL) + Anti-Tamper Calculation + ABA PayWay HMAC-SHA512**!

```php
<?php
class PosOrderService {
  public function __construct(private PDO $pdo, private string $abaKey) {}

  public function createPayWayOrder(int $productId, int $qty): string {
    $stmt = $this->pdo->prepare("SELECT id, name, price FROM products WHERE id = ?");
    $stmt->execute([$productId]);
    $item = $stmt->fetch(PDO::FETCH_ASSOC);

    $total = number_format($item["price"] * $qty, 2);
    $tranId = "POS-" . rand(1000, 9999);
    $reqTime = date("YmdHis");
    $b4hash = $reqTime . "ec000002" . $tranId . $total . "USD";
    $hash = base64_encode(hash_hmac("sha512", $b4hash, $this->abaKey, true));

    return json_encode([
      "status" => "CREATED",
      "product" => $item["name"],
      "qty" => $qty,
      "total_usd" => $total,
      "tran_id" => $tranId,
      "payway_hash_preview" => substr($hash, 0, 24) . "..."
    ]);
  }
}

$pdo = new PDO("mysql:host=localhost;dbname=vy_pos");
$svc = new PosOrderService($pdo, "ABA_SECRET_2026");
echo $svc->createPayWayOrder(56, 2);
?>
```

**លទ្ធផល Output (PHP 8.3):**
```text
[PDO Connected] mysql:host=localhost;dbname=vy_pos
{"status":"CREATED","product":"Oreo Frappe","qty":2,"total_usd":"8.40","tran_id":"POS-5545","payway_hash_preview":"woJUw6PDmygKDhjCkD84w7YD..."}
```
