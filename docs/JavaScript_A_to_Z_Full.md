# មេរៀន JavaScript សិក្សាចាប់ពី A–Z (ពេញលេញ ១០០% គ្រប់ ៧៨ មេរៀន & លំហាត់ — មិនសង្ខេប)

ឯកសារនេះរៀបចំ **គ្រប់ចំណុច និងគ្រប់លំហាត់ទាំងអស់ ១០០% (មិនកាត់ មិនរំលងសូម្បី ១ មេរៀន)** តាមលំដាប់ Timestamp នៃវីដេអូ **«មេរៀន JavaScript សិក្សាចាប់ពី A-Z»** (PhumCode Academy — [0:00 Welcome to JavaScript Course](https://www.youtube.com/watch?v=qvzkR6jVsog))។

> [!NOTE]
> រាល់មេរៀន និងលំហាត់ទាំង ៧៨ ខាងក្រោម មានភ្ជាប់ **Link ចុចទៅចំនាទីក្នុង YouTube**, **ការពន្យល់លម្អិតជាភាសាខ្មែរ**, **ដ្យាក្រាមរូបភាពគម្រូ (Visual Diagrams)**, **Example Code ពេញលេញ** និង **លទ្ធផល Output**។

---

## ផ្នែកទី ១៖ មូលដ្ឋានគ្រឹះ, Variables & Data Types (`00:00 – 29:29`)

### មេរៀនទី ០១ — [00:05](https://www.youtube.com/watch?v=qvzkR6jVsog&t=5s) របៀប Run JavaScript
JavaScript អាច Run បាន **៣ របៀបសំខាន់ៗ**៖
1. **នៅក្នុង Browser Consoleផ្ទាល់៖** បើក Chrome/Edge → ចុច `F12` → ចូល Tab **Console** → វាយកូដរួចចុច Enter។
2. **ភ្ជាប់ជាមួយ HTML File (សម្រាប់ធ្វើ Website)៖** សរសេរក្នុង `<script>...</script>` ឬភ្ជាប់ File ក្រៅ `<script src="app.js"></script>`។
3. **Run ជាមួយ Node.js ក្នុង VS Code Terminal (សម្រាប់តេស្តមេរៀន & Backend)៖** បង្កើត File `app.js` រួចវាយ `node app.js`។

```mermaid
flowchart LR
    Code["File កូដ (app.js)"] --> Way1["1. Browser (ភ្ជាប់តាម index.html)"]
    Code --> Way2["2. DevTools Console (ចុច F12)"]
    Code --> Way3["3. Node.js Terminal (node app.js)"]
```

**Example Code (`index.html` + `app.js`)៖**
```html
<!-- index.html -->
<!DOCTYPE html>
<html>
<head>
  <title>Learn JS</title>
</head>
<body>
  <h1>សួស្តី JavaScript!</h1>
  <!-- ភ្ជាប់ File JS នៅជិតបិទ body -->
  <script src="app.js"></script>
</body>
</html>
```
```javascript
// app.js
console.log("Hello, JavaScript!");
console.log("កូដនេះបង្ហាញនៅក្នុង Console (F12) ឬ Terminal!");
```

---

### មេរៀនទី ០២ — [04:06](https://www.youtube.com/watch?v=qvzkR6jVsog&t=246s) ស្វែងយល់អំពី Variables
* **និយមន័យ៖** Variable (អថេរ) គឺជា **ប្រអប់ផ្ទុកទិន្នន័យនៅក្នុង Memory** ដែលយើងដាក់ឈ្មោះឱ្យវា ដើម្បីងាយហៅទិន្នន័យនោះមកប្រើ ឬកែប្រែនៅពេលក្រោយ។
* **ច្បាប់ដាក់ឈ្មោះ Variable (Naming Rules)៖**
  * ហាមផ្តើមដោយលេខ (ឧ. `1name` ខុស → `name1` ត្រូវ)។
  * ហាមដកឃ្លា ឬប្រើសញ្ញា `-` (ត្រូវប្រើ **camelCase** ដូចជា `studentName`, `totalScore`)។
  * ហាមប្រើពាក្យជាន់នឹង Keyword របស់ JS (`let`, `if`, `for`, `function`)។
  * ប្រកាន់អក្សរធំ-តូច (`score` និង `Score` គឺជា Variable ២ ផ្សេងគ្នា)។

```javascript
let studentName = "Sopheaktra";
let age = 21;

console.log("ឈ្មោះសិស្ស:", studentName);
console.log("អាយុ:", age);
```

---

### មេរៀនទី ០៣ — [08:30](https://www.youtube.com/watch?v=qvzkR6jVsog&t=510s) ស្វែងយល់អំពី Keywords `let` & `var`
ទាំង `let` និង `var` អនុញ្ញាតឱ្យយើង **ប្តូរតម្លៃថ្មី (Reassign)** បានដូចគ្នា ប៉ុន្តែមានភាពខុសគ្នាធំ ២ យ៉ាង៖
1. **ការប្រកាសឈ្មោះជាន់គ្នា (Redeclare)៖** `var` អនុញ្ញាតឱ្យប្រកាសឈ្មោះដដែលជាន់គ្នាដោយមិនប្រាប់ថា Error (ងាយបង្ក Bug) ឯ **`let` ហាមប្រកាសឈ្មោះជាន់គ្នាក្នុង Scope តែមួយ**។
2. **Block Scope `{ ... }`៖** `let` រស់នៅតែក្នុងសញ្ញា `{ }` ដែលវាត្រូវបានបង្កើតប៉ុណ្ណោះ ឯ `var` ធ្លាយចេញក្រៅ `{ }`។

```javascript
// 1. ការកែតម្លៃថ្មីជាមួយ let (ត្រឹមត្រូវ)
let price = 3.5;
price = 4.0; // កែតម្លៃថ្មីបាន
console.log("តម្លៃថ្មី:", price); // 4

// 2. ភាពខុសគ្នានៃ Block Scope { }
if (true) {
  var oldStyle = "ខ្ញុំធ្លាយចេញក្រៅ { } បាន (var)";
  let modernStyle = "ខ្ញុំនៅតែក្នុង { } ប៉ុណ្ណោះ (let)";
  console.log(modernStyle);
}
console.log(oldStyle); // បង្ហាញធម្មតា (គ្រោះថ្នាក់ក្នុងកម្មវិធីធំ)
// console.log(modernStyle); // បើបើកបន្ទាត់នេះនឹង Error: modernStyle is not defined
```

---

### មេរៀនទី ០៤ — [11:04](https://www.youtube.com/watch?v=qvzkR6jVsog&t=664s) ស្វែងយល់អំពី `const`
* **`const` (Constant)** ប្រើសម្រាប់បង្កើត Variable ដែល **តម្លៃមិនអាចប្តូរ (Reassign) បានទេ** បន្ទាប់ពីបង្កើតរួច។
* ត្រូវតែផ្តល់តម្លៃឱ្យវាភ្លាមៗពេលប្រកាស (`const pi = 3.14;` — បើសរសេរ `const pi;` ទទេនឹង Error)។
* **ច្បាប់អនុវត្តជាក់ស្តែង៖** ប្រើ `const` ជាជម្រើសទី ១ ជានិច្ច លុះត្រាតែដឹងច្បាស់ថាតម្លៃនោះត្រូវបូក/កែប្រែនៅខាងក្រោម ទើបប្រើ `let`។

```javascript
const TAX_RATE = 0.10;
const APP_NAME = "MY POS SYSTEM";

console.log(APP_NAME, "| ពន្ធ:", TAX_RATE);

// TAX_RATE = 0.20; // Error: Assignment to constant variable.
```

---

### មេរៀនទី ០៥ — [13:30](https://www.youtube.com/watch?v=qvzkR6jVsog&t=810s) ស្វែងយល់អំពី Data Types
ក្នុង JavaScript ទិន្នន័យចែកជា ២ ក្រុមធំ៖ **Primitive Types** និង **Reference Types (Object/Array)**។ យើងប្រើ `typeof` ដើម្បីឆែកមើលប្រភេទទិន្នន័យ។

```mermaid
flowchart TD
    DT["JavaScript Data Types"] --> P["Primitive Types (តម្លៃទោល)"]
    DT --> R["Reference Types (រចនាសម្ព័ន្ធ)"]
    P --> P1["String ('Hello')"]
    P --> P2["Number (25, 4.20)"]
    P --> P3["Boolean (true / false)"]
    P --> P4["Undefined (មិនទាន់មានតម្លៃ)"]
    P --> P5["Null (ទទេដោយចេតនា)"]
    R --> R1["Object ({ key: value })"]
    R --> R2["Array ([1, 2, 3])"]
```

```javascript
const fullName = "Pheaktra";   // String
const salary = 450.75;         // Number
const isWorking = true;        // Boolean
let nextCourse;                // Undefined
const middleName = null;       // Null
const bigNumber = 9007199254740991n; // BigInt

console.log(typeof fullName);   // "string"
console.log(typeof salary);     // "number"
console.log(typeof isWorking);  // "boolean"
console.log(typeof nextCourse); // "undefined"
console.log(typeof middleName); // "object" (លក្ខណៈពិសេសពីកំណើតរបស់ JS)
```

---

### មេរៀនទី ០៦ — [20:57](https://www.youtube.com/watch?v=qvzkR6jVsog&t=1257s) ស្វែងយល់អំពី Objects (កម្រិតមូលដ្ឋាន)
* **Object** ប្រើសម្រាប់ប្រមូលទិន្នន័យច្រើនដែលពាក់ព័ន្ធនឹងរបស់តែមួយ ដាក់ចូលគ្នាជាគូ **`key: value`** (ហៅថា Properties) ក្នុងសញ្ញា `{ }`។
* របៀបហៅតម្លៃមកប្រើមាន ២ បែប៖ **Dot Notation** (`person.name`) និង **Bracket Notation** (`person["name"]`)។

```javascript
const product = {
  id: 56,
  name: "Oreo Frappe",
  price: 4.2,
  inStock: true
};

// ហៅប្រើតម្លៃ
console.log("ទំនិញ:", product.name);       // Dot notation
console.log("តម្លៃ:", product["price"]);   // Bracket notation

// កែតម្លៃ និងបន្ថែម Property ថ្មី
product.price = 4.5;
product.category = "Drinks";

console.log("ក្រោយកែប្រែ:", product);
```

---

### មេរៀនទី ០៧ — [25:08](https://www.youtube.com/watch?v=qvzkR6jVsog&t=1508s) លំហាត់ ៖ បង្កើត Object ក្នុង Object (Nested Object)
* **គោលបំណងលំហាត់៖** ចេះរៀបចំទិន្នន័យស្មុគស្មាញ (ដូចជាព័ត៌មានសិស្ស ដែលមានអាសយដ្ឋាន និងពិន្ទុតាមមុខវិជ្ជានៅខាងក្នុង)។

```javascript
const studentProfile = {
  studentId: "SW20-001",
  fullName: "Leng Sopheaktra",
  contact: {
    phone: "012-345-678",
    email: "pheaktra@example.com",
    address: {
      khan: "Sen Sok",
      city: "Phnom Penh"
    }
  },
  scores: {
    webDesign: 88,
    javascript: 92
  }
};

console.log("ឈ្មោះ:", studentProfile.fullName);
console.log("ខណ្ឌ:", studentProfile.contact.address.khan);
console.log("ក្រុង:", studentProfile.contact.address.city);
console.log("ពិន្ទុ JS:", studentProfile.scores.javascript);
```
**Output:**
```text
ឈ្មោះ: Leng Sopheaktra
ខណ្ឌ: Sen Sok
ក្រុង: Phnom Penh
ពិន្ទុ JS: 92
```

---

## ផ្នែកទី ២៖ Operators & ការគណនា (`29:29 – 53:35`)

### មេរៀនទី ០៨ — [29:29](https://www.youtube.com/watch?v=qvzkR6jVsog&t=1769s) ស្វែងយល់អំពី Arithmetic Operators
ប្រមាណវិធីគណិតវិទ្យាក្នុង JavaScript៖
* `+` (បូក), `-` (ដក), `*` (គុណ), `/` (ចែក)
* `%` (Modulus — ចែកយកសំណល់ ឧ. `10 % 3` សល់ `1` ប្រើឆែកលេខគូ/សេស)
* `**` (Exponentiation — ស្វ័យគុណ ឧ. `2 ** 3` = `8`)
* `++` (បន្ថែម 1), `--` (បន្ថយ 1)

```javascript
let a = 10;
let b = 3;

console.log("បូក:", a + b);       // 13
console.log("ដក:", a - b);       // 7
console.log("គុណ:", a * b);       // 30
console.log("ចែក:", (a / b).toFixed(2)); // "3.33"
console.log("សំណល់ (%):", a % b); // 1
console.log("ស្វ័យគុណ (**):", 2 ** 4); // 16

a++; // កើន 1 -> 11
b--; // ថយ 1 -> 2
console.log("ក្រោយ ++ និង -- :", a, b);
```

---

### មេរៀនទី ០៩ — [34:05](https://www.youtube.com/watch?v=qvzkR6jVsog&t=2045s) លំហាត់ ៖ គណនាពិន្ទុសរុប និងមធ្យមភាគសិស្ស
* **ប្រធានលំហាត់៖** បង្កើតពិន្ទុ ៥ មុខវិជ្ជារបស់សិស្ស រួចគណនា **ពិន្ទុសរុប (`totalScore`)** និង **មធ្យមភាគ (`averageScore`)**។

```javascript
const studentName = "Sopheaktra";
const math = 85;
const khmer = 78;
const english = 82;
const network = 90;
const webDev = 95;

const totalScore = math + khmer + english + network + webDev;
const averageScore = totalScore / 5;

console.log("=== លទ្ធផលសិក្សា ===");
console.log("សិស្ស:", studentName);
console.log("ពិន្ទុសរុប:", totalScore);
console.log("មធ្យមភាគ:", averageScore.toFixed(2));
```
**Output:**
```text
=== លទ្ធផលសិក្សា ===
សិស្ស: Sopheaktra
ពិន្ទុសរុប: 430
មធ្យមភាគ: 86.00
```

---

### មេរៀនទី ១០ — [37:32](https://www.youtube.com/watch?v=qvzkR6jVsog&t=2252s) ស្វែងយល់អំពី Assignment Operators
ប្រើសម្រាប់ផ្តល់តម្លៃ ឬគណនាបញ្ចូលទៅក្នុងអថេរដដែលដោយសរសេរខ្លី៖
* `=` ផ្តល់តម្លៃ (`let x = 10`)
* `+=` បូកបញ្ចូល (`x += 5` ដូចនឹង `x = x + 5`)
* `-=` ដកចេញ (`x -= 3` ដូចនឹង `x = x - 3`)
* `*=` គុណបញ្ចូល (`x *= 2` ដូចនឹង `x = x * 2`)
* `/=` ចែកបញ្ចូល (`x /= 4` ដូចនឹង `x = x / 4`)
* `%=` ចែកយកសំណល់បញ្ចូល (`x %= 3`)

```javascript
let wallet = 50;
wallet += 25; // បញ្ចូលលុយថែម 25 -> 75
wallet -= 15; // ចាយអស់ 15 -> 60
wallet *= 2;  // បានប្រាក់រង្វាន់គុណនឹង 2 -> 120
wallet /= 3;  // ចែកជា 3 ចំណែក -> 40

console.log("សមតុល្យចុងក្រោយ:", wallet); // 40
```

---

### មេរៀនទី ១១ — [41:31](https://www.youtube.com/watch?v=qvzkR6jVsog&t=2491s) លំហាត់ ៖ គណនាដោយប្រើ Assignment Operators
* **ប្រធានលំហាត់៖** គណនាទឹកប្រាក់កន្ត្រកទំនិញ (`cartTotal`) ដោយបន្ថែមទំនិញម្តងមួយមុខ បញ្ចុះតម្លៃជាសាច់ប្រាក់ និងបូកថ្លៃដឹកជញ្ជូន ដោយប្រើតែ Assignment Operators។

```javascript
let cartTotal = 0;

// បន្ថែមទំនិញទី 1 (កាហ្វេ 2 កែវ x 3.5)
cartTotal += 3.5 * 2;
console.log("បន្ទាប់ពីថែមកាហ្វេ:", cartTotal); // 7

// បន្ថែមទំនិញទី 2 (នំ 1 ដុំ = 2.5)
cartTotal += 2.5;
console.log("បន្ទាប់ពីថែមនំ:", cartTotal); // 9.5

// ប្រើគូប៉ុងបញ្ចុះតម្លៃ 1.5
cartTotal -= 1.5;
console.log("ក្រោយកាត់គូប៉ុង:", cartTotal); // 8

// បូកថ្លៃដឹកជញ្ជូន 1.25
cartTotal += 1.25;
console.log("សរុបត្រូវបង់ចុងក្រោយ:", cartTotal); // 9.25
```

---

### មេរៀនទី ១២ — [45:24](https://www.youtube.com/watch?v=qvzkR6jVsog&t=2724s) ស្វែងយល់អំពី Comparison Operators
សញ្ញាប្រៀបធៀប **តែងតែត្រឡប់តម្លៃមកវិញជា Boolean (`true` ឬ `false`)**៖
* `==` ស្មើ (ធូររលុង — ឆែកតែតម្លៃ មិនឆែក Data Type ឧ. `10 == "10"` ចេញ `true`)
* `===` **ស្មើដាច់ខាត (Strict Equal — ឆែកទាំងតម្លៃ និង Data Type ឧ. `10 === "10"` ចេញ `false`)**
* `!=` មិនស្មើ (ធូររលុង) · `!==` **មិនស្មើដាច់ខាត (Strict Not Equal)**
* `>` ធំជាង · `<` តូចជាង · `>=` ធំជាងឬស្មើ · `<=` តូចជាងឬស្មើ

```javascript
console.log(10 == "10");   // true  (ប្រយ័ត្ន!)
console.log(10 === "10");  // false (ត្រឹមត្រូវ គួរប្រើជានិច្ច)
console.log(10 !== "10");  // true
console.log(85 >= 50);     // true
console.log(40 < 50);      // true
```

---

### មេរៀនទី ១៣ — [49:29](https://www.youtube.com/watch?v=qvzkR6jVsog&t=2969s) លំហាត់ ៖ ធ្វើ Student's Information
* **ប្រធានលំហាត់៖** រៀបចំ Object ព័ត៌មានសិស្ស គណនាពិន្ទុមធ្យមភាគ និងប្រើ Comparison Operators ឆែកថាតើសិស្សនោះ **ជាប់ (`isPassed`)** និង **បានអាហារូបករណ៍ (`isScholarship`, មធ្យមភាគ `>= 90`)** ដែរឬទេ។

```javascript
const studentInfo = {
  id: "ST-2026",
  name: "Choronai",
  gender: "Female",
  webScore: 92,
  dbScore: 89,
  englishScore: 91
};

const total = studentInfo.webScore + studentInfo.dbScore + studentInfo.englishScore;
const avg = total / 3;

const isPassed = avg >= 50;
const isScholarship = avg >= 90;

console.log("អត្តលេខ:", studentInfo.id, "| ឈ្មោះ:", studentInfo.name);
console.log("ពិន្ទុមធ្យមភាគ:", avg.toFixed(2));
console.log("ប្រឡងជាប់ (>= 50):", isPassed);
console.log("ជាប់អាហារូបករណ៍ (>= 90):", isScholarship);
```

---

## ផ្នែកទី ៣៖ Conditions, Switch, Logical & Booleans (`53:35 – 2:18:20`)

### មេរៀនទី ១៤ — [53:35](https://www.youtube.com/watch?v=qvzkR6jVsog&t=3215s) ស្វែងយល់អំពី `if` Statement
`if` ប្រើសម្រាប់ដំណើរការប្លុកកូដ `{ ... }` **តែនៅពេលលក្ខខណ្ឌក្នុង `( )` មានតម្លៃពិត (`true`) ប៉ុណ្ណោះ**។ បើមិនពិត (`false`) វានឹងរំលងប្លុកនោះចោល។

```javascript
const temperature = 36;

if (temperature > 35) {
  console.log("អាកាសធាតុក្តៅខ្លាំង សូមពិសាទឹកឱ្យបានច្រើន!");
}
```

---

### មេរៀនទី ១៥ — [56:36](https://www.youtube.com/watch?v=qvzkR6jVsog&t=3396s) លំហាត់ ៖ ប្រើប្រាស់ `if`
* **ប្រធានលំហាត់៖** បើអតិថិជនទិញទំនិញចាប់ពី `20` ឡើងទៅ ឱ្យបញ្ចុះតម្លៃ `2` និងបង្ហាញសារអបអរសាទរ។

```javascript
let orderAmount = 25;

if (orderAmount >= 20) {
  console.log("អបអរសាទរ! អ្នកទទួលបានការបញ្ចុះតម្លៃ 2.00");
  orderAmount -= 2;
}

console.log("ទឹកប្រាក់ត្រូវបង់:", orderAmount); // 23
```

---

### មេរៀនទី ១៦ — [1:01:08](https://www.youtube.com/watch?v=qvzkR6jVsog&t=3668s) ស្វែងយល់អំពី `if...else` Statement
ប្រើសម្រាប់បំបែកផ្លូវជា ២ ច្បាស់លាស់៖ **បើពិត (`true`) ធ្វើផ្នែក `if` — តែបើមិនពិត (`false`) ធ្វើផ្នែក `else`**។

```mermaid
flowchart TD
    Check{"age >= 18 ?"} -- "true (ពិត)" --> Yes["អាចចុះឈ្មោះបោះឆ្នោតបាន"]
    Check -- "false (មិនពិត)" --> No["មិនទាន់គ្រប់អាយុទេ"]
```

```javascript
const age = 16;

if (age >= 18) {
  console.log("អ្នកគ្រប់អាយុចុះឈ្មោះហើយ។");
} else {
  console.log("សូមរង់ចាំដល់អាយុ 18 ឆ្នាំសិន។");
}
```

---

### មេរៀនទី ១៧ — [1:06:18](https://www.youtube.com/watch?v=qvzkR6jVsog&t=3978s) លំហាត់១ ៖ គណនា Score & Attendance
* **ប្រធានលំហាត់៖** សិស្សម្នាក់អាចប្រឡងជាប់បាន លុះត្រាតែមានពិន្ទុ `score >= 50` ហើយវត្តមាន `attendance >= 80` (%)។ ពិនិត្យដោយប្រើ `if...else`។

```javascript
const score = 68;
const attendance = 75; // មករៀនបាន 75%

if (score >= 50) {
  if (attendance >= 80) {
    console.log("លទ្ធផល៖ ជាប់ជាស្ថាពរ!");
  } else {
    console.log("លទ្ធផល៖ ធ្លាក់ (ពិន្ទុជាប់ តែខ្វះវត្តមាន < 80%)!");
  }
} else {
  console.log("លទ្ធផល៖ ធ្លាក់ (ពិន្ទុក្រោម 50)!");
}
```

---

### មេរៀនទី ១៨ — [1:10:05](https://www.youtube.com/watch?v=qvzkR6jVsog&t=4205s) លំហាត់២ ៖ ប្រព័ន្ធគ្រប់គ្រងពិន្ទុសិស្ស
* **ប្រធានលំហាត់៖** បូកពិន្ទុមុខវិជ្ជាទាំងអស់ គណនាមធ្យមភាគ បង្ហាញថា **ជាប់ ឬ ធ្លាក់** និងបង្ហាញថាតើខ្វះប៉ុន្មានពិន្ទុទៀតទើបជាប់ (បើធ្លាក់)។

```javascript
const student = {
  name: "Sokha",
  html: 45,
  css: 48,
  js: 42
};

const total = student.html + student.css + student.js;
const average = total / 3;

console.log(`សិស្ស: ${student.name} | សរុប: ${total} | មធ្យមភាគ: ${average.toFixed(2)}`);

if (average >= 50) {
  console.log("ស្ថានភាព៖ ប្រឡងជាប់!");
} else {
  const needed = (50 - average).toFixed(2);
  console.log(`ស្ថានភាព៖ ប្រឡងធ្លាក់ (ខ្វះមធ្យមភាគ ${needed} ពិន្ទុទៀតទើបគ្រប់ 50)`);
}
```

---

### មេរៀនទី ១៩ — [1:19:40](https://www.youtube.com/watch?v=qvzkR6jVsog&t=4780s) ស្វែងយល់អំពី `if...else if...else` Statement
ប្រើនៅពេលយើងមាន **លក្ខខណ្ឌច្រើនជាង ២ ជម្រើស**។ JavaScript នឹងឆែកពីលើចុះក្រោម — គ្រាន់តែជួបលក្ខខណ្ឌណាមួយ `true` មុនគេ វាធ្វើប្លុកនោះភ្លាម ហើយរំលងលក្ខខណ្ឌខាងក្រោមទាំងអស់។

```javascript
const timeHour = 14;

if (timeHour < 12) {
  console.log("អរុណសួស្តី (Good Morning)");
} else if (timeHour < 18) {
  console.log("ទិវាសួស្តី (Good Afternoon)");
} else {
  console.log("សាយណ្ហសួស្តី (Good Evening)");
}
```

---

### មេរៀនទី ២០ — [1:26:55](https://www.youtube.com/watch?v=qvzkR6jVsog&t=5215s) លំហាត់១ ៖ រកនិទ្ទេសរបស់សិស្ស (Grade A–F)
* **ប្រធានលំហាត់៖** កំណត់និទ្ទេសតាមមធ្យមភាគ៖ `90–100` = `A`, `80–89` = `B`, `70–79` = `C`, `60–69` = `D`, `50–59` = `E`, ក្រោម `50` = `F`។

```javascript
const avgScore = 84;
let grade = "";

if (avgScore >= 90) {
  grade = "A";
} else if (avgScore >= 80) {
  grade = "B";
} else if (avgScore >= 70) {
  grade = "C";
} else if (avgScore >= 60) {
  grade = "D";
} else if (avgScore >= 50) {
  grade = "E";
} else {
  grade = "F (ធ្លាក់)";
}

console.log(`មធ្យមភាគ ${avgScore} ទទួលបាននិទ្ទេស: ${grade}`);
```

---

### មេរៀនទី ២១ — [1:32:07](https://www.youtube.com/watch?v=qvzkR6jVsog&t=5527s) លំហាត់២ ៖ កំណត់តម្លៃបញ្ចុះតម្លៃតាមចំនួនទឹកប្រាក់ទិញ
* **ប្រធានលំហាត់៖**
  * ទិញចាប់ពី `200` ឡើង → បញ្ចុះ `20%`
  * ទិញចាប់ពី `100` ឡើង → បញ្ចុះ `15%`
  * ទិញចាប់ពី `50` ឡើង → បញ្ចុះ `10%`
  * ក្រោម `50` → គ្មានបញ្ចុះតម្លៃ (`0%`)

```javascript
const subTotal = 120;
let discountPct = 0;

if (subTotal >= 200) {
  discountPct = 20;
} else if (subTotal >= 100) {
  discountPct = 15;
} else if (subTotal >= 50) {
  discountPct = 10;
} else {
  discountPct = 0;
}

const saveMoney = (subTotal * discountPct) / 100;
const grandTotal = subTotal - saveMoney;

console.log(`តម្លៃដើម: ${subTotal}`);
console.log(`បញ្ចុះតម្លៃ (${discountPct}%): -${saveMoney}`);
console.log(`ទឹកប្រាក់ត្រូវបង់: ${grandTotal}`); // 102
```

---

### មេរៀនទី ២២ — [1:41:44](https://www.youtube.com/watch?v=qvzkR6jVsog&t=6104s) ស្វែងយល់អំពី Ternary Operator (`? :`)
ជាវិធីសរសេរ `if...else` បង្រួមមកត្រឹម **១ បន្ទាត់** សម្រាប់កំណត់តម្លៃឱ្យ Variable។
* **ទម្រង់៖** `លក្ខខណ្ឌ ? តម្លៃបើពិត : តម្លៃបើមិនពិត`

```javascript
const stockQty = 0;
const badgeText = stockQty > 0 ? "មានក្នុងស្តុក (In Stock)" : "អស់ពីស្តុក (Out of Stock)";

console.log(badgeText); // "អស់ពីស្តុក (Out of Stock)"
```

---

### មេរៀនទី ២៣ — [1:45:36](https://www.youtube.com/watch?v=qvzkR6jVsog&t=6336s) លំហាត់ ៖ Ternary
* **ប្រធានលំហាត់៖** ប្រើ Ternary ដើម្បីឆែកលេខគូ/សេស និងកំណត់ថ្លៃដឹកជញ្ជូន (បើទិញចាប់ពី `25` ឡើង Free ដឹកជញ្ជូន ក្រៅពីនោះថ្លៃដឹក `1.5`)។

```javascript
const num = 17;
const oddOrEven = num % 2 === 0 ? "លេខគូ" : "លេខសេស";
console.log(`${num} គឺជា ${oddOrEven}`);

const orderPrice = 30;
const deliveryFee = orderPrice >= 25 ? 0 : 1.5;
console.log(`ថ្លៃទំនិញ: ${orderPrice} | ថ្លៃដឹក: ${deliveryFee} | សរុប: ${orderPrice + deliveryFee}`);
```

---

### មេរៀនទី ២៤ — [1:49:16](https://www.youtube.com/watch?v=qvzkR6jVsog&t=6556s) ស្វែងយល់អំពី `switch` Statement
ប្រើជំនួស `if...else if` នៅពេលយើងចង់ **ប្រៀបធៀបតម្លៃអថេរតែមួយ ទៅនឹងករណី (`case`) ជាក់លាក់ច្រើន**។
* **សំខាន់៖** ត្រូវដាក់ `break;` នៅចុងរាល់ `case` នីមួយៗ បើមិនដាក់ទេ វានឹងហូរធ្លាក់ទៅ Run `case` ខាងក្រោមបន្តទៀត!

```javascript
const role = "cashier";

switch (role) {
  case "admin":
    console.log("សិទ្ធិពេញលេញ៖ អាចបន្ថែម/កែ/លុបទំនិញ និងមើលរបាយការណ៍។");
    break;
  case "cashier":
    console.log("សិទ្ធិអ្នកគិតលុយ៖ អាចលក់ និងបោះពុម្ពវិក្កយបត្រ។");
    break;
  default:
    console.log("សិទ្ធិភ្ញៀវ៖ មើលបានតែម៉ឺនុយប៉ុណ្ណោះ។");
}
```

---

### មេរៀនទី ២៥ — [1:56:58](https://www.youtube.com/watch?v=qvzkR6jVsog&t=7018s) លំហាត់ ៖ `switch` រកខែ (១–១២)
* **ប្រធានលំហាត់៖** បញ្ចូលលេខខែ `1` ដល់ `12` ហើយបង្ហាញឈ្មោះខែជាភាសាខ្មែរ។

```javascript
const monthNumber = 12;
let monthName = "";

switch (monthNumber) {
  case 1:  monthName = "មករា"; break;
  case 2:  monthName = "កុម្ភៈ"; break;
  case 3:  monthName = "មីនា"; break;
  case 4:  monthName = "មេសា"; break;
  case 5:  monthName = "ឧសភា"; break;
  case 6:  monthName = "មិថុនា"; break;
  case 7:  monthName = "កក្កដា"; break;
  case 8:  monthName = "សីហា"; break;
  case 9:  monthName = "កញ្ញា"; break;
  case 10: monthName = "តុលា"; break;
  case 11: monthName = "វិច្ឆិកា"; break;
  case 12: monthName = "ធ្នូ"; break;
  default: monthName = "លេខខែមិនត្រឹមត្រូវ (ត្រូវពី 1 ដល់ 12)";
}

console.log(`ខែទី ${monthNumber} គឺខែ: ${monthName}`);
```

---

### មេរៀនទី ២៦ — [2:02:58](https://www.youtube.com/watch?v=qvzkR6jVsog&t=7378s) ស្វែងយល់អំពី Logical Operators (`&&`, `||`, `!`)
ប្រើសម្រាប់ភ្ជាប់លក្ខខណ្ឌច្រើនបញ្ចូលគ្នា៖
* **`&&` (AND — និង)៖** ពិត (`true`) លុះត្រាតែ **ពិតទាំងសងខាង**។
* **`||` (OR — ឬ)៖** ពិត (`true`) ឱ្យតែមាន **ម្ខាងណាមួយពិត**។
* **`!` (NOT — មិន/ផ្ទុយ)៖** បង្វិល `true` ទៅ `false` និង `false` ទៅ `true`។

```javascript
const hasTicket = true;
const hasVIPCard = false;

console.log("ចូលសាលធម្មតា (Ticket ឬ VIP):", hasTicket || hasVIPCard); // true
console.log("ចូលបន្ទប់ VIP (Ticket និង VIP):", hasTicket && hasVIPCard); // false
console.log("មិនមាន VIP Card (!hasVIPCard):", !hasVIPCard);            // true
```

---

### មេរៀនទី ២៧ — [2:10:41](https://www.youtube.com/watch?v=qvzkR6jVsog&t=7841s) លំហាត់ ៖ ធ្វើ Login System
* **ប្រធានលំហាត់៖** អនុញ្ញាតឱ្យ Login ដោយប្រើ **Username ឬ Email** ជាមួយ **Password** ត្រឹមត្រូវ និងគណនីមិនត្រូវបាន Block (`!isBlocked`)។

```javascript
const savedUser = "pheaktra";
const savedEmail = "pheaktra@setec.edu";
const savedPass = "Sw20@2026";
const isBlocked = false;

const loginIdentifier = "pheaktra@setec.edu";
const loginPass = "Sw20@2026";

const isUserMatch = loginIdentifier === savedUser || loginIdentifier === savedEmail;
const isPassMatch = loginPass === savedPass;

if (isUserMatch && isPassMatch && !isBlocked) {
  console.log("Login ជោគជ័យ! សូមស្វាគមន៍មកកាន់ប្រព័ន្ធ។");
} else if (isBlocked) {
  console.log("គណនីរបស់អ្នកត្រូវបានផ្អាកបណ្តោះអាសន្ន!");
} else {
  console.log("Username/Email ឬ Password មិនត្រឹមត្រូវ!");
}
```

---

### មេរៀនទី ២៨ — [2:14:25](https://www.youtube.com/watch?v=qvzkR6jVsog&t=8065s) ស្វែងយល់អំពី Booleans (Truthy & Falsy)
ក្រៅពី `true` និង `false` ផ្ទាល់ JavaScript ក៏បំប្លែងតម្លៃផ្សេងៗទៅជា Boolean ពេលដាក់ក្នុង `if (...)` ដែរ៖
* **តម្លៃ Falsy ទាំង ៦ (មានន័យស្មើ `false`)៖** `false`, `0`, `""` (អក្សរទទេ), `null`, `undefined`, `NaN`។
* **តម្លៃ Truthy (មានន័យស្មើ `true`)៖** គ្រប់តម្លៃផ្សេងទៀតទាំងអស់ (ឧ. `"Hello"`, `1`, `-5`, `[]`, `{}`)។

```javascript
console.log(Boolean(""));        // false
console.log(Boolean(0));         // false
console.log(Boolean(null));      // false
console.log(Boolean("Coffee"));  // true
console.log(Boolean(100));       // true
```

---

### មេរៀនទី ២៩ — [2:16:29](https://www.youtube.com/watch?v=qvzkR6jVsog&t=8189s) លំហាត់ ៖ Booleans
* **ប្រធានលំហាត់៖** ពិនិត្យ Form ចុះឈ្មោះសិស្ស ថាតើគាត់បានបំពេញឈ្មោះ (`fullName.trim()`) និងបង់ថ្លៃសិក្សា (`paidAmount > 0`) ហើយឬនៅ ដោយប្រើ Boolean logic។

```javascript
const inputName = "  Leng Sopheaktra  ";
const paidAmount = 150;

const hasValidName = Boolean(inputName.trim());
const hasPaid = paidAmount > 0;

if (hasValidName && hasPaid) {
  console.log("ចុះឈ្មោះរួចរាល់សម្រាប់:", inputName.trim());
} else {
  console.log("សូមបំពេញឈ្មោះ និងបង់ប្រាក់ជាមុនសិន!");
}
```

---

## ផ្នែកទី ៤៖ Loops — ការធ្វើការងារដដែលៗ (`2:18:20 – 2:56:15`)

### មេរៀនទី ៣០ — [2:18:20](https://www.youtube.com/watch?v=qvzkR6jVsog&t=8300s) ស្វែងយល់អំពី `for` Loop
`for` Loop ប្រើសម្រាប់ដំណើរការកូដដដែលៗ **តាមចំនួនជុំដែលយើងកំណត់ច្បាស់លាស់**។
* **រចនាសម្ព័ន្ធ ៣ ផ្នែក៖** `for (1. តម្លៃចាប់ផ្តើម; 2. លក្ខខណ្ឌបន្តរត់; 3. ការបង្កើន/បន្ថយតម្លៃ)`

```mermaid
flowchart LR
    S1["1. let i = 1"] --> S2{"2. i <= 5 ?"}
    S2 -- "true" --> S3["3. ដំណើរការកូដក្នុង { }"]
    S3 --> S4["4. i++ (បូកថែម 1)"]
    S4 --> S2
    S2 -- "false" --> End["ចប់ Loop"]
```

```javascript
for (let i = 1; i <= 5; i++) {
  console.log("ជុំទី:", i);
}
```

---

### មេរៀនទី ៣១ — [2:22:39](https://www.youtube.com/watch?v=qvzkR6jVsog&t=8559s) លំហាត់១ ៖ Loops ពាក្យ `Hello, World!`
* **ប្រធានលំហាត់៖** បង្ហាញពាក្យ `"Hello, World!"` ចំនួន `10` ដង អមដោយលេខរៀងពី `1` ដល់ `10`។

```javascript
for (let count = 1; count <= 10; count++) {
  console.log(`${count}. Hello, World!`);
}
```

---

### មេរៀនទី ៣២ — [2:25:41](https://www.youtube.com/watch?v=qvzkR6jVsog&t=8741s) លំហាត់២ ៖ ធ្វើមេលេខ (មេលេខ ១ មេ)
* **ប្រធានលំហាត់៖** បង្កើតមេលេខគុណមួយមេ (ឧ. មេលេខ `9`) ចាប់ពី `9 x 1` រហូតដល់ `9 x 10`។

```javascript
const base = 9;
console.log(`=== មេលេខ ${base} ===`);

for (let i = 1; i <= 10; i++) {
  console.log(`${base} x ${i} = ${base * i}`);
}
```

---

### មេរៀនទី ៣៣ — [2:29:13](https://www.youtube.com/watch?v=qvzkR6jVsog&t=8953s) លំហាត់៣ ៖ ធ្វើមេលេខ ១–១០ (Nested `for` Loop)
* **ប្រធានលំហាត់៖** ប្រើ `for` Loop ២ ជាន់ (Loop ក្នុង Loop) ដើម្បីបង្ហាញមេលេខទាំងអស់ចាប់ពី **មេលេខ ១ រហូតដល់មេលេខ ១០**។

```javascript
for (let table = 1; table <= 10; table++) {
  console.log(`\n--- មេលេខ ${table} ---`);
  for (let num = 1; num <= 10; num++) {
    console.log(`${table} x ${num} = ${table * num}`);
  }
}
```

---

### មេរៀនទី ៣៤ — [2:34:24](https://www.youtube.com/watch?v=qvzkR6jVsog&t=9264s) ស្វែងយល់អំពី `while` Loop
`while` Loop **ឆែកលក្ខខណ្ឌមុន** — ដរាបណាលក្ខខណ្ឌនៅតែ `true` វានឹងបន្តរត់ជានិច្ច។ ស័ក្តិសមប្រើពេល **យើងមិនដឹងចំនួនជុំជាមុន**។

> [!WARNING]
> កុំភ្លេចផ្លាស់ប្តូរអថេរលក្ខខណ្ឌនៅក្នុង `while` (ឧ. `n++` ឬដកតម្លៃ) បើមិនដូច្នេះទេ វានឹងរត់គ្មានទីបញ្ចប់ (**Infinite Loop**) ធ្វើឱ្យគាំង Browser!

```javascript
let battery = 30;

while (battery < 100) {
  battery += 35;
  if (battery > 100) battery = 100;
  console.log(`កំពុងសាកថ្ម... ${battery}%`);
}
console.log("ថ្មពេញ 100% ហើយ!");
```

---

### មេរៀនទី ៣៥ — [2:37:31](https://www.youtube.com/watch?v=qvzkR6jVsog&t=9451s) លំហាត់១ ៖ ធ្វើប្រព័ន្ធសន្សំពិន្ទុសិស្ស
* **ប្រធានលំហាត់៖** សិស្សត្រូវសន្សំពិន្ទុកិច្ចការផ្ទះម្តងមួយសប្តាហ៍រហូតដល់គ្រប់ `100` ពិន្ទុ ដើម្បីប្តូរយកវិញ្ញាបនបត្រ ដោយប្រើ `while` Loop។

```javascript
const weeklyScores = [25, 30, 20, 35, 15];
let accumulatedPoints = 0;
let weekIndex = 0;

while (accumulatedPoints < 100 && weekIndex < weeklyScores.length) {
  const earned = weeklyScores[weekIndex];
  accumulatedPoints += earned;
  weekIndex++;
  console.log(`សប្តាហ៍ទី ${weekIndex}: បានថែម +${earned} -> សរុប = ${accumulatedPoints} ពិន្ទុ`);
}

if (accumulatedPoints >= 100) {
  console.log(`អបអរសាទរ! សន្សំគ្រប់គោលដៅក្នុងរយៈពេល ${weekIndex} សប្តាហ៍។`);
}
```

---

### មេរៀនទី ៣៦ — [2:41:16](https://www.youtube.com/watch?v=qvzkR6jVsog&t=9676s) ស្វែងយល់អំពី `do...while` Loop
ខុសពី `while` ធម្មតា ត្រង់ថា `do...while` **ដំណើរការកូដក្នុង `do { ... }` យ៉ាងហោចណាស់ ១ ដងសិន** ទើបវាទៅឆែកលក្ខខណ្ឌ `while (...)` នៅខាងក្រោម។

```javascript
let step = 10;

do {
  console.log("រត់យ៉ាងតិច 1 ដង ទោះ step មិនតូចជាង 5 ក៏ដោយ! step =", step);
  step++;
} while (step < 5);
```

---

### មេរៀនទី ៣៧ — [2:43:24](https://www.youtube.com/watch?v=qvzkR6jVsog&t=9804s) អនុវត្តលំហាត់ ៖ ប្រព័ន្ធ Login សាកល្បងបាន ៣ ដង
* **ប្រធានលំហាត់៖** ប្រើ `do...while` អនុញ្ញាតឱ្យអ្នកប្រើវាយ Password សាកល្បងបានយ៉ាងច្រើន **៣ ដង**។ បើត្រូវឱ្យឈប់ភ្លាម តែបើខុសគ្រប់ ៣ ដងឱ្យចាក់សោគណនី។

```javascript
const correctPin = "2026";
const userInputs = ["1111", "0000", "2026"]; // សាកកែតម្លៃទី 3 ដើម្បីតេស្តករណីចាក់សោ
let attempt = 0;
let isSuccess = false;

do {
  const enteredPin = userInputs[attempt];
  attempt++;
  console.log(`លើកទី ${attempt}/3 - បានបញ្ចូល PIN: ${enteredPin}`);

  if (enteredPin === correctPin) {
    isSuccess = true;
    console.log("PIN ត្រឹមត្រូវ! ចូលប្រព័ន្ធបានជោគជ័យ។");
  } else {
    console.log("PIN ខុស!");
  }
} while (!isSuccess && attempt < 3);

if (!isSuccess) {
  console.log("គណនីត្រូវបានចាក់សោ ដោយសារវាយខុស 3 ដង!");
}
```

---

### មេរៀនទី ៣៨ — [2:50:52](https://www.youtube.com/watch?v=qvzkR6jVsog&t=10252s) ស្វែងយល់អំពី `break` Statement
`break;` ប្រើសម្រាប់ **បញ្ឈប់ និងលោតចេញពី Loop (ឬ `switch`) ភ្លាមៗ** ទោះបីជាចំនួនជុំនៅមិនទាន់ចប់ក៏ដោយ។

```javascript
const productIds = [101, 102, 105, 108, 110];
const targetId = 105;

for (let i = 0; i < productIds.length; i++) {
  console.log("កំពុងស្វែងរកត្រង់ ID:", productIds[i]);
  if (productIds[i] === targetId) {
    console.log("រកឃើញទំនិញ ID 105 ហើយ! បញ្ឈប់ការស្វែងរក។");
    break; // មិនបាច់រត់ទៅឆែក 108 និង 110 ឱ្យខាតពេលទេ
  }
}
```

---

### មេរៀនទី ៣៩ — [2:52:45](https://www.youtube.com/watch?v=qvzkR6jVsog&t=10365s) ស្វែងយល់ `continue` & `break` Statement
* **`continue;`**៖ **រំលងតែជុំបច្ចុប្បន្នមួយប៉ុណ្ណោះ** រួចបន្តទៅជុំបន្ទាប់ធម្មតា។
* **`break;`**៖ **ផ្តាច់ឈប់ Loop ទាំងមូលតែម្តង**។

```javascript
for (let i = 1; i <= 8; i++) {
  if (i === 3) {
    console.log("(រំលងលេខ 3 ដោយ continue)");
    continue;
  }
  if (i === 7) {
    console.log("(ឈប់ត្រឹមលេខ 7 ដោយ break)");
    break;
  }
  console.log("លេខ:", i);
}
// Output នឹងបង្ហាញលេខ: 1, 2, (រំលង 3), 4, 5, 6, (ឈប់ត្រឹម 7)
```

---

## ផ្នែកទី ៥៖ Strings & String Methods (`2:56:15 – 3:11:35`)

### មេរៀនទី ៤០ — [2:56:15](https://www.youtube.com/watch?v=qvzkR6jVsog&t=10575s) ស្វែងយល់អំពី Strings
String គឺជាទិន្នន័យប្រភេទអក្សរ អាចសរសេរបាន ៣ របៀប៖
1. Single quotes: `'Hello'`
2. Double quotes: `"Hello"`
3. **Template Literals (Backticks `` `...` ``)៖** អាចបញ្ចូល Variable តាម `${...}` និងចុះបន្ទាត់បានយ៉ាងស្អាត។

```javascript
const user = "Pheaktra";
const course = "JavaScript A-Z";

// Template Literal (ពេញនិយមបំផុត)
const greeting = `សួស្តី ${user}! ស្វាគមន៍មកកាន់វគ្គ ${course}។`;

console.log(greeting);
console.log("ចំនួនតួអក្សរសរុប (.length):", greeting.length);
console.log("តួអក្សរដំបូងគេ [0]:", user[0]); // "P"
```

---

### មេរៀនទី ៤១ — [3:01:58](https://www.youtube.com/watch?v=qvzkR6jVsog&t=10918s) ស្វែងយល់អំពី String Methods
Methods សំខាន់ៗសម្រាប់កែច្នៃអក្សរ (String Methods មិនកែអក្សរដើមទេ តែត្រឡប់អក្សរថ្មីមកវិញ)៖

```javascript
const rawText = "   Cambodia Web Developer   ";

console.log(rawText.trim());                       // "Cambodia Web Developer" (កាត់ដកឃ្លាសងខាង)
console.log(rawText.trim().toUpperCase());         // "CAMBODIA WEB DEVELOPER"
console.log(rawText.trim().toLowerCase());         // "cambodia web developer"
console.log(rawText.trim().slice(0, 8));           // "Cambodia" (កាត់ពី index 0 ដល់មុន 8)
console.log(rawText.trim().replace("Web", "Full-Stack")); // "Cambodia Full-Stack Developer"
console.log("A,B,C".split(","));                   // ["A", "B", "C"] (បំបែកទៅជា Array)
console.log("Ha".repeat(3));                       // "HaHaHa"
```

---

### មេរៀនទី ៤២ — [3:06:39](https://www.youtube.com/watch?v=qvzkR6jVsog&t=11199s) ស្វែងយល់ String Search
Methods សម្រាប់ស្វែងរកពាក្យនៅក្នុង String (ប្រើញឹកញាប់ក្នុងមុខងារ Search ផលិតផល និងឆែកទម្រង់ Email/Phone)៖

```javascript
const title = "Learn Modern JavaScript and Angular Framework";

console.log(title.indexOf("JavaScript"));    // 13 (ទីតាំង index ដែលចាប់ផ្តើមពាក្យ; បើរកមិនឃើញចេញ -1)
console.log(title.includes("Angular"));      // true (មានពាក្យនេះឬអត់)
console.log(title.startsWith("Learn"));      // true (ផ្តើមដោយពាក្យនេះឬអត់)
console.log(title.endsWith("Framework"));    // true (បញ្ចប់ដោយពាក្យនេះឬអត់)

// របៀប Search មិនប្រកាន់អក្សរធំ-តូច (Case-insensitive Search)
const searchKeyword = "javascript";
const found = title.toLowerCase().includes(searchKeyword.toLowerCase());
console.log("រកឃើញដោយមិនប្រកាន់អក្សរធំតូច:", found); // true
```

---

## ផ្នែកទី ៦៖ Functions & Timers (`3:11:35 – 4:13:54`)

### មេរៀនទី ៤៣ — [3:11:35](https://www.youtube.com/watch?v=qvzkR6jVsog&t=11495s) ស្វែងយល់អំពី Functions
* **Function** គឺជាបណ្តុំកូដដែលយើងសរសេរទុកតែ **១ ដង** ហើយអាច **ហៅមកប្រើឡើងវិញ (Reuse) បានគ្រប់ទីកន្លែង** ដោយមិនបាច់សរសេរកូដដដែលៗ (គោលការណ៍ **DRY — Don't Repeat Yourself**)។

```mermaid
flowchart LR
    Call["ហៅ Function (Arguments)"] --> Box["ដំណើរការកូដក្នុង Function"]
    Box --> Ret["បោះលទ្ធផលមកវិញ (return)"]
```

```javascript
function showShopHeader() {
  console.log("==============================");
  console.log("   PHEAKTRA COFFEE & BAKERY   ");
  console.log("==============================");
}

showShopHeader(); // ហៅប្រើលើកទី 1
showShopHeader(); // ហៅប្រើលើកទី 2
```

---

### មេរៀនទី ៤៤ — [3:14:21](https://www.youtube.com/watch?v=qvzkR6jVsog&t=11661s) ស្វែងយល់អំពី Function Declarations
ជាទម្រង់ប្រកាស Function បែបមូលដ្ឋានដោយផ្តើមនឹងពាក្យ `function ឈ្មោះ(...) { ... }`។
* **លក្ខណៈពិសេស (Hoisting)៖** អាចហៅ Function Declaration មកប្រើមុនបន្ទាត់ដែលវាត្រូវបានសរសេរក៏បាន។

```javascript
// អាចហៅប្រើមុនបន្ទាត់ប្រកាសបាន (Hoisting)
console.log("ផលបូក =", addNumbers(15, 25)); // 40

function addNumbers(x, y) {
  return x + y;
}
```

---

### មេរៀនទី ៤៥ — [3:18:37](https://www.youtube.com/watch?v=qvzkR6jVsog&t=11917s) លំហាត់ ៖ សរសេរ Function ត្រួតពិនិត្យលទ្ធផលសិស្ស
* **ប្រធានលំហាត់៖** សរសេរ Function `checkStudentResult(name, score)` ដើម្បីពិនិត្យពិន្ទុ និងបង្ហាញនិទ្ទេស + លទ្ធផលជាប់/ធ្លាក់ សម្រាប់សិស្សច្រើននាក់។

```javascript
function checkStudentResult(name, score) {
  let grade = "F";
  if (score >= 90) grade = "A";
  else if (score >= 80) grade = "B";
  else if (score >= 70) grade = "C";
  else if (score >= 60) grade = "D";
  else if (score >= 50) grade = "E";

  const status = score >= 50 ? "ជាប់" : "ធ្លាក់";
  return `សិស្ស: ${name} | ពិន្ទុ: ${score} | និទ្ទេស: ${grade} (${status})`;
}

console.log(checkStudentResult("Dara", 91));
console.log(checkStudentResult("Voleak", 74));
console.log(checkStudentResult("Nita", 46));
```

---

### មេរៀនទី ៤៦ — [3:23:01](https://www.youtube.com/watch?v=qvzkR6jVsog&t=12181s) ស្វែងយល់ Function Expressions
គឺជាការបង្កើត Function (អត់ឈ្មោះ) ហើយ **យកទៅដាក់រក្សាទុកក្នុង Variable (`const`)**។
* **ចំណាំ៖** Function Expression **មិនអាចហៅមុនបន្ទាត់ដែលបង្កើតវាបានទេ** (ជួយឱ្យលំដាប់កូដមានរបៀបរៀបរយល្អ)។

```javascript
const greetCustomer = function (customerName) {
  return `សូមស្វាគមន៍អតិថិជន ${customerName}!`;
};

console.log(greetCustomer("Kosal"));
```

---

### មេរៀនទី ៤៧ — [3:25:29](https://www.youtube.com/watch?v=qvzkR6jVsog&t=12329s) លំហាត់១ ៖ សរសេរ Function គណនាផលគុណ
* **ប្រធានលំហាត់៖** បង្កើត Function Expression `multiply` សម្រាប់គណនាផលគុណនៃលេខ ២ ឬគណនាតម្លៃទំនិញ (`price * qty`)។

```javascript
const multiply = function (a, b) {
  return a * b;
};

console.log("6 x 8 =", multiply(6, 8));           // 48
console.log("តម្លៃកាហ្វេ 3 កែវ =", multiply(4.2, 3).toFixed(2)); // "12.60"
```

---

### មេរៀនទី ៤៨ — [3:29:05](https://www.youtube.com/watch?v=qvzkR6jVsog&t=12545s) លំហាត់២ ៖ ប្រព័ន្ធគណនាតម្លៃទំនិញ និងបញ្ចុះតម្លៃ
* **ប្រធានលំហាត់៖** សរសេរ Function Expression `calculateCheckout(itemName, price, qty, discountPercent)` គណនាតម្លៃដើម ទឹកប្រាក់បញ្ចុះតម្លៃ និងទឹកប្រាក់ត្រូវបង់ចុងក្រោយ។

```javascript
const calculateCheckout = function (itemName, price, qty, discountPercent) {
  const subTotal = price * qty;
  const discountAmount = (subTotal * discountPercent) / 100;
  const finalTotal = subTotal - discountAmount;

  return `${itemName} (x${qty}) | ដើម: ${subTotal.toFixed(2)} | បញ្ចុះ ${discountPercent}%: -${discountAmount.toFixed(2)} | សរុប: ${finalTotal.toFixed(2)}`;
};

console.log(calculateCheckout("Oreo Frappe", 4.2, 2, 10));
console.log(calculateCheckout("Croissant", 2.0, 5, 5));
```

---

### មេរៀនទី ៤៩ — [3:37:23](https://www.youtube.com/watch?v=qvzkR6jVsog&t=13043s) ស្វែងយល់អំពី Arrow Functions (`=>`)
ជាទម្រង់ Function ទំនើប (ES6+) ខ្លី និងស្អាតបំផុត ដែលបងឃើញប្រើគ្រប់កន្លែងក្នុង **Angular (`next: (data) => { ... }`)**។
* បើមានកូដតែ ១ បន្ទាត់ អាចលុប `{ }` និងពាក្យ `return` ចេញបាន (Implicit Return)។

```javascript
// ទម្រង់ពេញ
const squareFull = (n) => {
  return n * n;
};

// ទម្រង់កាត់ខ្លី 1 បន្ទាត់ (Implicit Return)
const squareShort = (n) => n * n;

console.log(squareFull(5));  // 25
console.log(squareShort(9)); // 81
```

---

### មេរៀនទី ៥០ — [3:39:48](https://www.youtube.com/watch?v=qvzkR6jVsog&t=13188s) លំហាត់១ ៖ រកផ្ទៃក្រឡា (ដោយប្រើ Arrow Function)
* **ប្រធានលំហាត់៖** បង្កើត Arrow Functions សម្រាប់រកផ្ទៃក្រឡាចតុកោណកែង (`width * height`) និងរង្វង់ (`Math.PI * r * r`)។

```javascript
const calcRectangleArea = (width, height) => width * height;
const calcCircleArea = (radius) => Math.PI * radius ** 2;

console.log("ផ្ទៃក្រឡាចតុកោណកែង (5 x 12):", calcRectangleArea(5, 12)); // 60
console.log("ផ្ទៃក្រឡារង្វង់ (r = 7):", calcCircleArea(7).toFixed(2));   // "153.94"
```

---

### មេរៀនទី ៥១ — [3:42:51](https://www.youtube.com/watch?v=qvzkR6jVsog&t=13371s) លំហាត់២ ៖ ប្រព័ន្ធគណនាប្រាក់ខែបុគ្គលិក
* **ប្រធានលំហាត់៖** សរសេរ Arrow Function គណនាប្រាក់ខែសុទ្ធរបស់បុគ្គលិក ដោយបូកប្រាក់ខែគោល (`baseSalary`), ប្រាក់ថែមម៉ោង (`otHours * otRate`), ប្រាក់លើកទឹកចិត្ត (`bonus`) និងកាត់ពន្ធបើប្រាក់ចំណូលសរុបលើស `300` (ពន្ធ `5%`)។

```javascript
const calculateEmployeeSalary = (empName, baseSalary, otHours, otRate, bonus = 0) => {
  const otPay = otHours * otRate;
  const grossSalary = baseSalary + otPay + bonus;
  const tax = grossSalary > 300 ? grossSalary * 0.05 : 0;
  const netSalary = grossSalary - tax;

  return {
    empName,
    grossSalary: grossSalary.toFixed(2),
    tax: tax.toFixed(2),
    netSalary: netSalary.toFixed(2)
  };
};

console.log(calculateEmployeeSalary("Sopheaktra", 350, 15, 4, 25));
```

---

### មេរៀនទី ៥២ — [3:51:49](https://www.youtube.com/watch?v=qvzkR6jVsog&t=13909s) ស្វែងយល់ Parameters, Arguments, `return`
* **Parameters៖** ឈ្មោះអថេរទទួលតម្លៃ ពេលយើង **បង្កើត** Function ឧ. `function sum(a, b)` (`a, b` ជា Parameters; អាចដាក់ Default value បាន ដូចជា `b = 0`)។
* **Arguments៖** តម្លៃពិតប្រាកដដែលយើង **បោះចូល** ពេលហៅ Function ឧ. `sum(10, 20)` (`10, 20` ជា Arguments)។
* **`return`៖** បញ្ជូនលទ្ធផលចេញពី Function មកក្រៅវិញ **និងបញ្ឈប់ Function ភ្លាមៗ** (កូដនៅក្រោម `return` មិនរត់ទេ)។

```javascript
// taxPct = 10 ជា Default Parameter (បើមិនបោះតម្លៃទី 2 មក វាយក 10 ស្វ័យប្រវត្តិ)
function addTax(amount, taxPct = 10) {
  if (amount <= 0) {
    return 0; // បញ្ចប់ Function ភ្លាមបើតម្លៃ <= 0
  }
  return amount + (amount * taxPct) / 100;
}

console.log(addTax(100));     // 110 (Arguments: 100, ប្រើ Default 10%)
console.log(addTax(100, 5));  // 105 (Arguments: 100 និង 5%)
```

---

### មេរៀនទី ៥៣ — [4:02:31](https://www.youtube.com/watch?v=qvzkR6jVsog&t=14551s) ស្វែងយល់អំពី Timers (គោលគំនិតទូទៅ)
ក្នុង JavaScript មាន Timer ២ សំខាន់សម្រាប់កំណត់ពេលដំណើរការកូដដោយស្វ័យប្រវត្តិ (គិតជា **Milliseconds — `1000ms = 1 វិនាទី`**)៖
1. **`setTimeout(fn, delayMs)`**៖ រង់ចាំគ្រប់ម៉ោងកំណត់ រួចដំណើរការកូដ **តែ ១ ដងគត់**។
2. **`setInterval(fn, intervalMs)`**៖ ដំណើរការកូដ **ដដែលៗរៀងរាល់រយៈពេលកំណត់** រហូតទាល់តែយើងបញ្ឈប់វា។

```javascript
console.log("1. ចាប់ផ្តើមកម្មវិធី...");

setTimeout(() => {
  console.log("3. ដំណើរការក្រោយរង់ចាំ 2 វិនាទី (2000ms)");
}, 2000);

console.log("2. បន្ទាត់នេះរត់ភ្លាមៗដោយមិនរង់ចាំ setTimeout ទេ!");
```

---

### មេរៀនទី ៥៤ — [4:02:12](https://www.youtube.com/watch?v=qvzkR6jVsog&t=14532s) ស្វែងយល់លម្អិត Timers (`clearTimeout` & `clearInterval`)
ពេលបង្កើត Timer វាត្រឡប់ `timerId` មួយមកវិញ ដែលយើងអាចប្រើដើម្បី **បោះបង់ ឬបញ្ឈប់ Timer**៖
* `clearTimeout(timeoutId)` — បោះបង់ `setTimeout` មុនពេលវាផ្ទុះម៉ោង។
* `clearInterval(intervalId)` — បញ្ឈប់ `setInterval` កុំឱ្យរាប់បន្តទៀត (ដូចនាឡិការាប់ថយក្រោយ Countdown Timer!)។

```javascript
// បង្កើតនាឡិការាប់ថយក្រោយពី 3 មក 0 វិនាទី
let secondsLeft = 3;

const countdownId = setInterval(() => {
  if (secondsLeft > 0) {
    console.log(`សល់ពេល: ${secondsLeft} វិនាទី...`);
    secondsLeft--;
  } else {
    console.log("អស់ម៉ោងហើយ! បញ្ឈប់ Timer។");
    clearInterval(countdownId); // បញ្ឈប់ setInterval
  }
}, 1000);
```

---

## ផ្នែកទី ៧៖ Objects ស៊ីជម្រៅ, `this`, Constructors & Dates (`4:13:54 – 4:49:59`)

### មេរៀនទី ៥៥ — [4:13:54](https://www.youtube.com/watch?v=qvzkR6jVsog&t=15234s) ស្វែងយល់អំពី Objects (កម្រិតស៊ីជម្រៅ)
នៅកម្រិតស៊ីជម្រៅ យើងរៀនពីរបៀប **បន្ថែម, កែប្រែ, លុប (`delete`), ឆែកមើល Property (`in`)** និងទាញបញ្ជី Keys/Values ចេញពី Object (`Object.keys()`, `Object.values()`, `Object.entries()`)។

```javascript
const laptop = {
  brand: "ASUS ROG",
  ram: "16GB",
  storage: "512GB SSD",
  price: 1150
};

laptop.ram = "32GB";        // កែតម្លៃ Property ដែលមានស្រាប់
laptop.gpu = "RTX 4060";    // បន្ថែម Property ថ្មី
delete laptop.storage;      // លុប Property ចេញពី Object

console.log("មាន gpu ក្នុង laptop ទេ?", "gpu" in laptop); // true
console.log("បញ្ជី Keys:", Object.keys(laptop));     // ["brand", "ram", "price", "gpu"]
console.log("បញ្ជី Values:", Object.values(laptop)); // ["ASUS ROG", "32GB", 1150, "RTX 4060"]
```

---

### មេរៀនទី ៥៦ — [4:16:24](https://www.youtube.com/watch?v=qvzkR6jVsog&t=15384s) លំហាត់ ៖ អំពី Objects
* **ប្រធានលំហាត់៖** បង្កើត Object `bankAccount` កែប្រែសមតុល្យ បន្ថែមស្ថានភាពគណនី និងរត់ Loop មើលគ្រប់ Property ទាំងអស់ដោយប្រើ `for...in`។

```javascript
const bankAccount = {
  accountNo: "001-889-999",
  owner: "Leng Sopheaktra",
  currency: "USD",
  balance: 500
};

bankAccount.balance += 250; // ដាក់ប្រាក់ថែម
bankAccount.status = "Active";

console.log("=== ព័ត៌មានគណនីធនាគារ ===");
for (let key in bankAccount) {
  console.log(`${key}: ${bankAccount[key]}`);
}
```

---

### មេរៀនទី ៥៧ — [4:19:51](https://www.youtube.com/watch?v=qvzkR6jVsog&t=15591s) ស្វែងយល់អំពី Object Methods
**Object Method** គឺជា **Function ដែលស្ថិតនៅខាងក្នុង Object** (ទុកសម្រាប់បញ្ជាឱ្យ Object នោះធ្វើសកម្មភាពអ្វីមួយ)។ អាចសរសេរជាទម្រង់ពេញ ឬ Shorthand ES6។

```javascript
const coffeeMachine = {
  brand: "Breville",
  makeEspresso: function () {
    return "កំពុងឆុង Espresso ក្តៅៗ...";
  },
  // ទម្រង់ខ្លី (ES6 Method Shorthand)
  cleanMachine() {
    return "ម៉ាស៊ីនត្រូវបានលាងសម្អាតរួចរាល់!";
  }
};

console.log(coffeeMachine.makeEspresso());
console.log(coffeeMachine.cleanMachine());
```

---

### មេរៀនទី ៥៨ — [5:23:53](https://www.youtube.com/watch?v=qvzkR6jVsog&t=19433s) *(4:23:53 ក្នុងលំដាប់មេរៀន)* លំហាត់ ៖ ប្រព័ន្ធគ្រប់គ្រងលទ្ធផលសិស្ស (ដោយប្រើ Object Methods)
* **ប្រធានលំហាត់៖** បង្កើត Object សិស្សដែលមានពិន្ទុមុខវិជ្ជា និងមាន Methods សម្រាប់គណនា `getTotal()`, `getAverage()`, និង `getGrade()`។

```javascript
const studentRecord = {
  name: "Mengchhun",
  web: 88,
  database: 82,
  network: 91,

  getTotal() {
    return this.web + this.database + this.network;
  },
  getAverage() {
    return this.getTotal() / 3;
  },
  getGrade() {
    const avg = this.getAverage();
    if (avg >= 90) return "A";
    if (avg >= 80) return "B";
    if (avg >= 70) return "C";
    if (avg >= 50) return "Pass";
    return "Fail";
  }
};

console.log("សិស្ស:", studentRecord.name);
console.log("ពិន្ទុសរុប:", studentRecord.getTotal());
console.log("មធ្យមភាគ:", studentRecord.getAverage().toFixed(2));
console.log("និទ្ទេស:", studentRecord.getGrade());
```

---

### មេរៀនទី ៥៩ — [4:29:34](https://www.youtube.com/watch?v=qvzkR6jVsog&t=16174s) ស្វែងយល់អំពី `this` ក្នុង Object Method
* ពាក្យគន្លឹះ **`this`** នៅក្នុង Object Method គឺសំដៅទៅលើ **Object ដែលកំពុងហៅ Method នោះផ្ទាល់**។
* **ប្រយ័ត្ន៖** សម្រាប់ Object Method ត្រូវប្រើ `function () {}` ឬ Method Shorthand `methodName() {}` — **កុំប្រើ Arrow Function `() => {}` ធ្វើជា Object Method** ព្រោះ Arrow Function គ្មាន `this` ផ្ទាល់ខ្លួនទេ!

```javascript
const userAccount = {
  username: "pheaktra_dev",
  points: 120,
  showProfile() {
    // `this` សំដៅលើ userAccount ផ្ទាល់ (ប្រសើរជាងសរសេរឈ្មោះ Variable រឹង)
    console.log(`គណនី: ${this.username} មានពិន្ទុសន្សំ ${this.points}`);
  }
};

userAccount.showProfile();
```

---

### មេរៀនទី ៦០ — [4:32:18](https://www.youtube.com/watch?v=qvzkR6jVsog&t=16338s) ស្វែងយល់អំពី Constructors
បើយើងចង់បង្កើត Object ១០០ សិស្ស ឬ ១០០ ទំនិញ យើងមិនអាចអង្គុយសរសេរ `{ ... }` ម្ដងមួយៗទេ។ **Constructor Function** គឺជា **«ពុម្ពគំរូ (Blueprint)»** សម្រាប់ផលិត Object ថ្មីៗដោយប្រើពាក្យគន្លឹះ **`new`** (ឈ្មោះ Constructor តែងផ្តើមដោយអក្សរធំ)។

```mermaid
flowchart LR
    BP["ពុម្ព Constructor: Product(id, name, price)"] --> N1["new Product(1, 'Latte', 2.5)"]
    BP --> N2["new Product(2, 'Mocha', 3.0)"]
    BP --> N3["new Product(3, 'Tea', 2.0)"]
```

```javascript
function Student(id, name, major) {
  this.id = id;
  this.name = name;
  this.major = major;
  this.introduce = function () {
    return `[${this.id}] ${this.name} - ជំនាញ ${this.major}`;
  };
}

const s1 = new Student("SW01", "Sopheaktra", "MIS / Web");
const s2 = new Student("SW02", "Thairath", "Design");

console.log(s1.introduce());
console.log(s2.introduce());
```

---

### មេរៀនទី ៦១ — [4:37:23](https://www.youtube.com/watch?v=qvzkR6jVsog&t=16643s) លំហាត់ ៖ គ្រប់គ្រងផលិតផល (ដោយប្រើ Constructor)
* **ប្រធានលំហាត់៖** បង្កើត Constructor `Product(code, name, price, stock)` ដែលមាន Method `sell(qty)` សម្រាប់កាត់ស្តុកពេលលក់ និង `getStockValue()` សម្រាប់គណនាតម្លៃស្តុកនៅសល់។

```javascript
function Product(code, name, price, stock) {
  this.code = code;
  this.name = name;
  this.price = price;
  this.stock = stock;

  this.sell = function (qty) {
    if (qty > this.stock) {
      console.log(`ស្តុក ${this.name} មិនគ្រប់គ្រាន់ទេ! (នៅសល់តែ ${this.stock})`);
      return;
    }
    this.stock -= qty;
    console.log(`លក់ ${this.name} ចំនួន ${qty} បានទឹកប្រាក់ ${(this.price * qty).toFixed(2)} | ស្តុកសល់: ${this.stock}`);
  };

  this.getStockValue = function () {
    return (this.price * this.stock).toFixed(2);
  };
}

const drink1 = new Product("P01", "Oreo Frappe", 4.2, 10);
drink1.sell(3);
console.log("តម្លៃស្តុកនៅសល់សរុប:", drink1.getStockValue());
```

---

### មេរៀនទី ៦២ — [4:41:11](https://www.youtube.com/watch?v=qvzkR6jVsog&t=16871s) ស្វែងយល់អំពី Dates (`new Date()`)
`Date` Object ប្រើសម្រាប់ទាញយក និងគណនាកាលបរិច្ឆេទ និងម៉ោង។
* **ចំណាំពិសេសក្នុង JS៖** `getMonth()` រាប់ខែចាប់ពី **`0` ដល់ `11`** (`0` = មករា, `11` = ធ្នូ) ដូច្នេះត្រូវ `+ 1` ជានិច្ចពេលយកលេខខែពិត!

```javascript
const now = new Date();

console.log("ឆ្នាំ (getFullYear):", now.getFullYear());
console.log("ខែ (getMonth + 1):", now.getMonth() + 1);
console.log("ថ្ងៃទី (getDate):", now.getDate());
console.log("ម៉ោង (getHours):", now.getHours());
console.log("នាទី (getMinutes):", now.getMinutes());
console.log("វិនាទី (getSeconds):", now.getSeconds());
```

---

### មេរៀនទី ៦៣ — [4:47:36](https://www.youtube.com/watch?v=qvzkR6jVsog&t=17256s) លំហាត់ ៖ ស្វែងរក Date បច្ចុប្បន្ន (Format ស្អាតសម្រាប់វិក្កយបត្រ)
* **ប្រធានលំហាត់៖** បង្ហាញថ្ងៃខែឆ្នាំ និងម៉ោងបច្ចុប្បន្នជាទម្រង់ `DD/MM/YYYY HH:MM:SS` និងបង្ហាញឈ្មោះថ្ងៃជាភាសាខ្មែរ។

```javascript
const today = new Date();
const khmerDays = ["អាទិត្យ", "ច័ន្ទ", "អង្គារ", "ពុធ", "ព្រហស្បតិ៍", "សុក្រ", "សៅរ៍"];

const dayName = khmerDays[today.getDay()];
const dd = String(today.getDate()).padStart(2, "0");
const mm = String(today.getMonth() + 1).padStart(2, "0");
const yyyy = today.getFullYear();

const hh = String(today.getHours()).padStart(2, "0");
const min = String(today.getMinutes()).padStart(2, "0");

console.log(`ថ្ងៃ${dayName} ទី ${dd}/${mm}/${yyyy} ម៉ោង ${hh}:${min}`);
```

---

## ផ្នែកទី ៨៖ Arrays, `forEach`, Sets & Maps (`4:49:59 – 6:19:32`)

### មេរៀនទី ៦៤ — [4:49:59](https://www.youtube.com/watch?v=qvzkR6jVsog&t=17399s) ស្វែងយល់អំពី Arrays
**Array** គឺជាបញ្ជីផ្ទុកទិន្នន័យច្រើនតម្លៃតាមលំដាប់លំដោយក្នុងសញ្ញា `[ ]`។
* ទីតាំង (**Index**) ក្នុង Array **តែងតែរាប់ចាប់ផ្តើមពីលេខ `0`** (`[0]` ធាតុទី ១, `[1]` ធាតុទី ២)។
* `.length` ប្រាប់ចំនួនធាតុសរុបក្នុង Array។

```javascript
const categories = ["Coffee", "Tea", "Smoothie", "Bakery"];

console.log("ធាតុទី 1 [0]:", categories[0]);                     // "Coffee"
console.log("ធាតុចុងក្រោយ:", categories[categories.length - 1]); // "Bakery"
console.log("ចំនួនសរុប:", categories.length);                    // 4

// កែតម្លៃតាម Index
categories[2] = "Frappe";
console.log("ក្រោយកែ:", categories);
```

---

### មេរៀនទី ៦៥ — [4:52:32](https://www.youtube.com/watch?v=qvzkR6jVsog&t=17552s) ស្វែងយល់អំពី Array Methods
Methods មូលដ្ឋានសំខាន់បំផុតសម្រាប់បន្ថែម លុប និងកាត់ Array៖
* **`push(x)`**៖ បន្ថែមចូល **ខាងចុង** Array
* **`pop()`**៖ ដកចេញពី **ខាងចុង** Array
* **`unshift(x)`**៖ បន្ថែមចូល **ខាងដើម** Array
* **`shift()`**៖ ដកចេញពី **ខាងដើម** Array
* **`splice(start, deleteCount, ...items)`**៖ លុប ឬជំនួសធាតុនៅចំកណ្តាល
* **`includes(x)`** / **`indexOf(x)`** / **`join(", ")`**

```javascript
const menuList = ["Latte", "Americano"];

menuList.push("Mocha");       // ["Latte", "Americano", "Mocha"]
menuList.unshift("Espresso"); // ["Espresso", "Latte", "Americano", "Mocha"]
const lastRemoved = menuList.pop(); // ដក "Mocha" ចេញ

// លុប 1 ធាតុត្រង់ index 1 ("Latte") ហើយដាក់ "Matcha" ជំនួស
menuList.splice(1, 1, "Matcha");

console.log("បញ្ជីបច្ចុប្បន្ន:", menuList.join(" | "));
console.log("ធាតុដែលបានដកចុងក្រោយ:", lastRemoved);
```

---

### មេរៀនទី ៦៦ — [4:57:53](https://www.youtube.com/watch?v=qvzkR6jVsog&t=17873s) ស្វែងយល់អំពី `sort()` និង `reverse()`
* **`sort()`** ទទេ តម្រៀបតាមតួអក្សរ (Alphabet `A -> Z`)។
* **សំខាន់សម្រាប់តម្រៀបលេខ៖** ត្រូវដាក់ Function ប្រៀបធៀប `(a, b) => a - b` (ពីតូចទៅធំ) ឬ `(a, b) => b - a` (ពីធំមកតូច) ព្រោះបើសរសេរ `.sort()` ទទេ វានឹងយល់ថា `"100"` តូចជាង `"20"`!
* **`reverse()`** ត្រឡប់លំដាប់ Array បញ្ច្រាសពីក្រោយមកមុខ។

```javascript
const names = ["Sok", "Dara", "Bopha", "Kosal"];
names.sort();
console.log("តម្រៀបឈ្មោះ A-Z:", names);
names.reverse();
console.log("បញ្ច្រាស Z-A:", names);

const scores = [75, 100, 42, 88, 9];
scores.sort((a, b) => a - b);
console.log("ពិន្ទុពីតូចទៅធំ:", scores); // [9, 42, 75, 88, 100]

scores.sort((a, b) => b - a);
console.log("ពិន្ទុពីធំមកតូច:", scores); // [100, 88, 75, 42, 9]
```

---

### មេរៀនទី ៦៧ — [5:00:44](https://www.youtube.com/watch?v=qvzkR6jVsog&t=18044s) ការប្រើប្រាស់ Arrays ជាមួយ Loops
ប្រើ `for (let i = 0; i < arr.length; i++)` ឬ `for (const item of arr)` ដើម្បីរត់ឆ្លងកាត់គ្រប់ធាតុក្នុង Array ស្វ័យប្រវត្តិ ទោះ Array មាន ១០ ឬ ១០០០ ធាតុក៏ដោយ។

```javascript
const prices = [2.5, 4.2, 3.0, 1.8];
let sum = 0;

for (let i = 0; i < prices.length; i++) {
  console.log(`ទំនិញទី ${i + 1}: ${prices[i]}`);
  sum += prices[i];
}

console.log("សរុបតម្លៃទាំងអស់:", sum.toFixed(2)); // "11.50"
```

---

### មេរៀនទី ៦៨ — [5:02:57](https://www.youtube.com/watch?v=qvzkR6jVsog&t=18177s) លំហាត់ ៖ Student Result System Using Array + `for` Loop
* **ប្រធានលំហាត់៖** មាន Array នៃ Object សិស្សជាច្រើននាក់។ ប្រើ `for` Loop គណនាចំនួនសិស្សជាប់ ចំនួនសិស្សធ្លាក់ ពិន្ទុមធ្យមភាគរួមនៃថ្នាក់ និងរកសិស្សពូកែជាងគេ (Top Student)។

```javascript
const classStudents = [
  { name: "Sopheaktra", score: 94 },
  { name: "Dara", score: 67 },
  { name: "Nita", score: 45 },
  { name: "Kosal", score: 82 },
  { name: "Mony", score: 39 }
];

let passCount = 0;
let failCount = 0;
let classTotal = 0;
let topStudent = classStudents[0];

for (let i = 0; i < classStudents.length; i++) {
  const st = classStudents[i];
  classTotal += st.score;

  if (st.score >= 50) {
    passCount++;
  } else {
    failCount++;
  }

  if (st.score > topStudent.score) {
    topStudent = st;
  }
}

console.log("ចំនួនសិស្សសរុប:", classStudents.length);
console.log("ជាប់:", passCount, "| ធ្លាក់:", failCount);
console.log("មធ្យមភាគប្រចាំថ្នាក់:", (classTotal / classStudents.length).toFixed(2));
console.log(`សិស្សពិន្ទុខ្ពស់ជាងគេ: ${topStudent.name} (${topStudent.score} ពិន្ទុ)`);
```

---

### មេរៀនទី ៦៩ — [5:18:40](https://www.youtube.com/watch?v=qvzkR6jVsog&t=19120s) ស្វែងយល់អំពី `forEach()`
`array.forEach((item, index) => { ... })` គឺជា Array Method ដែលជួយឱ្យយើង Loop លើគ្រប់ធាតុក្នុង Array **ដោយស្អាត និងខ្លីជាងការសរសេរ `for (let i = 0; ...)`**។

```javascript
const drinks = ["Oreo Frappe", "Jasmine Tea", "Iced Latte"];

drinks.forEach((drinkName, idx) => {
  console.log(`ម៉ឺនុយទី ${idx + 1}: ${drinkName}`);
});
```

---

### មេរៀនទី ៧០ — [5:22:29](https://www.youtube.com/watch?v=qvzkR6jVsog&t=19349s) លំហាត់ ៖ `forEach()` + Objects
* **ប្រធានលំហាត់៖** ប្រើ `forEach()` លើ Array នៃ Object ផលិតផល (ដូចទិន្នន័យ API ក្នុង Angular របស់បង) ដើម្បីគណនាតម្លៃក្រោយបញ្ចុះតម្លៃ និងសរុបទឹកប្រាក់ទាំងអស់។

```javascript
const apiProducts = [
  { pro_id: 56, proname: "Oreo Frappe", price: 4.2, qty: 2, discount: 10 },
  { pro_id: 57, proname: "Green Tea", price: 2.5, qty: 1, discount: 0 },
  { pro_id: 58, proname: "Croissant", price: 2.0, qty: 3, discount: 5 }
];

let grandTotal = 0;

apiProducts.forEach((item, index) => {
  const raw = item.price * item.qty;
  const net = raw * (1 - item.discount / 100);
  grandTotal += net;
  console.log(`${index + 1}. ${item.proname} x${item.qty} (បញ្ចុះ ${item.discount}%) = ${net.toFixed(2)}`);
});

console.log("សរុបរួមត្រូវបង់:", grandTotal.toFixed(2));
```

---

### មេរៀនទី ៧១ — [5:30:23](https://www.youtube.com/watch?v=qvzkR6jVsog&t=19823s) ស្វែងយល់អំពី Sets (`new Set()`)
**`Set`** គឺជារចនាសម្ព័ន្ធទិន្នន័យពិសេសក្នុង ES6 ដែល **រក្សាទុកតែតម្លៃមិនស្ទួនគ្នាប៉ុណ្ណោះ (Unique Values Only)**។ បើយើងដាក់តម្លៃដដែលចូលម្តងទៀត `Set` នឹងច្រានចោលដោយស្វ័យប្រវត្តិ!

```javascript
const rawTags = ["JS", "Angular", "JS", "CSS", "Angular", "NodeJS"];
const uniqueTags = new Set(rawTags);

console.log("Set មិនស្ទួន:", [...uniqueTags]); // ["JS", "Angular", "CSS", "NodeJS"]
console.log("ចំនួនពិតប្រាកដ (.size):", uniqueTags.size); // 4
```

---

### មេរៀនទី ៧២ — [5:34:34](https://www.youtube.com/watch?v=qvzkR6jVsog&t=20074s) ស្វែងយល់អំពី Set Methods
Methods សំខាន់ៗរបស់ `Set`៖
* `.add(value)` — បន្ថែមតម្លៃថ្មី (បើមិនទាន់មាន)
* `.has(value)` — ឆែកមើលថាតើមានតម្លៃនោះឬអត់ (`true` / `false` — លឿនខ្លាំង!)
* `.delete(value)` — លុបតម្លៃណាមួយចេញ
* `.clear()` — លុបសម្អាតទាំងអស់
* `.size` — មើលចំនួនធាតុក្នុង Set

```javascript
const activeUsers = new Set();

activeUsers.add("pheaktra");
activeUsers.add("kosal");
activeUsers.add("pheaktra"); // ស្ទួន មិនចូលទេ

console.log("មាន kosal កំពុង Online ទេ?", activeUsers.has("kosal")); // true
activeUsers.delete("kosal");
console.log("ចំនួនអ្នក Online នៅសល់:", activeUsers.size); // 1
```

---

### មេរៀនទី ៧៣ — [5:42:41](https://www.youtube.com/watch?v=qvzkR6jVsog&t=20561s) ការប្រើប្រាស់ `Set` ជាមួយ `forEach`
យើងអាចប្រើ `.forEach()` ឬ `for...of` ដើម្បីរត់បង្ហាញគ្រប់តម្លៃនៅក្នុង `Set` ម្តងមួយៗ។

```javascript
const branches = new Set(["Phnom Penh", "Siem Reap", "Battambang"]);

branches.forEach((city) => {
  console.log("សាខាហាងនៅខេត្ត/ក្រុង:", city);
});
```

---

### មេរៀនទី ៧៤ — [5:45:27](https://www.youtube.com/watch?v=qvzkR6jVsog&t=20727s) លំហាត់ ៖ ធ្វើប្រព័ន្ធគ្រប់គ្រងវគ្គសិក្សារបស់សិស្ស (ដោយប្រើ `Set`)
* **ប្រធានលំហាត់៖** បង្កើតមុខងារចុះឈ្មោះវគ្គសិក្សាឱ្យសិស្ស ដោយការពារកុំឱ្យចុះឈ្មោះមុខវិជ្ជាដដែលស្ទួនគ្នា អាចលុបមុខវិជ្ជាចេញ និងបង្ហាញបញ្ជីមុខវិជ្ជាទាំងអស់។

```javascript
const myCourses = new Set();

function enrollCourse(courseName) {
  if (myCourses.has(courseName)) {
    console.log(`[ស្ទួន] អ្នកបានចុះឈ្មោះវគ្គ "${courseName}" រួចហើយ!`);
  } else {
    myCourses.add(courseName);
    console.log(`[ជោគជ័យ] បានចុះឈ្មោះវគ្គ "${courseName}"`);
  }
}

enrollCourse("HTML & CSS");
enrollCourse("JavaScript A-Z");
enrollCourse("JavaScript A-Z"); // នឹងប្រាប់ថាស្ទួន
enrollCourse("Angular Full-Stack");

console.log(`\nវគ្គសិក្សាសរុប (${myCourses.size} មុខ):`);
myCourses.forEach((c) => console.log(" -", c));
```

---

### មេរៀនទី ៧៥ — [5:57:31](https://www.youtube.com/watch?v=qvzkR6jVsog&t=21451s) ស្វែងយល់អំពី Maps (`new Map()`)
**`Map`** គឺជារចនាសម្ព័ន្ធរក្សាទុកទិន្នន័យជាគូ **`Key -> Value`** ស្រដៀងនឹង Object ដែរ ប៉ុន្តែមានអត្ថប្រយោជន៍ពិសេសជាង Object៖
1. `Key` អាចជាប្រភេទអ្វីក៏បាន (លេខ `Number`, អក្សរ `String`, ឬសូម្បី `Object`!)។
2. រក្សាលំដាប់លំដោយនៃការបញ្ចូលទិន្នន័យបានត្រឹមត្រូវជានិច្ច និងមាន `.size` ស្រាប់។

```mermaid
flowchart LR
    K1["Key: 101 (ID)"] --> V1["Value: 'Oreo Frappe'"]
    K2["Key: 102 (ID)"] --> V2["Value: 'Jasmine Tea'"]
    K3["Key: 103 (ID)"] --> V3["Value: 'Croissant'"]
```

```javascript
const tableMap = new Map();
tableMap.set(1, "តុលេខ 1 (មានភ្ញៀវ)");
tableMap.set(2, "តុលេខ 2 (ទំនេរ)");

console.log(tableMap.get(1)); // "តុលេខ 1 (មានភ្ញៀវ)"
console.log("ចំនួនតុសរុប:", tableMap.size); // 2
```

---

### មេរៀនទី ៧៦ — [6:01:58](https://www.youtube.com/watch?v=qvzkR6jVsog&t=21718s) ស្វែងយល់អំពី Map Methods
Methods សំខាន់ៗទាំងអស់របស់ `Map`៖
* `.set(key, value)` — បញ្ចូល ឬកែតម្លៃតាម Key
* `.get(key)` — ទាញយកតម្លៃតាម Key
* `.has(key)` — ឆែកថាតើមាន Key នោះឬអត់ (`true` / `false`)
* `.delete(key)` — លុបគូទិន្នន័យតាម Key
* `.clear()` — លុបទាំងអស់ · `.size` — ចំនួនគូសរុប
* `.forEach((value, key) => { ... })` — រត់មើលគ្រប់គូទាំងអស់

```javascript
const priceList = new Map();
priceList.set("Latte", 2.5);
priceList.set("Frappe", 4.2);
priceList.set("Cake", 3.5);

priceList.set("Latte", 2.75); // កែតម្លៃ Latte
console.log("មានលក់ Frappe ទេ?", priceList.has("Frappe")); // true
priceList.delete("Cake");

priceList.forEach((price, drink) => {
  console.log(`${drink} => ${price.toFixed(2)}`);
});
```

---

### មេរៀនទី ៧៧ — [6:08:17](https://www.youtube.com/watch?v=qvzkR6jVsog&t=22097s) លំហាត់១ ៖ Student Information (ដោយប្រើ `Map`)
* **ប្រធានលំហាត់៖** ប្រើ `Map` រក្សាទុកព័ត៌មានសិស្សតាមអត្តលេខ (`studentId -> Object ព័ត៌មានសិស្ស`) ដើម្បីងាយស្វែងរក កែប្រែ និងបង្ហាញបញ្ជីសិស្សទាំងអស់។

```javascript
const studentDirectory = new Map();

studentDirectory.set("SW20-01", { name: "Leng Sopheaktra", major: "MIS", year: 2 });
studentDirectory.set("SW20-02", { name: "Kosal", major: "MIS", year: 2 });
studentDirectory.set("SW20-03", { name: "Choronai", major: "Design", year: 2 });

// ស្វែងរកសិស្សតាមអត្តលេខភ្លាមៗ
const searchId = "SW20-01";
if (studentDirectory.has(searchId)) {
  const info = studentDirectory.get(searchId);
  console.log(`រកឃើញ [${searchId}]: ${info.name} (ជំនាញ ${info.major}, ឆ្នាំទី ${info.year})`);
}

console.log("\n=== បញ្ជីសិស្សទាំងអស់ ===");
studentDirectory.forEach((info, id) => {
  console.log(`${id} -> ${info.name} | ${info.major}`);
});
```

---

### មេរៀនទី ៧៨ — [6:13:26](https://www.youtube.com/watch?v=qvzkR6jVsog&t=22406s) លំហាត់២ ៖ ធ្វើ Student Scores (ដោយប្រើ `Map`)
* **ប្រធានលំហាត់ចុងក្រោយនៃវីដេអូ (`6:13:26 – 6:19:32`)៖** ប្រើ `Map` រក្សាទុកពិន្ទុរបស់សិស្សម្នាក់ៗ គណនាពិន្ទុមធ្យមភាគ និទ្ទេស រកសិស្សពិន្ទុខ្ពស់បំផុត និងរាប់ចំនួនសិស្សជាប់/ធ្លាក់។

```javascript
const studentScores = new Map([
  ["Leng Sopheaktra", 95],
  ["Kosal", 83],
  ["Dara", 68],
  ["Sokha", 47],
  ["Voleak", 91]
]);

let sumScores = 0;
let passed = 0;
let topName = "";
let topScore = -1;

console.log("=== តារាងពិន្ទុ និងនិទ្ទេសសិស្ស ===");
studentScores.forEach((score, name) => {
  sumScores += score;
  if (score >= 50) passed++;
  if (score > topScore) {
    topScore = score;
    topName = name;
  }

  const grade =
    score >= 90 ? "A" :
    score >= 80 ? "B" :
    score >= 70 ? "C" :
    score >= 60 ? "D" :
    score >= 50 ? "E" : "F";

  console.log(`- ${name}: ${score} ពិន្ទុ (និទ្ទេស ${grade})`);
});

const avg = sumScores / studentScores.size;
console.log("----------------------------------");
console.log(`ចំនួនសិស្សសរុប: ${studentScores.size} នាក់ | ជាប់: ${passed} | ធ្លាក់: ${studentScores.size - passed}`);
console.log(`ពិន្ទុមធ្យមភាគរួម: ${avg.toFixed(2)}`);
console.log(`សិស្សពូកែប្រចាំថ្នាក់: ${topName} (${topScore} ពិន្ទុ)`);
```

---

## Project សរុបចុងក្រោយ (Capstone Project — ផ្គុំគ្រប់មេរៀន ០១ ដល់ ៧៨)

ខាងក្រោមជា **ប្រព័ន្ធគ្រប់គ្រងហាងកាហ្វេ & សមាជិកពេញលេញ (`Pheaktra POS & Loyalty System`)** ដែលប្រើប្រាស់គ្រប់ចំណេះដឹងទាំងអស់ពី **មេរៀនទី ០១ ដល់ ៧៨** (`let/const`, `Operators`, `if/else`, `switch`, `Ternary`, `Logical`, `Loops`, `break/continue`, `Strings`, `Arrow Functions`, `Constructor & this`, `Date`, `Arrays`, `sort`, `forEach`, `Set`, និង `Map`)៖

```javascript
// =========================================================================
// CAPSTONE PROJECT: PHEAKTRA POS & LOYALTY SYSTEM (ផ្គុំមេរៀនទី 01 - 78)
// =========================================================================

// 1. Constructor សម្រាប់បង្កើតផលិតផល (មេរៀន 59-61)
function MenuItem(id, name, category, price, stock) {
  this.id = id;
  this.name = name;
  this.category = category;
  this.price = price;
  this.stock = stock;
  this.isAvailable = function (qty) {
    return this.stock >= qty;
  };
}

// 2. បញ្ជីម៉ឺនុយក្នុង Array (មេរៀន 64-66)
const menuItems = [
  new MenuItem(1, "Oreo Frappe", "Frappe", 4.2, 15),
  new MenuItem(2, "Jasmine Tea", "Tea", 3.8, 12),
  new MenuItem(3, "Green Tea", "Tea", 2.5, 20),
  new MenuItem(4, "Butter Croissant", "Bakery", 2.0, 8),
  new MenuItem(5, "Iced Latte", "Coffee", 2.75, 0) // អស់ពីស្តុកសម្រាប់តេស្ត continue
];

// 3. ទាញប្រភេទទំនិញមិនស្ទួនដោយប្រើ Set (មេរៀន 71-74)
const categorySet = new Set();
menuItems.forEach((item) => categorySet.add(item.category));
console.log("ប្រភេទទំនិញទាំងអស់ក្នុងហាង:", [...categorySet].join(" | "));

// 4. ស្វែងរកទំនិញដែលមានក្នុងស្តុក និងតម្រៀបតម្លៃពីតូចទៅធំ (មេរៀន 39, 42, 66)
const searchAvailable = (keyword) => {
  const key = keyword.trim().toLowerCase();
  const found = [];

  for (let i = 0; i < menuItems.length; i++) {
    const item = menuItems[i];
    if (item.stock === 0) continue; // រំលងទំនិញអស់ស្តុក
    if (item.name.toLowerCase().includes(key) || item.category.toLowerCase().includes(key)) {
      found.push(item);
    }
  }
  return found.sort((a, b) => a.price - b.price);
};

console.log("\nទំនិញប្រភេទ 'tea' (ពីថោកទៅថ្លៃ):");
searchAvailable("  TEA ").forEach((p) => console.log(` - ${p.name}: ${p.price.toFixed(2)}`));

// 5. កន្ត្រកទំនិញប្រើ Map (itemId -> qty) និងកម្រិតសមាជិកប្រើ switch (មេរៀន 24, 75-78)
const orderCart = new Map();
orderCart.set(1, 2); // Oreo Frappe x 2
orderCart.set(3, 2); // Green Tea x 2
orderCart.set(4, 3); // Butter Croissant x 3

const getMemberBonusPct = (tier) => {
  switch (tier) {
    case "GOLD":   return 10;
    case "SILVER": return 5;
    default:       return 0;
  }
};

// 6. ចេញវិក្កយបត្រពេញលេញ (មេរៀន 08-29, 48-52, 62-63)
const checkoutOrder = (cashierName, customerName, memberTier) => {
  const now = new Date();
  const dateStr = `${String(now.getDate()).padStart(2, "0")}/${String(now.getMonth() + 1).padStart(2, "0")}/${now.getFullYear()}`;

  console.log("\n=============================================");
  console.log("         PHEAKTRA CAFE - INVOICE             ");
  console.log(`កាលបរិច្ឆេទ: ${dateStr} | អ្នកគិតលុយ: ${cashierName}`);
  console.log(`អតិថិជន: ${customerName} (កម្រិត: ${memberTier})`);
  console.log("---------------------------------------------");

  let subTotal = 0;

  orderCart.forEach((qty, id) => {
    const product = menuItems.find((m) => m.id === id);
    if (!product || !product.isAvailable(qty)) return;

    product.stock -= qty; // កាត់ស្តុក
    const lineAmount = product.price * qty;
    subTotal += lineAmount;
    console.log(`${product.name} (${product.price.toFixed(2)} x ${qty}) = ${lineAmount.toFixed(2)}`);
  });

  // បញ្ចុះតម្លៃតាមទឹកប្រាក់ + បន្ថែមភាគរយសមាជិក
  let orderDiscPct = subTotal >= 15 ? 10 : subTotal >= 10 ? 5 : 0;
  const memberDiscPct = getMemberBonusPct(memberTier);
  const totalDiscPct = orderDiscPct + memberDiscPct;

  const discMoney = (subTotal * totalDiscPct) / 100;
  const netPay = subTotal - discMoney;

  console.log("---------------------------------------------");
  console.log(`សរុបដើម (Subtotal):     ${subTotal.toFixed(2)}`);
  console.log(`បញ្ចុះតម្លៃសរុប (${totalDiscPct}%):   -${discMoney.toFixed(2)}`);
  console.log(`សរុបត្រូវបង់ (Net Pay):  ${netPay.toFixed(2)}`);
  console.log("=============================================");
};

checkoutOrder("Admin", "Leng Sopheaktra", "GOLD");
```


---

# ផ្នែកបន្ថែម៖ JavaScript Advanced & Full-Stack Production (មេរៀនទី ៨០ ដល់ ៩៥)

## ផ្នែកទី ១០៖ JavaScript កម្រិតខ្ពស់ — Modern ES6+ & Array Power

### មេរៀនទី ៨០ — ការបំបែកយកទិន្នន័យយ៉ាងខ្លីស្អាត (Object & Array Destructuring)

នៅពេលធ្វើការជាមួយ **REST API** (ដូចជាទិន្នន័យ JSON របស់ផលិតផល) ការសរសេរ `product.proname`, `product.price`, `product.discount` ដដែលៗធ្វើឱ្យកូដវែង។
**Destructuring** អនុញ្ញាតឱ្យយើង «ស្រង់» តម្លៃចេញពី Object ឬ Array មកដាក់ក្នុងអថេរត្រឹម **១ បន្ទាត់**!

- **Object Destructuring៖** `const { proname, price, qty = 1 } = product;` (អាចដាក់តម្លៃស្រាប់ `qty = 1` និងប្តូរឈ្មោះ `proname: name` បានទៀតផង)
- **Array Destructuring៖** `const [top1, top2] = scores;`

```javascript
const apiProduct = {
  pro_id: 56,
  proname: "Oreo Frappe",
  price: 4.20,
  discount: 10
};

// 1. Object Destructuring ព្រមជាមួយការប្តូរឈ្មោះ និងតម្លៃ Default
const { proname: title, price, discount, stock = 25 } = apiProduct;
console.log(`ទំនិញ: ${title} | តម្លៃ: $${price} | បញ្ចុះ: ${discount}% | ស្តុក: ${stock}`);

// 2. Array Destructuring
const topStudents = ["Sopheaktra", "Kosal", "Dara"];
const [firstPlace, secondPlace] = topStudents;
console.log(`លេខ 1: ${firstPlace}, លេខ 2: ${secondPlace}`);
```

### មេរៀនទី ៨១ — សញ្ញាចុចបីគ្រាប់ (...) សម្រាប់ចម្លង និងបញ្ចូលទិន្នន័យ (Spread & Rest Operators)

សញ្ញា `...` គឺជាឧបករណ៍សំខាន់បំផុតក្នុង **Angular, React, និង TypeScript** សម្រាប់កែទិន្នន័យដោយមិនធ្វើឱ្យខូចទិន្នន័យដើម (**Immutability**)៖
1. **Spread (`...`)** ៖ ពន្លាតធាតុក្នុង Array ឬ Object ដើម្បីចម្លង (Copy) ឬបញ្ចូលគ្នា (Merge)។
2. **Rest (`...args`)** ៖ ប្រមូល Arguments ច្រើនចូលជា Array តែមួយនៅក្នុង Function។

```javascript
// 1. Spread ជាមួយ Array (បញ្ចូលបញ្ជីទំនិញ 2 ចូលគ្នា)
const coffeeMenu = ["Latte", "Americano"];
const teaMenu = ["Matcha", "Thai Tea"];
const fullMenu = [...coffeeMenu, ...teaMenu, "Croissant"];
console.log("ម៉ឺនុយសរុប:", fullMenu);

// 2. Spread ជាមួយ Object (បង្កើត Object ថ្មីដោយកែតែ price)
const item = { id: 1, name: "Oreo Frappe", price: 4.20 };
const updatedItem = { ...item, price: 3.80, inStock: true };
console.log("ទំនិញដើម:", item);
console.log("ទំនិញកែតម្លៃថ្មី:", updatedItem);

// 3. Rest Parameter ក្នុង Function
const sumAll = (...numbers) => numbers.reduce((a, b) => a + b, 0);
console.log("ផលបូកសរុប:", sumAll(10, 20, 35, 5));
```

### មេរៀនទី ៨២ — ការពារ Error ទិន្នន័យទទេដោយ Optional Chaining (?.) និង Nullish Coalescing (??)

ចាំកូដក្នុង `pos.ts` របស់អ្នក `data.data ?? []` ទេ? នេះជាមុខងារការពារកម្មវិធីមិនឱ្យគាំងពេល API បោះទិន្នន័យ `null` ឬ `undefined` មក៖
- **`?.` (Optional Chaining)៖** ឆែកសុវត្ថិភាព — បើផ្នែកខាងមុខជា `null/undefined` វាឈប់ត្រឹមហ្នឹងហើយឱ្យ `undefined` ដោយ **មិនលោត Error ក្រហមគាំងវេបសាយឡើយ!**
- **`??` (Nullish Coalescing)៖** បើតម្លៃខាងឆ្វេងជា `null` ឬ `undefined` ទើបវាយកតម្លៃជំនួសខាងស្តាំ (ខុសពី `||` ត្រង់ថា `0 ?? 10` នៅតែរក្សាលេខ `0` ត្រឹមត្រូវ!)។

```javascript
const apiResponse1 = { success: true, data: ["Coffee", "Tea"] };
const apiResponse2 = { success: true, data: null };
const userProfile = { name: "Pheaktra", address: null };

// ប្រើ ?. និង ?? ដូចក្នុង Angular Service ពិតៗ
const list1 = apiResponse1?.data ?? [];
const list2 = apiResponse2?.data ?? [];
const city = userProfile?.address?.city ?? "មិនទាន់បញ្ចូលទីក្រុង";

// ប្រៀបធៀប || និង ?? លើលេខសូន្យ (0)
const discount = 0;
console.log("ប្រើ ?? លើលេខ 0:", discount ?? 10); // បាន 0 ត្រឹមត្រូវ!
console.log("List 1:", list1);
console.log("List 2 (ពេល API null):", list2);
console.log("ទីក្រុង:", city);
```

### មេរៀនទី ៨៣ — Array .map()៖ បម្លែងទម្រង់ទិន្នន័យគ្រប់ធាតុក្នុងបញ្ជី

`.map()` គឺជា Method ប្រើច្រើនជាងគេបំផុតក្នុង Web Development! វារត់លើគ្រប់ធាតុក្នុង Array ចាស់ រួចបង្កើតចេញជា **Array ថ្មីមានចំនួនធាតុស្មើដើម** តាមរូបមន្តដែលយើងកំណត់ (ឧទាហរណ៍៖ គណនាតម្លៃលក់ពិតក្រោយបញ្ចុះតម្លៃសម្រាប់គ្រប់ទំនិញពី API)។

```javascript
const products = [
  { id: 1, name: "Oreo Frappe", price: 4.20, discountPct: 10 },
  { id: 2, name: "Iced Latte", price: 2.50, discountPct: 0 },
  { id: 3, name: "Matcha Cream", price: 3.80, discountPct: 15 }
];

// បម្លែងទៅជាបញ្ជីថ្មីដែលមាន finalPrice គណនារួចស្រេច
const pricedMenu = products.map((p) => {
  const finalPrice = p.price * (1 - p.discountPct / 100);
  return {
    name: p.name,
    original: `$${p.price.toFixed(2)}`,
    final: `$${finalPrice.toFixed(2)}`
  };
});

pricedMenu.forEach((item) => {
  console.log(`${item.name}: ដើម ${item.original} -> លក់ ${item.final}`);
});
```

### មេរៀនទី ៨៤ — Array .filter() & .find()៖ មុខងារច្រោះ Category និងប្រអប់ Search

ពេលអ្នកចុចប៊ូតុង Category `"Coffee"` នៅលើអេក្រង់ POS ឬវាយអក្សរក្នុងប្រអប់ Search គឺគេប្រើ ២ មុខងារនេះ៖
- **`.filter(លក្ខខណ្ឌ)`** ៖ ច្រោះយក **គ្រប់ធាតុទាំងអស់** ដែលត្រូវលក្ខខណ្ឌ (បោះមកវិញជា Array)។
- **`.find(លក្ខខណ្ឌ)`** ៖ ស្វែងរក **ធាតុដំបូងតែ ១ គត់** ដែលត្រូវលក្ខខណ្ឌ (ដូច `getCategoryById` ក្នុង Angular Service របស់អ្នក!)។

```javascript
const products = [
  { id: 101, cate: "Coffee", name: "Iced Americano", price: 2.5 },
  { id: 102, cate: "Frappe", name: "Oreo Frappe", price: 4.2 },
  { id: 103, cate: "Coffee", name: "Caramel Latte", price: 3.2 },
  { id: 104, cate: "Bakery", name: "Croissant", price: 1.9 }
];

// 1. ច្រោះយកតែប្រភេទ Coffee
const onlyCoffee = products.filter((p) => p.cate === "Coffee");
console.log("ផលិតផលប្រភេទ Coffee:", onlyCoffee.map((x) => x.name));

// 2. ស្វែងរកទំនិញតាម ID = 102
const found = products.find((p) => p.id === 102);
console.log("រកឃើញ ID 102:", found.name, "- $" + found.price);
```

### មេរៀនទី ៨៥ — Array .reduce()៖ បូកសរុបវិក្កយបត្រ និងសរុបរបាយការណ៍ក្នុង ១ បន្ទាត់

`.reduce((សន្សំ, ធាតុបច្ចុប្បន្ន) => ..., តម្លៃចាប់ផ្តើម)` បង្រួម Array ទាំងមូលឱ្យក្លាយជាលទ្ធផលសរុបតែមួយ (ដូចជាទឹកប្រាក់សរុបក្នុងកន្ត្រក POS ឬរាប់ចំនួនទំនិញតាមប្រភេទ)។

```javascript
const cart = [
  { name: "Oreo Frappe", price: 4.20, qty: 2 },
  { name: "Iced Latte", price: 2.50, qty: 1 },
  { name: "Croissant", price: 1.90, qty: 3 }
];

// គណនាទឹកប្រាក់សរុប (price * qty) ដោយប្រើ reduce
const grandTotal = cart.reduce((sum, item) => sum + item.price * item.qty, 0);
const totalCups = cart.reduce((count, item) => count + item.qty, 0);

console.log(`ចំនួនទំនិញសរុបក្នុងកន្ត្រក: ${totalCups} មុខ`);
console.log(`ទឹកប្រាក់ត្រូវបង់សរុប: $${grandTotal.toFixed(2)}`);
```

### មេរៀនទី ៨៦ — Closures & Private State (សំណួរពេញនិយមពេលសម្ភាសន៍ការងារ)

**Closure** កើតឡើងនៅពេល Function ខាងក្នុងនៅតែ «ចងចាំ» និងអាចប្រើអថេររបស់ Function មេខាងក្រៅបាន ទោះបីជា Function មេដំណើរការចប់ហើយក៏ដោយ!
- អត្ថប្រយោជន៍ពិត៖ ប្រើសម្រាប់លាក់ទិន្នន័យសម្ងាត់ (**Private Variable** ដូចជាសមតុល្យលុយ `balance`) មិនឱ្យកូដខាងក្រៅកែផ្តេសផ្តាសបាន។

```javascript
function createWallet(owner, initialBalance) {
  let balance = initialBalance; // អថេរសម្ងាត់ (ខាងក្រៅកែផ្ទាល់មិនបានទេ!)

  return {
    deposit(amount) {
      balance += amount;
      console.log(`${owner} ដាក់ប្រាក់ +$${amount} -> សមតុល្យ: $${balance}`);
    },
    pay(amount) {
      if (amount > balance) {
        console.log("ទឹកប្រាក់មិនគ្រប់គ្រាន់ទេ!");
      } else {
        balance -= amount;
        console.log(`${owner} ចំណាយ -$${amount} -> សមតុល្យនៅសល់: $${balance}`);
      }
    }
  };
}

const myWallet = createWallet("Pheaktra", 50);
myWallet.deposit(25);
myWallet.pay(18);
```

### មេរៀនទី ៨៧ — ES6 Classes, Inheritance (extends / super) និង Private Fields (#)

ជំនួសឱ្យការប្រើ `function Product(...)` បុរាណ JavaScript សម័យថ្មី និង **Angular/TypeScript** ប្រើ `class`, `constructor`, `extends`, `super()`, និង `#privateField` ដូចភាសា C# និង Python ដែរ!

```javascript
class User {
  #password; // Private field (#) លាក់សម្ងាត់ក្នុង Class

  constructor(username, password) {
    this.username = username;
    this.#password = password;
  }

  checkLogin(inputPass) {
    return this.#password === inputPass;
  }
}

class AdminUser extends User {
  constructor(username, password, branch) {
    super(username, password);
    this.branch = branch;
  }

  getBadge() {
    return `[ADMIN] ${this.username} - សាខា ${this.branch}`;
  }
}

const admin = new AdminUser("pheaktra_dev", "123456", "ភ្នំពេញ");
console.log(admin.getBadge());
console.log("ផ្ទៀងផ្ទាត់លេខសម្ងាត់ 123456:", admin.checkLogin("123456"));
```

## ផ្នែកទី ១១៖ DOM, Async/Await, Fetch REST API & TypeScript

### មេរៀនទី ៨៨ — DOM Manipulation & Event Handling (បញ្ជា HTML ឱ្យរស់រវើក)

**DOM (Document Object Model)** គឺជាស្ពានភ្ជាប់ JavaScript ទៅកាន់ធាតុ HTML នៅលើទំព័រវេបសាយ៖
- `document.querySelector("#btn")` ឬ `document.getElementById("list")` ៖ ចាប់យកធាតុ HTML
- `element.textContent` / `element.innerHTML` / `element.classList.toggle("active")` ៖ កែអក្សរ និងស្ទីល CSS
- `button.addEventListener("click", () => { ... })` ៖ ចាប់ព្រឹត្តិការណ៍ពេលអ្នកប្រើចុចប៊ូតុង!

ខាងក្រោមជាគំរូមុខងារបង្កើត HTML Card ផលិតផលដោយស្វ័យប្រវត្តិ (Template Rendering Pattern)៖

```javascript
// មុខងារបំប្លែងទិន្នន័យ Object ទៅជាកូដ HTML Product Card ស្វ័យប្រវត្តិ
function renderProductCardHTML(p) {
  const finalPrice = (p.price * (1 - p.discount / 100)).toFixed(2);
  return [
    `<div class="product-card" data-id="${p.pro_id}">`,
    `  <h3>${p.proname}</h3>`,
    `  <span class="badge">-${p.discount}%</span>`,
    `  <p class="price">$${finalPrice}</p>`,
    `  <button class="btn-add">បញ្ចូលកន្ត្រក</button>`,
    `</div>`
  ].join("\n");
}

const sampleProduct = { pro_id: 56, proname: "Oreo Frappe", price: 4.20, discount: 10 };
console.log("កូដ HTML ដែលបង្កើតសម្រាប់ដាក់ចូល DOM (container.innerHTML):");
console.log(renderProductCardHTML(sampleProduct));
```

### មេរៀនទី ៨៩ — ការបម្លែង JSON និងរក្សាទុកទិន្នន័យក្នុង Browser (JSON & LocalStorage)

ពេលទាក់ទងជាមួយ API ឬរក្សាទុកកន្ត្រកទំនិញក្នុង `localStorage` របស់ Browser យើងត្រូវចេះបញ្ជា ២ នេះឱ្យស្ទាត់៖
- `JSON.stringify(obj)` ៖ បម្លែង JavaScript Object/Array ទៅជាអត្ថបទ JSON (ដើម្បីផ្ញើទៅ API ឬរក្សាទុកក្នុង `localStorage.setItem("cart", json)`).
- `JSON.parse(jsonString)` ៖ បម្លែងអត្ថបទ JSON ត្រឡប់មកជា JavaScript Object/Array វិញ!

```javascript
const cartItems = [
  { id: 56, name: "Oreo Frappe", qty: 2, price: 4.20 },
  { id: 57, name: "Green Tea", qty: 1, price: 2.50 }
];

// 1. បម្លែង Object ទៅជា JSON String (សម្រាប់ផ្ញើទៅ API ឬ localStorage)
const jsonPayload = JSON.stringify(cartItems);
console.log("JSON String:", jsonPayload);

// 2. បម្លែងពី JSON String មកជា Array ដើមវិញ
const restoredCart = JSON.parse(jsonPayload);
console.log("ទាញមកវិញធាតុទី 1:", restoredCart[0].name, "ចំនួន:", restoredCart[0].qty);
```

### មេរៀនទី ៩០ — យល់ច្បាស់ពី Promises (resolve, reject, .then, .catch)

ការហៅទិន្នន័យពី Server តាមអ៊ីនធឺណិតត្រូវការពេលរង់ចាំ (ឧ. `200ms–1000ms`)។ **Promise** គឺជា «ការសន្យា» របស់ JavaScript ដែលមាន ៣ ស្ថានភាព៖
1. `Pending` ៖ កំពុងរង់ចាំ Server ឆ្លើយតប
2. `Fulfilled (resolve)` ៖ ជោគជ័យ ទទួលបានទិន្នន័យ (`.then(...)`)
3. `Rejected (reject)` ៖ បរាជ័យ ដាច់អ៊ីនធឺណិត ឬ Error (`.catch(...)`)

```javascript
function fakeFetchCategories(serverOnline) {
  return new Promise((resolve, reject) => {
    setTimeout(() => {
      if (serverOnline) {
        resolve(["Coffee", "Frappe", "Bakery"]);
      } else {
        reject(new Error("500 Server Error: មិនអាចភ្ជាប់ទៅ Server បានទេ!"));
      }
    }, 60);
  });
}

console.log("កំពុងទាញទិន្នន័យពី Server...");
fakeFetchCategories(true)
  .then((categories) => console.log("ជោគជ័យ! បញ្ជី Category:", categories))
  .catch((err) => console.log("បរាជ័យ:", err.message));
```

### មេរៀនទី ៩១ — Async / Await & Try-Catch (សរសេរកូដរង់ចាំ API យ៉ាងស្អាតទំនើប)

`async / await` គឺជារបៀបសរសេរ Promise សម័យថ្មីដែលងាយអានបំផុត៖
- ដាក់ពាក្យ `async` នៅពីមុខ Function
- ដាក់ពាក្យ `await` នៅពីមុខការងារដែលត្រូវរង់ចាំ ហើយស្រោបក្នុង `try { ... } catch (err) { ... }` ដើម្បីចាប់ Error ដោយសុវត្ថិភាព!

```javascript
function queryOrderFromDB(orderId) {
  return new Promise((resolve, reject) => {
    setTimeout(() => {
      if (orderId === 101) resolve({ id: 101, customer: "Pheaktra", total: 12.60 });
      else reject(new Error("រកមិនឃើញវិក្កយបត្រលេខ " + orderId));
    }, 50);
  });
}

async function loadOrderDetails(id) {
  try {
    const order = await queryOrderFromDB(id);
    console.log(`វិក្កយបត្រ #${order.id} | អតិថិជន: ${order.customer} | សរុប: $${order.total}`);
  } catch (err) {
    console.log("ចាប់បានកំហុស:", err.message);
  }
}

loadOrderDetails(101);
loadOrderDetails(999);
```

### មេរៀនទី ៩២ — ការហៅ REST API ពិតប្រាកដដោយ fetch() (GET & POST JSON ដូច Postman)

នៅពេលធ្វើការងារ Frontend ពិតប្រាកដ គេប្រើ `fetch(url, options)` ដើម្បីភ្ជាប់ទៅកាន់ Backend API (ដូចអ្វីដែលអ្នកតេស្តក្នុង **Postman**)៖
- **`GET` Request៖** ទាញយកបញ្ជីទិន្នន័យ (`await fetch(url)` -> `await res.json()`)
- **`POST` Request៖** បញ្ជូនទិន្នន័យថ្មីទៅរក្សាទុកក្នុង Database ដោយកំណត់ `method: "POST"`, `headers: { "Content-Type": "application/json" }`, និង `body: JSON.stringify(payload)`!

```javascript
// គំរូស្តង់ដារនៃការសរសេរ API Client (GET & POST JSON)
async function createCategoryRequest(payload, mockFetch) {
  const response = await mockFetch("https://mouyriel.com/api/category", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(payload)
  });

  if (!response.ok) {
    throw new Error(`HTTP Error ${response.status}`);
  }
  return await response.json();
}

