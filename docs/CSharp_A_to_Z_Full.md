# មេរៀន C# Full Course A–Z + Advanced Web API ជាភាសាខ្មែរងាយយល់ (៦៥ មេរៀនពេញ)
> រួមបញ្ចូលទាំងវគ្គ **Bro Code C# Full Course** + **C# Advanced (LINQ, Async/Await, EF Core & ASP.NET Core Web API)**

---

## ផ្នែកទី ១៖ មូលដ្ឋានគ្រឹះ C# & ទិន្នន័យ (Basics & Data)

### មេរៀនទី ១ — ស្គាល់ភាសា C# និងរចនាសម្ព័ន្ធកូដដំបូង (C# Tutorial for Beginners)

**C# (អានថា ស៊ី-ស្ហាប / See-Sharp)** គឺជាភាសាសរសេរកូដដ៏ពេញនិយមបំផុតមួយរបស់ក្រុមហ៊ុន **Microsoft** ដែលដំណើរការលើប្រព័ន្ធ **.NET**។ នៅកម្ពុជា និងជុំវិញពិភពលោក គេប្រើ C# ខ្លាំងណាស់សម្រាប់៖
- បង្កើតកម្មវិធីកុំព្យូទ័រ និងប្រព័ន្ធគ្រប់គ្រងហាង/ធនាគារ (**Windows Forms / WPF / POS System**)
- បង្កើត Backend API និងវេបសាយខ្នាតធំ (**ASP.NET Core Web API**)
- បង្កើតហ្គេម 2D/3D លើទូរស័ព្ទ និងកុំព្យូទ័រ (**Unity Game Engine**)

> [!TIP] ប្រៀបធៀបជាមួយ JavaScript (ឱ្យឆាប់យល់)
> នៅក្នុង **JavaScript** អ្នកអាចសរសេរ `console.log("Hello")` តែ ១ បន្ទាត់ដំណើរការភ្លាម។ ចំណែក **C#** គឺជាភាសាមានរចនាសម្ព័ន្ធច្បាស់លាស់ (Object-Oriented & Strongly Typed)៖ កូដទាំងអស់ត្រូវស្ថិតនៅក្នុង `class` ហើយកម្មវិធីតែងតែចាប់ផ្តើមដំណើរការពីចំណុច `Main()` ជានិច្ច និងបញ្ចប់រាល់បន្ទាត់កូដដោយសញ្ញា `;` (Semicolon)។

| ផ្នែកសំខាន់ក្នុង C# | តួនាទីជាភាសាខ្មែរ |
| :--- | :--- |
| `using System;` | ហៅបណ្ណាល័យមូលដ្ឋានរបស់ C# មកប្រើ (ដើម្បីប្រើ `Console` បាន) |
| `namespace MyFirstProgram` | ប្រអប់ដាក់ឈ្មោះគម្រោង ដើម្បីរៀបចំ Class កុំឱ្យជាន់ឈ្មោះគ្នា |
| `class Program` | ប្រអប់មេផ្ទុកកូដ និងមុខងាររបស់កម្មវិធី |
| `static void Main(string[] args)` | **ទ្វារចូលមេ (Entry Point)** — ពេលចុច Run កម្មវិធីចាប់ផ្តើមអានពីត្រង់នេះមុនគេ |

```mermaid
flowchart LR
  A["សរសេរកូដ .cs"] --> B["C# Compiler ត្រួតពិនិត្យកំហុស"] --> C["ចូលតាមទ្វារ Main()"] --> D["បង្ហាញលទ្ធផលលើ Console"]
```

```csharp
using System;

namespace MyFirstProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("សួស្តី! ស្វាគមន៍មកកាន់មេរៀន C# ភាសាខ្មែរ!");
            Console.WriteLine("I like pizza!");
            Console.WriteLine("It's really good!");
        }
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
សួស្តី! ស្វាគមន៍មកកាន់មេរៀន C# ភាសាខ្មែរ!
I like pizza!
It's really good!
```

### មេរៀនទី ២ — ការបង្ហាញលទ្ធផល និងអក្សរពិសេស (Output & Escape Sequences)

ដើម្បីបង្ហាញអក្សរ ឬលទ្ធផលលើអេក្រង់ Console ក្នុង C# គេប្រើបញ្ជា ២ សំខាន់គឺ៖
- `Console.WriteLine("...")` ៖ បោះអក្សរចេញ **ហើយចុះបន្ទាត់ថ្មីដោយស្វ័យប្រវត្តិ** (ដូច `console.log()` ក្នុង JS)។
- `Console.Write("...")` ៖ បោះអក្សរចេញ **ដោយមិនចុះបន្ទាត់ថ្មីទេ** (អក្សរបន្ទាប់នឹងតជាប់គ្នា)។

**សញ្ញាពិសេសក្នុងអក្សរ (Escape Sequences)៖**
| សញ្ញា | អត្ថន័យជាភាសាខ្មែរ | ឧទាហរណ៍ |
| :--- | :--- | :--- |
| `\n` | ចុះបន្ទាត់ថ្មី (New Line) | `"សួស្តី\nពិភពលោក"` |
| `\t` | ដកឃ្លាធំមួយ Tab (Horizontal Tab) | `"ឈ្មោះ:\tភក្ត្រា"` |
| `\"` | បង្ហាញសញ្ញាធ្មេញកណ្តុរ `"` ក្នុង String | `"គាត់និយាយថា \"សួស្តី\""` |
| `\\` | បង្ហាញសញ្ញា Backslash `\` មួយ | `"C:\\Users\\Downloads"` |

> [!NOTE] ការសរសេរចំណាំ (Comments)
> ប្រើ `//` សម្រាប់សរសេរចំណាំ ១ បន្ទាត់ និង `/* ... */` សម្រាប់សរសេរចំណាំច្រើនបន្ទាត់ (ដូចគ្នាបេះបិទនឹង JavaScript)។ កុំព្យូទ័រនឹងមិនយក Comment ទៅដំណើរការទេ។

```csharp
using System;

class Program
{
    static void Main()
    {
        // Write មិនចុះបន្ទាត់ទេ
        Console.Write("Hey! ");
        Console.WriteLine("Hello C#!");

        // ប្រើ Escape Sequences (\t និង \n និង \")
        Console.WriteLine("ឈ្មោះ:\tSopheaktra");
        Console.WriteLine("ជំនាញ:\tFull-Stack\nប្រទេស:\tកម្ពុជា");
        Console.WriteLine("គ្រូនិយាយថា: \"រៀន C# ងាយយល់ណាស់!\"");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
Hey! Hello C#!
ឈ្មោះ:	Sopheaktra
ជំនាញ:	Full-Stack
ប្រទេស:	កម្ពុជា
គ្រូនិយាយថា: "រៀន C# ងាយយល់ណាស់!"
```

### មេរៀនទី ៣ — អថេរ និងប្រភេទទិន្នន័យ (Variables & Data Types)

**Variable (អថេរ)** គឺជាប្រអប់ផ្ទុកទិន្នន័យនៅក្នុង Memory។ ភាពខុសគ្នាធំបំផុតរវាង **JavaScript** និង **C#** គឺ៖
- ក្នុង **JavaScript** អ្នកប្រើតែ `let x = ...` សម្រាប់គ្រប់ទិន្នន័យ។
- ក្នុង **C#** អ្នកត្រូវបញ្ជាក់ **ប្រភេទទិន្នន័យ (Data Type)** ឱ្យច្បាស់មុនឈ្មោះអថេរ!

| ប្រភេទទិន្នន័យ C# | ផ្ទុកទិន្នន័យអ្វី? | ឧទាហរណ៍កូដ C# |
| :--- | :--- | :--- |
| `int` | លេខគត់ (គ្មានក្បៀស) | `int age = 21;` |
| `double` | លេខទសភាគ (មានក្បៀស) | `double height = 172.5;` |
| `bool` | តម្លៃពិត ឬ មិនពិត (`true` / `false`) | `bool alive = true;` |
| `char` | តួអក្សរ ឬនិមិត្តសញ្ញាតែ **១ តួ** (ប្រើ `' '`) | `char symbol = '@';` |
| `string` | អត្ថបទ ឬពាក្យច្រើនតួអក្សរ (ប្រើ `" "`) | `string name = "Bro";` |

> [!WARNING] ចំណុចត្រូវចាំក្នុង C#
> ក្នុង C# សញ្ញា `' '` (Single Quote) ប្រើសម្រាប់តែ `char` **១ តួអក្សរ** ប៉ុណ្ណោះ ដូចជា `'A'` ឬ `'@'`។ ចំណែក `string` ដាច់ខាតត្រូវប្រើ `" "` (Double Quotes) ដូចជា `"Pheaktra"`!

```csharp
using System;

class Program
{
    static void Main()
    {
        int x;       // ១. ប្រកាសអថេរ (Declaration)
        x = 123;     // ២. ផ្តល់តម្លៃ (Initialization)
        int y = 321; // ប្រកាស និងផ្តល់តម្លៃរួមគ្នា
        int z = x + y;

        int age = 21;
        double height = 172.5;
        bool alive = true;
        char symbol = '@';
        string name = "Pheaktra";
        string userName = symbol + name;

        Console.WriteLine("x + y = " + z);
        Console.WriteLine("ឈ្មោះ: " + name);
        Console.WriteLine("អាយុ: " + age + " ឆ្នាំ");
        Console.WriteLine("កម្ពស់: " + height + " cm");
        Console.WriteLine("កំពុងសិក្សា? " + alive);
        Console.WriteLine("Username: " + userName);
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
x + y = 444
ឈ្មោះ: Pheaktra
អាយុ: 21 ឆ្នាំ
កម្ពស់: 172.5 cm
កំពុងសិក្សា? True
Username: @Pheaktra
```

### មេរៀនទី ៤ — តម្លៃថេរមិនអាចកែប្រែ (Constants — const)

**Constant (`const`)** គឺជាតម្លៃថេរដែលកំណត់រួចហើយ **មិនអាចកែប្រែបានឡើយ** រហូតដល់ចប់កម្មវិធី (ដូច `const` នៅក្នុង JavaScript ដែរ)។
- ជួយការពារកុំឱ្យអ្នកសរសេរកូដច្រឡំដៃកែតម្លៃសំខាន់ៗ ដូចជាតម្លៃ `π = 3.14159` ឬអត្រាពន្ធ។
- បើអ្នកព្យាយាមសរសេរ `pi = 420;` បន្ទាប់ពីដាក់ `const` នោះ C# Compiler នឹងលោត Error ភ្លាមមុនពេល Run!

```csharp
using System;

class Program
{
    static void Main()
    {
        const double pi = 3.14159;
        // pi = 420; // បើបើកបន្ទាត់នេះ នឹងលោត Error ព្រោះ pi ជា const!

        double radius = 5;
        double area = pi * radius * radius;

        Console.WriteLine("តម្លៃថេរ Pi = " + pi);
        Console.WriteLine("ក្រឡាផ្ទៃរង្វង់ (r=5) = " + area);
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
តម្លៃថេរ Pi = 3.14159
ក្រឡាផ្ទៃរង្វង់ (r=5) = 78.53975
```

### មេរៀនទី ៥ — ការបម្លែងប្រភេទទិន្នន័យ (Type Casting)

**Type Casting** គឺជាការបម្លែងតម្លៃពីប្រភេទទិន្នន័យមួយទៅប្រភេទមួយទៀត (ឧទាហរណ៍៖ បម្លែងអក្សរ `"25"` ពីប្រអប់វាយបញ្ចូល ទៅជាលេខ `int` ដើម្បីយកទៅបូកដកបាន)។

ក្នុង C# គេនិយមប្រើ `Convert` class និង `.GetType()` ដើម្បីឆែកមើលប្រភេទទិន្នន័យ៖
- `Convert.ToInt32(a)` ៖ បម្លែងទៅជាលេខគត់ (`int` / `System.Int32`)
- `Convert.ToDouble(c)` ៖ បម្លែងទៅជាលេខទសភាគ (`double` / `System.Double`)
- `Convert.ToString(e)` ៖ បម្លែងទៅជាអក្សរ (`string` / `System.String`)
- `Convert.ToChar(g)` ៖ បម្លែងអក្សរ ១ តួទៅជា `char` (`System.Char`)
- `Convert.ToBoolean(i)` ៖ បម្លែង `"true"` / `"false"` ទៅជា `bool` (`System.Boolean`)

```csharp
using System;

class Program
{
    static void Main()
    {
        double a = 3.14;
        int b = Convert.ToInt32(a); // បម្លែង double ទៅ int (កាត់ក្បៀសចោល)

        int c = 123;
        double d = Convert.ToDouble(c) + 0.1;

        int e = 321;
        string f = Convert.ToString(e);

        string g = "$";
        char h = Convert.ToChar(g);

        string i = "true";
        bool j = Convert.ToBoolean(i);

        Console.WriteLine(b + " ជាប្រភេទ: " + b.GetType());
        Console.WriteLine(d + " ជាប្រភេទ: " + d.GetType());
        Console.WriteLine(f + " ជាប្រភេទ: " + f.GetType());
        Console.WriteLine(h + " ជាប្រភេទ: " + h.GetType());
        Console.WriteLine(j + " ជាប្រភេទ: " + j.GetType());
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
3 ជាប្រភេទ: System.Int32
123.1 ជាប្រភេទ: System.Double
321 ជាប្រភេទ: System.String
$ ជាប្រភេទ: System.Char
True ជាប្រភេទ: System.Boolean
```

### មេរៀនទី ៦ — ការទទួលទិន្នន័យវាយបញ្ចូលពីអ្នកប្រើ (User Input)

ដើម្បីឱ្យអ្នកប្រើវាយអក្សរ ឬលេខបញ្ចូលពី Keyboard នៅក្នុង Console គេប្រើ `Console.ReadLine()`។

> [!IMPORTANT] ចំណុចសំខាន់បំផុត!
> `Console.ReadLine()` **តែងតែផ្តល់លទ្ធផលមកវិញជា `string` (អក្សរ) ជានិច្ច!**
> ដូច្នេះ បើអ្នកចង់ឱ្យគេបញ្ចូល **អាយុ** ឬ **តម្លៃទំនិញ** ជាលេខ អ្នកត្រូវប្រើ `Convert.ToInt32(Console.ReadLine())` ឬ `Convert.ToDouble(Console.ReadLine())` ដើម្បីបម្លែងវាទៅជាលេខសិន។

```mermaid
flowchart LR
  A["អ្នកប្រើវាយ 21"] --> B["Console.ReadLine() បានអក្សរ '21'"] --> C["Convert.ToInt32() បម្លែងជាលេខ 21"] --> D["យកទៅគណនា ឬបង្ហាញ"]
```

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("តើអ្នកឈ្មោះអ្វី?");
        string name = Console.ReadLine();

        Console.WriteLine("តើអ្នកមានអាយុប៉ុន្មានឆ្នាំ?");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("សួស្តី " + name + "!");
        Console.WriteLine("អ្នកមានអាយុ " + age + " ឆ្នាំ (ឆ្នាំក្រោយអាយុ " + (age + 1) + " ឆ្នាំ)");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
