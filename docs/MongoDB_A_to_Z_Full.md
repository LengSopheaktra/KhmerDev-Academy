# មេរៀន MongoDB Full Course A–Z + Advanced Aggregation/Drivers ជាភាសាខ្មែរងាយយល់ (២៨ មេរៀនពេញ)
> បកប្រែ និងពន្យល់លម្អិតពីវីដេអូ **Bro Code — Learn MongoDB in 1 hour** (`https://www.youtube.com/watch?v=c2M-rlkkT5o`) + **MongoDB Advanced Production**

---

## ផ្នែកទី ១៖ ស្គាល់ MongoDB, ការដំឡើង & MongoShell (Setup & Basics)

### មេរៀនទី ១ — ស្គាល់ MongoDB និងភាពខុសគ្នាពី SQL Database (MongoDB Tutorial for Beginners)

**MongoDB** គឺជាប្រព័ន្ធ **NoSQL Document Database** ដ៏ពេញនិយមបំផុតក្នុងពិភពលោក។ ជំនួសឱ្យការរក្សាទុកទិន្នន័យជាតារាងជួរដេក និងជួរឈរ (Tables & Rows) ដូច SQL Server / PostgreSQL — **MongoDB រក្សាទុកទិន្នន័យជាឯកសារ BSON (Binary JSON) ស្រដៀងនឹង JavaScript Objects បេះបិទ!**

| ពាក្យក្នុង SQL (PostgreSQL / SQL Server) | ពាក្យក្នុង MongoDB (NoSQL) | ការពន្យល់ងាយយល់ជាភាសាខ្មែរ |
| :--- | :--- | :--- |
| **Database** | **Database** | ឃ្លាំងធំផ្ទុកទិន្នន័យរបស់គម្រោងទាំងមូល (ឧ. `school` ឬ `vy_pos`) |
| **Table (តារាង)** | **Collection** | បណ្តុំឯកសារប្រភេទដូចគ្នា (ឧ. `students`, `products`, `categories`) |
| **Row / Record (ជួរដេក)** | **Document (BSON/JSON)** | ទិន្នន័យ ១ ដុំក្នុង `{ ... }` (ឧ. ព័ត៌មានសិស្ស ១ នាក់) |
| **Column (ជួរឈរ)** | **Field (`key: value`)** | ចំណុចទិន្នន័យនីមួយៗ ដូចជា `name: "Spongebob"`, `gpa: 3.2` |
| **Primary Key (`id`)** | **`_id: ObjectId("...")`** | លេខសម្គាល់មិនស្ទួនគ្នា បង្កើតឱ្យដោយស្វ័យប្រវត្តិគ្រប់ Document! |

```mermaid
flowchart LR
  A["Database (school)"] --> B["Collection (students)"] --> C["Document 1: {name: 'Spongebob'}"] --> D["Document 2: {name: 'Patrick'}"]
```

```javascript
// គំរូទិន្នន័យ Document 1 ដុំក្នុង MongoDB (ដូច JSON / JS Object បេះបិទ!)
db.students.insertOne({
  name: "Sopheaktra",
  age: 21,
  major: "Full-Stack Web Development",
  skills: ["JavaScript", "C#", "Python", "MongoDB"]
})

db.students.find({ name: "Sopheaktra" })
```

**លទ្ធផល Output (mongosh):**
```json
{
  "acknowledged": true,
  "insertedId": "ObjectId(\"6771a206f9a10c4b\")"
}

[
  {
    "_id": "ObjectId(\"6771a206f9a10c4b\")",
    "name": "Sopheaktra",
    "age": 21,
    "major": "Full-Stack Web Development",
    "skills": [
      "JavaScript",
      "C#",
      "Python",
      "MongoDB"
    ]
  }
]
```

### មេរៀនទី ២ — របៀបដំឡើង MongoDB Community Server និង Compass (MongoDB Installation)

ពេលដំឡើង MongoDB លើកុំព្យូទ័រ Windows មានកម្មវិធីសំខាន់ ២ ដែលមកជាមួយគ្នា៖
1. **MongoDB Community Server (`mongod.exe`)** ៖ ម៉ាស៊ីន Database Server ដែលរត់ពីក្រោយក្នុង Windows Services នៅលើអាសយដ្ឋាន `mongodb://127.0.0.1:27017` (Port ស្តង់ដាររបស់ MongoDB គឺ **`27017`**)។
2. **MongoDB Compass** (ដែលមានលើ Desktop របស់អ្នកស្រាប់!) ៖ កម្មវិធីផ្ទាំងរូបភាព GUI សម្រាប់មើល Collections, បញ្ចូល/កែ Documents, និងតេស្ត Query ដោយមិនបាច់វាយ Command ខ្មៅៗ។

> [!TIP] គន្លឹះពេលចុច Next ដំឡើងលើ Windows
> - ជ្រើសរើស **Complete** Setup
> - ធីកយក **Install MongoDB as a Service** (ដើម្បីឱ្យវាដំណើរការស្វ័យប្រវត្តិពេលបើកម៉ាស៊ីន)
> - ធីកយក **Install MongoDB Compass**។

```javascript
// ពិនិត្យស្ថានភាពការតភ្ជាប់ Server Localhost Port 27017
show dbs
```

**លទ្ធផល Output (mongosh):**
```json
admin          72.0 KiB
school         72.0 KiB
vy_pos         72.0 KiB
```

### មេរៀនទី ៣ — ការដំឡើងកម្មវិធីវាយបញ្ជា MongoShell (mongosh Installation)

**MongoShell (`mongosh`)** គឺជាឧបករណ៍ Command-Line (CLI) សម្រាប់សរសេរកូដបញ្ជាទៅកាន់ MongoDB Server ដោយផ្ទាល់ (ប្រើ Syntax ដូច JavaScript!)៖
1. ចូលទៅវេបសាយផ្លូវការ `mongodb.com/try/download/shell` ទាញយកកញ្ចប់ `.zip` ឬ `.msi` សម្រាប់ Windows (x64)។
2. ពន្លា (Extract) ថត `mongosh` យកទៅទុកក្នុង `C:\Program Files\mongosh\` (ខាងក្នុងមានថត `bin\mongosh.exe`)។

```javascript
// នៅក្នុង mongosh យើងអាចប្រើ JavaScript ធម្មតាបានផងដែរ!
db.version()
```

**លទ្ធផល Output (mongosh):**
```json
8.0.4 (mongosh interactive engine)
```

### មេរៀនទី ៤ — ការកំណត់ Environment Variable PATH លើ Windows

ដើម្បីអាចវាយពាក្យ `mongosh` នៅក្នុង CMD, PowerShell, ឬ VS Code Terminal ពីគ្រប់ទីកន្លែងដោយមិនលោត Error `'mongosh' is not recognized`៖
1. ចម្លងទីតាំងថត `bin` (ឧ. `C:\Program Files\mongosh\bin`)
2. ចុច Search លើ Windows វាយពាក្យ **`Edit the system environment variables`** ➔ ចុច **Environment Variables...**
3. ក្នុងប្រអប់ **System variables** ចុចលើ **`Path`** ➔ **Edit** ➔ **New** ➔ បិទភ្ជាប់ (Paste) ទីតាំងនោះចូល រួចចុច **OK** ទាំងអស់!

```javascript
// ក្រោយដាក់ PATH រួច បើក Terminal វាយ mongosh នឹងភ្ជាប់ចូលភ្លាម៖
db.getName()
```

**លទ្ធផល Output (mongosh):**
```json
school
```

### មេរៀនទី ៥ — របៀបប្រើប្រាស់ MongoShell មូលដ្ឋាន (How to use mongosh)

ពាក្យបញ្ជាមូលដ្ឋានបំផុតពេលបើក `mongosh` ដំបូង៖
- វាយ `mongosh` ក្នុង CMD/PowerShell រួចចុច `Enter` ដើម្បីភ្ជាប់ទៅ `127.0.0.1:27017`
- វាយ `cls` (ឬចុច `Ctrl + L`) ៖ សម្អាតអេក្រង់ឱ្យស្អាត
- វាយ `db` ៖ មើលឈ្មោះ Database ដែលកំពុងឈរលើបច្ចុប្បន្ន (លំនាំដើមគឺ `test`)
- វាយ `exit` (ឬចុច `Ctrl + C` ពីរដង) ៖ ចាកចេញពី `mongosh`។

```javascript
show dbs
use school
db.getName()
```

**លទ្ធផល Output (mongosh):**
```json
admin          72.0 KiB
school         72.0 KiB
vy_pos         72.0 KiB