// សាកល្បងដំណើរការ POST Payload ដូចក្នុង Postman របស់អ្នក
const mockServer = async (url, opts) => ({
  ok: true,
  status: 201,
  json: async () => ({ status: 201, message: "Created!", saved: JSON.parse(opts.body) })
});

createCategoryRequest(
  { catename: "Coffee", cateremark: "កាហ្វេ", catecode: "Pheaktra", Userid: 1 },
  mockServer
).then((res) => console.log("API Response:", res));
```

### មេរៀនទី ៩៣ — ស្ថាបត្យកម្មបំបែកឯកសារកូដ ES Modules (export & import)

ក្នុងគម្រោងការងារពិត គេមិនដាក់កូដរាប់ពាន់បន្ទាត់ក្នុងឯកសារតែមួយទេ! គេប្រើ **ES Modules** បំបែកតាមតួនាទី៖
- ឯកសារ `mathUtils.js` ឬ `category.service.ts` ប្រើពាក្យ **`export`** ដើម្បីបញ្ចេញ Function/Class ឱ្យគេប្រើ។
- ឯកសារ `app.js` ឬ `pos.ts` ប្រើពាក្យ **`import { CategoryService } from './category-service';`** ដើម្បីទាញយកមកប្រើ!

```javascript
// ក្នុងគម្រោងពិត៖
// [ឯកសារ currency.js]  -> export const formatUSD = (n) => `$${n.toFixed(2)}`;
// [ឯកសារ pos.js]       -> import { formatUSD } from './currency.js';