តើអ្នកឈ្មោះអ្វី?
តើអ្នកមានអាយុប៉ុន្មានឆ្នាំ?
សួស្តី Sopheaktra!
អ្នកមានអាយុ 21 ឆ្នាំ (ឆ្នាំក្រោយអាយុ 22 ឆ្នាំ)
```

### មេរៀនទី ៧ — សញ្ញាគណនាប្រមាណវិធី (Arithmetic Operators)

សញ្ញាគណនាក្នុង C# មានដូចជា បូក (`+`), ដក (`-`), គុណ (`*`), ចែក (`/`), និងចែកយកសំណល់ (`%`)។
អ្នកអាចសរសេរទម្រង់ខ្លី (Shortcut) បានដូចគ្នានឹង JavaScript៖
- បន្ថែម៖ `friends = friends + 2;` ➔ `friends += 2;` ហើយបើបូក ១ គឺ `friends++;`
- បន្ថយ៖ `friends = friends - 1;` ➔ `friends -= 1;` ហើយបើដក ១ គឺ `friends--;`

> [!WARNING] ប្រយ័ត្នការចែកលេខគត់ (`int / int`) ក្នុង C#!
> ក្នុង JavaScript `5 / 2` បាន `2.5`។ **ប៉ុន្តែក្នុង C#** បើអថេរជា `int` នោះ `5 / 2` នឹងបានត្រឹមតែ `2` ប៉ុណ្ណោះ (ដាច់ក្បៀសចោល)! បើចង់បានទសភាគ ត្រូវប្រកាសអថេរជា `double`។

```csharp
using System;