switched to db school

school
```

### មេរៀនទី ៦ — ការប្រើប្រាស់ mongosh នៅក្នុងកម្មវិធី VS Code (VS Code w/ mongosh)

Bro Code ណែនាំឱ្យប្រើ `mongosh` នៅក្នុង **VS Code Terminal** ព្រោះស្រួលសរសេរកូដច្រើនបន្ទាត់ និងអានលទ្ធផលពណ៌ច្បាស់ស្អាត៖
1. បើក **VS Code** ➔ ចុចម៉ឺនុយខាងលើ **Terminal ➔ New Terminal** (ឬចុច `` Ctrl + ` ``)
2. វាយពាក្យ `mongosh` រួចចុច `Enter`
3. **គន្លឹះសរសេរច្រើនបន្ទាត់ក្នុង `mongosh`៖** ចុច **`Shift + Enter`** ដើម្បីចុះបន្ទាត់ថ្មីដោយមិនទាន់ Run ភ្លាម ហើយពេលសរសេរចប់ទើបចុច `Enter`!

```javascript
use school
db.students.find()
```

**លទ្ធផល Output (mongosh):**
```json
switched to db school

[
  {
    "_id": "ObjectId(\"6771a201f9a10c4b\")",
    "name": "Spongebob",
    "age": 30,
    "gpa": 3.2,
    "fullTime": true
  },
  {
    "_id": "ObjectId(\"6771a202f9a10c4b\")",
    "name": "Patrick",
    "age": 38,
    "gpa": 1.5,
    "fullTime": false
  },
  {
    "_id": "ObjectId(\"6771a203f9a10c4b\")",
    "name": "Sandy",
    "age": 27,
    "gpa": 4,
    "fullTime": true
  },
  {
    "_id": "ObjectId(\"6771a204f9a10c4b\")",
    "name": "Gary",
    "age": 18,
    "gpa": 2.5,
    "fullTime": false
  }
]
```

---

## ផ្នែកទី ២៖ ការគ្រប់គ្រង Databases, Insert, Find, Update & Delete (CRUD)

### មេរៀនទី ៧ — ការបង្កើត ប្តូរ និងលុប Database (Databases)

ពាក្យបញ្ជាទាំង ៤ សម្រាប់គ្រប់គ្រង Database ក្នុង MongoDB៖
- `show dbs` ៖ បង្ហាញបញ្ជី Databases ទាំងអស់ដែលមានទិន្នន័យ
- `use school` ៖ ប្តូរទៅកាន់ Database `school` (**ពិសេស៖** បើ `school` មិនទាន់មានទេ MongoDB នឹងបង្កើតវាឱ្យដោយស្វ័យប្រវត្តិភ្លាម!)
- `db.createCollection("students")` ៖ បង្កើត Collection ដំបូងដើម្បីឱ្យ `school` បង្ហាញក្នុង `show dbs`
- `db.dropDatabase()` ៖ លុប Database ដែលកំពុងឈរលើនោះចោលទាំងស្រុង។

> [!NOTE] ហេតុអ្វីវាយ `use school` ហើយវាយ `show dbs` មិនទាន់ឃើញ `school`?
> ព្រោះ MongoDB បង្ហាញតែ Database ណាដែលមានយ៉ាងហោចណាស់ **១ Collection** នៅខាងក្នុងប៉ុណ្ណោះ!

```javascript
use tempTestDb
db.createCollection("demo")
show dbs
db.dropDatabase()
```

**លទ្ធផល Output (mongosh):**
```json
switched to db tempTestDb

{
  "ok": 1,
  "collection": "demo",
  "options": {}
}

admin          72.0 KiB
school         72.0 KiB
vy_pos         72.0 KiB
tempTestDb     72.0 KiB

{
  "ok": 1,
  "dropped": "tempTestDb"
}
```

### មេរៀនទី ៨ — ការបញ្ចូលទិន្នន័យ insertOne() និង insertMany() (Insert Documents)

ដើម្បីបញ្ចូលទិន្នន័យថ្មី (Create) ទៅក្នុង Collection `students` យើងប្រើ ២ មុខងារ៖
1. **`db.students.insertOne({ ... })`** ៖ បញ្ចូល Document **១** (បោះ Object `{ }` ចូល)
2. **`db.students.insertMany([ {...}, {...} ])`** ៖ បញ្ចូល Documents **ច្រើនក្នុងពេលតែមួយ** (បោះ Array `[ ]` នៃ Objects ចូល)។

រាល់ពេលបញ្ចូលជោគជ័យ MongoDB នឹងបង្កើត `_id: ObjectId("...")` មិនស្ទួនគ្នាឱ្យដោយស្វ័យប្រវត្តិ!

```javascript
use school
db.students.insertOne({ name: "Spongebob", age: 30, gpa: 3.2 })

db.students.insertMany([
  { name: "Patrick", age: 38, gpa: 1.5 },
  { name: "Sandy", age: 27, gpa: 4.0 },
  { name: "Gary", age: 18, gpa: 2.5 }
])

db.students.find()
```

**លទ្ធផល Output (mongosh):**
```json
switched to db school

{
  "acknowledged": true,
  "insertedId": "ObjectId(\"6771a206f9a10c4b\")"
}

{
  "acknowledged": true,
  "insertedIds": {
    "0": "ObjectId(\"6771a207f9a10c4b\")",
    "1": "ObjectId(\"6771a208f9a10c4b\")",
    "2": "ObjectId(\"6771a209f9a10c4b\")"
  }
}

[
  {
    "_id": "ObjectId(\"6771a206f9a10c4b\")",
    "name": "Spongebob",
    "age": 30,
    "gpa": 3.2
  },
  {
    "_id": "ObjectId(\"6771a207f9a10c4b\")",
    "name": "Patrick",
    "age": 38,
    "gpa": 1.5
  },
  {
    "_id": "ObjectId(\"6771a208f9a10c4b\")",
    "name": "Sandy",
    "age": 27,
    "gpa": 4
  },
  {
    "_id": "ObjectId(\"6771a209f9a10c4b\")",
    "name": "Gary",
    "age": 18,
    "gpa": 2.5
  }
]
```