// សាកល្បង Module Pattern ក្នុង Sandbox:
const CurrencyModule = (() => {
  const KHR_RATE = 4050;
  const formatUSD = (n) => `$${n.toFixed(2)}`;
  const toKHR = (usd) => `${(usd * KHR_RATE).toLocaleString("en-US")} ៛`;
  return { formatUSD, toKHR }; // Export មុខងារចេញក្រៅ
})();

const price = 4.20;
console.log("តម្លៃជាដុល្លារ:", CurrencyModule.formatUSD(price));
console.log("តម្លៃជាលុយរៀល:", CurrencyModule.toKHR(price));
```

### មេរៀនទី ៩៤ — ស្ពានភ្ជាប់ទៅ TypeScript & Angular Service (@Injectable & Observable)

ពេលអ្នករៀន **Angular** នៅសាលា អ្នកកំពុងសរសេរ **TypeScript** (គឺជា JavaScript ដែលបន្ថែមប្រភេទទិន្នន័យ `interface`, `: string`, `: number` ដូច C# ដើម្បីចាប់កំហុសមុនពេល Run!)៖

| ចំណុចក្នុង Angular `pos.ts` | អត្ថន័យពិតពីក្រោយវា |
| :--- | :--- |
| `@Injectable({ providedIn: 'root' })` | កំណត់ថា Class នេះជា **Service** (មិនមែន `@Service()` ទេ!) |
| `constructor(private cateService: CategoryService)` | **Dependency Injection** — Angular បង្កើត Service បោះចូលឱ្យស្វ័យប្រវត្តិ |
| `this.http.get(url).subscribe({ next, error })` | **RxJS Observable** — ដូច Promise `.then()/.catch()` តែអាចទទួលទិន្នន័យបន្តបន្ទាប់បាន! |

```javascript
// ត្រាប់តាមដំណើរការពិតនៃ Angular Observable .subscribe({ next, error }) ក្នុង JS
class MiniObservable {
  constructor(producer) { this.producer = producer; }
  subscribe(handlers) {
    try {
      this.producer((data) => handlers.next && handlers.next(data));
    } catch (err) {
      if (handlers.error) handlers.error(err);
    }
  }
}