class Program
{
    static void Main()
    {
        int friends = 5;
        friends += 2; // 5 + 2 = 7
        friends++;    // 7 + 1 = 8
        Console.WriteLine("ចំនួនមិត្តភក្តិ (int): " + friends);

        // ប្រៀបធៀបការចែក int និង double
        int intDiv = 10 / 3;
        double doubleDiv = 10.0 / 3.0;
        int remainder = 10 % 3; // សំណល់នៃ 10 ចែកនឹង 3

        Console.WriteLine("10 / 3 (ជា int) = " + intDiv);
        Console.WriteLine("10.0 / 3.0 (ជា double) = " + doubleDiv);
        Console.WriteLine("10 % 3 (សំណល់) = " + remainder);
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ចំនួនមិត្តភក្តិ (int): 8
10 / 3 (ជា int) = 3
10.0 / 3.0 (ជា double) = 3.3333333333333335
10 % 3 (សំណល់) = 1
```

### មេរៀនទី ៨ — រូបមន្តគណិតវិទ្យា (Math Class)

C# មាន `Math` class ស្រាប់សម្រាប់គណនារូបមន្តគណិតវិទ្យាដោយមិនបាច់សរសេររូបមន្តខ្លួនឯង៖

| Method ក្នុង `Math` | តួនាទីជាភាសាខ្មែរ | ឧទាហរណ៍ |
| :--- | :--- | :--- |
| `Math.Pow(x, 2)` | លើកស្វ័យគុណ (`x²`) | `Math.Pow(3, 2)` ➔ `9` |
| `Math.Sqrt(x)` | រកឫសការ៉េ (`√x`) | `Math.Sqrt(81)` ➔ `9` |
| `Math.Abs(x)` | តម្លៃដាច់ខាត (ប្តូរលេខដកទៅបូក) | `Math.Abs(-5)` ➔ `5` |
| `Math.Round(x)` | បង្គត់លេខតាមក្បួនគណិតវិទ្យា | `Math.Round(3.14)` ➔ `3` |
| `Math.Ceiling(x)` | បង្គត់ឡើងលើជានិច្ច | `Math.Ceiling(3.14)` ➔ `4` |
| `Math.Floor(x)` | បង្គត់ចុះក្រោមជានិច្ច | `Math.Floor(3.99)` ➔ `3` |
| `Math.Max(a, b)` / `Math.Min(a, b)` | រកលេខធំបំផុត / តូចបំផុត | `Math.Max(3, 9)` ➔ `9` |

```csharp
using System;

class Program
{
    static void Main()
    {
        double x = 3.14;
        double y = 5;

        Console.WriteLine("3.14 ស្វ័យគុណ 2 = " + Math.Pow(3, 2));
        Console.WriteLine("ឫសការ៉េនៃ 81 = " + Math.Sqrt(81));
        Console.WriteLine("តម្លៃដាច់ខាតនៃ -15 = " + Math.Abs(-15));
        Console.WriteLine("បង្គត់ Round(3.14) = " + Math.Round(x));
        Console.WriteLine("បង្គត់ឡើងលើ Ceiling(3.14) = " + Math.Ceiling(x));
        Console.WriteLine("បង្គត់ចុះក្រោម Floor(3.99) = " + Math.Floor(3.99));
        Console.WriteLine("លេខធំបំផុតរវាង 3.14 និង 5 = " + Math.Max(x, y));
        Console.WriteLine("លេខតូចបំផុតរវាង 3.14 និង 5 = " + Math.Min(x, y));
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
3.14 ស្វ័យគុណ 2 = 9
ឫសការ៉េនៃ 81 = 9
តម្លៃដាច់ខាតនៃ -15 = 15
បង្គត់ Round(3.14) = 3
បង្គត់ឡើងលើ Ceiling(3.14) = 4
បង្គត់ចុះក្រោម Floor(3.99) = 3
លេខធំបំផុតរវាង 3.14 និង 5 = 5
លេខតូចបំផុតរវាង 3.14 និង 5 = 3.14
```

### មេរៀនទី ៩ — ការបង្កើតលេខចៃដន្យ (Random Numbers)

ពេលបង្កើតហ្គេម (ដូចជាបោះគ្រាប់ឡុកឡាក់ ឬហ្គេមទាយលេខ) យើងត្រូវការបង្កើតលេខចៃដន្យ (Pseudo-random numbers) ដោយបង្កើត Object ចេញពី `Random` class៖
- `Random random = new Random();`
- `random.Next(1, 7)` ៖ ចាប់លេខគត់ចាប់ពី `1` ដល់ `6` (**ចំណាំ៖** លេខខាងចុង `7` គឺមិនរាប់បញ្ចូលទេ!)
- `random.NextDouble()` ៖ ចាប់លេខទសភាគចៃដន្យចន្លោះពី `0.0` ដល់ `1.0`

```csharp
using System;

class Program
{
    static void Main()
    {
        Random random = new Random(42); // ដាក់ seed ឬទុក () ទទេដើម្បីចៃដន្យរាល់ពេល

        int dice1 = random.Next(1, 7); // គ្រាប់ឡុកឡាក់ទី១ (1 ដល់ 6)
        int dice2 = random.Next(1, 7); // គ្រាប់ឡុកឡាក់ទី២ (1 ដល់ 6)
        int dice3 = random.Next(1, 7); // គ្រាប់ឡុកឡាក់ទី៣ (1 ដល់ 6)
        double chance = random.NextDouble();

        Console.WriteLine("គ្រាប់ឡុកឡាក់ទី ១: " + dice1);
        Console.WriteLine("គ្រាប់ឡុកឡាក់ទី ២: " + dice2);
        Console.WriteLine("គ្រាប់ឡុកឡាក់ទី ៣: " + dice3);
        Console.WriteLine("លេខទសភាគចៃដន្យ (0-1): " + Math.Round(chance, 4));
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
គ្រាប់ឡុកឡាក់ទី ១: 5
គ្រាប់ឡុកឡាក់ទី ២: 1
គ្រាប់ឡុកឡាក់ទី ៣: 1
លេខទសភាគចៃដន្យ (0-1): 0.5228
```

### មេរៀនទី ១០ — លំហាត់ Project៖ គណនាជ្រុងអ៊ីប៉ូតេនុសត្រីកោណកែង (Hypotenuse Calculator)

នេះជាលំហាត់ Project តូចទី១ របស់ Bro Code! យើងនឹងសរសេរកម្មវិធីគណនាជ្រុងវែងបំផុត $c$ (អ៊ីប៉ូតេនុស) នៃត្រីកោណកែង តាមទ្រឹស្តីបទពីតាគ័រ៖

**រូបមន្តពីតាគ័រ៖** `c = √(a² + b²)`

ជំហាននៃការសរសេរកូដ៖
1. ទទួលតម្លៃជ្រុង `a` និងជ្រុង `b` ពីអ្នកប្រើតាម `Convert.ToDouble(Console.ReadLine())`
2. ប្រើ `Math.Sqrt((a * a) + (b * b))` ដើម្បីគណនាជ្រុង `c`
3. បង្ហាញលទ្ធផលលើអេក្រង់ Console

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("បញ្ចូលប្រវែងជ្រុង A:");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("បញ្ចូលប្រវែងជ្រុង B:");
        double b = Convert.ToDouble(Console.ReadLine());

        double c = Math.Sqrt((a * a) + (b * b));

        Console.WriteLine("ជ្រុង A = " + a + ", ជ្រុង B = " + b);
        Console.WriteLine("ប្រវែងអ៊ីប៉ូតេនុស C = " + c);
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
បញ្ចូលប្រវែងជ្រុង A:
បញ្ចូលប្រវែងជ្រុង B:
ជ្រុង A = 3, ជ្រុង B = 4
ប្រវែងអ៊ីប៉ូតេនុស C = 5
```

### មេរៀនទី ១១ — មុខងារកែច្នៃអត្ថបទ (String Methods)

នៅក្នុង C# អថេរប្រភេទ `string` មាន Methods និង Property មានប្រយោជន៍ជាច្រើនសម្រាប់រៀបចំអក្សរ៖

| Method / Property | តួនាទីជាភាសាខ្មែរ | លទ្ធផលឧទាហរណ៍ |
| :--- | :--- | :--- |
| `fullName.ToUpper()` | ប្តូរអក្សរទាំងអស់ទៅជាអក្សរធំ | `"BRO CODE"` |
| `fullName.ToLower()` | ប្តូរអក្សរទាំងអស់ទៅជាអក្សរតូច | `"bro code"` |
| `phone.Replace("-", "/")` | ជំនួសតួអក្សរចាស់ដោយតួអក្សរថ្មី | `"123/456/7890"` |
| `fullName.Insert(0, "@")` | ស៊កអក្សរចូលតាមទីតាំង Index | `"@Bro Code"` |
| `fullName.Length` | រាប់ចំនួនតួអក្សរសរុប (ជា Property គ្មាន `()`) | `8` |
| `fullName.Substring(0, 3)` | កាត់យកអក្សរចាប់ពីទីតាំង `0` ចំនួន `3` តួ | `"Bro"` |

```csharp
using System;

class Program
{
    static void Main()
    {
        string fullName = "Bro Code";
        string phoneNumber = "012-345-678";

        Console.WriteLine("អក្សរធំ: " + fullName.ToUpper());
        Console.WriteLine("អក្សរតូច: " + fullName.ToLower());
        Console.WriteLine("ប្តូរសញ្ញាលេខទូរស័ព្ទ: " + phoneNumber.Replace("-", " "));
        Console.WriteLine("ថែម @ ខាងមុខ: " + fullName.Insert(0, "@"));
        Console.WriteLine("ចំនួនតួអក្សរសរុប: " + fullName.Length);

        string firstName = fullName.Substring(0, 3);
        string lastName = fullName.Substring(4, 4);
        Console.WriteLine("នាមត្រកូល: " + firstName + " | នាមខ្លួន: " + lastName);
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
អក្សរធំ: BRO CODE
អក្សរតូច: bro code
ប្តូរសញ្ញាលេខទូរស័ព្ទ: 012 345 678
ថែម @ ខាងមុខ: @Bro Code
ចំនួនតួអក្សរសរុប: 8
នាមត្រកូល: Bro | នាមខ្លួន: Code
```

---

## ផ្នែកទី ២៖ លក្ខខណ្ឌ, ជុំ Loop & ហ្គេមអនុវត្ត (Control Flow & Games)

### មេរៀនទី ១២ — ការដាក់លក្ខខណ្ឌសម្រេចចិត្ត (If / Else If / Else Statements)

`if statement` ប្រើសម្រាប់ឱ្យកម្មវិធីចេះសម្រេចចិត្ត៖ បើលក្ខខណ្ឌពិត (`true`) វាធ្វើកូដក្នុង `{ ... }` តែបើមិនពិត វារំលងទៅឆែក `else if` ឬ `else` បន្ទាប់។

> [!WARNING] លំដាប់នៃលក្ខខណ្ឌសំខាន់ណាស់!
> C# ឆែកលក្ខខណ្ឌពីលើចុះក្រោម។ ឧទាហរណ៍ បើអ្នកដាក់ `if (age >= 18)` នៅខាងលើ `else if (age >= 100)` នោះអ្នកអាយុ `105` ឆ្នាំនឹងជាប់ត្រឹមលក្ខខណ្ឌ `>= 18` មុនបាត់! ដូច្នេះត្រូវដាក់លក្ខខណ្ឌពិសេស/តឹងរ៉ឹងជាង (`>= 100`) នៅខាងលើមុន។

```mermaid
flowchart TD
  A["បញ្ចូលអាយុ age"] --> B{"age >= 100 ?"}
  B -- "ពិត" --> C["អ្នកមានអាយុវែងណាស់!"]
  B -- "មិនពិត" --> D{"age >= 18 ?"}
  D -- "ពិត" --> E["ចុះឈ្មោះជោគជ័យ!"]
  D -- "មិនពិត" --> F["ត្រូវមានអាយុ 18+ ឡើងទៅ!"]
```

```csharp
using System;

class Program
{
    static void Main()
    {
        int age = 21;

        if (age >= 100)
        {
            Console.WriteLine("អ្នកមានអាយុច្រើនពេកសម្រាប់ចុះឈ្មោះ!");
        }
        else if (age >= 18)
        {
            Console.WriteLine("អ្នកគ្រប់អាយុហើយ អាចចុះឈ្មោះបាន!");
        }
        else if (age < 0)
        {
            Console.WriteLine("អ្នកមិនទាន់កើតនៅឡើយទេ!");
        }
        else
        {
            Console.WriteLine("សូមអភ័យទោស! ត្រូវមានអាយុចាប់ពី 18 ឆ្នាំឡើងទៅ។");
        }
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
អ្នកគ្រប់អាយុហើយ អាចចុះឈ្មោះបាន!
```

### មេរៀនទី ១៣ — ការបំបែកជម្រើសដោយ Switch Statement (Switches)

`switch` គឺជាជម្រើសដ៏ស្អាត និងមានប្រសិទ្ធភាពជំនួសការសរសេរ `else if` ច្រើនដងពេក នៅពេលយើងប្រៀបធៀបអថេរតែមួយទៅនឹងតម្លៃជាក់លាក់ច្រើនករណី (`case`)។
- រាល់ `case` ដែលមានកូដខាងក្នុង ក្នុង C# **ដាច់ខាតត្រូវបញ្ចប់ដោយ `break;`** (ខុសពី JS ដែលភ្លេច `break` វាធ្លាក់ចុះក្រោម ក្នុង C# បើភ្លេច `break;` វានឹងលោត Error ជួយប្រាប់យើងភ្លាម!)។
- `default:` នឹងដំណើរការនៅពេលគ្មាន `case` ណាមួយត្រូវគ្នា។

```csharp
using System;

class Program
{
    static void Main()
    {
        string day = "Friday";

        switch (day)
        {
            case "Monday":
                Console.WriteLine("ថ្ងៃនេះគឺថ្ងៃចន្ទ — ចាប់ផ្តើមការងារថ្មី!");
                break;
            case "Friday":
                Console.WriteLine("ថ្ងៃនេះគឺថ្ងៃសុក្រ — ជិតដល់ថ្ងៃសម្រាកហើយ!");
                break;
            case "Saturday":
            case "Sunday":
                Console.WriteLine("ថ្ងៃចុងសប្តាហ៍ — សម្រាក និងរៀនកូដបន្ថែម!");
                break;
            default:
                Console.WriteLine(day + " គឺជាថ្ងៃធ្វើការធម្មតា។");
                break;
        }
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ថ្ងៃនេះគឺថ្ងៃសុក្រ — ជិតដល់ថ្ងៃសម្រាកហើយ!
```

### មេរៀនទី ១៤ — សញ្ញាតក្កវិទ្យាភ្ជាប់លក្ខខណ្ឌ (Logical Operators && និង ||)

**Logical Operators** ប្រើសម្រាប់ភ្ជាប់លក្ខខណ្ឌចាប់ពី ២ ឡើងទៅនៅក្នុង `if` តែមួយ (ដូចគ្នាបេះបិទនឹង JavaScript)៖
- `&&` (**AND — និង**) ៖ លក្ខខណ្ឌទាំងសងខាង **ត្រូវតែពិតទាំងពីរ** ទើបលទ្ធផលពិត។
- `||` (**OR — ឬ**) ៖ ឱ្យតែមានលក្ខខណ្ឌ **ណាមួយពិត** នោះលទ្ធផលពិតភ្លាម។

```csharp
using System;

class Program
{
    static void Main()
    {
        double temp = 24.5;

        if (temp >= 18 && temp <= 30)
        {
            Console.WriteLine("សីតុណ្ហភាព " + temp + "°C អាកាសធាតុល្មមស្រួលខ្លួនណាស់!");
        }
        else if (temp <= -20 || temp >= 45)
        {
            Console.WriteLine("ប្រយ័ត្ន! សីតុណ្ហភាពគ្រោះថ្នាក់ កុំចេញក្រៅផ្ទះ!");
        }
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
សីតុណ្ហភាព 24.5°C អាកាសធាតុល្មមស្រួលខ្លួនណាស់!
```

### មេរៀនទី ១៥ — ការរត់ជុំដដែលៗតាមលក្ខខណ្ឌ (While Loops)

`while loop` នឹងដំណើរការកូដដដែលៗជាបន្តបន្ទាប់ **ដរាបណាលក្ខខណ្ឌនៅតែពិត (`true`)**។
- គេនិយមប្រើ `while` នៅពេលយើងមិនដឹងចំនួនជុំពិតប្រាកដជាមុន (ឧទាហរណ៍៖ សួរឱ្យអ្នកប្រើវាយឈ្មោះម្តងហើយម្តងទៀត រហូតទាល់តែគេវាយឈ្មោះមិនទទេ!)។
- **ប្រយ័ត្ន៖** បើលក្ខខណ្ឌពិតរហូតគ្មានថ្ងៃក្លាយជា `false` វានឹងក្លាយជា **Infinite Loop** (គាំងកម្មវិធី)។

```csharp
using System;

class Program
{
    static void Main()
    {
        string name = "";

        while (name == "")
        {
            Console.Write("សូមបញ្ចូលឈ្មោះរបស់អ្នក: ");
            name = Console.ReadLine();
        }

        Console.WriteLine("\nសួស្តី " + name + "! អរគុណដែលបានបញ្ចូលឈ្មោះ។");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
សូមបញ្ចូលឈ្មោះរបស់អ្នក: សូមបញ្ចូលឈ្មោះរបស់អ្នក: 
សួស្តី Pheaktra! អរគុណដែលបានបញ្ចូលឈ្មោះ។
```

### មេរៀនទី ១៦ — ការរត់ជុំមានចំនួនកំណត់ច្បាស់លាស់ (For Loops)

`for loop` ប្រើនៅពេលយើងដឹងចំនួនជុំដែលត្រូវរត់ច្បាស់លាស់។ ទម្រង់របស់វាមាន ៣ ផ្នែកក្នុងវង់ក្រចក៖
`for (ចំណុចចាប់ផ្តើម; លក្ខខណ្ឌបន្ត; ការកើនឬថយជុំ)`

ឧទាហរណ៍៖ `for (int i = 5; i > 0; i--)` នឹងរាប់ថយក្រោយពី `5` ដល់ `1` រួចប្រកាស `"HAPPY NEW YEAR!"`។

```csharp
using System;

class Program
{
    static void Main()
    {
        // រាប់ឡើងម្តង 2 លេខ
        for (int i = 2; i <= 8; i += 2)
        {
            Console.WriteLine("ជុំរាប់ឡើង: " + i);
        }

        Console.WriteLine("--- រាប់ថយក្រោយឆ្លងឆ្នាំ ---");
        for (int i = 5; i > 0; i--)
        {
            Console.WriteLine(i + "...");
        }
        Console.WriteLine("HAPPY NEW YEAR!");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ជុំរាប់ឡើង: 2
ជុំរាប់ឡើង: 4
ជុំរាប់ឡើង: 6
ជុំរាប់ឡើង: 8
--- រាប់ថយក្រោយឆ្លងឆ្នាំ ---
5...
4...
3...
2...
1...
HAPPY NEW YEAR!
```

### មេរៀនទី ១៧ — ជុំ Loop ក្នុងជុំ Loop (Nested Loops)

**Nested Loop** គឺជាការដាក់ Loop មួយនៅខាងក្នុង Loop មួយទៀត។
- **Loop ខាងក្រៅ (`i`)** គ្រប់គ្រង **ជួរដេក (Rows)**។
- **Loop ខាងក្នុង (`j`)** គ្រប់គ្រង **ជួរឈរ (Columns)** ក្នុងជួរដេកនីមួយៗ។
គេប្រើវាច្រើនណាស់សម្រាប់គូរតារាង 2D, ក្រឡាអុក, ឬរៀបចំទិន្នន័យតារាង។

```csharp
using System;

class Program
{
    static void Main()
    {
        int rows = 3;
        int columns = 6;
        string symbol = "@";

        Console.WriteLine("គូរចតុកោណកែង " + rows + " ជួរដេក x " + columns + " ជួរឈរ:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                Console.Write(symbol + " ");
            }
            Console.WriteLine(); // ចុះបន្ទាត់ពេលចប់ ១ ជួរដេក
        }
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
គូរចតុកោណកែង 3 ជួរដេក x 6 ជួរឈរ:
@ @ @ @ @ @ 
@ @ @ @ @ @ 
@ @ @ @ @ @
```

### មេរៀនទី ១៨ — លំហាត់ហ្គេមទី ១៖ ហ្គេមទាយលេខសម្ងាត់ (Number Guessing Game)

ហ្គេមទី ១ របស់ Bro Code! កុំព្យូទ័រនឹងចាប់លេខសម្ងាត់មួយចន្លោះពី `1` ដល់ `100` ហើយអ្នកលេងត្រូវទាយរហូតដល់ត្រូវ៖
- បើទាយធំជាងលេខសម្ងាត់ កម្មវិធីប្រាប់ថា `"ធំពេកហើយ! (Too high)"`
- បើទាយតូចជាងលេខសម្ងាត់ កម្មវិធីប្រាប់ថា `"តូចពេកហើយ! (Too low)"`
- រាប់ចំនួនដងដែលបានទាយ (`guesses`) និងសួរថាចង់លេងម្តងទៀតឬអត់ (`Y/N`)។

```csharp
using System;

class Program
{
    static void Main()
    {
        Random random = new Random(7);
        bool playAgain = true;

        while (playAgain)
        {
            int number = random.Next(1, 101); // លេខសម្ងាត់ 1 - 100
            int guess = 0;
            int guesses = 0;

            Console.WriteLine("=== ហ្គេមទាយលេខសម្ងាត់ (1 - 100) ===");
            while (guess != number)
            {
                guess = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("អ្នកទាយលេខ: " + guess);

                if (guess > number)
                    Console.WriteLine(guess + " ធំជាងលេខសម្ងាត់! (Too high)");
                else if (guess < number)
                    Console.WriteLine(guess + " តូចជាងលេខសម្ងាត់! (Too low)");

                guesses++;
            }

            Console.WriteLine("អបអរសាទរ! លេខត្រឹមត្រូវគឺ: " + number);
            Console.WriteLine("អ្នកបានទាយសរុប: " + guesses + " ដង");
            Console.WriteLine("ចង់លេងម្តងទៀតទេ? (Y/N):");
            string response = Console.ReadLine().ToUpper();
            playAgain = (response == "Y");
        }
        Console.WriteLine("អរគុណសម្រាប់ការលេង!");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
=== ហ្គេមទាយលេខសម្ងាត់ (1 - 100) ===
អ្នកទាយលេខ: 50
50 ធំជាងលេខសម្ងាត់! (Too high)
អ្នកទាយលេខ: 25
25 តូចជាងលេខសម្ងាត់! (Too low)
អ្នកទាយលេខ: 39
អបអរសាទរ! លេខត្រឹមត្រូវគឺ: 39
អ្នកបានទាយសរុប: 3 ដង
ចង់លេងម្តងទៀតទេ? (Y/N):
អរគុណសម្រាប់ការលេង!
```

### មេរៀនទី ១៩ — លំហាត់ហ្គេមទី ២៖ ហ្គេមប៉ាវ-ស៊ីង-ស៊ុម (Rock-Paper-Scissors Game)

ហ្គេមទី ២៖ **ប៉ាវ-ស៊ីង-ស៊ុម (`ROCK`, `PAPER`, `SCISSORS`)** រវាងអ្នកលេង និងកុំព្យូទ័រ!
- កុំព្យូទ័រប្រើ `random.Next(1, 4)` ដើម្បីចាប់ជម្រើស `1=ROCK` (ថ្ម), `2=PAPER` (ក្រដាស), `3=SCISSORS` (កន្ត្រៃ)។
- យើងប្រើ `switch (player)` រួមជាមួយ `if / else` ខាងក្នុង ដើម្បីកាត់សេចក្តីថា **ឈ្នះ (You win!)**, **ចាញ់ (You lose!)**, ឬ **ស្មើគ្នា (It's a draw!)**។

```csharp
using System;

class Program
{
    static void Main()
    {
        Random random = new Random(2);
        bool playAgain = true;

        while (playAgain)
        {
            string player = "";
            string computer = "";

            while (player != "ROCK" && player != "PAPER" && player != "SCISSORS")
            {
                Console.WriteLine("ជ្រើសរើស ROCK, PAPER, ឬ SCISSORS:");
                player = Console.ReadLine().ToUpper();
            }

            switch (random.Next(1, 4))
            {
                case 1: computer = "ROCK"; break;
                case 2: computer = "PAPER"; break;
                case 3: computer = "SCISSORS"; break;
            }

            Console.WriteLine("អ្នកលេង: " + player + " vs កុំព្យូទ័រ: " + computer);

            if (player == computer)
                Console.WriteLine("លទ្ធផល៖ ស្មើគ្នា! (It's a draw!)");
            else if ((player == "ROCK" && computer == "SCISSORS") ||
                     (player == "PAPER" && computer == "ROCK") ||
                     (player == "SCISSORS" && computer == "PAPER"))
                Console.WriteLine("លទ្ធផល៖ អ្នកឈ្នះហើយ! (You win!)");
            else
                Console.WriteLine("លទ្ធផល៖ អ្នកចាញ់ហើយ! (You lose!)");

            Console.WriteLine("លេងម្តងទៀតទេ? (Y/N):");
            playAgain = (Console.ReadLine().ToUpper() == "Y");
        }
        Console.WriteLine("ចប់ហ្គេម សូមអរគុណ!");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ជ្រើសរើស ROCK, PAPER, ឬ SCISSORS:
អ្នកលេង: ROCK vs កុំព្យូទ័រ: SCISSORS
លទ្ធផល៖ អ្នកឈ្នះហើយ! (You win!)
លេងម្តងទៀតទេ? (Y/N):
ចប់ហ្គេម សូមអរគុណ!
```

### មេរៀនទី ២០ — លំហាត់ Project៖ ម៉ាស៊ីនគិតលេខ (Calculator Program)

បង្កើតម៉ាស៊ីនគិតលេខ Console ពេញលេញដោយប្រើ `do...while` loop និង `switch`៖
- បញ្ចូលលេខទី ១ (`num1`) និងលេខទី ២ (`num2`)
- ជ្រើសរើសសញ្ញាប្រមាណវិធី `+`, `-`, `*`, `/`
- គណនាលទ្ធផល និងអាចគណនាបន្តទៀតតាមចិត្ត!

```csharp
using System;

class Program
{
    static void Main()
    {
        do
        {
            Console.WriteLine("------------------");
            Console.WriteLine("កម្មវិធីម៉ាស៊ីនគិតលេខ C#");
            Console.WriteLine("------------------");

            double num1 = Convert.ToDouble(Console.ReadLine());
            double num2 = Convert.ToDouble(Console.ReadLine());
            string op = Console.ReadLine();

            switch (op)
            {
                case "+":
                    Console.WriteLine($"លទ្ធផល: {num1} + {num2} = " + (num1 + num2));
                    break;
                case "-":
                    Console.WriteLine($"លទ្ធផល: {num1} - {num2} = " + (num1 - num2));
                    break;
                case "*":
                    Console.WriteLine($"លទ្ធផល: {num1} * {num2} = " + (num1 * num2));
                    break;
                case "/":
                    Console.WriteLine($"លទ្ធផល: {num1} / {num2} = " + (num1 / num2));
                    break;
                default:
                    Console.WriteLine("សញ្ញាប្រមាណវិធីមិនត្រឹមត្រូវ!");
                    break;
            }

            Console.WriteLine("ចង់គណនាបន្តទៀតទេ? (Y/N):");
        } while (Console.ReadLine().ToUpper() == "Y");

        Console.WriteLine("ជម្រាបលា!");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
------------------
កម្មវិធីម៉ាស៊ីនគិតលេខ C#
------------------
លទ្ធផល: 15 * 4 = 60
ចង់គណនាបន្តទៀតទេ? (Y/N):
ជម្រាបលា!
```

---

## ផ្នែកទី ៣៖ Arrays, Methods & កំហុសកម្មវិធី (Arrays & Methods)

### មេរៀនទី ២១ — បញ្ជីផ្ទុកទិន្នន័យច្រើនតម្លៃ (Arrays)

**Array** គឺជាអថេរតែមួយដែលអាចផ្ទុកតម្លៃច្រើនក្នុងពេលតែមួយ។

> [!IMPORTANT] ភាពខុសគ្នារវាង Array ក្នុង C# និង JavaScript
> ១. ក្នុង **C#** ធាតុទាំងអស់ក្នុង Array ត្រូវតែមាន **ប្រភេទទិន្នន័យដូចគ្នា** (ឧ. `string[]` ដាក់បានតែអក្សរ)។
> ២. **ទំហំថេរ (Fixed Size)៖** ពេលបង្កើត Array មាន ៣ ធាតុហើយ មិនអាច `.push()` ថែមធាតុទី ៤ ដូច JS បានទេ (បើចង់ថែមដកសេរី យើងនឹងរៀន `List<T>` នៅមេរៀនទី ៤៤!)។
> ៣. សរសេរវង់ក្រចកកោង `{ "BMW", "Mustang" }` ជំនួស `[ ... ]` ពេលផ្តល់តម្លៃដំបូង។

```csharp
using System;

class Program
{
    static void Main()
    {
        // វិធីទី១៖ បង្កើត Array ព្រមជាមួយតម្លៃស្រាប់
        string[] cars = { "BMW", "Mustang", "Corvette" };

        // កែតម្លៃធាតុទី 0
        cars[0] = "Tesla";

        Console.WriteLine("ចំនួនឡានសរុប: " + cars.Length);
        for (int i = 0; i < cars.Length; i++)
        {
            Console.WriteLine("ឡានទី " + i + ": " + cars[i]);
        }
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ចំនួនឡានសរុប: 3
ឡានទី 0: Tesla
ឡានទី 1: Mustang
ឡានទី 2: Corvette
```

### មេរៀនទី ២២ — ការរត់លើគ្រប់ធាតុក្នុងបញ្ជីយ៉ាងខ្លីស្អាត (Foreach Loop)

`foreach` គឺជាវិធីខ្លី និងស្រួលអានបំផុតសម្រាប់ទាញយកធាតុម្តងមួយៗចេញពី Array ឬ List (ស្រដៀងនឹង `for (const car of cars)` ឬ `cars.forEach(...)` ក្នុង JavaScript)។
- **គុណសម្បត្តិ៖** កូដខ្លី ស្អាត មិនភ័យច្រឡំ Index ហួសព្រំដែន។
- **ដែនកំណត់៖** វារត់ពីដើមដល់ចប់ម្តងមួយៗជានិច្ច (បើចង់រត់បញ្ច្រាស ឬរំលងម្តង ២ ធាតុ ត្រូវប្រើ `for` loop ធម្មតា)។

```csharp
using System;

class Program
{
    static void Main()
    {
        string[] cars = { "Tesla", "Mustang", "Corvette", "Porsche" };

        foreach (string car in cars)
        {
            Console.WriteLine("ម៉ូដែលឡាន: " + car);
        }
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ម៉ូដែលឡាន: Tesla
ម៉ូដែលឡាន: Mustang
ម៉ូដែលឡាន: Corvette
ម៉ូដែលឡាន: Porsche
```

### មេរៀនទី ២៣ — ការបង្កើតមុខងារហៅប្រើឡើងវិញ (Methods)

**Method** នៅក្នុង C# គឺដូចគ្នានឹង **Function** នៅក្នុង JavaScript ដែរ — វាជាបណ្តុំកូដដែលយើងសរសេរតែម្តង ហើយអាចហៅប្រើ (Invoke) ប៉ុន្មានដងក៏បាន!
- **Parameters** គឺជាអថេរទទួលតម្លៃនៅក្បាល Method ដូចជា `(string birthdayBoy, int yearsOld)`។
- **Arguments** គឺជាតម្លៃពិតដែលយើងបោះចូលពេលហៅ Method ដូចជា `("Pheaktra", 21)`។
- `void` មានន័យថា Method នេះគ្រាន់តែធ្វើការងារប៉ុណ្ណោះ មិនបោះតម្លៃ (`return`) មកវិញទេ។

```csharp
using System;

class Program
{
    static void Main()
    {
        string name = "Pheaktra";
        int age = 21;

        SingHappyBirthday(name, age);
    }

    static void SingHappyBirthday(string birthdayBoy, int yearsOld)
    {
        Console.WriteLine("Happy birthday to you!");
        Console.WriteLine("Happy birthday dear " + birthdayBoy + "!");
        Console.WriteLine("អ្នកមានអាយុ " + yearsOld + " ឆ្នាំហើយ!");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
Happy birthday to you!
Happy birthday dear Pheaktra!
អ្នកមានអាយុ 21 ឆ្នាំហើយ!
```

### មេរៀនទី ២៤ — ការបញ្ជូនលទ្ធផលចេញពី Method (Return Keyword)

ពេលយើងចង់ឱ្យ Method គណនាអ្វីមួយ ហើយបោះលទ្ធផលត្រឡប់មកកន្លែងដែលបានហៅវាវិញ៖
1. ប្តូរពាក្យ `void` នៅក្បាល Method ទៅជា **ប្រភេទទិន្នន័យដែលត្រូវបោះមកវិញ** (ឧ. `static double Multiply(...)`)។
2. ប្រើពាក្យគន្លឹះ `return` តាមពីក្រោយដោយតម្លៃលទ្ធផល។

```csharp
using System;

class Program
{
    static void Main()
    {
        double x = 4.5;
        double y = 3.0;
        double result = Multiply(x, y);

        Console.WriteLine($"{x} * {y} = {result}");
    }

    static double Multiply(double a, double b)
    {
        return a * b;
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
4.5 * 3 = 13.5
```

### មេរៀនទី ២៥ — ការបង្កើត Method ឈ្មោះដូចគ្នាតែ Parameter ខុសគ្នា (Method Overloading)

**Method Overloading** គឺជាសមត្ថភាពពិសេសរបស់ C# (ដែល JavaScript គ្មាន!) ដែលអនុញ្ញាតឱ្យយើងបង្កើត Methods ច្រើន **មានឈ្មោះដូចគ្នាបេះបិទ** ដរាបណាចំនួន ឬប្រភេទរបស់ Parameters ខុសគ្នា!
- **Method Signature** = `ឈ្មោះ Method` + `Parameters`។
- បើយើងហៅ `Multiply(2, 3)` C# ដឹងដោយស្វ័យប្រវត្តិថាត្រូវប្រើ Method មាន ២ តម្លៃ។ បើហៅ `Multiply(2, 3, 4)` វាប្រើ Method មាន ៣ តម្លៃ!

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("គុណលេខ 2 តួ: " + Multiply(2, 3));
        Console.WriteLine("គុណលេខ 3 តួ: " + Multiply(2, 3, 4));
    }

    static double Multiply(double a, double b)
    {
        return a * b;
    }

    static double Multiply(double a, double b, double c)
    {
        return a * b * c;
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
គុណលេខ 2 តួ: 6
គុណលេខ 3 តួ: 24
```

### មេរៀនទី ២៦ — ការទទួលតម្លៃប៉ុន្មានក៏បានក្នុង Method តែមួយ (Params Keyword)

ជំនួសឱ្យការសរសេរ Method Overloading ច្រើនដងសម្រាប់បូកទំនិញ ២ មុខ, ៣ មុខ, ឬ ១០ មុខ យើងអាចប្រើពាក្យគន្លឹះ `params` (ស្រដៀង `...rest` ក្នុង JavaScript)!
- `static double CheckOut(params double[] prices)` អនុញ្ញាតឱ្យយើងបោះលេខប៉ុន្មានតួក៏បានចូលទៅក្នុង Method ហើយ C# នឹងប្រមូលវាដាក់ចូលជា Array `prices` ដោយស្វ័យប្រវត្តិ។

```csharp
using System;

class Program
{
    static void Main()
    {
        double total = CheckOut(3.99, 5.75, 15.00, 1.02);
        Console.WriteLine("ទឹកប្រាក់សរុបត្រូវបង់: $" + total);
    }

    static double CheckOut(params double[] prices)
    {
        double total = 0;
        foreach (double price in prices)
        {
            total += price;
        }
        return total;
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ទឹកប្រាក់សរុបត្រូវបង់: $25.76
```

### មេរៀនទី ២៧ — ការចាប់កំហុសកុំឱ្យរលត់កម្មវិធី (Exception Handling — try / catch / finally)

**Exception** គឺជាកំហុសដែលកើតឡើងពេលកម្មវិធីកំពុងដំណើរការ (ឧទាហរណ៍៖ អ្នកប្រើច្រឡំវាយអក្សរ `"pizza"` ចូលក្នុងប្រអប់លេខ ឬយកលេខចែកនឹងសូន្យ `0`)។ ដើម្បីការពារកុំឱ្យកម្មវិធីគាំង ឬបិទភ្លាមៗ គេប្រើ៖
- `try { ... }` ៖ ដាក់កូដណាដែលអាចប្រឈមនឹងកំហុស។
- `catch (FormatException)` ៖ ចាប់កំហុសពេលវាយខុសទម្រង់ (ដូចជាវាយអក្សរជំនួសលេខ)។
- `catch (DivideByZeroException)` ៖ ចាប់កំហុសពេលយកលេខគត់ចែកនឹង `0`។
- `finally { ... }` ៖ កូដក្នុងនេះ **តែងតែដំណើរការជានិច្ច** ទោះមាន Error ឬគ្មាន Error ក៏ដោយ!

```csharp
using System;

class Program
{
    static void Main()
    {
        try
        {
            int x = Convert.ToInt32(Console.ReadLine());
            int y = Convert.ToInt32(Console.ReadLine());
            int result = x / y;
            Console.WriteLine("លទ្ធផលចែក: " + result);
        }
        catch (FormatException)
        {
            Console.WriteLine("កំហុស៖ សូមបញ្ចូលតែលេខប៉ុណ្ណោះ ហាមវាយអក្សរ!");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("កំហុស៖ មិនអាចយកលេខចែកនឹងសូន្យ (0) បានឡើយ!");
        }
        finally
        {
            Console.WriteLine("អរគុណសម្រាប់ការប្រើប្រាស់កម្មវិធី! (finally)");
        }
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
កំហុស៖ មិនអាចយកលេខចែកនឹងសូន្យ (0) បានឡើយ!
អរគុណសម្រាប់ការប្រើប្រាស់កម្មវិធី! (finally)
```

### មេរៀនទី ២៨ — ការសរសេរលក្ខខណ្ឌខ្លី ១ បន្ទាត់ (Conditional / Ternary Operator)

**Conditional Operator (`? :`)** ប្រើសម្រាប់សរសេរ `if / else` ខ្លីត្រឹម ១ បន្ទាត់ (ដូច Ternary ក្នុង JavaScript បេះបិទ)៖
`លក្ខខណ្ឌ ? តម្លៃបើពិត : តម្លៃបើមិនពិត`

```csharp
using System;

class Program
{
    static void Main()
    {
        double temperature = 20;

        string message = (temperature >= 15)
            ? "អាកាសធាតុក្តៅល្មមនៅខាងក្រៅ!"
            : "អាកាសធាតុត្រជាក់ណាស់ ពាក់អាវរងាផង!";

        Console.WriteLine("សីតុណ្ហភាព " + temperature + "°C -> " + message);
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
សីតុណ្ហភាព 20°C -> អាកាសធាតុក្តៅល្មមនៅខាងក្រៅ!
```

### មេរៀនទី ២៩ — ការបញ្ចូលអថេរក្នុងអក្សរយ៉ាងស្អាត (String Interpolation — $"...")

**String Interpolation** អនុញ្ញាតឱ្យយើងស៊កអថេរចូលក្នុងអក្សរដោយផ្ទាល់ មិនបាច់ប្រើសញ្ញា `+` តគ្នារញ៉េរញ៉ៃទេ!
- ក្នុង **JavaScript** គេប្រើ Backticks `` `Hello ${name}` ``។
- ក្នុង **C#** គេដាក់សញ្ញាដុល្លារ `$` នៅពីមុខធ្មេញកណ្តុរ៖ `$"Hello {firstName} {lastName}"`។
- ពិសេសជាងនេះ៖ `{age,10}` នឹងទុកចន្លោះទទេ ១០ តួអក្សរសម្រាប់តម្រឹមជួរឱ្យស្អាត!

```csharp
using System;

class Program
{
    static void Main()
    {
        string firstName = "Leng";
        string lastName = "Sopheaktra";
        int age = 21;

        Console.WriteLine($"សួស្តី {firstName} {lastName}!");
        Console.WriteLine($"អ្នកមានអាយុ {age} ឆ្នាំ។");
        Console.WriteLine($"តម្រឹមស្តាំ 10 ខ្ទង់: [{age,10}]");
        Console.WriteLine($"តម្រឹមឆ្វេង 10 ខ្ទង់: [{age,-10}]");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
សួស្តី Leng Sopheaktra!
អ្នកមានអាយុ 21 ឆ្នាំ។
តម្រឹមស្តាំ 10 ខ្ទង់: [        21]
តម្រឹមឆ្វេង 10 ខ្ទង់: [21        ]
```

### មេរៀនទី ៣០ — តារាង Array ច្រើនវិមាត្រ / 2D Grid (Multidimensional Arrays)

**Multidimensional Array (`string[,]`)** គឺជា Array នៃ Array ដែលមានទម្រង់ជាតារាង **ជួរដេក និងជួរឈរ (Grid / Matrix)** ដូចជាចំណតឡាន ឬតារាងពិន្ទុ។
- `parkingLot.GetLength(0)` ៖ យកចំនួន **ជួរដេក (Rows)**។
- `parkingLot.GetLength(1)` ៖ យកចំនួន **ជួរឈរ (Columns)**។

```csharp
using System;

class Program
{
    static void Main()
    {
        string[,] parkingLot = {
            { "Mustang", "F-150", "Explorer" },
            { "Corvette", "Camaro", "Silverado" },
            { "Corolla", "Camry", "Rav4" }
        };

        // ប្តូរឡាននៅជួរដេកទី 0 ជួរឈរទី 2
        parkingLot[0, 2] = "Fusion";

        for (int i = 0; i < parkingLot.GetLength(0); i++)
        {
            for (int j = 0; j < parkingLot.GetLength(1); j++)
            {
                Console.Write(parkingLot[i, j].PadRight(12));
            }
            Console.WriteLine();
        }
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
Mustang     F-150       Fusion      
Corvette    Camaro      Silverado   
Corolla     Camry       Rav4
```

---

## ផ្នែកទី ៤៖ OOP — Classes, Objects & Constructors

### មេរៀនទី ៣១ — ការផ្តុំកូដតាមមុខងារជា Class (Classes)

**Class** គឺជាបណ្តុំកូដដែលទាក់ទងគ្នា ឬជា **ប្លង់មេ (Blueprint)** សម្រាប់បង្កើត Objects។
ក្នុងឧទាហរណ៍ដំបូងនេះ យើងបង្កើត `static class Messages` ដាច់ដោយឡែកមួយសម្រាប់ទុកតែមុខងារបង្ហាញសារស្វាគមន៍ ដើម្បីឱ្យកូដក្នុង `Program` មានរបៀបរៀបរយ និងងាយគ្រប់គ្រង។

```csharp
using System;

class Program
{
    static void Main()
    {
        Messages.Hello();
        Messages.Waiting();
        Messages.Bye();
    }
}

static class Messages
{
    public static void Hello()
    {
        Console.WriteLine("សួស្តី! ស្វាគមន៍មកកាន់ប្រព័ន្ធ C# OOP!");
    }
    public static void Waiting()
    {
        Console.WriteLine("កំពុងដំណើរការទិន្នន័យ សូមរង់ចាំ...");
    }
    public static void Bye()
    {
        Console.WriteLine("អរគុណ! ជួបគ្នាពេលក្រោយ!");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
សួស្តី! ស្វាគមន៍មកកាន់ប្រព័ន្ធ C# OOP!
កំពុងដំណើរការទិន្នន័យ សូមរង់ចាំ...
អរគុណ! ជួបគ្នាពេលក្រោយ!
```

### មេរៀនទី ៣២ — ការបង្កើតវត្ថុពិតចេញពី Class (Objects)

**Object** គឺជាវត្ថុដែលបង្កើតចេញពីពុម្ពគំរូ `Class` (ដូចជាប្លង់ផ្ទះ ១ អាចសង់ចេញជាផ្ទះពិតប្រាកដច្រើនខ្នង)។ Object នីមួយៗមាន៖
- **Fields (លក្ខណៈសម្បត្តិ — អ្វីដែលវាមាន)៖** ដូចជា `name`, `age`។
- **Methods (សកម្មភាព — អ្វីដែលវាធ្វើបាន)៖** ដូចជា `Eat()`, `Sleep()`។

```csharp
using System;

class Program
{
    static void Main()
    {
        Human human1 = new Human();
        human1.name = "Rick";
        human1.age = 65;

        Human human2 = new Human();
        human2.name = "Morty";
        human2.age = 16;

        human1.Eat();
        human1.Sleep();

        human2.Eat();
        human2.Sleep();
    }
}

class Human
{
    public string name;
    public int age;

    public void Eat()
    {
        Console.WriteLine($"{name} (អាយុ {age}) កំពុងញ៉ាំអាហារ។");
    }
    public void Sleep()
    {
        Console.WriteLine($"{name} កំពុងគេងសម្រាក។");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
Rick (អាយុ 65) កំពុងញ៉ាំអាហារ។
Rick កំពុងគេងសម្រាក។
Morty (អាយុ 16) កំពុងញ៉ាំអាហារ។
Morty កំពុងគេងសម្រាក។
```

### មេរៀនទី ៣៣ — មុខងារកំណត់តម្លៃដំបូងពេលបង្កើត Object (Constructors)

**Constructor** គឺជា Method ពិសេសនៅក្នុង Class ដែលមាន **ឈ្មោះដូចគ្នាបេះបិទនឹងឈ្មោះ Class** ហើយវានឹងដំណើរការដោយស្វ័យប្រវត្តិភ្លាមៗនៅពេលយើងសរសេរ `new Car(...)`។
- ជួយឱ្យយើងបោះតម្លៃដំបូងចូលក្នុងបន្ទាត់តែមួយ `new Car("Ford", "Mustang", 2024, "Red")` ដោយមិនបាច់សរសេរ `car1.make = ...` ម្តងមួយបន្ទាត់ដូចមុនឡើយ!

```csharp
using System;

class Program
{
    static void Main()
    {
        Car car1 = new Car("Ford", "Mustang", 2024, "ពណ៌ក្រហម");
        Car car2 = new Car("Chevy", "Corvette", 2025, "ពណ៌ខៀវ");

        car1.Drive();
        car2.Drive();
    }
}

class Car
{
    public string make;
    public string model;
    public int year;
    public string color;

    public Car(string make, string model, int year, string color)
    {
        this.make = make;
        this.model = model;
        this.year = year;
        this.color = color;
    }

    public void Drive()
    {
        Console.WriteLine($"អ្នកកំពុងបើកឡាន {make} {model} ឆ្នាំ {year} ({color})។");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
អ្នកកំពុងបើកឡាន Ford Mustang ឆ្នាំ 2024 (ពណ៌ក្រហម)។
អ្នកកំពុងបើកឡាន Chevy Corvette ឆ្នាំ 2025 (ពណ៌ខៀវ)។
```

### មេរៀនទី ៣៤ — សមាជិករួមរបស់ Class ទាំងមូល (Static Modifier)

ពាក្យគន្លឹះ `static` កំណត់ថា អថេរ ឬ Method នោះ **ជារបស់រួមនៃ Class ទាំងមូល** មិនមែនជារបស់ផ្ទាល់ខ្លួននៃ Object ណាមួយឡើយ។
- ឧទាហរណ៍៖ បើយើងដាក់ `public static int numberOfCars;` នោះរាល់ពេលបង្កើតឡានថ្មី `new Car(...)` ចំនួនរួម `Car.numberOfCars` នឹងកើនឡើងរួមគ្នាទាំងអស់!

```csharp
using System;

class Program
{
    static void Main()
    {
        Car car1 = new Car("Mustang");
        Car car2 = new Car("Corvette");
        Car car3 = new Car("Lambo");

        // ហៅតាមឈ្មោះ Class ផ្ទាល់ (Car.numberOfCars)
        Console.WriteLine("ចំនួនឡានបានបង្កើតសរុប: " + Car.numberOfCars);
        Car.StartRace();
    }
}

class Car
{
    public string model;
    public static int numberOfCars;

    public Car(string model)
    {
        this.model = model;
        numberOfCars++;
    }

    public static void StartRace()
    {
        Console.WriteLine("ការប្រណាំងឡានទាំងអស់បានចាប់ផ្តើមហើយ!");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ចំនួនឡានបានបង្កើតសរុប: 3
ការប្រណាំងឡានទាំងអស់បានចាប់ផ្តើមហើយ!
```

### មេរៀនទី ៣៥ — ការបង្កើត Constructor ច្រើនជម្រើសក្នុង Class តែមួយ (Overloaded Constructors)

ដូច Method Overloading ដែរ Class តែមួយអាចមាន **Constructors ច្រើន** ដែលទទួលចំនួន Parameters ខុសៗគ្នា!
- ឧទាហរណ៍ល្បីរបស់ Bro Code៖ ភីហ្សា (`Pizza`) ខ្លះកម្ម៉ង់ពេញគ្រឿង (នំប៉័ង + ទឹកជ្រលក់ + ឈីស + Topping) ឯខ្លះកម្ម៉ង់អត់ Topping ឬឈីសសុទ្ធ។

```csharp
using System;

class Program
{
    static void Main()
    {
        Pizza p1 = new Pizza("សំបកក្រាស់", "ទឹកប៉េងប៉ោះ", "Mozzarella", "Pepperoni");
        Pizza p2 = new Pizza("សំបកស្តើង", "ទឹកប៉េងប៉ោះ", "Cheddar");

        p1.ShowPizza();
        p2.ShowPizza();
    }
}

class Pizza
{
    string bread, sauce, cheese, topping;

    public Pizza(string bread, string sauce, string cheese)
    {
        this.bread = bread;
        this.sauce = sauce;
        this.cheese = cheese;
        this.topping = "គ្មាន Topping បន្ថែម";
    }

    public Pizza(string bread, string sauce, string cheese, string topping)
    {
        this.bread = bread;
        this.sauce = sauce;
        this.cheese = cheese;
        this.topping = topping;
    }

    public void ShowPizza()
    {
        Console.WriteLine($"ភីហ្សា៖ {bread} | {sauce} | {cheese} | {topping}");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ភីហ្សា៖ សំបកក្រាស់ | ទឹកប៉េងប៉ោះ | Mozzarella | Pepperoni
ភីហ្សា៖ សំបកស្តើង | ទឹកប៉េងប៉ោះ | Cheddar | គ្មាន Topping បន្ថែម
```

---

## ផ្នែកទី ៥៖ OOP កម្រិតខ្ពស់ — Inheritance, Polymorphism & Interfaces

### មេរៀនទី ៣៦ — ការផ្ទេរមរតកកូដពី Class មេទៅ Class កូន (Inheritance)

**Inheritance (ការស្នងមរតក)** អនុញ្ញាតឱ្យ Class កូន (Child Class) ទទួលបាន Fields និង Methods ទាំងអស់ពី Class មេ (Parent Class) ដោយប្រើសញ្ញា `:` (ឧ. `class Car : Vehicle`)។
- ជួយកុំឱ្យយើងសរសេរកូដ `speed` និង `Go()` ដដែលៗនៅក្នុង `Car`, `Bicycle`, និង `Boat`!

```mermaid
flowchart TD
  V["Vehicle (Class មេ: speed, Go())"] --> C["Car : Vehicle (wheels = 4)"]
  V --> B["Bicycle : Vehicle (wheels = 2)"]
  V --> T["Boat : Vehicle (wheels = 0)"]
```

```csharp
using System;

class Program
{
    static void Main()
    {
        Car car = new Car();
        Bicycle bicycle = new Bicycle();
        Boat boat = new Boat();

        Console.WriteLine($"ឡានមានកង់: {car.wheels} | ល្បឿនដើម: {car.speed}");
        car.Go();
        Console.WriteLine($"កង់មានកង់: {bicycle.wheels} | ទូកមានកង់: {boat.wheels}");
    }
}

class Vehicle
{
    public int speed = 0;
    public void Go()
    {
        Console.WriteLine("យានជំនិះនេះកំពុងធ្វើដំណើរទៅមុខ!");
    }
}

class Car : Vehicle { public int wheels = 4; }
class Bicycle : Vehicle { public int wheels = 2; }
class Boat : Vehicle { public int wheels = 0; }
```

**លទ្ធផល Output (.NET 9):**
```text
ឡានមានកង់: 4 | ល្បឿនដើម: 0
យានជំនិះនេះកំពុងធ្វើដំណើរទៅមុខ!
កង់មានកង់: 2 | ទូកមានកង់: 0
```

### មេរៀនទី ៣៧ — Class អរូបីការពារមិនឱ្យបង្កើត Object ផ្ទាល់ (Abstract Classes)

ពេលខ្លះ Class មេដូចជា `Vehicle` (យានជំនិះទូទៅ) គ្រាន់តែជាគំនិតរួមប៉ុណ្ណោះ — ក្នុងពិភពពិត គេទិញ **ឡាន**, **ម៉ូតូ**, ឬ **ទូក** មិនមែនទិញ «យានជំនិះទទេៗមិនដឹងប្រភេទ» ឡើយ!
- ការដាក់ `abstract class Vehicle` នឹង **ហាមឃាត់មិនឱ្យនរណាសរសេរ `new Vehicle()` ដោយផ្ទាល់** ដើម្បីសុវត្ថិភាពរចនាសម្ព័ន្ធកូដ។

```csharp
using System;

class Program
{
    static void Main()
    {
        Car car = new Car();
        // Vehicle v = new Vehicle(); // Error! មិនអាច new Abstract class បានទេ!

        Console.WriteLine("បង្កើត Car ចេញពី abstract Vehicle បានជោគជ័យ (អតិបរមា " + car.maxSpeed + " km/h)");
    }
}

abstract class Vehicle
{
    public int speed = 0;
}

class Car : Vehicle
{
    public int maxSpeed = 240;
}
```

**លទ្ធផល Output (.NET 9):**
```text
បង្កើត Car ចេញពី abstract Vehicle បានជោគជ័យ (អតិបរមា 240 km/h)
```

### មេរៀនទី ៣៨ — ការដាក់ Objects ច្រើនចូលក្នុង Array តែមួយ (Array of Objects)

ក្រៅពី `int[]` និង `string[]` យើងក៏អាចបង្កើត Array សម្រាប់ផ្ទុក Objects ដែលយើងបង្កើតខ្លួនឯងបានដែរ! ឧទាហរណ៍៖ យានដ្ឋាន `Car[] garage` ផ្ទុកឡាន `Car` ចំនួន ៣ គ្រឿង។

```csharp
using System;

class Program
{
    static void Main()
    {
        Car[] garage = {
            new Car("Mustang"),
            new Car("Corvette"),
            new Car("Lambo")
        };

        foreach (Car car in garage)
        {
            Console.WriteLine("ឡានក្នុងយានដ្ឋាន: " + car.model);
        }
    }
}

class Car
{
    public string model;
    public Car(string model) { this.model = model; }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ឡានក្នុងយានដ្ឋាន: Mustang
ឡានក្នុងយានដ្ឋាន: Corvette
ឡានក្នុងយានដ្ឋាន: Lambo
```

### មេរៀនទី ៣៩ — ការបោះ Object ចូលក្នុង Method និងចម្លង Object (Objects as Arguments)

យើងអាចបោះ Object ទាំងមូលចូលទៅក្នុង Method ជា Parameter (ឧ. បោះឡានចូលហាងបាញ់ថ្នាំ `ChangeColor(car1, "Silver")`) ឬឱ្យ Method បង្កើត និង Return Object ថ្មីចេញមកវិញ (`Copy(car1)`)។

```csharp
using System;

class Program
{
    static void Main()
    {
        Car car1 = new Car("Mustang", "Red");
        ChangeColor(car1, "Silver"); // ប្តូរពណ៌ car1

        Car car2 = Copy(car1);       // ចម្លងចេញជា Object ថ្មីមួយទៀត

        Console.WriteLine($"Car 1: {car1.model} ({car1.color})");
        Console.WriteLine($"Car 2 (Copied): {car2.model} ({car2.color})");
    }

    public static void ChangeColor(Car car, string color)
    {
        car.color = color;
    }

    public static Car Copy(Car car)
    {
        return new Car(car.model, car.color);
    }
}

class Car
{
    public string model, color;
    public Car(string model, string color)
    {
        this.model = model;
        this.color = color;
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
Car 1: Mustang (Silver)
Car 2 (Copied): Mustang (Silver)
```

### មេរៀនទី ៤០ — ការកែច្នៃ Method របស់មេឱ្យសមនឹងកូននីមួយៗ (Method Overriding)

**Method Overriding** អនុញ្ញាតឱ្យ Class កូនកែប្រែសកម្មភាព Method ដែលទទួលបានពីមេ ឱ្យមានលក្ខណៈផ្ទាល់ខ្លួន៖
1. នៅលើ Method របស់ Class មេ ត្រូវដាក់ពាក្យ `virtual` (អនុញ្ញាតឱ្យកូនកែបាន)។
2. នៅលើ Method របស់ Class កូន ត្រូវដាក់ពាក្យ `override` (សរសេរជាន់ពីលើ)។

```csharp
using System;

class Program
{
    static void Main()
    {
        Dog dog = new Dog();
        Cat cat = new Cat();

        dog.Speak();
        cat.Speak();
    }
}

class Animal
{
    public virtual void Speak()
    {
        Console.WriteLine("សត្វបញ្ចេញសំឡេង *brrr*");
    }
}

class Dog : Animal
{
    public override void Speak()
    {
        Console.WriteLine("ឆ្កែព្រុស៖ វ៉ូស! វ៉ូស! (Woof!)");
    }
}

class Cat : Animal
{
    public override void Speak()
    {
        Console.WriteLine("ឆ្មាស្រែក៖ ម៉्याव! (Meow!)");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ឆ្កែព្រុស៖ វ៉ូស! វ៉ូស! (Woof!)
ឆ្មាស្រែក៖ ម៉्याव! (Meow!)
```

### មេរៀនទី ៤១ — ការបម្លែង Object ជាអក្សរស្អាតដោយស្វ័យប្រវត្តិ (ToString Method)

តាមធម្មតា បើអ្នកសរសេរ `Console.WriteLine(car)` C# នឹងបង្ហាញតែឈ្មោះ Class ទទេៗ។ ប៉ុន្តែបើយើង `override` មុខងារ `ToString()` នៅក្នុង Class នោះរាល់ពេលយើងបោះ `car` ចូល `Console.WriteLine(car)` វានឹងបង្ហាញព័ត៌មានលម្អិតរបស់ Object នោះយ៉ាងស្អាតភ្លាមៗ!

```csharp
using System;

class Program
{
    static void Main()
    {
        Car car = new Car("Chevy", "Corvette", 2024, "Blue");
        Console.WriteLine(car); // ហៅ car.ToString() ដោយស្វ័យប្រវត្តិ!
    }
}

class Car
{
    string make, model, color;
    int year;

    public Car(string make, string model, int year, string color)
    {
        this.make = make; this.model = model; this.year = year; this.color = color;
    }

    public override string ToString()
    {
        return $"រថយន្ត៖ {make} {model} ({year}) - ពណ៌ {color}";
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
រថយន្ត៖ Chevy Corvette (2024) - ពណ៌ Blue
```

### មេរៀនទី ៤២ — ពហុទម្រង់៖ Object ច្រើនប្រភេទស្ថិតក្រោមមេតែមួយ (Polymorphism)

**Polymorphism** មកពីភាសាក្រិក (`Poly` = ច្រើន, `Morph` = ទម្រង់) មានន័យថា Object មួយអាចដើរតួជាច្រើនប្រភេទបាន៖ ឧទាហរណ៍ `Car` គឺជា `Car` ផង និងជា `Vehicle` ផង!
- ដូច្នេះ យើងអាចប្រមូល `Car`, `Bicycle`, និង `Boat` ដាក់ចូលក្នុង Array តែមួយ `Vehicle[] vehicles` រួចប្រើ Loop ហៅ `v.Go()` ព្រមគ្នាបានយ៉ាងអស្ចារ្យ!

```csharp
using System;

class Program
{
    static void Main()
    {
        Vehicle[] vehicles = { new Car(), new Bicycle(), new Boat() };

        foreach (Vehicle v in vehicles)
        {
            v.Go();
        }
    }
}

class Vehicle { public virtual void Go() { } }
class Car : Vehicle { public override void Go() { Console.WriteLine("ឡានកំពុងបើកបរលើផ្លូវជាតិ!"); } }
class Bicycle : Vehicle { public override void Go() { Console.WriteLine("កង់កំពុងធាក់លើផ្លូវកង់!"); } }
class Boat : Vehicle { public override void Go() { Console.WriteLine("ទូកកំពុងបើកលើផ្ទៃទឹក!"); } }
```

**លទ្ធផល Output (.NET 9):**
```text
ឡានកំពុងបើកបរលើផ្លូវជាតិ!
កង់កំពុងធាក់លើផ្លូវកង់!
ទូកកំពុងបើកលើផ្ទៃទឹក!
```

### មេរៀនទី ៤៣ — កិច្ចសន្យាកំណត់មុខងារត្រូវធ្វើ (Interfaces)

**Interface** គឺជា «កិច្ចសន្យា (Contract)» ដែលប្រកាសថាតើ Class មួយ **ត្រូវតែមាន Method អ្វីខ្លះ** តែទុកឱ្យ Class នីមួយៗសរសេរកូដខាងក្នុងដោយខ្លួនឯង។
- ក្នុង C# Class មួយអាចស្នងមរតកពី Class មេបានតែ **១** ប៉ុណ្ណោះ ប៉ុន្តែអាចប្រើ **Interfaces ច្រើនក្នុងពេលតែមួយ** បាន! (ឧទាហរណ៍៖ ត្រី `Fish : IPrey, IPredator` គឺជាចំណីរបស់ត្រីធំផង និងជាអ្នកប្រមាញ់ត្រីតូចផង!)

```csharp
using System;

class Program
{
    static void Main()
    {
        Rabbit rabbit = new Rabbit();
        Hawk hawk = new Hawk();
        Fish fish = new Fish();

        rabbit.Flee();
        hawk.Hunt();
        fish.Flee();
        fish.Hunt();
    }
}

interface IPrey { void Flee(); }
interface IPredator { void Hunt(); }

class Rabbit : IPrey
{
    public void Flee() { Console.WriteLine("ទន្សាយរត់គេចខ្លួនយ៉ាងលឿន!"); }
}

class Hawk : IPredator
{
    public void Hunt() { Console.WriteLine("ស្ទាំងកំពុងហើរប្រមាញ់ចំណី!"); }
}

class Fish : IPrey, IPredator
{
    public void Flee() { Console.WriteLine("ត្រីហែលគេចពីត្រីធំ!"); }
    public void Hunt() { Console.WriteLine("ត្រីកំពុងដេញស៊ីត្រីតូចជាង!"); }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ទន្សាយរត់គេចខ្លួនយ៉ាងលឿន!
ស្ទាំងកំពុងហើរប្រមាញ់ចំណី!
ត្រីហែលគេចពីត្រីធំ!
ត្រីកំពុងដេញស៊ីត្រីតូចជាង!
```

---

## ផ្នែកទី ៦៖ Lists, Properties, Enums, Generics & Multithreading

### មេរៀនទី ៤៤ — បញ្ជីទិន្នន័យបត់បែនបន្ថែម/លុបបានតាមចិត្ត (Lists — List<T>)

`List<T>` (មកពី `System.Collections.Generic`) គឺជាបញ្ជីទិន្នន័យដែល **អាចរីក ឬរួមទំហំដោយស្វ័យប្រវត្តិ** (ដូច Array នៅក្នុង JavaScript បេះបិទ)!
- `.Add("pizza")` ៖ បន្ថែមធាតុថ្មីទៅខាងចុង (ដូច `.push()` ក្នុង JS)
- `.Remove("fries")` ៖ លុបធាតុចេញ
- `.Insert(0, "sushi")` ៖ ស៊កធាតុចូលតាមទីតាំង
- `.Count` ៖ រាប់ចំនួនធាតុសរុបក្នុង List
- `.Sort()` / `.Reverse()` / `.Contains(...)`

```csharp
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> food = new List<string>();
        food.Add("Pizza");
        food.Add("Hamburger");
        food.Add("Hotdog");
        food.Add("Fries");

        food.Remove("Fries");
        food.Insert(0, "Sushi");

        Console.WriteLine("ចំនួនមុខម្ហូបសរុប: " + food.Count);
        Console.WriteLine("មាន Pizza ទេ? " + food.Contains("Pizza"));

        foreach (string item in food)
        {
            Console.WriteLine("- " + item);
        }
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ចំនួនមុខម្ហូបសរុប: 4
មាន Pizza ទេ? True
- Sushi
- Pizza
- Hamburger
- Hotdog
```

### មេរៀនទី ៤៥ — ការផ្ទុក Objects ជាបញ្ជី List (List of Objects)

ក្នុងការធ្វើ Project ជាក់ស្តែង (ដូចជាបញ្ជីសិស្ស ផលិតផល ឬអ្នកលេងហ្គេម) គេស្ទើរតែតែងតែប្រើ `List<Player>` ឬ `List<Product>` ជានិច្ច ព្រោះយើងអាចបន្ថែម Object ថ្មីចូលគ្រប់ពេលដោយ `players.Add(new Player("Chad"))`។

```csharp
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Player> players = new List<Player>();

        players.Add(new Player("Chad"));
        players.Add(new Player("Steve"));
        players.Add(new Player("Karen"));

        foreach (Player player in players)
        {
            Console.WriteLine(player);
        }
    }
}

class Player
{
    public string username;
    public Player(string username) { this.username = username; }
    public override string ToString() { return "អ្នកលេង៖ " + username; }
}
```

**លទ្ធផល Output (.NET 9):**
```text
អ្នកលេង៖ Chad
អ្នកលេង៖ Steve
អ្នកលេង៖ Karen
```

### មេរៀនទី ៤៦ — ការការពារទិន្នន័យដោយ Getters & Setters (Encapsulation)

**Getters & Setters (Properties)** ជួយការពារសុវត្ថិភាពទិន្នន័យក្នុង Class៖
- លាក់ Field ដើមជា `private int speed;` កុំឱ្យខាងក្រៅកែផ្តេសផ្តាស។
- `get` ៖ សម្រាប់អានតម្លៃចេញ។
- `set` ៖ សម្រាប់ត្រួតពិនិត្យតម្លៃថ្មី (`value`) មុនអនុញ្ញាតឱ្យរក្សាទុក (ឧទាហរណ៍៖ បើបញ្ចូលល្បឿនឡានលើស `500` ឱ្យទប់ត្រឹម `500` ជានិច្ច!)។

```csharp
using System;

class Program
{
    static void Main()
    {
        Car car = new Car(400);
        car.Speed = 1000000; // ព្យាយាមដាក់ល្បឿនហួសកំណត់ តែ Setter ជួយទប់ត្រឹម 500!

        Console.WriteLine("ល្បឿនឡានពិតប្រាកដ: " + car.Speed + " km/h");
    }
}

class Car
{
    private int speed;

    public Car(int speed)
    {
        Speed = speed;
    }

    public int Speed
    {
        get { return speed; }
        set
        {
            if (value > 500) speed = 500;
            else speed = value;
        }
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ល្បឿនឡានពិតប្រាកដ: 500 km/h
```

### មេរៀនទី ៤៧ — ការសរសេរ Property ខ្លីស្វ័យប្រវត្តិ (Auto-Implemented Properties)

ប្រសិនបើយើងមិនត្រូវការសរសេរលក្ខខណ្ឌឆែកពិសេសនៅក្នុង `get` ឬ `set` ទេ C# ផ្តល់ផ្លូវកាត់ដ៏ខ្លីត្រឹម ១ បន្ទាត់គឺ៖
`public string Model { get; set; }`
អ្នកនឹងឃើញទម្រង់ `{ get; set; }` នេះនៅគ្រប់ Project C# និង ASP.NET Web API ទាំងអស់!

```csharp
using System;

class Program
{
    static void Main()
    {
        Car car = new Car("Porsche 911");
        Console.WriteLine("ម៉ូដែលរថយន្ត: " + car.Model);
    }
}

class Car
{
    public string Model { get; set; }

    public Car(string model)
    {
        this.Model = model;
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ម៉ូដែលរថយន្ត: Porsche 911
```

### មេរៀនទី ៤៨ — សំណុំឈ្មោះតម្លៃថេរមានលេខកូដ (Enums)

**Enum (Enumeration)** គឺជាប្រភេទពិសេសសម្រាប់ដាក់ឈ្មោះឱ្យសំណុំតម្លៃថេរជាលេខគត់ ដើម្បីឱ្យកូដងាយអាន និងមិនច្រឡំវាយអក្សរខុស (ដូចជាឈ្មោះភព ថ្ងៃក្នុងសប្តាហ៍ ឬស្ថានភាព Order៖ `Pending`, `Paid`, `Cancelled`)។
- `.ToString()` យកឈ្មោះ Enum ជាអក្សរ។
- `(int)PlanetRadius.Earth` ទាញយកលេខគត់របស់វា (`6371` km)។

```csharp
using System;

class Program
{
    static void Main()
    {
        string name = PlanetRadius.Earth.ToString();
        int radius = (int)PlanetRadius.Earth;
        double volume = Volume(PlanetRadius.Earth);

        Console.WriteLine($"ភព៖ {name}");
        Console.WriteLine($"កាំភពផែនដី៖ {radius} km");
        Console.WriteLine($"មាឌភពផែនដី៖ {Math.Round(volume)} km^3");
    }

    public static double Volume(PlanetRadius radius)
    {
        return (4.0 / 3.0) * Math.PI * Math.Pow((int)radius, 3);
    }
}

enum PlanetRadius
{
    Mercury = 2439,
    Venus = 6051,
    Earth = 6371,
    Mars = 3389
}
```

**លទ្ធផល Output (.NET 9):**
```text
ភព៖ Earth
កាំភពផែនដី៖ 6371 km
មាឌភពផែនដី៖ 1083206916846 km^3
```

### មេរៀនទី ៤៩ — កូដបត់បែនប្រើបានគ្រប់ប្រភេទទិន្នន័យ (Generics — <T>)

**Generics (`<T>`)** អនុញ្ញាតឱ្យយើងសរសេរ Method ឬ Class **តែមួយដង** តែអាចទទួលយកគ្រប់ប្រភេទទិន្នន័យទាំងអស់ (`int`, `double`, `string`, Object...) ដោយរក្សាសុវត្ថិភាពប្រភេទទិន្នន័យ 100%!
- គ្រាន់តែបន្ថែម `<Thing>` ឬ `<T>` នៅក្រោយឈ្មោះ Method៖ `public static void DisplayElements<T>(T[] array)`។

```csharp
using System;

class Program
{
    static void Main()
    {
        int[] intArray = { 1, 2, 3 };
        double[] doubleArray = { 1.5, 2.5, 3.5 };
        string[] stringArray = { "កាហ្វេ", "តែបៃតង", "ទឹកក្រូច" };

        DisplayElements(intArray);
        DisplayElements(doubleArray);
        DisplayElements(stringArray);
    }

    public static void DisplayElements<T>(T[] array)
    {
        foreach (T item in array)
        {
            Console.Write(item + "  ");
        }
        Console.WriteLine();
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
1  2  3  
1.5  2.5  3.5  
កាហ្វេ  តែបៃតង  ទឹកក្រូច
```

### មេរៀនទី ៥០ — ការដំណើរការការងារច្រើនក្នុងពេលតែមួយ (Multithreading)

**Thread** គឺជាផ្លូវដំណើរការរបស់កម្មវិធី។ តាមធម្មតា កម្មវិធីមាន `Main Thread` តែមួយដែលធ្វើការម្តងមួយជំហាន។
**Multithreading (`using System.Threading;`)** អនុញ្ញាតឱ្យយើងបំបែក `Thread` ច្រើនឱ្យ **រត់ទន្ទឹមគ្នាក្នុងពេលតែមួយ** (ឧទាហរណ៍៖ `Timer #1` រាប់ថយក្រោយ ខណៈពេលដែល `Timer #2` រាប់ឡើងលើក្នុងពេលជាមួយគ្នា!)។

```csharp
using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Thread mainThread = Thread.CurrentThread;
        mainThread.Name = "Main Thread";

        Thread thread1 = new Thread(() => CountDown("Timer #1"));
        Thread thread2 = new Thread(() => CountUp("Timer #2"));

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();
        Console.WriteLine(mainThread.Name + " បានបញ្ចប់ការងារទាំងអស់!");
    }

    public static void CountDown(string name)
    {
        for (int i = 3; i >= 1; i--)
        {
            Console.WriteLine($"{name} រាប់ថយ៖ {i} វិនាទី");
            Thread.Sleep(50);
        }
    }

    public static void CountUp(string name)
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{name} រាប់ឡើង៖ {i} វិនាទី");
            Thread.Sleep(50);
        }
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
Timer #1 រាប់ថយ៖ 3 វិនាទី
Timer #2 រាប់ឡើង៖ 1 វិនាទី
Timer #1 រាប់ថយ៖ 2 វិនាទី
Timer #2 រាប់ឡើង៖ 2 វិនាទី
Timer #2 រាប់ឡើង៖ 3 វិនាទី
Timer #1 រាប់ថយ៖ 1 វិនាទី
Main Thread បានបញ្ចប់ការងារទាំងអស់!
```

---

## ផ្នែកទី ៧៖ Capstone Project សរុប C# OOP

### Project សរុបចុងក្រោយ — ប្រព័ន្ធគ្រប់គ្រងហាងកាហ្វេ C# OOP (Coffee POS Capstone)

សូមអបអរសាទរដែលបានរៀនចប់គ្រប់ **៥០ មេរៀនពេញលេញ** ពីវគ្គ C# Full Course របស់ Bro Code!
នៅក្នុង **Capstone Project** នេះ យើងយកចំណេះដឹងសំខាន់ៗទាំងអស់មកបញ្ចូលគ្នាបង្កើតជា **ប្រព័ន្ធគិតលុយហាងកាហ្វេ (Coffee Shop POS)**៖
1. `enum Category` សម្រាប់បែងចែកប្រភេទទំនិញ (`Coffee`, `Tea`, `Bakery`)
2. `class Product` ប្រើ **Auto-Implemented Properties (`{ get; set; }`)**, **Constructor**, និង `override ToString()`
3. `List<Product>` សម្រាប់ផ្ទុកបញ្ជីមុខទំនិញក្នុងកន្ត្រក
4. **Methods**, `foreach`, **String Interpolation (`$"..."`)**, និងការគណនាបញ្ចុះតម្លៃស្វ័យប្រវត្តិ!

```csharp
using System;
using System.Collections.Generic;

enum Category { Coffee, Tea, Bakery }

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Category Type { get; set; }
    public double Price { get; set; }
    public int Qty { get; set; }

    public Product(int id, string name, Category type, double price, int qty)
    {
        Id = id; Name = name; Type = type; Price = price; Qty = qty;
    }

    public double SubTotal()
    {
        return Price * Qty;
    }

    public override string ToString()
    {
        return $"#{Id} {Name,-16} [{Type,-6}] ${Price:F2} x {Qty} = ${SubTotal():F2}";
    }
}

class Program
{
    static void Main()
    {
        List<Product> cart = new List<Product>
        {
            new Product(1, "Iced Latte", Category.Coffee, 2.50, 2),
            new Product(2, "Matcha Frappe", Category.Tea, 3.25, 1),
            new Product(3, "Croissant", Category.Bakery, 1.90, 2)
        };

        Console.WriteLine("================================================");
        Console.WriteLine("       វិក្កយបត្រហាងកាហ្វេ V.Y-CAFE POS (C#)");
        Console.WriteLine("================================================");

        double grandTotal = 0;
        foreach (Product item in cart)
        {
            Console.WriteLine(item);
            grandTotal += item.SubTotal();
        }

        double discount = (grandTotal >= 10.0) ? grandTotal * 0.10 : 0.0;
        double finalPay = grandTotal - discount;

        Console.WriteLine("------------------------------------------------");
        Console.WriteLine($"សរុបដើម (Subtotal):   ${grandTotal:F2}");
        Console.WriteLine($"បញ្ចុះតម្លៃ (10%):     -${discount:F2}");
        Console.WriteLine($"ប្រាក់ត្រូវបង់សរុប:     ${finalPay:F2}");
        Console.WriteLine("================================================");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
================================================
       វិក្កយបត្រហាងកាហ្វេ V.Y-CAFE POS (C#)
================================================
#1 Iced Latte       [Coffee] $2.50 x 2 = $5.00
#2 Matcha Frappe    [Tea   ] $3.25 x 1 = $3.25
#3 Croissant        [Bakery] $1.90 x 2 = $3.80
------------------------------------------------
សរុបដើម (Subtotal):   $12.05
បញ្ចុះតម្លៃ (10%):     -$1.21
ប្រាក់ត្រូវបង់សរុប:     $10.85
================================================
```

---

## ផ្នែកទី ៨៖ C# កម្រិតខ្ពស់ — LINQ, Lambda, Async/Await & JSON

### មេរៀនទី ៥២ — ការការពារកំហុសទិន្នន័យទទេ (Nullable Types int?, ?. និង ??)

កំហុសដែលជួបញឹកញាប់បំផុតក្នុង C# ពេលធ្វើការជាមួយ Database គឺ `NullReferenceException` (ពេលជួរឈរក្នុង Database មានតម្លៃ `NULL`)។
- `int? discount = null;` ៖ សញ្ញា `?` អនុញ្ញាតឱ្យ `int`, `double`, `bool` អាចទទួលតម្លៃ `null` បាន។
- `customer?.Name` ៖ ឆែកសុវត្ថិភាព បើ `customer` ជា `null` មិនគាំងកម្មវិធីទេ។
- `discount ?? 0` ៖ បើ `discount` ជា `null` ឱ្យយកលេខ `0` ជំនួសភ្លាម!

```csharp
using System;

class Program
{
    static void Main()
    {
        int? dbDiscount = null;
        string dbRemark = null;

        int finalDiscount = dbDiscount ?? 0;
        string remark = dbRemark ?? "គ្មានកំណត់សម្គាល់";

        Console.WriteLine($"បញ្ចុះតម្លៃ (ក្រោយការពារ null): {finalDiscount}%");
        Console.WriteLine($"ចំណាំ: {remark}");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
បញ្ចុះតម្លៃ (ក្រោយការពារ null): 0%
ចំណាំ: គ្មានកំណត់សម្គាល់
```

### មេរៀនទី ៥៣ — មុខងារខ្លី Lambda (=>), Action និង Func

**Lambda Expression (`x => x * 2`)** ក្នុង C# គឺដូចគ្នាបេះបិទនឹង **Arrow Function** នៅក្នុង JavaScript!
- `Func<double, double>` ៖ អថេរផ្ទុក Function ដែល **មាន Return តម្លៃ** (ប្រភេទចុងក្រោយគឺ Return Type)។
- `Action<string>` ៖ អថេរផ្ទុក Function ដែល **គ្មាន Return (`void`)**។
ការយល់ Lambda គឺជាកូនសោដើម្បីប្រើ **LINQ** និង **ASP.NET Core** បានស្ទាត់ជំនាញ!

```csharp
using System;

class Program
{
    static void Main()
    {
        // Func: ទទួល double 2 តួ រួច return double (តម្លៃក្រោយបញ្ចុះ %)
        Func<double, double, double> calcNet = (price, discPct) => price * (1 - discPct / 100.0);

        // Action: ទទួល string រួចបង្ហាញលើ Console (void)
        Action<string> logBanner = msg => Console.WriteLine($"[POS LOG] {msg}");

        logBanner("កំពុងគណនាតម្លៃ Oreo Frappe...");
        Console.WriteLine($"តម្លៃលក់ពិត: ${calcNet(4.20, 10):F2}");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
[POS LOG] កំពុងគណនាតម្លៃ Oreo Frappe...
តម្លៃលក់ពិត: $3.78
```

### មេរៀនទី ៥៤ — អំណាចនៃ LINQ៖ ច្រោះ តម្រៀប និងស្វែងរកទិន្នន័យ (.Where, .OrderBy, .FirstOrDefault)

**LINQ (`using System.Linq;`)** គឺជាអាវុធពិសេសបំផុតរបស់ C# ដែលអ្នកសរសេរ C# ប្រើរាល់ថ្ងៃ! វាអនុញ្ញាតឱ្យយើងច្រោះ និងស្វែងរកទិន្នន័យដូចសរសេរ SQL នៅក្នុង C# ត្រឹម ១ បន្ទាត់៖
- `.Where(p => p.Price < 4.0)` ៖ ច្រោះយកទំនិញតាមលក្ខខណ្ឌ (ដូច `.filter()` ក្នុង JS / `WHERE` ក្នុង SQL)
- `.OrderByDescending(p => p.Price)` ៖ តម្រៀបពីថ្លៃទៅថោក
- `.FirstOrDefault(p => p.Id == 2)` ៖ រកធាតុទី ១ ដែលត្រូវលក្ខខណ្ឌ (បើរកមិនឃើញ ឱ្យ `null` មិនគាំងទេ!)

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Item
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Cate { get; set; }
    public double Price { get; set; }
}

class Program
{
    static void Main()
    {
        var menu = new List<Item>
        {
            new Item { Id = 1, Name = "Iced Latte", Cate = "Coffee", Price = 2.50 },
            new Item { Id = 2, Name = "Oreo Frappe", Cate = "Frappe", Price = 4.20 },
            new Item { Id = 3, Name = "Americano", Cate = "Coffee", Price = 2.00 },
            new Item { Id = 4, Name = "Mocha", Cate = "Coffee", Price = 3.25 }
        };

        var coffees = menu
            .Where(x => x.Cate == "Coffee")
            .OrderByDescending(x => x.Price)
            .ToList();

        Console.WriteLine("--- បញ្ជី Coffee តម្រៀបពីថ្លៃទៅថោក ---");
        foreach (var c in coffees)
            Console.WriteLine($"{c.Name,-15} ${c.Price:F2}");

        var found = menu.FirstOrDefault(x => x.Id == 2);
        Console.WriteLine($"\nស្វែងរក ID=2: {found?.Name} (${found?.Price:F2})");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
--- បញ្ជី Coffee តម្រៀបពីថ្លៃទៅថោក ---
Mocha           $3.25
Iced Latte      $2.50
Americano       $2.00

ស្វែងរក ID=2: Oreo Frappe ($4.20)
```

### មេរៀនទី ៥៥ — របាយការណ៍លក់ដោយ LINQ (.Select, .GroupBy, .Sum, .Average)

បង្កើតរបាយការណ៍សង្ខេបការលក់តាមប្រភេទទំនិញដោយមិនបាច់សរសេរ Loop ស៊ាំញ៉ាំ៖
- `.Select(...)` ៖ បម្លែងទម្រង់ទិន្នន័យ (ដូច `.map()` ក្នុង JS / `SELECT` ក្នុង SQL)
- `.GroupBy(x => x.Category)` ៖ បែងចែកជាក្រុមតាម Category
- `.Sum(...)`, `.Count()`, `.Average(...)`, `.Max(...)`

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Sale { public string Cate; public double Amount; }

class Program
{
    static void Main()
    {
        var sales = new List<Sale>
        {
            new Sale { Cate = "Coffee", Amount = 5.00 },
            new Sale { Cate = "Bakery", Amount = 3.80 },
            new Sale { Cate = "Coffee", Amount = 6.50 },
            new Sale { Cate = "Bakery", Amount = 1.90 }
        };

        var report = sales
            .GroupBy(s => s.Cate)
            .Select(g => new {
                Category = g.Key,
                Orders = g.Count(),
                Revenue = g.Sum(x => x.Amount)
            });

        foreach (var row in report)
            Console.WriteLine($"ប្រភេទ {row.Category,-8} | ចំនួនលក់: {row.Orders} | ចំណូល: ${row.Revenue:F2}");

        Console.WriteLine($"ចំណូលសរុបរួម: ${sales.Sum(x => x.Amount):F2}");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ប្រភេទ Coffee   | ចំនួនលក់: 2 | ចំណូល: $11.50
ប្រភេទ Bakery   | ចំនួនលក់: 2 | ចំណូល: $5.70
ចំណូលសរុបរួម: $17.20
```

### មេរៀនទី ៥៦ — ការប្រើ Record សម្រាប់បង្កើត API DTO ត្រឹម ១ បន្ទាត់ (C# Records)

ក្នុង C# ទំនើប (.NET 6/8/9) ពេលបង្កើត **DTO (Data Transfer Object)** សម្រាប់ទទួល ឬបោះ JSON តាម API គេប្រើ `public record` ជំនួសការសរសេរ Class វែងៗ៖
- `public record ProductDto(int Id, string Name, double Price);` បង្កើតទាំង Constructor, Properties, `ToString()` ស្អាត និងការប្រៀបធៀបតម្លៃ `==` ឱ្យដោយស្វ័យប្រវត្តិ!

```csharp
using System;

public record ProductDto(int Id, string Name, double Price);

class Program
{
    static void Main()
    {
        var p1 = new ProductDto(56, "Oreo Frappe", 4.20);
        // បង្កើត Record ថ្មីដោយកែតែ Price តាមពាក្យគន្លឹះ 'with'
        var p2 = p1 with { Price = 3.78 };

        Console.WriteLine(p1);
        Console.WriteLine(p2);
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ProductDto { Id = 56, Name = Oreo Frappe, Price = 4.2 }
ProductDto { Id = 56, Name = Oreo Frappe, Price = 3.78 }
```

### មេរៀនទី ៥៧ — ការបន្ថែម Method ថ្មីចូលក្នុង String ឬប្រភេទស្រាប់ (Extension Methods)

**Extension Method** អនុញ្ញាតឱ្យយើងបន្ថែមមុខងារថ្មីចូលទៅក្នុង `double` ឬ `string` របស់ប្រព័ន្ធ .NET ដោយប្រើពាក្យ `this` នៅមុខ Parameter ទី ១ ក្នុង `static class` (ឧទាហរណ៍៖ បន្ថែម `price.ToKhmerRiel()` លើគ្រប់លេខ `double`)!

```csharp
using System;

static class CurrencyExtensions
{
    public static string ToKhmerRiel(this double usd)
    {
        double riel = Math.Round((usd * 4050) / 100.0) * 100;
        return $"{riel:N0} ៛";
    }
}

class Program
{
    static void Main()
    {
        double coffeePrice = 4.20;
        Console.WriteLine($"តម្លៃដុល្លារ: ${coffeePrice:F2}");
        Console.WriteLine($"បម្លែងជារៀលតាម Extension Method: {coffeePrice.ToKhmerRiel()}");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
តម្លៃដុល្លារ: $4.20
បម្លែងជារៀលតាម Extension Method: 17,000 ៛
```

### មេរៀនទី ៥៨ — ការសរសេរកូដមិនគាំងប្រព័ន្ធ (Async / Await & Task<T>)

នៅក្នុង **ASP.NET Core Web API** រាល់ការហៅ Database ឬ API ខាងក្រៅ **ត្រូវតែប្រើ `async Task<...>` និង `await`** ដើម្បីឱ្យ Server អាចទទួលអ្នកប្រើរាប់ពាន់នាក់ក្នុងពេលតែមួយដោយមិនគាំងរង់ចាំ!

```csharp
using System;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        RunAsyncDemo().GetAwaiter().GetResult();
    }

    static async Task RunAsyncDemo()
    {
        Console.WriteLine("1. កំពុងទាញទិន្នន័យពី Database...");
        string data = await FetchCategoryFromDbAsync();
        Console.WriteLine("2. ទទួលបានជោគជ័យ: " + data);
    }

    static async Task<string> FetchCategoryFromDbAsync()
    {
        await Task.Delay(40); // ត្រាប់តាមការរង់ចាំ Database 40ms
        return "[Coffee, Frappe, Bakery]";
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
1. កំពុងទាញទិន្នន័យពី Database...
2. ទទួលបានជោគជ័យ: [Coffee, Frappe, Bakery]
```

### មេរៀនទី ៥៩ — ការបម្លែង C# Object ទៅមកជាមួយ JSON API (System.Text.Json)

បណ្ណាល័យផ្លូវការ `System.Text.Json` ប្រើសម្រាប់បម្លែងរវាង C# Object និងអត្ថបទ JSON (ដូច `JSON.stringify` និង `JSON.parse` ក្នុង JavaScript)៖
- `JsonSerializer.Serialize(obj)` ៖ បម្លែងពី C# Object ទៅជា JSON
- `JsonSerializer.Deserialize<CategoryPayload>(json)` ៖ បម្លែងពី JSON មកជា C# Object

```csharp
using System;
using System.Text.Json;

public class CategoryPayload
{
    public string catename { get; set; }
    public string catecode { get; set; }
    public int Userid { get; set; }
}

class Program
{
    static void Main()
    {
        var cate = new CategoryPayload { catename = "Coffee", catecode = "Pheaktra", Userid = 1 };

        string json = JsonSerializer.Serialize(cate);
        Console.WriteLine("បម្លែងជា JSON: " + json);

        var parsed = JsonSerializer.Deserialize<CategoryPayload>(json);
        Console.WriteLine($"អានពី JSON វិញ -> Name: {parsed.catename}, Code: {parsed.catecode}");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
បម្លែងជា JSON: {"catename":"Coffee","catecode":"Pheaktra","Userid":1}
អានពី JSON វិញ -> Name: Coffee, Code: Pheaktra
```

---

## ផ្នែកទី ៩៖ Database (EF Core) & ASP.NET Core Web API

### មេរៀនទី ៦០ — ស្ថាបត្យកម្ម Dependency Injection (DI) និង Interface Service

ទាំងក្នុង **Angular** និង **ASP.NET Core** គេប្រើ **Dependency Injection (DI)** ដូចគ្នាបេះបិទ៖
1. បង្កើត Interface `ICategoryService` កំណត់មុខងារ។
2. បង្កើត Class `CategoryService : ICategoryService` សរសេរកូដភ្ជាប់ Database។
3. បោះ `ICategoryService` ចូលតាម Constructor របស់ Controller (ដូច `constructor(private cateService: CategoryService)` ក្នុង Angular `pos.ts` របស់អ្នក!)។

```csharp
using System;
using System.Collections.Generic;

interface ICategoryService
{
    List<string> GetAll();
}

class SqlCategoryService : ICategoryService
{
    public List<string> GetAll() => new List<string> { "Coffee", "Tea", "Bakery" };
}

class PosController
{
    private readonly ICategoryService _service;

    // Constructor Dependency Injection!
    public PosController(ICategoryService service)
    {
        _service = service;
    }

    public void ShowCategories()
    {
        Console.WriteLine("Categories ពី DI Service: " + string.Join(", ", _service.GetAll()));
    }
}

class Program
{
    static void Main()
    {
        ICategoryService service = new SqlCategoryService();
        var controller = new PosController(service);
        controller.ShowCategories();
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
Categories ពី DI Service: Coffee, Tea, Bakery
```

### មេរៀនទី ៦១ — Entity Framework Core (EF Core)៖ ភ្ជាប់ C# ទៅ SQL Database ដោយមិនបាច់សរសេរ SQL វែងៗ

**EF Core** គឺជា ORM ផ្លូវការរបស់ .NET សម្រាប់ភ្ជាប់ទៅ **SQL Server / PostgreSQL / MySQL**៖
- `DbSet<Category> Categories` តំណាងឱ្យតារាង (Table) `Categories` ក្នុង Database។
- `db.Categories.Add(newCate)` + `db.SaveChanges()` ស្មើនឹង `INSERT INTO Categories ...`។
- `db.Categories.Where(...).ToList()` ស្មើនឹង `SELECT * FROM Categories WHERE ...`!

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class CategoryEntity
{
    public int CateId { get; set; }
    public string CateName { get; set; }
    public string CateCode { get; set; }
}

// គំរូត្រាប់តាម AppDbContext របស់ EF Core
class FakeDbContext
{
    public List<CategoryEntity> Categories { get; } = new List<CategoryEntity>();
    public int SaveChanges() => Categories.Count;
}

class Program
{
    static void Main()
    {
        var db = new FakeDbContext();
        db.Categories.Add(new CategoryEntity { CateId = 1, CateName = "Coffee", CateCode = "Pheaktra" });
        db.Categories.Add(new CategoryEntity { CateId = 2, CateName = "Frappe", CateCode = "Pheaktra" });
        db.SaveChanges();

        var myData = db.Categories.Where(c => c.CateCode == "Pheaktra").ToList();
        Console.WriteLine($"ទាញចេញពី Table Categories បាន {myData.Count} ជួរ៖");
        foreach (var c in myData)
            Console.WriteLine($"- ID:{c.CateId} | {c.CateName} (Code: {c.CateCode})");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
ទាញចេញពី Table Categories បាន 2 ជួរ៖
- ID:1 | Coffee (Code: Pheaktra)
- ID:2 | Frappe (Code: Pheaktra)
```

### មេរៀនទី ៦២ — របៀបបង្កើត Backend REST API ពិតប្រាកដ (ASP.NET Core Web API Controller)

តើ API ដូច `https://mouyriel.com/api/category` ដែលអ្នកហៅពី Angular និង Postman គេសរសេរយ៉ាងម៉េចនៅខាង Backend?
នៅក្នុង **ASP.NET Core Web API** គេប្រើ Attributes៖
- `[Route("api/[controller]")]` ➔ បង្កើត URL `/api/category`
- `[HttpGet("{catecode}")]` ➔ ទទួល `GET /api/category/Pheaktra`
- `[HttpPost]` ➔ ទទួល JSON Body ពី Postman ហើយរក្សាទុកចូល Database!

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

// គំរូដំណើរការពិតនៃ CategoryController ក្នុង ASP.NET Core Web API
class CategoryApiController
{
    private readonly List<Dictionary<string, object>> _table = new List<Dictionary<string, object>>();

    // [HttpPost("api/category")]
    public string PostCategory(string catename, string catecode, int userId)
    {
        var row = new Dictionary<string, object>
        {
            ["cateid"] = _table.Count + 1,
            ["catename"] = catename,
            ["catecode"] = catecode,
            ["Userid"] = userId
        };
        _table.Add(row);
        return JsonSerializer.Serialize(new { statusCode = 201, message = "Created", data = row });
    }

    // [HttpGet("api/category/{code}")]
    public string GetByCode(string code)
    {
        var rows = _table.Where(r => (string)r["catecode"] == code).ToList();
        return JsonSerializer.Serialize(new { success = true, data = rows });
    }
}

class Program
{
    static void Main()
    {
        var api = new CategoryApiController();
        Console.WriteLine("POST -> " + api.PostCategory("Coffee", "Pheaktra", 1));
        Console.WriteLine("GET  -> " + api.GetByCode("Pheaktra"));
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
POST -> {"statusCode":201,"message":"Created","data":{"cateid":1,"catename":"Coffee","catecode":"Pheaktra","Userid":1}}
GET  -> {"success":true,"data":[{"cateid":1,"catename":"Coffee","catecode":"Pheaktra","Userid":1}]}
```

### មេរៀនទី ៦៣ — ការត្រួតពិនិត្យទិន្នន័យ API Validation (ហេតុអ្វី Postman លោត 422 Validation Failed?)

ចាំពេលអ្នក POST ក្នុង Postman ដោយភ្លេចដាក់ `"Userid": 1` ហើយ Server ឆ្លើយតប `422 Unprocessable Entity: "The Userid field is required."` ទេ?
នោះគឺជា **Server-Side Validation** ដើម្បីការពារកុំឱ្យទិន្នន័យមិនគ្រប់ចូលធ្វើឱ្យខូច Database!

```csharp
using System;
using System.Collections.Generic;

class CreateCategoryRequest
{
    public string CateName { get; set; }
    public int? UserId { get; set; }
}

class Program
{
    static void Main()
    {
        var badReq = new CreateCategoryRequest { CateName = "Coffee", UserId = null };
        ValidateRequest(badReq);

        var goodReq = new CreateCategoryRequest { CateName = "Coffee", UserId = 1 };
        ValidateRequest(goodReq);
    }

    static void ValidateRequest(CreateCategoryRequest req)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(req.CateName))
            errors.Add("The catename field is required.");
        if (req.UserId == null)
            errors.Add("The Userid field is required.");

        if (errors.Count > 0)
            Console.WriteLine("422 Validation failed: " + string.Join(" | ", errors));
        else
            Console.WriteLine($"201 Created: រក្សាទុក '{req.CateName}' សម្រាប់ Userid={req.UserId} ជោគជ័យ!");
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
422 Validation failed: The Userid field is required.
201 Created: រក្សាទុក 'Coffee' សម្រាប់ Userid=1 ជោគជ័យ!
```

### មេរៀនទី ៦៤ — សុវត្ថិភាពប្រព័ន្ធ Login៖ Password Hashing (SHA-256) & Bearer Token

ក្នុងប្រព័ន្ធពិត **ហាមដាច់ខាតរក្សាទុកលេខសម្ងាត់ (Password) ជាអក្សរដើម (`"123456"`) ក្នុង Database!**
1. គេបំប្លែង Password ទៅជាកូដ **Hash** (ឧ. `SHA256` / `BCrypt`) មុនរក្សាទុក។
2. ពេល Login ត្រូវ គេចេញកាតសម្គាល់ **JWT Bearer Token** ឱ្យ Frontend (Angular) ភ្ជាប់មកតាម Header `Authorization: Bearer <token>`។

```csharp
using System;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static string HashPassword(string rawPassword)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawPassword + "_SALT_KH"));
        return Convert.ToHexString(bytes).Substring(0, 24);
    }

    static void Main()
    {
        string savedHash = HashPassword("Secret@2026");
        Console.WriteLine("Password Hash ក្នុង DB: " + savedHash);

        bool loginOk = HashPassword("Secret@2026") == savedHash;
        Console.WriteLine("ផ្ទៀងផ្ទាត់ការ Login ត្រឹមត្រូវ?: " + loginOk);
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
Password Hash ក្នុង DB: 33706E60BE5A3C6011ECFA6C
ផ្ទៀងផ្ទាត់ការ Login ត្រឹមត្រូវ?: True
```

### មេរៀនទី ៦៥ — ⭐ Advanced C# Capstone៖ ម៉ាស៊ីនវិភាគទិន្នន័យលក់ POS + LINQ + Async + JSON API

បញ្ចូលបច្ចេកទេស **C# កម្រិតខ្ពស់ទាំងអស់** (`record`, `Extension Methods`, `async/await`, `LINQ GroupBy/OrderBy/Sum`, និង `JsonSerializer`) បង្កើតជាប្រព័ន្ធ Backend API របាយការណ៍លក់ប្រចាំថ្ងៃ!

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

public record OrderLine(string Product, string Category, double Price, int Qty);

class Program
{
    static void Main() => RunBackendReportAsync().GetAwaiter().GetResult();

    static async Task RunBackendReportAsync()
    {
        await Task.Delay(20);
        var orders = new List<OrderLine>
        {
            new OrderLine("Oreo Frappe", "Frappe", 4.20, 3),
            new OrderLine("Iced Latte", "Coffee", 2.50, 4),
            new OrderLine("Americano", "Coffee", 2.00, 2),
            new OrderLine("Croissant", "Bakery", 1.90, 3)
        };

        var byCategory = orders
            .GroupBy(o => o.Category)
            .Select(g => new {
                category = g.Key,
                cups = g.Sum(x => x.Qty),
                totalUsd = Math.Round(g.Sum(x => x.Price * x.Qty), 2)
            })
            .OrderByDescending(x => x.totalUsd)
            .ToList();

        var apiResponse = new
        {
            status = 200,
            grandTotalUsd = Math.Round(orders.Sum(o => o.Price * o.Qty), 2),
            breakdown = byCategory
        };

        Console.WriteLine(JsonSerializer.Serialize(apiResponse, new JsonSerializerOptions { WriteIndented = true }));
    }
}
```

**លទ្ធផល Output (.NET 9):**
```text
{
  "status": 200,
  "grandTotalUsd": 32.3,
  "breakdown": [
    {
      "category": "Coffee",
      "cups": 6,
      "totalUsd": 14
    },
    {
      "category": "Frappe",
      "cups": 3,
      "totalUsd": 12.6
    },
    {
      "category": "Bakery",
      "cups": 3,
      "totalUsd": 5.7
    }
  ]
}
```