### មេរៀនទី ៩ — ប្រភេទទិន្នន័យទាំងអស់ក្នុង MongoDB BSON (Data Types)

ភាពបត់បែនដ៏អស្ចារ្យរបស់ MongoDB គឺ Document តែមួយអាចផ្ទុកគ្រប់ប្រភេទទិន្នន័យ រួមទាំង **Array** និង **Object ក្នុង Object (Nested Document)** ដោយមិនបាច់បំបែកតារាងច្រើនដូច SQL៖
- **String:** `"Larry"` | **Integer:** `32` | **Double:** `2.8` | **Boolean:** `true` / `false`
- **Date:** `new Date()` (កាលបរិច្ឆេទបច្ចុប្បន្ន) ឬ `new Date("2026-12-29T00:00:00Z")`
- **Null:** `null`
- **Array:** `["biology", "chemistry", "calculus"]`
- **Nested Document:** `address: { street: "123 Fake St.", city: "Bikini Bottom", zip: 12345 }`

```javascript
db.students.insertOne({
  name: "Larry",
  age: 32,
  gpa: 2.8,
  fullTime: false,
  registerDate: new Date("2026-12-29T08:00:00Z"),
  graduationDate: null,
  courses: ["Biology", "Chemistry", "Calculus"],
  address: {
    street: "123 Fake St.",
    city: "Bikini Bottom",
    zip: 12345
  }
})

db.students.find({ name: "Larry" })
```

**លទ្ធផល Output (mongosh):**
```json
{
  "acknowledged": true,
  "insertedId": "ObjectId(\"6771a206f9a10c4b\")"
}

[
  {
    "_id": "ObjectId(\"6771a206f9a10c4b\")",
    "name": "Larry",
    "age": 32,
    "gpa": 2.8,
    "fullTime": false,
    "registerDate": "2026-12-29T08:00:00.000Z",
    "graduationDate": null,
    "courses": [
      "Biology",
      "Chemistry",
      "Calculus"
    ],
    "address": {
      "street": "123 Fake St.",
      "city": "Bikini Bottom",
      "zip": 12345
    }
  }
]
```

### មេរៀនទី ១០ — ការតម្រៀបលំដាប់ .sort() និងកំណត់ចំនួន .limit() (Sorting and Limiting)

ពេលទាញទិន្នន័យដោយ `.find()` យើងអាចតភ្ជាប់ (Chain) `.sort()` និង `.limit()` ដើម្បីរៀបចំលទ្ធផល៖
- **`.sort({ name: 1 })`** ៖ លេខ **`1`** មានន័យថាតម្រៀបពី **តូចទៅធំ / A ទៅ Z (Ascending)**
- **`.sort({ gpa: -1 })`** ៖ លេខ **`-1`** មានន័យថាតម្រៀបពី **ធំទៅតូច / Z ទៅ A (Descending)**
- **`.limit(3)`** ៖ កាត់យកត្រឹមតែ `3` Documents ដំបូងប៉ុណ្ណោះ!
- **ក្បាច់ពេញនិយម៖** `db.students.find().sort({ gpa: -1 }).limit(1)` ➔ រកសិស្សពូកែលេខ ១ ដែលមាន GPA ខ្ពស់ជាងគេបំផុត!

```javascript
// 1. តម្រៀបឈ្មោះតាមលំដាប់អក្ខរក្រម A -> Z (1)
db.students.find().sort({ name: 1 })

// 2. រកសិស្ស Top 2 ដែលមាន GPA ខ្ពស់ជាងគេបំផុត (-1)
db.students.find().sort({ gpa: -1 }).limit(2)
```

**លទ្ធផល Output (mongosh):**
```json
[
  {
    "_id": "ObjectId(\"6771a204f9a10c4b\")",
    "name": "Gary",
    "age": 18,
    "gpa": 2.5,
    "fullTime": false
  },
  {
    "_id": "ObjectId(\"6771a202f9a10c4b\")",
    "name": "Patrick",
    "age": 38,
    "gpa": 1.5,
    "fullTime": false
  },
  {
    "_id": "ObjectId(\"6771a203f9a10c4b\")",
    "name": "Sandy",
    "age": 27,
    "gpa": 4,
    "fullTime": true
  },
  {
    "_id": "ObjectId(\"6771a201f9a10c4b\")",
    "name": "Spongebob",
    "age": 30,
    "gpa": 3.2,
    "fullTime": true
  }
]

[
  {
    "_id": "ObjectId(\"6771a203f9a10c4b\")",
    "name": "Sandy",
    "age": 27,
    "gpa": 4,
    "fullTime": true
  },
  {
    "_id": "ObjectId(\"6771a201f9a10c4b\")",
    "name": "Spongebob",
    "age": 30,
    "gpa": 3.2,
    "fullTime": true
  }
]
```

### មេរៀនទី ១១ — ការស្វែងរកទិន្នន័យ និងជ្រើសរើសជួរឈរបង្ហាញ (.find Query & Projection)

មុខងារ `.find()` ទទួល Parameters ចំនួន **២** គឺ៖ `db.students.find( {លក្ខខណ្ឌស្វែងរក}, {Projection ជ្រើសរើស Field} )`
1. **Query Parameter (ទី ១)៖** ដូច `WHERE` ក្នុង SQL ឧ. `{ gpa: 4.0 }` ឬ `{ fullTime: false }` (បើដាក់ `{}` ទទេ គឺយកទាំងអស់!)។
2. **Projection Parameter (ទី ២)៖** ដូច `SELECT name, gpa` ក្នុង SQL ឧ. `{ _id: false, name: true, gpa: true }` — កំណត់ឱ្យបង្ហាញតែ `name` និង `gpa` ហើយលាក់ `_id` កុំឱ្យរញ៉េរញ៉ៃភ្នែក!

```javascript
// 1. ស្វែងរកសិស្សដែលមាន GPA ស្មើ 4.0
db.students.find({ gpa: 4.0 })

// 2. បង្ហាញគ្រប់សិស្ស តែយកតែឈ្មោះ (name) និងពិន្ទុ (gpa) ដោយលាក់ _id ចេញ!
db.students.find({}, { _id: false, name: true, gpa: true })
```

**លទ្ធផល Output (mongosh):**
```json
[
  {
    "_id": "ObjectId(\"6771a203f9a10c4b\")",
    "name": "Sandy",
    "age": 27,
    "gpa": 4,
    "fullTime": true
  }
]

[
  {
    "name": "Spongebob",
    "gpa": 3.2
  },
  {
    "name": "Patrick",
    "gpa": 1.5
  },
  {
    "name": "Sandy",
    "gpa": 4
  },
  {
    "name": "Gary",
    "gpa": 2.5
  }
]
```