class CategoryService {
  GetApiCategory() {
    return new MiniObservable((emit) => {
      emit({ success: true, data: [{ id: 1, catename: "Coffee" }, { id: 2, catename: "Frappe" }] });
    });
  }
}

// ដំណើរការដូចក្នុង ngOnInit() នៃ pos.ts របស់អ្នក 100%!
const service = new CategoryService();
service.GetApiCategory().subscribe({
  next: (data) => {
    const lsCategory = Array.isArray(data) ? data : (data.data ?? []);
    console.log("lsCategory ទទួលបាន:", lsCategory);
  },
  error: (err) => console.error("API Error:", err)
});
```

### មេរៀនទី ៩៥ — ⭐ Advanced JS Capstone៖ ប្រព័ន្ធ POS Cart Engine (Async Service + Filter + Map + Reduce)

បញ្ចូលបច្ចេកទេស **JavaScript កម្រិតខ្ពស់ទាំងអស់** ក្នុងប្រព័ន្ធ POS តែមួយ៖ `ES6 Class`, `Async/Await API`, `Destructuring`, `Spread (...)`, `.filter()`, `.map()`, `.reduce()`, និងការគណនាវិក្កយបត្រជា USD & ប្រាក់រៀល!

```javascript
class PosEngine {
  #cart = [];