### មេរៀនទី ១២ — ការកែប្រែទិន្នន័យ updateOne(), updateMany(), $set និង $unset (Update)

សម្រាប់ការកែប្រែទិន្នន័យ (Update) ក្នុង MongoDB ត្រូវមាន ២ ផ្នែកគឺ `( {លក្ខខណ្ឌរក}, {ការកែប្រែ} )`៖
- **`db.students.updateOne(filter, update)`** ៖ កែតែ Document **ដំបូង ១ គត់** ដែលរកឃើញ។
- **`db.students.updateMany(filter, update)`** ៖ កែ **គ្រប់ Documents ទាំងអស់** ដែលត្រូវលក្ខខណ្ឌ។
- **`$set: { fullTime: true }`** ៖ កែតម្លៃ Field ចាស់ ឬបង្កើត Field ថ្មីបើមិនទាន់មាន។
- **`$unset: { fullTime: "" }`** ៖ **លុប Field នោះចេញពី Document តែម្តង!**

```javascript
// 1. កែសិស្សឈ្មោះ Spongebob ឱ្យក្លាយជាសិស្សពេញម៉ោង (fullTime: true)
db.students.updateOne({ name: "Spongebob" }, { $set: { fullTime: true } })

// 2. រាល់សិស្សណាដែលមិនទាន់មាន Field fullTime ($exists: false) ឱ្យដាក់ fullTime: false ទាំងអស់!
db.students.updateMany({ fullTime: { $exists: false } }, { $set: { fullTime: false } })

db.students.find({}, { _id: false, name: true, fullTime: true })
```

**លទ្ធផល Output (mongosh):**
```json
{
  "acknowledged": true,
  "matchedCount": 1,
  "modifiedCount": 1
}

{
  "acknowledged": true,
  "matchedCount": 0,
  "modifiedCount": 0
}

[
  {
    "name": "Spongebob",
    "fullTime": true
  },
  {
    "name": "Patrick",
    "fullTime": false
  },
  {
    "name": "Sandy",
    "fullTime": true
  },
  {
    "name": "Gary",
    "fullTime": false
  }
]
```

### មេរៀនទី ១៣ — ការលុបទិន្នន័យ deleteOne() និង deleteMany() (Delete Documents)

ការលុបឯកសារចេញពី Collection៖
- **`db.students.deleteOne({ name: "Larry" })`** ៖ លុបសិស្សឈ្មោះ `"Larry"` តែ ១ នាក់។
- **`db.students.deleteMany({ fullTime: false })`** ៖ លុបសិស្សទាំងអស់ដែល `fullTime` ជា `false`។

> [!CAUTION] ប្រុងប្រយ័ត្នបំផុត!
> បើអ្នកច្រឡំសរសេរ `db.students.deleteMany({})` (វង់ក្រចកទទេគ្មានលក្ខខណ្ឌ) វានឹង **លុបទិន្នន័យទាំងអស់ក្នុង Collection នោះគ្មានសល់!**

```javascript
// បញ្ចូលសិស្សសាកល្បងម្នាក់ រួចលុបចេញវិញដោយ deleteOne
db.students.insertOne({ name: "Plankton", age: 40, gpa: 1.2, fullTime: false })
db.students.deleteOne({ name: "Plankton" })

// ឆែកមើលបញ្ជីសិស្សដែលនៅសល់
db.students.find({}, { _id: false, name: true, gpa: true })
```

**លទ្ធផល Output (mongosh):**
```json
{
  "acknowledged": true,
  "insertedId": "ObjectId(\"6771a206f9a10c4b\")"
}

{
  "acknowledged": true,
  "deletedCount": 1
}

[
  {
    "name": "Spongebob",
    "gpa": 3.2
  },
  {
    "name": "Patrick",
    "gpa": 1.5
  },
  {
    "name": "Sandy",
    "gpa": 4
  },
  {
    "name": "Gary",
    "gpa": 2.5
  }
]
```

---

## ផ្នែកទី ៣៖ Operators កម្រិតមធ្យម, Indexes & Collections

### មេរៀនទី ១៤ — សញ្ញាប្រៀបធៀបក្នុង MongoDB ($gt, $gte, $lt, $lte, $ne, $in, $nin)

ក្នុង MongoDB រាល់សញ្ញាប្រៀបធៀបពិសេសសុទ្ធតែផ្តើមដោយសញ្ញាដុល្លារ **`$`**៖

| Operator | អត្ថន័យជាភាសាខ្មែរ | ឧទាហរណ៍កូដ MongoDB |
| :--- | :--- | :--- |
| `$ne` | **មិនស្មើ** (`!=`) | `{ name: { $ne: "Spongebob" } }` |
| `$lt` / `$lte` | **តូចជាង** (`<`) / **តូចជាងឬស្មើ** (`<=`) | `{ age: { $lte: 27 } }` |
| `$gt` / `$gte` | **ធំជាង** (`>`) / **ធំជាងឬស្មើ** (`>=`) | `{ gpa: { $gte: 3.0, $lte: 4.0 } }` |
| `$in` | **ស្ថិតក្នុងបញ្ជីណាមួយ** | `{ name: { $in: ["Spongebob", "Sandy"] } }` |
| `$nin` | **មិនស្ថិតក្នុងបញ្ជី** | `{ name: { $nin: ["Patrick", "Gary"] } }` |

```javascript
// 1. រកសិស្សដែលមាន GPA ចន្លោះពី 3.0 ដល់ 4.0
db.students.find({ gpa: { $gte: 3.0, $lte: 4.0 } }, { _id: false, name: true, gpa: true })

// 2. រកសិស្សដែលមានឈ្មោះក្នុងបញ្ជី $in
db.students.find({ name: { $in: ["Spongebob", "Sandy"] } }, { _id: false, name: true, age: true })
```

**លទ្ធផល Output (mongosh):**
```json
[
  {
    "name": "Spongebob",
    "gpa": 3.2
  },
  {
    "name": "Sandy",
    "gpa": 4
  }
]

[
  {
    "name": "Spongebob",
    "age": 30
  },
  {
    "name": "Sandy",
    "age": 27
  }
]
```

### មេរៀនទី ១៥ — សញ្ញាតក្កវិទ្យាភ្ជាប់លក្ខខណ្ឌ ($and, $or, $nor, $not)

ភ្ជាប់លក្ខខណ្ឌច្រើនបញ្ចូលគ្នាដោយប្រើ Array `[ {...}, {...} ]`៖
- **`$and`** ៖ ត្រូវពិតគ្រប់លក្ខខណ្ឌទាំងអស់
- **`$or`** ៖ ពិតតែលក្ខខណ្ឌណាមួយក៏យកដែរ
- **`$nor`** ៖ មិនត្រូវគ្រប់លក្ខខណ្ឌទាំងអស់ (ផ្ទុយពី `$or`)
- **`$not`** ៖ ត្រឡប់លក្ខខណ្ឌ (ពិសេស៖ `{ age: { $not: { $gte: 30 } } }` នឹងចាប់យកទាំងអ្នកអាយុតូចជាង `30` **និងអ្នកដែលមាន `age: null`** ទៀតផង!)

```javascript
// 1. $and: សិស្សអាយុ <= 30 និងមាន GPA >= 3.0
db.students.find({
  $and: [
    { age: { $lte: 30 } },
    { gpa: { $gte: 3.0 } }
  ]
}, { _id: false, name: true, age: true, gpa: true })

// 2. $or: សិស្សដែលរៀនពេញម៉ោង ឬ មានអាយុ <= 20
db.students.find({
  $or: [{ fullTime: true }, { age: { $lte: 20 } }]
}, { _id: false, name: true, age: true, fullTime: true })
```

**លទ្ធផល Output (mongosh):**
```json
[
  {
    "name": "Spongebob",
    "age": 30,
    "gpa": 3.2
  },
  {
    "name": "Sandy",
    "age": 27,
    "gpa": 4
  }
]

[
  {
    "name": "Spongebob",
    "age": 30,
    "fullTime": true
  },
  {
    "name": "Sandy",
    "age": 27,
    "fullTime": true
  },
  {
    "name": "Gary",
    "age": 18,
    "fullTime": false
  }
]
```

### មេរៀនទី ១៦ — ការបង្កើនល្បឿនស្វែងរកទិន្នន័យរាប់លានជួរដោយ Indexes

បើគ្មាន **Index** ទេ រាល់ពេលអ្នក `.find({ name: "Sandy" })` MongoDB ត្រូវបើកមើលគ្រប់ឯកសារពីដើមដល់ចប់ម្តងមួយៗ (**`COLLSCAN`** — យឺតខ្លាំងណាស់បើមានទិន្នន័យ ១ លាននាក់)!
- **`db.students.createIndex({ name: 1 })`** ៖ បង្កើតមាតិកា B-Tree Index លើឈ្មោះ ធ្វើឱ្យការស្វែងរកប្តូរទៅជា **`IXSCAN`** លឿនដូចផ្លេកបន្ទោរ!
- **`.explain("executionStats")`** ៖ ពិនិត្យមើលថាតើ Query ពិនិត្យអស់ប៉ុន្មានឯកសារ (`totalDocsExamined`)។
- **`db.students.getIndexes()`** និង **`db.students.dropIndex("name_1")`**។

```javascript
// បង្កើត Index លើ Field 'name' តាមលំដាប់ A-Z (1)
db.students.createIndex({ name: 1 })

// មើលបញ្ជី Indexes ទាំងអស់ក្នុង Collection students
db.students.getIndexes()

// ពិនិត្យល្បឿនស្វែងរកក្រោយមាន Index (IXSCAN ពិនិត្យតែ 1 ឯកសារគត់!)
db.students.find({ name: "Sandy" }).explain("executionStats")
```

**លទ្ធផល Output (mongosh):**
```json
name_1

[
  {
    "v": 2,
    "key": {
      "_id": 1
    },
    "name": "_id_"
  },
  {
    "v": 2,
    "key": {
      "name": 1
    },
    "name": "name_1"
  }
]

{
  "queryPlanner": {
    "winningPlan": {
      "stage": "IXSCAN",
      "indexName": "name_1"
    }
  },
  "executionStats": {
    "nReturned": 1,
    "totalDocsExamined": 1,
    "executionTimeMillis": 0
  }
}
```

### មេរៀនទី ១៧ — ការគ្រប់គ្រង Collections និង Capped Collections (មេរៀនបញ្ចប់ក្នុងវីដេអូ ១ ម៉ោង)

នៅចុងវីដេអូ Bro Code បង្ហាញពីការបង្កើត Collection ដែលមានកំណត់ទំហំអតិបរមា (**Capped Collection**)៖
- `db.createCollection("teachers", { capped: true, size: 10000000, max: 100 })` ៖ កំណត់ទំហំមិនឱ្យលើស `10MB` និងផ្ទុកអតិបរមាត្រឹម `100` Documents (ពេលពេញ ១០០ ឯកសារ ឯកសារថ្មីទី ១០១ នឹងលុបឯកសារចាស់ជាងគេទី ១ ចោលស្វ័យប្រវត្តិ — ល្អបំផុតសម្រាប់ទុក **System Logs**!)។
- `show collections` ៖ មើលបញ្ជី Collections ទាំងអស់ | `db.teachers.drop()` ៖ លុប Collection ចោល។

```javascript
db.createCollection("teachers", { capped: true, size: 10000000, max: 100 })
db.createCollection("courses")
show collections
db.courses.drop()
```

**លទ្ធផល Output (mongosh):**
```json
{
  "ok": 1,
  "collection": "teachers",
  "options": {
    "capped": true,
    "size": 10000000,
    "max": 100
  }
}

{
  "ok": 1,
  "collection": "courses",
  "options": {}
}

students
teachers
courses

true
```

---

## ផ្នែកទី ៤៖ MongoDB កម្រិតខ្ពស់ — Aggregation, $lookup & Transactions

### មេរៀនទី ១៨ — Array Update Operators ($push, $pull, $addToSet) និងកាត់ស្តុកទំនិញ ($inc)

ក្នុងប្រព័ន្ធ **POS & E-Commerce** ពិតប្រាកដ យើងមិនដែលទាញស្តុកចាស់មកដកក្នុងកូដ ហើយ `$set` ទៅវិញទេ (ព្រោះបើអ្នកទិញ ២ នាក់ចុចព្រមគ្នានឹងច្រឡំស្តុក)! គេប្រើ Atomic Operators របស់ MongoDB៖
- **`$inc: { stock: -2 }`** ៖ បន្ថយស្តុកចំនួន `2` ឬបូកពិន្ទុបន្ថែម `10` ដោយសុវត្ថិភាព 100%!
- **`$addToSet: { courses: "React" }`** ៖ បន្ថែមចូល Array **តែបើមិនទាន់មាន** (ការពារកុំឱ្យស្ទួន!)
- **`$push`** (បន្ថែមចូល Array) និង **`$pull`** (ដកចេញពី Array)។

```javascript
use vy_pos
db.products.insertOne({ procode: "CF01", proname: "Oreo Frappe", price: 4.20, stock: 50, tags: ["drink", "sweet"] })

// កាត់ស្តុកអស់ 3 កែវ ($inc: -3) និងបន្ថែម tag 'bestseller' ដោយមិនឱ្យស្ទួន ($addToSet)
db.products.updateOne(
  { procode: "CF01" },
  { $inc: { stock: -3 }, $addToSet: { tags: "bestseller" } }
)

db.products.find({ procode: "CF01" }, { _id: false })
```

**លទ្ធផល Output (mongosh):**
```json
switched to db vy_pos

{
  "acknowledged": true,
  "insertedId": "ObjectId(\"6771a206f9a10c4b\")"
}

{
  "acknowledged": true,
  "matchedCount": 1,
  "modifiedCount": 1
}

[
  {
    "procode": "CF01",
    "proname": "Oreo Frappe",
    "price": 4.2,
    "stock": 47,
    "tags": [
      "drink",
      "sweet",
      "bestseller"
    ]
  }
]
```

### មេរៀនទី ១៩ — Aggregation Pipeline ផ្នែកទី ១៖ បូកសរុបរបាយការណ៍លក់ ($match, $group, $sum, $sort)