  addItem(product, qty = 1) {
    const existing = this.#cart.find((x) => x.pro_id === product.pro_id);
    if (existing) {
      this.#cart = this.#cart.map((x) =>
        x.pro_id === product.pro_id ? { ...x, qty: x.qty + qty } : x
      );
    } else {
      this.#cart = [...this.#cart, { ...product, qty }];
    }
  }

  checkout() {
    console.log("========= វិក្កយបត្រ ADVANCED JS POS =========");
    const lines = this.#cart.map(({ proname, price, discount = 0, qty }) => {
      const unitNet = price * (1 - discount / 100);
      const lineTotal = unitNet * qty;
      return { label: `${proname} x${qty} (-${discount}%)`, lineTotal };
    });

    lines.forEach((l) => console.log(`${l.label.padEnd(28)} $${l.lineTotal.toFixed(2)}`));

    const totalUSD = lines.reduce((sum, l) => sum + l.lineTotal, 0);
    const totalKHR = Math.round((totalUSD * 4050) / 100) * 100;
    console.log("--------------------------------------------");
    console.log(`សរុបជាដុល្លារ : $${totalUSD.toFixed(2)}`);
    console.log(`សរុបជារៀល   : ${totalKHR.toLocaleString("en-US")} ៛`);
  }
}

async function runPosDemo() {
  const apiProducts = await Promise.resolve([
    { pro_id: 56, proname: "Oreo Frappe", price: 4.20, discount: 10 },
    { pro_id: 57, proname: "Iced Latte", price: 2.50, discount: 0 }
  ]);

  const pos = new PosEngine();
  pos.addItem(apiProducts[0], 2);
  pos.addItem(apiProducts[1], 1);
  pos.checkout();
}

runPosDemo();
```