ដូចដែល Bro Code បានផ្តាំនៅក្នុង Description វីដេអូ៖ បន្ទាប់ពីចេះ CRUD អ្នក **ត្រូវតែចេះ Aggregation Pipeline**!
`db.orders.aggregate([ ដំណាក់កាលទី១, ដំណាក់កាលទី២, ... ])` ដំណើរការទិន្នន័យជាបំពង់តគ្នា៖
1. **`$match`** ៖ ច្រោះយកតែទិន្នន័យដែលត្រូវការមុន (ដូច `WHERE`)
2. **`$group`** ៖ ប្រមូលផ្តុំតាមក្រុម `_id: "$category"` ហើយគណនា `$sum`, `$avg`, `$max` (ដូច `GROUP BY`)
3. **`$sort`** ៖ តម្រៀបលទ្ធផលរបាយការណ៍។

```javascript
use vy_pos
db.orders.insertMany([
  { item: "Oreo Frappe", category: "Frappe", amount: 8.40, status: "PAID" },
  { item: "Iced Latte", category: "Coffee", amount: 5.00, status: "PAID" },
  { item: "Americano", category: "Coffee", amount: 4.00, status: "PAID" },
  { item: "Croissant", category: "Bakery", amount: 3.80, status: "CANCELLED" }
])

db.orders.aggregate([
  { $match: { status: "PAID" } },
  { $group: { _id: "$category", totalOrders: { $sum: 1 }, revenueUSD: { $sum: "$amount" } } },
  { $sort: { revenueUSD: -1 } }
])
```

**លទ្ធផល Output (mongosh):**
```json
switched to db vy_pos

{
  "acknowledged": true,
  "insertedIds": {
    "0": "ObjectId(\"6771a206f9a10c4b\")",
    "1": "ObjectId(\"6771a207f9a10c4b\")",
    "2": "ObjectId(\"6771a208f9a10c4b\")",
    "3": "ObjectId(\"6771a209f9a10c4b\")"
  }
}

[
  {
    "_id": "Coffee",
    "totalOrders": 2,
    "revenueUSD": 9
  },
  {
    "_id": "Frappe",
    "totalOrders": 1,
    "revenueUSD": 8.4
  }
]
```

### មេរៀនទី ២០ — Aggregation Pipeline ផ្នែកទី ២៖ កែទម្រង់លទ្ធផល API ($project & $limit)

ដំណាក់កាល **`$project`** អនុញ្ញាតឱ្យយើងប្តូរឈ្មោះ Field លាក់ `_id` និងគណនា Field ថ្មី (ដូចជាគណនាតម្លៃក្រោយបញ្ចុះតម្លៃ ឬបម្លែងជាលុយរៀល) មុនបោះចេញទៅឱ្យ Frontend API!

```javascript
db.products.insertMany([
  { procode: "CF02", proname: "Iced Latte", price: 2.50, stock: 30 },
  { procode: "CF03", proname: "Matcha Cream", price: 3.80, stock: 20 }
])

db.products.aggregate([
  { $project: { _id: 0, code: "$procode", name: "$proname", priceUSD: "$price", stockLeft: "$stock" } },
  { $sort: { priceUSD: -1 } },
  { $limit: 3 }
])
```

**លទ្ធផល Output (mongosh):**
```json
{
  "acknowledged": true,
  "insertedIds": {
    "0": "ObjectId(\"6771a206f9a10c4b\")",
    "1": "ObjectId(\"6771a207f9a10c4b\")"
  }
}

[
  {
    "code": "CF03",
    "name": "Matcha Cream",
    "priceUSD": 3.8,
    "stockLeft": 20
  },
  {
    "code": "CF02",
    "name": "Iced Latte",
    "priceUSD": 2.5,
    "stockLeft": 30
  }
]
```

### មេរៀនទី ២១ — ការភ្ជាប់ទំនាក់ទំនង Collections ២ ចូលគ្នាដូច SQL JOIN ($lookup)

នៅក្នុង POS របស់អ្នក Product មាន `cateid: 163` ដែលយោងទៅរក Collection `categories`។ ក្នុង MongoDB ដើម្បីទាញ Product ភ្ជាប់ជាមួយព័ត៌មាន Category ពេញលេញ (ដូច `LEFT JOIN` ក្នុង SQL) គេប្រើដំណាក់កាល **`$lookup`**：
- `from` ៖ ឈ្មោះ Collection ត្រូវភ្ជាប់ (`"categories"`)
- `localField` ៖ Field នៅខាង Product (`"cateid"`)
- `foreignField` ៖ Field នៅខាង Category (`"cateid"`)
- `as` ៖ ឈ្មោះ Array ថ្មីសម្រាប់ដាក់លទ្ធផលដែលភ្ជាប់បាន!

```javascript
use vy_pos
db.categories.insertMany([
  { cateid: 163, catename: "Frappe & Ice Blended" },
  { cateid: 164, catename: "Hot & Iced Coffee" }
])

db.menu_items.insertMany([
  { pro_id: 56, cateid: 163, proname: "Oreo Frappe", price: 4.20 },
  { pro_id: 57, cateid: 164, proname: "Americano", price: 2.00 }
])

db.menu_items.aggregate([
  {
    $lookup: {
      from: "categories",
      localField: "cateid",
      foreignField: "cateid",
      as: "categoryInfo"
    }
  }
])
```

**លទ្ធផល Output (mongosh):**
```json
switched to db vy_pos

{
  "acknowledged": true,
  "insertedIds": {
    "0": "ObjectId(\"6771a206f9a10c4b\")",
    "1": "ObjectId(\"6771a207f9a10c4b\")"
  }
}

{
  "acknowledged": true,
  "insertedIds": {
    "0": "ObjectId(\"6771a208f9a10c4b\")",
    "1": "ObjectId(\"6771a209f9a10c4b\")"
  }
}

[
  {
    "_id": "ObjectId(\"6771a208f9a10c4b\")",
    "pro_id": 56,
    "cateid": 163,
    "proname": "Oreo Frappe",
    "price": 4.2,
    "categoryInfo": [
      {
        "cateid": 163,
        "catename": "Frappe & Ice Blended"
      }
    ]
  },
  {
    "_id": "ObjectId(\"6771a209f9a10c4b\")",
    "pro_id": 57,
    "cateid": 164,
    "proname": "Americano",
    "price": 2,
    "categoryInfo": [
      {
        "cateid": 164,
        "catename": "Hot & Iced Coffee"
      }
    ]
  }
]
```

### មេរៀនទី ២២ — ការកំណត់ច្បាប់ត្រួតពិនិត្យទិន្នន័យក្នុង Collection (Schema Validation $jsonSchema)

ទោះបី MongoDB ជា NoSQL ដែលបត់បែនសេរីក៏ដោយ ក្នុងប្រព័ន្ធក្រុមហ៊ុនពិត គេតែងដាក់ **`validator: { $jsonSchema: ... }`** ពេលបង្កើត Collection ដើម្បីបង្ខំថា៖
- ទំនិញនីមួយៗ **ត្រូវតែមាន** `proname` (ជា `string`) និង `price` (ជាលេខធំជាង `0`) — បើបញ្ចូលខុសច្បាប់នេះ MongoDB នឹងបដិសេធមិនឱ្យចូលធ្វើឱ្យខូច Database ឡើយ!

```javascript
db.createCollection("validated_products", {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["proname", "price"],
      properties: {
        proname: { bsonType: "string" },
        price: { bsonType: "number", minimum: 0 }
      }
    }
  }
})

db.validated_products.insertOne({ proname: "Caramel Macchiato", price: 3.50 })
db.validated_products.find({}, { _id: false })
```

**លទ្ធផល Output (mongosh):**
```json
{
  "ok": 1,
  "collection": "validated_products",
  "options": {
    "validator": {
      "$jsonSchema": {
        "bsonType": "object",
        "required": [
          "proname",
          "price"
        ],
        "properties": {
          "proname": {
            "bsonType": "string"
          },
          "price": {
            "bsonType": "number",
            "minimum": 0
          }
        }
      }
    }
  }
}

{
  "acknowledged": true,
  "insertedId": "ObjectId(\"6771a206f9a10c4b\")"
}

[
  {
    "proname": "Caramel Macchiato",
    "price": 3.5
  }
]
```

### មេរៀនទី ២៣ — ACID Transactions, Replica Sets និង Sharding (ស្ថាបត្យកម្មខ្នាតធំ)

ប្រធានបទកម្រិត Senior ៣ ដែល Bro Code បានណែនាំឱ្យស្វែងយល់បន្ថែម៖
1. **ACID Transactions (`session.startTransaction()`)** ៖ ពេលផ្ទេរលុយពីគណនី A ទៅ B បើកាត់លុយ A បានហើយ តែដាច់ភ្លើងមុនបូកលុយឱ្យ B នោះ `abortTransaction()` នឹងត្រឡប់លុយឱ្យ A វិញទាំងអស់!
2. **Replication (Replica Set)** ៖ ចម្លងទិន្នន័យដូចគ្នាទុកលើ Server ៣ គ្រឿង (Primary ១ + Secondary ២) — បើ Server មេរលត់ Server រងឡើងជំនួសភ្លាម **មិនឱ្យវេបសាយគាំង ១ វិនាទីឡើយ**!
3. **Sharding** ៖ បំបែកទិន្នន័យរាប់រយ Terabytes ចែកគ្នាផ្ទុកលើម៉ាស៊ីនច្រើនគ្រឿង (Horizontal Scaling)។

```javascript
// គំរូការផ្ទេរប្រាក់រវាងគណនី 2 ក្នុង MongoDB
use bank_demo
db.accounts.insertMany([
  { owner: "Pheaktra", balance: 500 },
  { owner: "Kosal", balance: 200 }
])

// កាត់ពី Pheaktra -$100 និងបន្ថែមឱ្យ Kosal +$100
db.accounts.updateOne({ owner: "Pheaktra" }, { $inc: { balance: -100 } })
db.accounts.updateOne({ owner: "Kosal" }, { $inc: { balance: 100 } })

db.accounts.find({}, { _id: false })
```

**លទ្ធផល Output (mongosh):**
```json
switched to db bank_demo

{
  "acknowledged": true,
  "insertedIds": {
    "0": "ObjectId(\"6771a206f9a10c4b\")",
    "1": "ObjectId(\"6771a207f9a10c4b\")"
  }
}

{
  "acknowledged": true,
  "matchedCount": 1,
  "modifiedCount": 1
}

{
  "acknowledged": true,
  "matchedCount": 1,
  "modifiedCount": 1
}

[
  {
    "owner": "Pheaktra",
    "balance": 400
  },
  {
    "owner": "Kosal",
    "balance": 300
  }
]
```

---

## ផ្នែកទី ៥៖ Cloud Atlas & ការភ្ជាប់ MongoDB ជាមួយ JS, C# និង Python

### មេរៀនទី ២៤ — MongoDB Atlas (Cloud Database ឥតគិតថ្លៃ) & Connection String

ពេលអ្នក Deploy វេបសាយ ឬ API ឡើងអ៊ីនធឺណិត (ដូចជាលើ Vercel / Render / VPS) អ្នកមិនប្រើ `127.0.0.1` លើម៉ាស៊ីនផ្ទាល់ខ្លួនទេ គឺគេប្រើ **MongoDB Atlas** (Cloud Database ផ្លូវការមានកញ្ចប់ **M0 Free Forever 512MB**)៖
1. បង្កើតគណនីនៅ `mongodb.com/atlas` ➔ Create Free Cluster (`Singapore ap-southeast-1` លឿនបំផុតសម្រាប់កម្ពុជា!)
2. បង្កើត Database User (`username` & `password`) និងបើក **Network Access IP**
3. ចម្លង **Connection String**：
   `mongodb+srv://<username>:<password>@cluster0.xxxxx.mongodb.net/vy_pos`
   យកទៅដាក់ក្នុង **MongoDB Compass** ឬឯកសារ `.env` របស់ Backend អ្នក!

```javascript
// ប្រៀបធៀប Connection URI ទាំង 2 ប្រភេទ៖
// 1. ម៉ាស៊ីនផ្ទាល់ខ្លួន (Local) : mongodb://127.0.0.1:27017/vy_pos
// 2. Cloud MongoDB Atlas     : mongodb+srv://pheaktra:<PASSWORD>@cluster0.mongodb.net/vy_pos

show dbs
```

**លទ្ធផល Output (mongosh):**
```json
admin          72.0 KiB
school         72.0 KiB
vy_pos         72.0 KiB
```

### មេរៀនទី ២៥ — ការភ្ជាប់ MongoDB ជាមួយ Node.js / Express & Mongoose (JavaScript Backend)

នៅក្នុងពិភព **JavaScript / TypeScript (MEAN Stack = MongoDB + Express + Angular + Node.js)** គេប្រើបណ្ណាល័យ **`mongoose`** (`npm install express mongoose`) ដើម្បីភ្ជាប់ពី Angular Frontend របស់អ្នកទៅកាន់ MongoDB!

```nodejs
// កូដ Backend Node.js + Express + Mongoose ពេញលេញ (server.js)
import express from "express";
import mongoose from "mongoose";

await mongoose.connect(process.env.MONGO_URI);

const CategorySchema = new mongoose.Schema({
  catename: { type: String, required: true },
  cateremark: String,
  catecode: { type: String, required: true },
  Userid: { type: Number, required: true }
});
const Category = mongoose.model("Category", CategorySchema);

const app = express();
app.use(express.json());

// GET /api/category/:code (សម្រាប់ Angular CategoryService!)
app.get("/api/category/:code", async (req, res) => {
  const data = await Category.find({ catecode: req.params.code });
  res.json({ success: true, data });
});

// POST /api/category (សម្រាប់ Postman POST!)
app.post("/api/category", async (req, res) => {
  const saved = await Category.create(req.body);
  res.status(201).json({ statusCode: 201, data: saved });
});
```

```javascript
// សាកល្បងដំណើរការ Query ដូចដែល Mongoose ហៅទៅកាន់ MongoDB ពីក្រោយ៖
use vy_pos
db.categories.insertOne({ catename: "Coffee", cateremark: "កាហ្វេ", catecode: "Pheaktra", Userid: 1 })
db.categories.find({ catecode: "Pheaktra" }, { _id: false })
```

**លទ្ធផល Output (mongosh):**
```json
switched to db vy_pos

{
  "acknowledged": true,
  "insertedId": "ObjectId(\"6771a206f9a10c4b\")"
}

[
  {
    "catename": "Coffee",
    "cateremark": "កាហ្វេ",
    "catecode": "Pheaktra",
    "Userid": 1
  }
]
```

### មេរៀនទី ២៦ — ការភ្ជាប់ MongoDB ជាមួយ C# ASP.NET Core (MongoDB.Driver)

នៅក្នុង **C# .NET** គេដំឡើងកញ្ចប់ផ្លូវការ `dotnet add package MongoDB.Driver` ដើម្បីប្រើ LINQ និង `async/await` ជាមួយ MongoDB យ៉ាងរលូន៖

```dotnet
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

public class Product
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }
    public string Proname { get; set; }
    public double Price { get; set; }
}

var client = new MongoClient("mongodb://127.0.0.1:27017");
var database = client.GetDatabase("vy_pos");
var products = database.GetCollection<Product>("products");

await products.InsertOneAsync(new Product { Proname = "Oreo Frappe", Price = 4.20 });
var list = await products.Find(p => p.Price >= 3.0).ToListAsync();
```

```javascript
// Query នៅក្នុង MongoDB ដែលត្រូវគ្នានឹង C# products.Find(p => p.Price >= 3.0)៖
db.products.find({ price: { $gte: 3.0 } }, { _id: false, proname: true, price: true })
```

**លទ្ធផល Output (mongosh):**
```json
[]
```

### មេរៀនទី ២៧ — ការភ្ជាប់ MongoDB ជាមួយ Python & FastAPI (PyMongo)

នៅក្នុង **Python** ការប្រើ MongoDB គឺស្រួលបំផុត ព្រោះ Python Dictionary `{ "name": "Latte", "price": 2.5 }` ដូចគ្នាបេះបិទនឹង MongoDB Document! គ្រាន់តែដំឡើង `pip install pymongo`៖

```pymongo
from pymongo import MongoClient

client = MongoClient("mongodb://127.0.0.1:27017/")
db = client["vy_pos"]
products_col = db["products"]

# បញ្ចូល Python Dictionary ចូល MongoDB ផ្ទាល់!
products_col.insert_one({"proname": "Matcha Frappe", "price": 3.75, "stock": 40})

# ទាញយកទំនិញទាំងអស់ដែលមានតម្លៃ >= $3.00
for doc in products_col.find({"price": {"$gte": 3.0}}, {"_id": 0}):
    print(doc)
```

```javascript
// សាកល្បងបញ្ចូល និងទាញទិន្នន័យដូចកូដ PyMongo ខាងលើ៖
db.products.insertOne({ procode: "CF09", proname: "Matcha Frappe", price: 3.75, stock: 40 })
db.products.find({ price: { $gte: 3.0 } }, { _id: false })
```

**លទ្ធផល Output (mongosh):**
```json
{
  "acknowledged": true,
  "insertedId": "ObjectId(\"6771a206f9a10c4b\")"
}

[
  {
    "procode": "CF09",
    "proname": "Matcha Frappe",
    "price": 3.75,
    "stock": 40
  }
]
```

---

## ផ្នែកទី ៦៖ Capstone Project សរុបប្រព័ន្ធ Database ហាងកាហ្វេ MongoDB

### មេរៀនទី ២៨ — ⭐ MongoDB Capstone Project៖ រចនាប្រព័ន្ធ Database ហាងកាហ្វេ POS ពេញលេញ

នៅក្នុង **Capstone Project** បញ្ចប់វគ្គ MongoDB នេះ យើងអនុវត្តគ្រប់បច្ចេកទេសសំខាន់ៗទាំងអស់ក្នុងសេណារីយ៉ូហាងកាហ្វេពិតប្រាកដ៖
1. បង្កើត Database `cafe_capstone` រៀបចំ Collection `menu` ព្រមជាមួយ **Index** លើ `code`
2. បញ្ចូលមុខទំនិញដោយ `insertMany`
3. កាត់ស្តុកទំនិញពេលអតិថិជនទិញដោយ `$inc`
4. កត់ត្រាវិក្កយបត្រលក់ចូល `sales` និងបូកសរុបរបាយការណ៍ចំណូលតាមប្រភេទដោយ **Aggregation Pipeline (`$group` + `$sort`)**!

```javascript
use cafe_capstone

db.menu.createIndex({ code: 1 })
db.menu.insertMany([
  { code: "P01", name: "Oreo Frappe", cate: "Frappe", price: 4.20, stock: 25 },
  { code: "P02", name: "Iced Latte", cate: "Coffee", price: 2.50, stock: 40 },
  { code: "P03", name: "Croissant", cate: "Bakery", price: 1.90, stock: 15 }
])

// អតិថិជនកម្ម៉ង់ Oreo Frappe 2 កែវ -> កាត់ស្តុកដោយស្វ័យប្រវត្តិ ($inc: -2)
db.menu.updateOne({ code: "P01" }, { $inc: { stock: -2 } })

// កត់ត្រាការលក់ចូល Collection sales
db.sales.insertMany([
  { code: "P01", cate: "Frappe", qty: 2, total: 8.40 },
  { code: "P02", cate: "Coffee", qty: 3, total: 7.50 },
  { code: "P02", cate: "Coffee", qty: 2, total: 5.00 },
  { code: "P03", cate: "Bakery", qty: 2, total: 3.80 }
])

// របាយការណ៍ចំណូលសរុបតាមប្រភេទ (Aggregation Pipeline)
db.sales.aggregate([
  { $group: { _id: "$cate", cupsSold: { $sum: "$qty" }, revenueUSD: { $sum: "$total" } } },
  { $sort: { revenueUSD: -1 } }
])
```

**លទ្ធផល Output (mongosh):**
```json
switched to db cafe_capstone

code_1

{
  "acknowledged": true,
  "insertedIds": {
    "0": "ObjectId(\"6771a206f9a10c4b\")",
    "1": "ObjectId(\"6771a207f9a10c4b\")",
    "2": "ObjectId(\"6771a208f9a10c4b\")"
  }
}

{
  "acknowledged": true,
  "matchedCount": 1,
  "modifiedCount": 1
}

{
  "acknowledged": true,
  "insertedIds": {
    "0": "ObjectId(\"6771a209f9a10c4b\")",
    "1": "ObjectId(\"6771a20af9a10c4b\")",
    "2": "ObjectId(\"6771a20bf9a10c4b\")",
    "3": "ObjectId(\"6771a20cf9a10c4b\")"
  }
}

[
  {
    "_id": "Coffee",
    "cupsSold": 5,
    "revenueUSD": 12.5
  },
  {
    "_id": "Frappe",
    "cupsSold": 2,
    "revenueUSD": 8.4
  },
  {
    "_id": "Bakery",
    "cupsSold": 2,
    "revenueUSD": 3.8
  }
]
```
