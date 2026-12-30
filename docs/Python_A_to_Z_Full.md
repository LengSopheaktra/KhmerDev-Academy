# មេរៀន Python Full Course A–Z + Advanced FastAPI/AI ជាភាសាខ្មែរងាយយល់ (៩០ មេរៀនពេញ)
> រួមបញ្ចូលទាំងវគ្គ ១២ ម៉ោង **Bro Code Python Full Course** + **Python Advanced (Asyncio, SQLite, FastAPI & Gemini AI)**

---

## ផ្នែកទី ១៖ មូលដ្ឋានគ្រឹះ Python, អថេរ & ការគណនា (Basics & Math)

### មេរៀនទី ១ — ស្គាល់ភាសា Python និងកូដដំបូង (Python Tutorial for Beginners) — [00:00:00](https://www.youtube.com/watch?v=ix9cRaBkVe0)

**Python** គឺជាភាសាសរសេរកូដដែល **ងាយអាន និងងាយរៀនបំផុតក្នុងពិភពលោក** ហើយក៏ជាភាសាលេខ ១ សម្រាប់ **AI / Machine Learning, Data Science, Web Backend (Django / FastAPI), និង Automation**។

> [!TIP] ប្រៀបធៀប Python ជាមួយ JavaScript និង C# (ឱ្យឆាប់យល់ភ្លាម!)
> - មិនបាច់សរសេរ `class Program` ឬ `static void Main()` ដូច C# ទេ!
> - មិនបាច់ដាក់សញ្ញា `;` (Semicolon) នៅចុងបន្ទាត់ និងមិនប្រើ `{ ... }` សម្រាប់ប្លុកកូដទេ (Python ប្រើការចូលបន្ទាត់ **Indentation 4 spaces** ជំនួស `{ }`)។
> - បង្ហាញអក្សរលើអេក្រង់ដោយប្រើត្រឹមពាក្យ `print("...")` និងសរសេរចំណាំ (Comment) ដោយសញ្ញា `#`។

```mermaid
flowchart LR
  A["សរសេរកូដ main.py"] --> B["Python Interpreter អានពីលើចុះក្រោម"] --> C["បង្ហាញលទ្ធផលតាម print()"]
```

```python
# នេះជាកូដ Python ដំបូងរបស់ខ្ញុំ!
print("សួស្តី! ស្វាគមន៍មកកាន់មេរៀន Python ភាសាខ្មែរ!")
print("I like pizza!")
print("It's really good!")
```

**លទ្ធផល Output (Python 3):**
```text
សួស្តី! ស្វាគមន៍មកកាន់មេរៀន Python ភាសាខ្មែរ!
I like pizza!
It's really good!
```

### មេរៀនទី ២ — អថេរ និងប្រភេទទិន្នន័យមូលដ្ឋាន ៤ ប្រភេទ (Variables) — [00:05:49](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=349s)

**Variable (អថេរ)** ក្នុង Python ប្រកាសងាយបំផុត៖ **មិនបាច់សរសេរ `let` ដូច JS ឬ `int/string` ដូច C# ឡើយ** គឺគ្រាន់តែដាក់ `ឈ្មោះ = តម្លៃ` តែម្តង!

ប្រភេទទិន្នន័យមូលដ្ឋានទាំង ៤ ក្នុង Python៖
| ប្រភេទ (Type) | ការពិពណ៌នាជាភាសាខ្មែរ | ឧទាហរណ៍ក្នុង Python |
| :--- | :--- | :--- |
| **String (`str`)** | អត្ថបទ ឬតួអក្សរ (ប្រើ `" "` ឬ `' '`) | `first_name = "Pheaktra"` |
| **Integer (`int`)** | លេខគត់គ្មានក្បៀស | `age = 21` |
| **Float (`float`)** | លេខទសភាគមានក្បៀស | `price = 10.99` |
| **Boolean (`bool`)** | ពិត ឬ មិនពិត (**ចំណាំ៖ អក្សរធំ** `True` / `False`) | `is_student = True` |

> [!NOTE] f-string (`f"..."`) ក្នុង Python
> ដាក់អក្សរ `f` នៅពីមុខធ្មេញកណ្តុរ `f"Hello {first_name}"` ដើម្បីបញ្ចូលអថេរក្នុងអក្សរ (ដូច `$"..."` ក្នុង C# និង `` `${...}` `` ក្នុង JS)!

```python
# 1. Strings (អត្ថបទ)
first_name = "Pheaktra"
food = "ភីហ្សា"

# 2. Integers (លេខគត់)
age = 21
num_of_students = 30

# 3. Float (លេខទសភាគ)
price = 10.99
gpa = 3.85

# 4. Boolean (True ឬ False — អក្សរដំបូងត្រូវតែធំ!)
is_student = True

print(f"សួស្តី {first_name}! អ្នកចូលចិត្តញ៉ាំ{food}")
print(f"អាយុ: {age} ឆ្នាំ | ថ្នាក់រៀនមានសិស្ស: {num_of_students} នាក់")
print(f"តម្លៃ: ${price} | GPA: {gpa}")
print(f"តើជាសិស្សមែនទេ? {is_student}")
```

**លទ្ធផល Output (Python 3):**
```text
សួស្តី Pheaktra! អ្នកចូលចិត្តញ៉ាំភីហ្សា
អាយុ: 21 ឆ្នាំ | ថ្នាក់រៀនមានសិស្ស: 30 នាក់
តម្លៃ: $10.99 | GPA: 3.85
តើជាសិស្សមែនទេ? True
```

### មេរៀនទី ៣ — ការបម្លែងប្រភេទទិន្នន័យ (Type Casting) — [00:16:05](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=965s)

**Type Casting** គឺជាការបម្លែងអថេរពីប្រភេទមួយទៅប្រភេទមួយទៀត ដោយប្រើ Functions ខ្លីៗ ៤ និង `type()` សម្រាប់ឆែកប្រភេទ៖
- `str(x)` ៖ បម្លែងទៅជាអក្សរ
- `int(x)` ៖ បម្លែងទៅជាលេខគត់ (កាត់ក្បៀសចោល)
- `float(x)` ៖ បម្លែងទៅជាលេខទសភាគ
- `bool(x)` ៖ បម្លែងទៅជា `True` / `False` (**គន្លឹះ៖** អក្សរទទេ `""` គឺ `False` តែបើមានអក្សរ `"Bro"` គឺ `True` — ល្អសម្រាប់ឆែកថាគេបានវាយឈ្មោះឬអត់!)

```python
name = "Bro Code"
age = 25
gpa = 3.7
is_student = True

print("ប្រភេទដើមរបស់ gpa:", type(gpa))

gpa = int(gpa)       # 3.7 -> 3
age = float(age)     # 25 -> 25.0
age_str = str(25) + "1"  # "25" + "1" = "251"
has_name = bool(name)    # "Bro Code" មិនទទេ -> True

print("gpa ក្រោយ int():", gpa)
print("age ក្រោយ float():", age)
print("age_str តអក្សរ:", age_str)
print("has_name ជា bool:", has_name)
```

**លទ្ធផល Output (Python 3):**
```text
ប្រភេទដើមរបស់ gpa: <class 'float'>
gpa ក្រោយ int(): 3
age ក្រោយ float(): 25.0
age_str តអក្សរ: 251
has_name ជា bool: True
```

### មេរៀនទី ៤ — ការទទួលទិន្នន័យពីអ្នកប្រើ និងគណនាក្រឡាផ្ទៃ (User Input) — [00:21:15](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=1275s)

ក្នុង Python យើងប្រើ `input("សំណួរ...")` ដើម្បីទទួលអ្វីដែលអ្នកប្រើវាយពី Keyboard។
- ដូច `Console.ReadLine()` ក្នុង C# ដែរ៖ **`input()` តែងតែផ្តល់លទ្ធផលជា `str` (អក្សរ) ជានិច្ច!**
- បើចង់យកទៅបូក ដក គុណ ចែក ត្រូវស្រោបដោយ `int(input(...))` ឬ `float(input(...))`។

```python
name = input("តើអ្នកឈ្មោះអ្វី?: ")
age = int(input("តើអ្នកអាយុប៉ុន្មាន?: "))
age = age + 1

# លំហាត់៖ គណនាក្រឡាផ្ទៃចតុកោណកែង
length = float(input("បញ្ចូលបណ្តោយ (cm): "))
width = float(input("បញ្ចូលទទឹង (cm): "))
area = length * width

print(f"សួស្តី {name}! រីករាយថ្ងៃកំណើត គម្រប់អាយុ {age} ឆ្នាំ!")
print(f"ក្រឡាផ្ទៃចតុកោណកែង ({length} x {width}) = {area} cm²")
```

**លទ្ធផល Output (Python 3):**
```text
តើអ្នកឈ្មោះអ្វី?: Sopheaktra
តើអ្នកអាយុប៉ុន្មាន?: 21
បញ្ចូលបណ្តោយ (cm): 12.5
បញ្ចូលទទឹង (cm): 4
សួស្តី Sopheaktra! រីករាយថ្ងៃកំណើត គម្រប់អាយុ 22 ឆ្នាំ!
ក្រឡាផ្ទៃចតុកោណកែង (12.5 x 4.0) = 50.0 cm²
```

### មេរៀនទី ៥ — ⭐ Project ទី ១៖ ហ្គេមបំពេញពាក្យបង្កើតសាច់រឿងកំប្លែង (Madlibs Game) — [00:32:42](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=1962s)

**Madlibs** គឺជាហ្គេមបំពេញពាក្យ (នាម គុណនាម កិរិយាសព្ទ) ចូលក្នុងចន្លោះទទេ ដើម្បីបង្កើតជាសាច់រឿងកំប្លែងដោយប្រើ `input()` និង `f-strings`!

```python
adjective1 = input("បញ្ចូលគុណនាមទី១ (ឧ. ស្រស់ស្អាត/ចម្លែក): ")
noun1 = input("បញ្ចូលឈ្មោះសត្វ ឬមនុស្ស (ឧ. ស្វា/មនុស្សយន្ត): ")
adjective2 = input("បញ្ចូលគុណនាមទី២ (ឧ. កំប្លែង/ខឹង): ")
verb1 = input("បញ្ចូលសកម្មភាព (ឧ. រាំ/ច្រៀង): ")
adjective3 = input("បញ្ចូលអារម្មណ៍ (ឧ. សប្បាយចិត្តខ្លាំង): ")

print("\n--- សាច់រឿង Madlibs របស់អ្នក ---")
print(f"ថ្ងៃនេះខ្ញុំបានទៅលេងសួនសត្វដ៏{adjective1}មួយ។")
print(f"នៅក្នុងទ្រុងមួយ ខ្ញុំបានឃើញ {noun1} មួយក្បាល!")
print(f"{noun1} នោះមើលទៅពិតជា{adjective2} ហើយកំពុងតែ{verb1}។")
print(f"ខ្ញុំមានអារម្មណ៍ថា{adjective3}មែនទែន!")
```

**លទ្ធផល Output (Python 3):**
```text
បញ្ចូលគុណនាមទី១ (ឧ. ស្រស់ស្អាត/ចម្លែក): អស្ចារ្យ
បញ្ចូលឈ្មោះសត្វ ឬមនុស្ស (ឧ. ស្វា/មនុស្សយន្ត): ផេនដា
បញ្ចូលគុណនាមទី២ (ឧ. កំប្លែង/ខឹង): គួរឱ្យអស់សំណើច
បញ្ចូលសកម្មភាព (ឧ. រាំ/ច្រៀង): រាំវង់
បញ្ចូលអារម្មណ៍ (ឧ. សប្បាយចិត្តខ្លាំង): សប្បាយរីករាយ

--- សាច់រឿង Madlibs របស់អ្នក ---
ថ្ងៃនេះខ្ញុំបានទៅលេងសួនសត្វដ៏អស្ចារ្យមួយ។
នៅក្នុងទ្រុងមួយ ខ្ញុំបានឃើញ ផេនដា មួយក្បាល!
ផេនដា នោះមើលទៅពិតជាគួរឱ្យអស់សំណើច ហើយកំពុងតែរាំវង់។
ខ្ញុំមានអារម្មណ៍ថាសប្បាយរីករាយមែនទែន!
```

### មេរៀនទី ៦ — ប្រមាណវិធីគណិតវិទ្យា និងបណ្ណាល័យ math (Arithmetic & Math) — [00:37:55](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=2275s)

សញ្ញាគណនាពិសេសរបស់ Python និងមុខងារក្នុង `import math`៖
- `+`, `-`, `*`, `/` (ចែកធម្មតាបានទសភាគជានិច្ច), `//` (ចែកយកតែចំនួនគត់), `%` (ចែកយកសំណល់), `**` (លើកស្វ័យគុណ ឧ. `5 ** 2 = 25`)។
- មុខងារស្រាប់៖ `round(x)`, `abs(x)`, `pow(4, 3)`, `max(x, y, z)`, `min(x, y, z)`។
- ក្នុង `import math` ៖ `math.pi`, `math.e`, `math.sqrt(x)`, `math.ceil(x)`, `math.floor(x)`។

```python
import math

radius = 5.0
circumference = 2 * math.pi * radius
area = math.pi * pow(radius, 2)

a = 3.0
b = 4.0
hypotenuse = math.sqrt(pow(a, 2) + pow(b, 2))

print(f"បរិមាត្ររង្វង់ (r=5): {round(circumference, 2)} cm")
print(f"ក្រឡាផ្ទៃរង្វង់ (r=5): {round(area, 2)} cm²")
print(f"អ៊ីប៉ូតេនុសត្រីកោណកែង (3, 4): {hypotenuse} cm")
print(f"ចែកយកគត់ 10 // 3 = {10 // 3} | ស្វ័យគុណ 2 ** 5 = {2 ** 5}")
```

**លទ្ធផល Output (Python 3):**
```text
បរិមាត្ររង្វង់ (r=5): 31.42 cm
ក្រឡាផ្ទៃរង្វង់ (r=5): 78.54 cm²
អ៊ីប៉ូតេនុសត្រីកោណកែង (3, 4): 5.0 cm
ចែកយកគត់ 10 // 3 = 3 | ស្វ័យគុណ 2 ** 5 = 32
```

### មេរៀនទី ៧ — លក្ខខណ្ឌសម្រេចចិត្ត if / elif / else (If Statements) — [00:51:46](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=3106s)

ក្នុង Python គេសរសេរ `elif` (មកពីពាក្យ `else if`) ហើយប្រើសញ្ញាចុចពីរ `:` នៅចុងលក្ខខណ្ឌ រួចចូលបន្ទាត់ ៤ ដកឃ្លា (Indentation) ជំនួសវង់ក្រចកកោង `{ }`!

```python
age = 20

if age >= 100:
    print("អ្នកមានអាយុច្រើនពេកសម្រាប់ចុះឈ្មោះកាត!")
elif age >= 18:
    print("អ្នកគ្រប់អាយុហើយ អាចចុះឈ្មោះបើកកាតធនាគារបាន!")
elif age < 0:
    print("អ្នកមិនទាន់កើតនៅឡើយទេ!")
else:
    print("សូមអភ័យទោស! ត្រូវមានអាយុចាប់ពី 18 ឆ្នាំឡើងទៅ។")
```

**លទ្ធផល Output (Python 3):**
```text
អ្នកគ្រប់អាយុហើយ អាចចុះឈ្មោះបើកកាតធនាគារបាន!
```

### មេរៀនទី ៨ — ⭐ Project ទី ២៖ ម៉ាស៊ីនគិតលេខ Python (Calculator Program) — [01:00:06](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=3606s)

សរសេរកម្មវិធីម៉ាស៊ីនគិតលេខ Python ដោយទទួលសញ្ញាប្រមាណវិធី (`+`, `-`, `*`, `/`) និងលេខ ២ តួ រួចបង្ហាញលទ្ធផលបង្គត់ត្រឹម ៣ ខ្ទង់ក្រោយក្បៀស។

```python
operator = input("ជ្រើសរើសប្រមាណវិធី (+ - * /): ")
num1 = float(input("បញ្ចូលលេខទី 1: "))
num2 = float(input("បញ្ចូលលេខទី 2: "))

if operator == "+":
    result = num1 + num2
    print(f"លទ្ធផល: {round(result, 3)}")
elif operator == "-":
    result = num1 - num2
    print(f"លទ្ធផល: {round(result, 3)}")
elif operator == "*":
    result = num1 * num2
    print(f"លទ្ធផល: {round(result, 3)}")
elif operator == "/":
    result = num1 / num2
    print(f"លទ្ធផល: {round(result, 3)}")
else:
    print(f"សញ្ញា '{operator}' មិនត្រឹមត្រូវឡើយ!")
```

**លទ្ធផល Output (Python 3):**
```text
ជ្រើសរើសប្រមាណវិធី (+ - * /): *
បញ្ចូលលេខទី 1: 12.5
បញ្ចូលលេខទី 2: 4
លទ្ធផល: 50.0
```

### មេរៀនទី ៩ — ⭐ Project ទី ៣៖ កម្មវិធីបម្លែងទម្ងន់ គីឡូក្រាម និងផោន (Weight Converter) — [01:05:59](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=3959s)

បម្លែងទម្ងន់ទៅវិញទៅមករវាង **គីឡូក្រាម (`K`)** និង **ផោន (`L`)** ដោយរូបមន្ត `1 kg = 2.205 lbs`។

```python
weight = float(input("បញ្ចូលទម្ងន់របស់អ្នក: "))
unit = input("ខ្នាតជា គីឡូក្រាម ឬ ផោន? (K ឬ L): ").upper()

if unit == "K":
    weight = weight * 2.205
    unit_lbl = "Lbs."
    print(f"ទម្ងន់ក្រោយបម្លែងគឺ: {round(weight, 2)} {unit_lbl}")
elif unit == "L":
    weight = weight / 2.205
    unit_lbl = "Kgs."
    print(f"ទម្ងន់ក្រោយបម្លែងគឺ: {round(weight, 2)} {unit_lbl}")
else:
    print(f"ខ្នាត '{unit}' មិនត្រឹមត្រូវទេ!")
```

**លទ្ធផល Output (Python 3):**
```text
បញ្ចូលទម្ងន់របស់អ្នក: 65
ខ្នាតជា គីឡូក្រាម ឬ ផោន? (K ឬ L): K
ទម្ងន់ក្រោយបម្លែងគឺ: 143.33 Lbs.
```

### មេរៀនទី ១០ — ⭐ Project ទី ៤៖ កម្មវិធីបម្លែងសីតុណ្ហភាព °C និង °F (Temperature Converter) — [01:09:59](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=4199s)

បម្លែងសីតុណ្ហភាពរវាងអង្សាសេ (`C`) និងអង្សាហ្វារិនហៃ (`F`)៖
- ពី `C` ទៅ `F` ៖ `F = (9 * C) / 5 + 32`
- ពី `F` ទៅ `C` ៖ `C = (F - 32) * 5 / 9`

```python
unit = input("ខ្នាតសីតុណ្ហភាពជា Celsius ឬ Fahrenheit (C/F): ").upper()
temp = float(input("បញ្ចូលសីតុណ្ហភាព: "))

if unit == "C":
    converted = round((9 * temp) / 5 + 32, 1)
    print(f"{temp}°C ស្មើនឹង {converted}°F")
elif unit == "F":
    converted = round((temp - 32) * 5 / 9, 1)
    print(f"{temp}°F ស្មើនឹង {converted}°C")
else:
    print(f"'{unit}' មិនមែនជាខ្នាតត្រឹមត្រូវឡើយ!")
```

**លទ្ធផល Output (Python 3):**
```text
ខ្នាតសីតុណ្ហភាពជា Celsius ឬ Fahrenheit (C/F): C
បញ្ចូលសីតុណ្ហភាព: 32
32.0°C ស្មើនឹង 89.6°F
```

### មេរៀនទី ១១ — សញ្ញាតក្កវិទ្យាជាពាក្យអង់គ្លេស (Logical Operators: and, or, not) — [01:13:58](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=4438s)

ខុសពី JS និង C# ដែលប្រើសញ្ញា `&&`, `||`, `!` — ក្នុង **Python** គេប្រើពាក្យអង់គ្លេសចំៗតែម្តងគឺ៖
- `and` ៖ ត្រូវពិតទាំងសងខាង (ជំនួស `&&`)
- `or` ៖ ពិតតែម្ខាងក៏បាន (ជំនួស `||`)
- `not` ៖ ត្រឡប់ពីពិតទៅមិនពិត (ជំនួស `!`)

```python
temp = 26
is_sunny = True

if temp > 35 or temp < 0:
    print("កម្មវិធីក្រៅផ្ទះត្រូវបានលុបចោល ព្រោះអាកាសធាតុខ្លាំងពេក!")
elif 20 <= temp <= 32 and is_sunny:
    print("អាកាសធាតុក្តៅល្មម និងមានពន្លឺថ្ងៃល្អណាស់!")
elif not is_sunny:
    print("មេឃកំពុងស្រទំ មិនសូវមានថ្ងៃទេ។")
```

**លទ្ធផល Output (Python 3):**
```text
អាកាសធាតុក្តៅល្មម និងមានពន្លឺថ្ងៃល្អណាស់!
```

### មេរៀនទី ១២ — លក្ខខណ្ឌខ្លី ១ បន្ទាត់បែប Python (Conditional Expressions) — [01:21:28](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=4888s)

ទម្រង់លក្ខខណ្ឌខ្លី ១ បន្ទាត់ (Ternary) ក្នុង Python សរសេរដូចប្រយោគនិយាយធម្មតា៖
`តម្លៃបើពិត if លក្ខខណ្ឌ else តម្លៃបើមិនពិត`

```python
num = 8
age = 21
user_role = "admin"

parity = "លេខគូ (Even)" if num % 2 == 0 else "លេខសេស (Odd)"
status = "មនុស្សពេញវ័យ (Adult)" if age >= 18 else "កុមារ (Child)"
access = "សិទ្ធិពេញលេញ (Full Access)" if user_role == "admin" else "សិទ្ធិមានកំណត់"

print(f"លេខ {num} គឺជា: {parity}")
print(f"អាយុ {age}: {status}")
print(f"តួនាទី {user_role}: {access}")
```

**លទ្ធផល Output (Python 3):**
```text
លេខ 8 គឺជា: លេខគូ (Even)
អាយុ 21: មនុស្សពេញវ័យ (Adult)
តួនាទី admin: សិទ្ធិពេញលេញ (Full Access)
```

### មេរៀនទី ១៣ — មុខងារកែច្នៃអក្សរ និងផ្ទៀងផ្ទាត់ Username (String Methods) — [01:27:03](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=5223s)

មុខងារសំខាន់ៗសម្រាប់គ្រប់គ្រង String ក្នុង Python៖
- `len(s)` ៖ រាប់ចំនួនតួអក្សរ
- `s.find("o")` / `s.rfind("o")` ៖ រកទីតាំង Index ដំបូង / ចុងក្រោយ (បើរកមិនឃើញ បាន `-1`)
- `s.capitalize()`, `s.upper()`, `s.lower()`
- `s.isdigit()` (សុទ្ធតែលេខ?), `s.isalpha()` (សុទ្ធតែតួអក្សរគ្មានលេខ/ដកឃ្លា?)
- `s.count("-")`, `s.replace("-", " ")`

**លំហាត់ផ្ទៀងផ្ទាត់ Username៖** មិនលើស ១២ តួអក្សរ, ហាមមានដកឃ្លា, និងហាមមានលេខ!

```python
username = "PheaktraKH"

print("ប្រវែងអក្សរ:", len(username))
print("អក្សរធំទាំងអស់:", username.upper())

# លំហាត់ត្រួតពិនិត្យ Username
if len(username) > 12:
    print("កំហុស៖ Username មិនអាចលើស 12 តួអក្សរទេ!")
elif not username.find(" ") == -1:
    print("កំហុស៖ Username មិនអាចមានដកឃ្លាទេ!")
elif not username.isalpha():
    print("កំហុស៖ Username ត្រូវមានតែតួអក្សរ ហាមមានលេខ!")
else:
    print(f"ស្វាគមន៍ {username}! Username ត្រឹមត្រូវ 100%។")
```

**លទ្ធផល Output (Python 3):**
```text
ប្រវែងអក្សរ: 10
អក្សរធំទាំងអស់: PHEAKTRAKH
ស្វាគមន៍ PheaktraKH! Username ត្រឹមត្រូវ 100%។
```

### មេរៀនទី ១៤ — ការកាត់ និងត្រឡប់អក្សរយ៉ាងពិសេស (String Indexing & Slicing) — [01:39:08](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=5948s)

Python មានសមត្ថភាពកាត់អក្សរ (**Slicing**) ខ្លាំងបំផុតដោយទម្រង់ `string[start : end : step]`៖
- `credit_number[0]` ៖ តួអក្សរទី ១ | `credit_number[-1]` ៖ **តួអក្សរចុងក្រោយគេ!**
- `credit_number[:4]` ៖ កាត់យក ៤ តួដំបូង
- `credit_number[-4:]` ៖ កាត់យក ៤ តួចុងក្រោយ (ឧ. បង្ហាញលេខកាត `XXXX-XXXX-XXXX-3456`)
- `credit_number[::-1]` ៖ **ត្រឡប់អក្សរពីក្រោយមកមុខវិញក្នុង ១ បន្ទាត់!**

```python
credit_number = "1234-5678-9012-3456"

print("4 ខ្ទង់ដំបូង:", credit_number[0:4])
print("តួចុងក្រោយគេ [-1]:", credit_number[-1])

last_digits = credit_number[-4:]
print(f"លេខកាតលាក់សុវត្ថិភាព: XXXX-XXXX-XXXX-{last_digits}")

reversed_card = credit_number[::-1]
print("ត្រឡប់បញ្ច្រាស [::-1]:", reversed_card)
```

**លទ្ធផល Output (Python 3):**
```text
4 ខ្ទង់ដំបូង: 1234
តួចុងក្រោយគេ [-1]: 6
លេខកាតលាក់សុវត្ថិភាព: XXXX-XXXX-XXXX-3456
ត្រឡប់បញ្ច្រាស [::-1]: 6543-2109-8765-4321
```

### មេរៀនទី ១៥ — ការកំណត់ទម្រង់ទសភាគ និងសញ្ញាក្បៀសលុយ (Format Specifiers) — [01:46:35](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=6395s)

នៅក្នុង `f-string` យើងអាចប្រើ `:` តាមពីក្រោយដោយកូដកំណត់ទម្រង់ (`{value:flags}`) ដ៏ស្អាត៖
- `{price:.2f}` ៖ បង្ហាញទសភាគ **២ ខ្ទង់ក្រោយក្បៀស**
- `{price:,}` ៖ ដាក់សញ្ញាក្បៀស `,` បំបែកខ្ទង់ពាន់ដោយស្វ័យប្រវត្តិ (ឧ. `3,141.59`)
- `{price:+,.2f}` ៖ បង្ហាញសញ្ញា `+` ឬ `-` + ក្បៀសពាន់ + ទសភាគ ២ ខ្ទង់!
- `{price:>10}` / `{price:<10}` / `{price:^10}` ៖ តម្រឹមស្តាំ / ឆ្វេង / កណ្តាល។

```python
price1 = 3000.14159
price2 = -9870.65
price3 = 1200.34

print(f"Price 1: ${price1:+,.2f}")
print(f"Price 2: ${price2:+,.2f}")
print(f"Price 3: ${price3:+,.2f}")
```

**លទ្ធផល Output (Python 3):**
```text
Price 1: $+3,000.14
Price 2: $-9,870.65
Price 3: $+1,200.34
```

---

## ផ្នែកទី ២៖ Loops & បណ្តុំទិន្នន័យ Lists, Sets, Tuples, Dicts

### មេរៀនទី ១៦ — ជុំ While Loop សម្រាប់ផ្ទៀងផ្ទាត់ការបញ្ចូល (While Loops) — [01:51:55](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=6715s)

`while loop` រត់កូដដដែលៗដរាបណាលក្ខខណ្ឌនៅតែ `True` — ល្អបំផុតសម្រាប់បង្ខំឱ្យអ្នកប្រើបញ្ចូលទិន្នន័យត្រឹមត្រូវសិនទើបឱ្យទៅមុខទៀត!

```python
name = input("បញ្ចូលឈ្មោះរបស់អ្នក: ")
while name == "":
    print("អ្នកមិនទាន់វាយឈ្មោះទេ!")
    name = input("បញ្ចូលឈ្មោះរបស់អ្នកម្តងទៀត: ")

num = int(input("បញ្ចូលលេខចន្លោះ 1 ដល់ 10: "))
while num < 1 or num > 10:
    print(f"{num} មិនត្រឹមត្រូវទេ!")
    num = int(input("បញ្ចូលលេខចន្លោះ 1 ដល់ 10: "))

print(f"សួស្តី {name}! អ្នកបានជ្រើសរើសលេខ {num}។")
```

**លទ្ធផល Output (Python 3):**
```text
បញ្ចូលឈ្មោះរបស់អ្នក: 
អ្នកមិនទាន់វាយឈ្មោះទេ!
បញ្ចូលឈ្មោះរបស់អ្នកម្តងទៀត: Pheaktra
បញ្ចូលលេខចន្លោះ 1 ដល់ 10: 15
15 មិនត្រឹមត្រូវទេ!
បញ្ចូលលេខចន្លោះ 1 ដល់ 10: 7
សួស្តី Pheaktra! អ្នកបានជ្រើសរើសលេខ 7។
```

### មេរៀនទី ១៧ — ⭐ Project ទី ៥៖ គណនាការប្រាក់សន្សំធនាគារ (Compound Interest Calculator) — [01:58:53](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=7133s)

គណនាទឹកប្រាក់សរុបក្រោយដាក់សន្សំការប្រាក់ المركب (Compound Interest) តាមរូបមន្ត៖
`Total = Principal * pow((1 + rate / 100), time)` ដោយប្រើ `while` ការពារកុំឱ្យបញ្ចូលលេខតូចជាង ឬស្មើ `0`។

```python
principal = float(input("បញ្ចូលប្រាក់ដើមដាក់សន្សំ ($): "))
while principal <= 0:
    principal = float(input("ប្រាក់ដើមត្រូវធំជាង 0 ($): "))

rate = float(input("បញ្ចូលអត្រាការប្រាក់ប្រចាំឆ្នាំ (%): "))
while rate <= 0:
    rate = float(input("អត្រាការប្រាក់ត្រូវធំជាង 0 (%): "))

time = int(input("បញ្ចូលរយៈពេលសន្សំ (ឆ្នាំ): "))
while time <= 0:
    time = int(input("រយៈពេលត្រូវធំជាង 0 (ឆ្នាំ): "))

total = principal * pow((1 + rate / 100), time)
print(f"សមតុល្យសរុបក្រោយសន្សំ {time} ឆ្នាំ (ការប្រាក់ {rate}%): ${total:,.2f}")
```

**លទ្ធផល Output (Python 3):**
```text
បញ្ចូលប្រាក់ដើមដាក់សន្សំ ($): 1000
បញ្ចូលអត្រាការប្រាក់ប្រចាំឆ្នាំ (%): 6.5
បញ្ចូលរយៈពេលសន្សំ (ឆ្នាំ): 5
សមតុល្យសរុបក្រោយសន្សំ 5 ឆ្នាំ (ការប្រាក់ 6.5%): $1,370.09
```

### មេរៀនទី ១៨ — ជុំ For Loop ជាមួយ range() និង reversed() (For Loops) — [02:06:28](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=7588s)

ក្នុង Python `for loop` ប្រើជាមួយ `range(start, stop, step)` ឬរត់លើ String/List ផ្ទាល់តែម្តង៖
- `range(1, 11)` ៖ រាប់ពី `1` ដល់ `10` (លេខចុង `11` មិនរាប់បញ្ចូលទេ!)
- `reversed(range(1, 6))` ៖ រាប់ថយក្រោយពី `5` ដល់ `1`
- `continue` ៖ រំលងលេខនោះ (ឧ. រំលងលេខសំណាងមិនល្អ `13`) | `break` ៖ ឈប់ភ្លាម។

```python
print("រាប់ថយក្រោយ:")
for x in reversed(range(1, 6)):
    print(x)
print("HAPPY NEW YEAR!")

print("រត់ពី 1 ដល់ 15 តែរំលងលេខ 13:")
for x in range(1, 16):
    if x == 13:
        continue
    print(x, end=" ")
print()
```

**លទ្ធផល Output (Python 3):**
```text
រាប់ថយក្រោយ:
5
4
3
2
1
HAPPY NEW YEAR!
រត់ពី 1 ដល់ 15 តែរំលងលេខ 13:
1 2 3 4 5 6 7 8 9 10 11 12 14 15
```

### មេរៀនទី ១៩ — ⭐ Project ទី ៦៖ នាឡិការាប់ថយក្រោយ HH:MM:SS (Countdown Timer) — [02:11:33](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=7893s)

បំបែកវិនាទីសរុបទៅជា **ម៉ោង:នាទី:វិនាទី (`00:01:05`)** ដោយប្រើសំណល់ `% 60` និងទម្រង់ `{seconds:02}` (បន្ថែមលេខ `0` ខាងមុខពេលមាន ១ ខ្ទង់)!

```python
import time

my_time = 4  # សាកល្បងរាប់ថយក្រោយ 4 វិនាទី

for x in range(my_time, 0, -1):
    seconds = x % 60
    minutes = int(x / 60) % 60
    hours = int(x / 3600)
    print(f"{hours:02}:{minutes:02}:{seconds:02}")
    time.sleep(0.05)

print("TIME'S UP! អស់ម៉ោងហើយ!")
```

**លទ្ធផល Output (Python 3):**
```text
00:00:04
00:00:03
00:00:02
00:00:01
TIME'S UP! អស់ម៉ោងហើយ!
```

### មេរៀនទី ២០ — Loop ក្នុង Loop និង print(..., end="") (Nested Loops) — [02:17:28](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=8248s)

តាមធម្មតា `print()` ចុះបន្ទាត់ថ្មីរាល់ពេល។ បើយើងដាក់ `print(symbol, end=" ")` វានឹងបោះអក្សរតគ្នាលើបន្ទាត់តែមួយ (ដូច `Console.Write()` ក្នុង C#)!

```python
rows = 3
columns = 7
symbol = "#"

for x in range(rows):
    for y in range(columns):
        print(symbol, end=" ")
    print()  # ចុះបន្ទាត់ថ្មីពេលចប់ 1 ជួរដេក
```

**លទ្ធផល Output (Python 3):**
```text
# # # # # # # 
# # # # # # # 
# # # # # # #
```

### មេរៀនទី ២១ — ប្រៀបធៀប List [], Set {}, និង Tuple () (Collections) — [02:23:03](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=8583s)

Python មានបណ្តុំទិន្នន័យ (Collections) សំខាន់ ៣ ដែលត្រូវចាំឱ្យច្បាស់៖

| ប្រភេទ | សញ្ញា | លំដាប់ (Ordered) | កែប្រែបាន (Changeable) | ទិន្នន័យស្ទួន (Duplicates) |
| :--- | :--- | :--- | :--- | :--- |
| **List** | `["a", "b"]` | មានលំដាប់ច្បាស់ | កែ/ថែម/លុបបាន (`.append()`, `.remove()`) | អនុញ្ញាតឱ្យស្ទួន |
| **Set** | `{"a", "b"}` | គ្មានលំដាប់ Index | ថែម/លុបបាន (`.add()`, `.remove()`) | **ហាមស្ទួន!** |
| **Tuple** | `("a", "b")` | មានលំដាប់ច្បាស់ | **មិនអាចកែប្រែបានទេ (លឿនជាង List!)** | អនុញ្ញាតឱ្យស្ទួន |

```python
# 1. List [] - កែប្រែ និងថែមដកបានសេរី
fruits = ["apple", "orange", "banana", "coconut"]
fruits.append("mango")
fruits.remove("orange")
fruits.sort()
print("List ផ្លែឈើ:", fruits)

# 2. Set {} - លុបធាតុស្ទួនចោលដោយស្វ័យប្រវត្តិ
unique_tags = {"python", "web", "python", "ai"}
print("Set មិនស្ទួន:", sorted(unique_tags))

# 3. Tuple () - ថេរ លឿន និងសុវត្ថិភាព
coordinates = (11.5564, 104.9282)
print("Tuple កូអរដោនេភ្នំពេញ:", coordinates)
```

**លទ្ធផល Output (Python 3):**
```text
List ផ្លែឈើ: ['apple', 'banana', 'coconut', 'mango']
Set មិនស្ទួន: ['ai', 'python', 'web']
Tuple កូអរដោនេភ្នំពេញ: (11.5564, 104.9282)
```

### មេរៀនទី ២២ — ⭐ Project ទី ៧៖ កម្មវិធីកន្ត្រកទិញទំនិញ (Shopping Cart Program) — [02:38:08](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=9488s)

បញ្ចូលឈ្មោះម្ហូប និងតម្លៃចូលក្នុង `foods = []` និង `prices = []` រហូតដល់អ្នកប្រើវាយអក្សរ `q` (Quit) រួចបូកសរុបទឹកប្រាក់ត្រូវបង់!

```python
foods = []
prices = []
total = 0

while True:
    food = input("បញ្ចូលមុខម្ហូបត្រូវទិញ (វាយ q ដើម្បីគិតលុយ): ")
    if food.lower() == "q":
        break
    else:
        price = float(input(f"បញ្ចូលតម្លៃរបស់ {food}: $"))
        foods.append(food)
        prices.append(price)

print("----- កន្ត្រកទំនិញរបស់អ្នក -----")
for food in foods:
    print(food, end=" | ")

for price in prices:
    total += price

print(f"\nទឹកប្រាក់សរុបត្រូវបង់: ${total:.2f}")
```

**លទ្ធផល Output (Python 3):**
```text
បញ្ចូលមុខម្ហូបត្រូវទិញ (វាយ q ដើម្បីគិតលុយ): Pizza
បញ្ចូលតម្លៃរបស់ Pizza: $8.50
បញ្ចូលមុខម្ហូបត្រូវទិញ (វាយ q ដើម្បីគិតលុយ): Iced Latte
បញ្ចូលតម្លៃរបស់ Iced Latte: $2.75
បញ្ចូលមុខម្ហូបត្រូវទិញ (វាយ q ដើម្បីគិតលុយ): q
----- កន្ត្រកទំនិញរបស់អ្នក -----
Pizza | Iced Latte | 
ទឹកប្រាក់សរុបត្រូវបង់: $11.25
```

### មេរៀនទី ២៣ — បញ្ជី 2D និងប៊ូតុងចុចលេខទូរស័ព្ទ (2D Collections) — [02:45:21](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=9921s)

**2D Collection** គឺជា List ឬ Tuple ដែលផ្ទុក Lists/Tuples ជាច្រើនទៀតនៅខាងក្នុង (ដូចតារាងក្រឡា ឬបន្ទះចុចលេខទូរស័ព្ទ Keypad ពី `1` ដល់ `#`)។

```python
num_pad = (
    (1, 2, 3),
    (4, 5, 6),
    (7, 8, 9),
    ("*", 0, "#")
)

print("--- បន្ទះចុចលេខទូរស័ព្ទ ---")
for row in num_pad:
    for num in row:
        print(num, end="  ")
    print()
```

**លទ្ធផល Output (Python 3):**
```text
--- បន្ទះចុចលេខទូរស័ព្ទ ---
1  2  3  
4  5  6  
7  8  9  
*  0  #
```

### មេរៀនទី ២៤ — ⭐ Project ទី ៨៖ ហ្គេមសំណួរចម្លើយពហុជ្រើសរើស (Quiz Game) — [02:53:59](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=10439s)

ប្រើ Tuples និង 2D Tuple ដើម្បីរៀបចំសំណួរ ជម្រើស `A, B, C, D` ចម្លើយត្រឹមត្រូវ និងគណនាភាគរយពិន្ទុប្រឡង!

```python
questions = (
    "1. តើភាសាណាពេញនិយមបំផុតសម្រាប់ AI?",
    "2. តើភពណាក្តៅជាងគេក្នុងប្រព័ន្ធព្រះអាទិត្យ?",
    "3. តើឆ្អឹងក្នុងរាងកាយមនុស្សពេញវ័យមានប៉ុន្មាន?"
)

options = (
    ("A. HTML", "B. Python", "C. CSS", "D. SQL"),
    ("A. Mercury", "B. Venus", "C. Earth", "D. Mars"),
    ("A. 206", "B. 207", "C. 208", "D. 209")
)

answers = ("B", "B", "A")
guesses = []
score = 0

for q_num in range(len(questions)):
    print("-------------------------")
    print(questions[q_num])
    for opt in options[q_num]:
        print(opt)
    guess = input("ជ្រើសរើស (A, B, C, D): ").upper()
    guesses.append(guess)
    if guess == answers[q_num]:
        score += 1
        print("ត្រឹមត្រូវ! (CORRECT)")
    else:
        print(f"ខុសហើយ! ចម្លើយត្រូវគឺ {answers[q_num]}")

pct = int(score / len(questions) * 100)
print(f"\nពិន្ទុសរុបរបស់អ្នក: {score}/{len(questions)} ({pct}%)")
```

**លទ្ធផល Output (Python 3):**
```text
-------------------------
1. តើភាសាណាពេញនិយមបំផុតសម្រាប់ AI?
A. HTML
B. Python
C. CSS
D. SQL
ជ្រើសរើស (A, B, C, D): B
ត្រឹមត្រូវ! (CORRECT)
-------------------------
2. តើភពណាក្តៅជាងគេក្នុងប្រព័ន្ធព្រះអាទិត្យ?
A. Mercury
B. Venus
C. Earth
D. Mars
ជ្រើសរើស (A, B, C, D): B
ត្រឹមត្រូវ! (CORRECT)
-------------------------
3. តើឆ្អឹងក្នុងរាងកាយមនុស្សពេញវ័យមានប៉ុន្មាន?
A. 206
B. 207
C. 208
D. 209
ជ្រើសរើស (A, B, C, D): A
ត្រឹមត្រូវ! (CORRECT)

ពិន្ទុសរុបរបស់អ្នក: 3/3 (100%)
```

### មេរៀនទី ២៥ — វចនានុក្រមផ្ទុកគូ Key និង Value (Dictionaries) — [03:03:27](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=11007s)

**Dictionary (`dict`)** គឺជាបណ្តុំទិន្នន័យជាគូ `{key: value}` (ដូច Object ឬ `Map` នៅក្នុង JavaScript)!
- `capitals.get("Cambodia")` ៖ ទាញតម្លៃតាម Key ដោយសុវត្ថិភាព (បើគ្មាន វាឱ្យ `None` មិន Error ទេ)
- `capitals.update({"Japan": "Tokyo"})` ៖ បន្ថែម ឬកែតម្លៃ
- `capitals.pop("China")` ៖ លុបគូទិន្នន័យចេញ
- `capitals.keys()`, `capitals.values()`, `capitals.items()`

```python
capitals = {
    "Cambodia": "Phnom Penh",
    "USA": "Washington D.C.",
    "Japan": "Tokyo"
}

capitals.update({"France": "Paris"})

print("រាជធានីកម្ពុជា:", capitals.get("Cambodia"))
print("--- បញ្ជីប្រទេស និងរដ្ឋធានីទាំងអស់ ---")
for country, city in capitals.items():
    print(f"{country}: {city}")
```

**លទ្ធផល Output (Python 3):**
```text
រាជធានីកម្ពុជា: Phnom Penh
--- បញ្ជីប្រទេស និងរដ្ឋធានីទាំងអស់ ---
Cambodia: Phnom Penh
USA: Washington D.C.
Japan: Tokyo
France: Paris
```

### មេរៀនទី ២៦ — ⭐ Project ទី ៩៖ បញ្ជីមុខម្ហូបរោងកុន (Concession Stand Program) — [03:11:33](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=11493s)

ប្រើ `Dictionary` បង្កើតម៉ឺនុយលក់ពោតលីង និងភេសជ្ជៈនៅរោងកុន ឱ្យអតិថិជនរើសមុខទំនិញដាក់ចូលកន្ត្រក រួចគណនាវិក្កយបត្រសរុប!

```python
menu = {
    "popcorn": 4.50,
    "pizza": 3.50,
    "nachos": 4.00,
    "soda": 2.00,
    "lemonade": 2.50
}

cart = []
total = 0

print("--------- MENU រោងកុន ---------")
for key, value in menu.items():
    print(f"{key:10}: ${value:.2f}")
print("-------------------------------")

while True:
    food = input("ជ្រើសរើសមុខទំនិញ (វាយ q ដើម្បីបញ្ចប់): ").lower()
    if food == "q":
        break
    elif menu.get(food) is not None:
        cart.append(food)

print("------ ការកម្ម៉ង់របស់អ្នក ------")
for food in cart:
    total += menu.get(food)
    print(food, end=" ")

print(f"\nសរុបទឹកប្រាក់: ${total:.2f}")
```

**លទ្ធផល Output (Python 3):**
```text
--------- MENU រោងកុន ---------
popcorn   : $4.50
pizza     : $3.50
nachos    : $4.00
soda      : $2.00
lemonade  : $2.50
-------------------------------
ជ្រើសរើសមុខទំនិញ (វាយ q ដើម្បីបញ្ចប់): popcorn
ជ្រើសរើសមុខទំនិញ (វាយ q ដើម្បីបញ្ចប់): soda
ជ្រើសរើសមុខទំនិញ (វាយ q ដើម្បីបញ្ចប់): pizza
ជ្រើសរើសមុខទំនិញ (វាយ q ដើម្បីបញ្ចប់): q
------ ការកម្ម៉ង់របស់អ្នក ------
popcorn soda pizza 
សរុបទឹកប្រាក់: $10.00
```

### មេរៀនទី ២៧ — ការបង្កើតលេខចៃដន្យ និងសាប់បៀ (Random Numbers) — [03:19:42](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=11982s)

បណ្ណាល័យ `import random` ក្នុង Python មានមុខងារខ្លាំងៗសម្រាប់បង្កើតហ្គេម៖
- `random.randint(1, 6)` ៖ ចាប់លេខគត់ពី `1` ដល់ `6` (**រាប់បញ្ចូលទាំង 6!**)
- `random.random()` ៖ ចាប់លេខទសភាគចន្លោះ `0.0` ដល់ `1.0`
- `random.choice(options)` ៖ ចាប់យកធាតុមួយដោយចៃដន្យចេញពី List/Tuple
- `random.shuffle(cards)` ៖ **សាប់លំដាប់បញ្ជីបៀឱ្យច្របូកច្របល់!**

```python
import random

random.seed(42)

dice = random.randint(1, 6)
options = ("rock", "paper", "scissors")
computer_pick = random.choice(options)

cards = ["2", "7", "10", "J", "Q", "K", "A"]
random.shuffle(cards)

print("បោះគ្រាប់ឡុកឡាក់ (1-6):", dice)
print("កុំព្យូទ័ររើស:", computer_pick)
print("បៀក្រោយសាប់ shuffle():", cards)
```

**លទ្ធផល Output (Python 3):**
```text
បោះគ្រាប់ឡុកឡាក់ (1-6): 6
កុំព្យូទ័ររើស: rock
បៀក្រោយសាប់ shuffle(): ['J', 'Q', 'A', '7', '10', 'K', '2']
```

### មេរៀនទី ២៨ — ⭐ Project ទី ១០៖ ហ្គេមទាយលេខសម្ងាត់ Python (Number Guessing Game) — [03:24:16](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=12256s)

កុំព្យូទ័រចាប់លេខសម្ងាត់ចន្លោះ `1` ដល់ `100` ហើយប្រើ `.isdigit()` ឆែកការពារកុំឱ្យអ្នកលេងវាយអក្សរខុស រួចប្រាប់តម្រុយ `Too high!` ឬ `Too low!`។

```python
import random

random.seed(7)
lowest_num = 1
highest_num = 100
answer = random.randint(lowest_num, highest_num)
guesses = 0

print(f"=== ហ្គេមទាយលេខ Python ({lowest_num} ដល់ {highest_num}) ===")

while True:
    guess_str = input("វាយលេខដែលអ្នកទាយ: ")
    if not guess_str.isdigit():
        print("មិនត្រឹមត្រូវទេ! សូមវាយតែលេខប៉ុណ្ណោះ។")
        continue

    guess = int(guess_str)
    guesses += 1

    if guess < answer:
        print(f"{guess} តូចជាងលេខសម្ងាត់! (Too low)")
    elif guess > answer:
        print(f"{guess} ធំជាងលេខសម្ងាត់! (Too high)")
    else:
        print(f"ត្រឹមត្រូវ! ចម្លើយគឺ {answer} (ទាយអស់ {guesses} ដង)")
        break
```

**លទ្ធផល Output (Python 3):**
```text
=== ហ្គេមទាយលេខ Python (1 ដល់ 100) ===
វាយលេខដែលអ្នកទាយ: 50
50 ធំជាងលេខសម្ងាត់! (Too high)
វាយលេខដែលអ្នកទាយ: 30
30 តូចជាងលេខសម្ងាត់! (Too low)
វាយលេខដែលអ្នកទាយ: 42
ត្រឹមត្រូវ! ចម្លើយគឺ 42 (ទាយអស់ 3 ដង)
```

### មេរៀនទី ២៩ — ⭐ Project ទី ១១៖ ហ្គេមប៉ាវ-ស៊ីង-ស៊ុម Python (Rock, Paper, Scissors) — [03:32:37](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=12757s)

ប្រើ `random.choice(("rock", "paper", "scissors"))` ប្រកួតជាមួយអ្នកលេង និងកាត់សេចក្តីឈ្នះ-ចាញ់-ស្មើ!

```python
import random

random.seed(1)
options = ("rock", "paper", "scissors")
running = True

while running:
    player = ""
    computer = random.choice(options)

    while player not in options:
        player = input("ជ្រើសរើស (rock, paper, scissors): ").lower()

    print(f"អ្នកលេង: {player} vs កុំព្យូទ័រ: {computer}")

    if player == computer:
        print("លទ្ធផល៖ ស្មើគ្នា! (Tie!)")
    elif (player == "rock" and computer == "scissors") or          (player == "paper" and computer == "rock") or          (player == "scissors" and computer == "paper"):
        print("លទ្ធផល៖ អ្នកឈ្នះហើយ! (You win!)")
    else:
        print("លទ្ធផល៖ អ្នកចាញ់ហើយ! (You lose!)")

    if input("លេងម្តងទៀតទេ? (y/n): ").lower() != "y":
        running = False

print("អរគុណសម្រាប់ការលេង!")
```

**លទ្ធផល Output (Python 3):**
```text
ជ្រើសរើស (rock, paper, scissors): paper
អ្នកលេង: paper vs កុំព្យូទ័រ: rock
លទ្ធផល៖ អ្នកឈ្នះហើយ! (You win!)
លេងម្តងទៀតទេ? (y/n): n
អរគុណសម្រាប់ការលេង!
```

### មេរៀនទី ៣០ — ⭐ Project ទី ១២៖ កម្មវិធីបោះគ្រាប់ឡុកឡាក់រូបភាព (Dice Roller Program) — [03:42:06](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=13326s)

ប្រើ `Dictionary` រក្សាទុករូបគ្រាប់ឡុកឡាក់ ASCII Art ពីលេខ `1` ដល់ `6` រួចបោះគ្រាប់ឡុកឡាក់ច្រើនគ្រាប់ព្រមគ្នា និងបូកពិន្ទុសរុប!

```python
import random

random.seed(10)
dice_art = {
    1: ("+-------+", "|       |", "|   o   |", "|       |", "+-------+"),
    2: ("+-------+", "| o     |", "|       |", "|     o |", "+-------+"),
    3: ("+-------+", "| o     |", "|   o   |", "|     o |", "+-------+"),
    4: ("+-------+", "| o   o |", "|       |", "| o   o |", "+-------+"),
    5: ("+-------+", "| o   o |", "|   o   |", "| o   o |", "+-------+"),
    6: ("+-------+", "| o   o |", "| o   o |", "| o   o |", "+-------+")
}

num_of_dice = int(input("តើចង់បោះគ្រាប់ឡុកឡាក់ប៉ុន្មានគ្រាប់?: "))
dice = [random.randint(1, 6) for _ in range(num_of_dice)]

for line in range(5):
    for die in dice:
        print(dice_art.get(die)[line], end="  ")
    print()

print(f"លេខដែលចេញ: {dice} | ពិន្ទុសរុប: {sum(dice)}")
```

**លទ្ធផល Output (Python 3):**
```text
តើចង់បោះគ្រាប់ឡុកឡាក់ប៉ុន្មានគ្រាប់?: 3
+-------+  +-------+  +-------+  
| o   o |  |       |  | o   o |  
|   o   |  |   o   |  |       |  
| o   o |  |       |  | o   o |  
+-------+  +-------+  +-------+  
លេខដែលចេញ: [5, 1, 4] | ពិន្ទុសរុប: 10
```

---

## ផ្នែកទី ៣៖ Functions, Modules & ហ្គេមអនុវត្តធំៗ

### មេរៀនទី ៣១ — ការបង្កើតមុខងារប្រើឡើងវិញ def និង return (Functions) — [03:52:12](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=13932s)

ក្នុង Python យើងបង្កើត Function ដោយប្រើពាក្យគន្លឹះ `def ឈ្មោះ_function(parameters):` និងប្រើ `return` ដើម្បីបោះលទ្ធផលមកវិញ។

```python
def display_invoice(username, amount, due_date):
    print(f"សួស្តី {username}!")
    print(f"វិក្កយបត្រចំនួន ${amount:.2f} ត្រូវបង់ត្រឹមថ្ងៃទី {due_date}។")

def create_name(first, last):
    return first.capitalize() + " " + last.capitalize()

display_invoice("Pheaktra", 42.50, "31/12")
full_name = create_name("leng", "sopheaktra")
print("ឈ្មោះពេញ:", full_name)
```

**លទ្ធផល Output (Python 3):**
```text
សួស្តី Pheaktra!
វិក្កយបត្រចំនួន $42.50 ត្រូវបង់ត្រឹមថ្ងៃទី 31/12។
ឈ្មោះពេញ: Leng Sopheaktra
```

### មេរៀនទី ៣២ — ការដាក់តម្លៃស្រាប់ឱ្យ Parameter (Default Arguments) — [04:02:50](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=14570s)

**Default Argument** គឺជាការកំណត់តម្លៃស្រាប់ឱ្យ Parameter (ឧ. `discount=0, tax=0.05`) ដើម្បីឱ្យពេលហៅ Function បើមិនបោះតម្លៃនោះទេ វានឹងប្រើតម្លៃស្រាប់ដោយស្វ័យប្រវត្តិ!

```python
def net_price(list_price, discount=0, tax=0.05):
    return list_price * (1 - discount) * (1 + tax)

print(f"តម្លៃធម្មតា ($500): ${net_price(500):.2f}")
print(f"តម្លៃបញ្ចុះ 10% ($500): ${net_price(500, 0.10):.2f}")
print(f"តម្លៃបញ្ចុះ 10% រួចពន្ធ ($500): ${net_price(500, 0.10, 0):.2f}")
```

**លទ្ធផល Output (Python 3):**
```text
តម្លៃធម្មតា ($500): $525.00
តម្លៃបញ្ចុះ 10% ($500): $472.50
តម្លៃបញ្ចុះ 10% រួចពន្ធ ($500): $450.00
```

### មេរៀនទី ៣៣ — ការបោះតម្លៃដោយបញ្ជាក់ឈ្មោះ Parameter (Keyword Arguments) — [04:08:56](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=14936s)

**Keyword Arguments** អនុញ្ញាតឱ្យយើងបញ្ជាក់ `ឈ្មោះ=តម្លៃ` ពេលហៅ Function (ឧ. `last="Sopheaktra", first="Leng"`) ធ្វើឱ្យកូដច្បាស់លាស់ និងមិនខ្វល់ពីលំដាប់មុខក្រោយ! (ឧទាហរណ៍ជិតខ្លួន៖ `sep="-"` នៅក្នុង `print()`)។

```python
def hello(greeting, title, first, last):
    print(f"{greeting} {title}{first} {last}")

# ដាក់ឈ្មោះភ្ជាប់ ទោះប្តូរលំដាប់ក៏នៅតែត្រឹមត្រូវ!
hello("សួស្តី", last="Sopheaktra", first="Leng", title="Mr. ")

# Keyword argument sep="-" ក្នុង print()
print("012", "345", "678", sep="-")
```

**លទ្ធផល Output (Python 3):**
```text
សួស្តី Mr. Leng Sopheaktra
012-345-678
```

### មេរៀនទី ៣៤ — ទទួលតម្លៃសេរីគ្មានដែនកំណត់ (*args និង **kwargs) — [04:15:40](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=15340s)

ចំណុចពិសេសបំផុតមួយក្នុង Python៖
- `*args` (**Arguments**) ៖ ប្រមូលតម្លៃធម្មតាប៉ុន្មានតួក៏បាន ដាក់ចូលជា **Tuple**។
- `**kwargs` (**Keyword Arguments**) ៖ ប្រមូលតម្លៃមានឈ្មោះ `key=value` ប៉ុន្មានគូក៏បាន ដាក់ចូលជា **Dictionary**!

```python
def shipping_label(*args, **kwargs):
    for arg in args:
        print(arg, end=" ")
    print()
    print(f"អាសយដ្ឋាន៖ {kwargs.get('street')}, {kwargs.get('city')}, {kwargs.get('country')}")

shipping_label(
    "Mr.", "Leng", "Sopheaktra",
    street="ផ្លូវ 271",
    city="ភ្នំពេញ",
    country="កម្ពុជា"
)
```

**លទ្ធផល Output (Python 3):**
```text
Mr. Leng Sopheaktra 
អាសយដ្ឋាន៖ ផ្លូវ 271, ភ្នំពេញ, កម្ពុជា
```

### មេរៀនទី ៣៥ — វត្ថុដែលអាចរត់ Loop ម្តងមួយធាតុបាន (Iterables) — [04:30:33](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=16233s)

**Iterable** គឺជារាល់ទិន្នន័យណាដែលអាចដាក់ក្នុង `for item in ...:` បាន រួមមាន៖ `List`, `Tuple`, `Set`, `String` (រត់ម្តង ១ តួអក្សរ!), និង `Dictionary`។

```python
name = "PYTHON"
for char in name:
    print(char, end="-")
print()

my_dict = {"A": 95, "B": 85, "C": 75}
for grade, min_score in my_dict.items():
    print(f"និទ្ទេស {grade} >= {min_score} ពិន្ទុ")
```

**លទ្ធផល Output (Python 3):**
```text
P-Y-T-H-O-N-
និទ្ទេស A >= 95 ពិន្ទុ
និទ្ទេស B >= 85 ពិន្ទុ
និទ្ទេស C >= 75 ពិន្ទុ
```

### មេរៀនទី ៣៦ — ការឆែកថាតើមានធាតុនៅខាងក្នុងឬអត់ (Membership Operators: in / not in) — [04:37:04](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=16624s)

ប្រើ `in` និង `not in` ដើម្បីឆែកយ៉ាងលឿនថាតើអក្សរ ឬធាតុមួយមាននៅក្នុង `String`, `List`, `Set`, ឬ `Dictionary` ឬអត់ (ឧ. ឆែកថា Email មានសញ្ញា `@` និង `.` ត្រឹមត្រូវឬអត់)!

```python
email = "pheaktra@gmail.com"

if "@" in email and "." in email:
    print(f"អ៊ីមែល '{email}' មានទម្រង់ត្រឹមត្រូវ!")
else:
    print("អ៊ីមែលមិនត្រឹមត្រូវទេ!")

students = {"Kosal", "Dara", "Pheaktra"}
search = "Pheaktra"
if search in students:
    print(f"រកឃើញសិស្សឈ្មោះ {search} នៅក្នុងថ្នាក់!")
```

**លទ្ធផល Output (Python 3):**
```text
អ៊ីមែល 'pheaktra@gmail.com' មានទម្រង់ត្រឹមត្រូវ!
រកឃើញសិស្សឈ្មោះ Pheaktra នៅក្នុងថ្នាក់!
```

### មេរៀនទី ៣៧ — ការបង្កើត និងច្រោះបញ្ជីក្នុង ១ បន្ទាត់ (List Comprehensions) — [04:45:56](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=17156s)

**List Comprehension** គឺជាក្បាច់សរសេរកូដដ៏ខ្លី និងពេញនិយមបំផុតក្នុង Python សម្រាប់បង្កើត List ថ្មីត្រឹម ១ បន្ទាត់៖
`[កន្សោមលទ្ធផល for ធាតុ in បញ្ជី if លក្ខខណ្ឌ]`

```python
doubles = [x * 2 for x in range(1, 6)]
squares = [z * z for z in range(1, 6)]

grades = [85, 42, 79, 90, 56, 61, 30]
passing_grades = [g for g in grades if g >= 60]

print("គុណនឹង 2:", doubles)
print("ការ៉េ:", squares)
print("ពិន្ទុជាប់ (>=60):", passing_grades)
```

**លទ្ធផល Output (Python 3):**
```text
គុណនឹង 2: [2, 4, 6, 8, 10]
ការ៉េ: [1, 4, 9, 16, 25]
ពិន្ទុជាប់ (>=60): [85, 79, 90, 61]
```

### មេរៀនទី ៣៨ — ការបំបែកជម្រើស match-case ជំនួស switch (Match-Case Statements) — [04:56:17](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=17777s)

ចាប់ពី Python 3.10+ មក Python មាន `match ... case` (ដូច `switch` ក្នុង JS/C# តែខ្លាំងជាង និងមិនបាច់សរសេរ `break` ឡើយ!)៖
- ប្រើសញ្ញា `|` សម្រាប់ភ្ជាប់ច្រើនករណី (ឧ. `case "Saturday" | "Sunday":`)
- ប្រើ `case _:` ជំនួស `default:`។

```python
def is_weekend(day):
    match day:
        case "Saturday" | "Sunday":
            return True
        case "Monday" | "Tuesday" | "Wednesday" | "Thursday" | "Friday":
            return False
        case _:
            return False

print("តើថ្ងៃ Sunday ជាចុងសប្តាហ៍ទេ?:", is_weekend("Sunday"))
print("តើថ្ងៃ Tuesday ជាចុងសប្តាហ៍ទេ?:", is_weekend("Tuesday"))
```

**លទ្ធផល Output (Python 3):**
```text
តើថ្ងៃ Sunday ជាចុងសប្តាហ៍ទេ?: True
តើថ្ងៃ Tuesday ជាចុងសប្តាហ៍ទេ?: False
```

### មេរៀនទី ៣៩ — ការបំបែកឯកសារកូដ និងហៅ Modules មកប្រើ (Modules) — [05:02:13](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=18133s)

**Module** គឺជាឯកសារ `.py` ដែលផ្ទុកកូដ Functions/Variables សម្រាប់យកទៅ `import` ប្រើនៅឯកសារផ្សេងៗ៖
- `import math` (ហៅឈ្មោះពេញ `math.pi`)
- `import math as m` (ដាក់ឈ្មោះហៅក្រៅខ្លី `m.pi`)
- `from math import pi, sqrt` (ទាញយកតែមុខងារដែលត្រូវការ)

```python
import math as m

def square(x):
    return x ** 2

def cube(x):
    return x ** 3

print("តម្លៃ Pi ពី module math:", round(m.pi, 5))
print("ការ៉េនៃ 4:", square(4))
print("គូបនៃ 3:", cube(3))
```

**លទ្ធផល Output (Python 3):**
```text
តម្លៃ Pi ពី module math: 3.14159
ការ៉េនៃ 4: 16
គូបនៃ 3: 27
```

### មេរៀនទី ៤០ — ដែនកំណត់អថេរ និងច្បាប់ LEGB (Scope Resolution) — [05:08:51](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=18531s)

Python ស្វែងរកអថេរតាមលំដាប់អាទិភាព **LEGB**៖
1. **L — Local** (អថេរក្នុង Function បច្ចុប្បន្ន)
2. **E — Enclosed** (អថេរក្នុង Function មេខាងក្រៅ)
3. **G — Global** (អថេរនៅខាងក្រៅបង្អស់នៃឯកសារ)
4. **B — Built-in** (របស់ស្រាប់ក្នុង Python ដូចជា `e` ក្នុង `math`)

```python
x = "Global X"  # Global scope

def outer():
    x = "Enclosed X"  # Enclosed scope

    def inner():
        x = "Local X"  # Local scope (អាទិភាពទី 1)
        print("ខាងក្នុង inner():", x)

    inner()
    print("ខាងក្នុង outer():", x)

outer()
print("ខាងក្រៅបង្អស់:", x)
```

**លទ្ធផល Output (Python 3):**
```text
ខាងក្នុង inner(): Local X
ខាងក្នុង outer(): Enclosed X
ខាងក្រៅបង្អស់: Global X
```

### មេរៀនទី ៤១ — អត្ថន័យនៃ if __name__ == '__main__': — [05:14:22](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=18862s)

ពេលយើងសរសេរកម្មវិធី Python ធំៗ គេតែងដាក់ `if __name__ == '__main__': main()` នៅខាងក្រោមបង្អស់៖
- បើយើង **Run ឯកសារនោះដោយផ្ទាល់** `__name__` នឹងស្មើ `'__main__'` ដូច្នេះ `main()` ដំណើរការ។
- បើយើងគ្រាន់តែ **`import` ឯកសារនោះចូលឯកសារផ្សេង** វានឹងមិនច្រឡំ Run `main()` ដោយស្វ័យប្រវត្តិទេ!

```python
def favorite_food(food):
    print(f"ម្ហូបដែលអ្នកចូលចិត្តគឺ {food}")

def main():
    print("កម្មវិធីមេកំពុងដំណើរការផ្ទាល់!")
    favorite_food("អាម៉ុកត្រី")

if __name__ == '__main__':
    main()
```

**លទ្ធផល Output (Python 3):**
```text
កម្មវិធីមេកំពុងដំណើរការផ្ទាល់!
ម្ហូបដែលអ្នកចូលចិត្តគឺ អាម៉ុកត្រី
```

### មេរៀនទី ៤២ — ⭐ Project ទី ១៣៖ កម្មវិធីគណនីធនាគារ ATM (Banking Program) — [05:23:34](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=19414s)

បែងចែកកូដជា Functions ស្អាតៗ៖ `show_balance()`, `deposit()`, និង `withdraw()` ព្រមទាំងឆែកការពារកុំឱ្យដកប្រាក់លើសសមតុល្យ!

```python
def show_balance(balance):
    print(f"សមតុល្យបច្ចុប្បន្នរបស់អ្នក: ${balance:,.2f}")

def deposit():
    amount = float(input("បញ្ចូលទឹកប្រាក់ត្រូវដាក់ ($): "))
    if amount < 0:
        print("ចំនួនទឹកប្រាក់មិនត្រឹមត្រូវ!")
        return 0
    return amount

def withdraw(balance):
    amount = float(input("បញ្ចូលទឹកប្រាក់ត្រូវដក ($): "))
    if amount > balance:
        print("សមតុល្យមិនគ្រប់គ្រាន់ទេ!")
        return 0
    elif amount < 0:
        print("ត្រូវធំជាង 0!")
        return 0
    return amount

balance = 100.0
is_running = True

while is_running:
    print("--- ប្រព័ន្ធធនាគារ PYTHON BANK (1.មើលលុយ 2.ដាក់លុយ 3.ដកលុយ 4.ចាកចេញ) ---")
    choice = input("ជ្រើសរើស (1-4): ")
    if choice == "1":
        show_balance(balance)
    elif choice == "2":
        balance += deposit()
    elif choice == "3":
        balance -= withdraw(balance)
    elif choice == "4":
        is_running = False

show_balance(balance)
print("អរគុណសម្រាប់ការប្រើប្រាស់ធនាគារយើងខ្ញុំ!")
```

**លទ្ធផល Output (Python 3):**
```text
--- ប្រព័ន្ធធនាគារ PYTHON BANK (1.មើលលុយ 2.ដាក់លុយ 3.ដកលុយ 4.ចាកចេញ) ---
ជ្រើសរើស (1-4): 2
បញ្ចូលទឹកប្រាក់ត្រូវដាក់ ($): 250
--- ប្រព័ន្ធធនាគារ PYTHON BANK (1.មើលលុយ 2.ដាក់លុយ 3.ដកលុយ 4.ចាកចេញ) ---
ជ្រើសរើស (1-4): 3
បញ្ចូលទឹកប្រាក់ត្រូវដក ($): 80
--- ប្រព័ន្ធធនាគារ PYTHON BANK (1.មើលលុយ 2.ដាក់លុយ 3.ដកលុយ 4.ចាកចេញ) ---
ជ្រើសរើស (1-4): 4
សមតុល្យបច្ចុប្បន្នរបស់អ្នក: $270.00
អរគុណសម្រាប់ការប្រើប្រាស់ធនាគារយើងខ្ញុំ!
```

### មេរៀនទី ៤៣ — ⭐ Project ទី ១៤៖ ហ្គេមបង្វិលរង្វាន់ (Python Slot Machine) — [05:38:34](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=20314s)

បង្វិលនិមិត្តសញ្ញា ៣ ជួរដោយ `random.choice` បើចេញដូចគ្នាទាំង ៣ នឹងឈ្នះរង្វាន់គុណនឹង `3x`, `5x`, ឬ `20x`!

```python
import random

random.seed(12)

def spin_row():
    symbols = ["🍒", "🍉", "🍋", "🔔", "⭐"]
    return [random.choice(symbols) for _ in range(3)]

def get_payout(row, bet):
    if row[0] == row[1] == row[2]:
        multipliers = {"🍒": 3, "🍉": 4, "🍋": 5, "🔔": 10, "⭐": 20}
        return bet * multipliers.get(row[0], 0)
    return 0

balance = 100
bet = int(input("សមតុល្យ $100 - បញ្ចូលប្រាក់ភ្នាល់ ($): "))
balance -= bet

row = spin_row()
print("លទ្ធផលបង្វិល៖ " + " | ".join(row))
payout = get_payout(row, bet)

if payout > 0:
    print(f"អបអរសាទរ! អ្នកឈ្នះ ${payout}!")
else:
    print("សោកស្តាយ មិនត្រូវរង្វាន់ជុំនេះទេ!")
balance += payout
print(f"សមតុល្យចុងក្រោយ: ${balance}")
```

**លទ្ធផល Output (Python 3):**
```text
សមតុល្យ $100 - បញ្ចូលប្រាក់ភ្នាល់ ($): 20
លទ្ធផលបង្វិល៖ 🔔 | 🍋 | ⭐
សោកស្តាយ មិនត្រូវរង្វាន់ជុំនេះទេ!
សមតុល្យចុងក្រោយ: $80
```

### មេរៀនទី ៤៤ — ⭐ Project ទី ១៥៖ កម្មវិធីបំប្លែងសារសម្ងាត់ (Encryption Program) — [05:58:45](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=21525s)

បង្កើតប្រព័ន្ធបំប្លែងសារសម្ងាត់ (**Substitution Cipher**) ដោយសាប់តារាងតួអក្សរ `key` ដើម្បី **Encrypt (លាក់សារ)** និង **Decrypt (បកប្រែសារដើមវិញ)**!

```python
import random
import string

random.seed(99)
chars = " " + string.ascii_letters + string.digits + string.punctuation
chars = list(chars)
key = chars.copy()
random.shuffle(key)

# 1. Encrypt (លាក់សារ)
plain_text = input("បញ្ចូលសារដើមត្រូវលាក់សម្ងាត់: ")
cipher_text = ""
for letter in plain_text:
    index = chars.index(letter)
    cipher_text += key[index]

# 2. Decrypt (បំប្លែងមកសារដើមវិញ)
decrypted = ""
for letter in cipher_text:
    index = key.index(letter)
    decrypted += chars[index]

print(f"សារដើម     : {plain_text}")
print(f"សារសម្ងាត់   : {cipher_text}")
print(f"បកប្រែវិញ   : {decrypted}")
```

**លទ្ធផល Output (Python 3):**
```text
បញ្ចូលសារដើមត្រូវលាក់សម្ងាត់: Hello Python 2026!
សារដើម     : Hello Python 2026!
សារសម្ងាត់   : DS22TuX(x:TouH_H ~
បកប្រែវិញ   : Hello Python 2026!
```

### មេរៀនទី ៤៥ — ⭐ Project ទី ១៦៖ ហ្គេមទាយពាក្យអង់គ្លេស (Hangman Game) — [06:07:26](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=22046s)

ហ្គេមដ៏ល្បី **Hangman**៖ ទាយពាក្យម្តង ១ តួអក្សរ! រាល់ពេលទាយខុស រូបមនុស្សនឹងត្រូវគូរបន្ថែម ១ ផ្នែក រហូតដល់ទាយត្រូវពាក្យទាំងមូល ឬអស់ជីវិត ៦ ដង។

```python
answer = "python"
hint = ["_"] * len(answer)
wrong_guesses = 0
guessed_letters = set()

print("=== ហ្គេមទាយពាក្យ HANGMAN ===")
while "_" in hint and wrong_guesses < 6:
    print("ពាក្យ៖ " + " ".join(hint))
    guess = input("ទាយអក្សរ 1 តួ: ").lower()

    if guess in guessed_letters:
        print(f"អក្សរ '{guess}' ធ្លាប់ទាយរួចហើយ!")
        continue
    guessed_letters.add(guess)

    if guess in answer:
        for i in range(len(answer)):
            if answer[i] == guess:
                hint[i] = guess
    else:
        wrong_guesses += 1
        print(f"ខុសហើយ! (ខុស {wrong_guesses}/6 ដង)")

print("ពាក្យពេញគឺ៖ " + "".join(hint))
print("អបអរសាទរ អ្នកឈ្នះហើយ!" if "_" not in hint else "ចាញ់ហើយ!")
```

**លទ្ធផល Output (Python 3):**
```text
=== ហ្គេមទាយពាក្យ HANGMAN ===
ពាក្យ៖ _ _ _ _ _ _
ទាយអក្សរ 1 តួ: p
ពាក្យ៖ p _ _ _ _ _
ទាយអក្សរ 1 តួ: y
ពាក្យ៖ p y _ _ _ _
ទាយអក្សរ 1 តួ: a
ខុសហើយ! (ខុស 1/6 ដង)
ពាក្យ៖ p y _ _ _ _
ទាយអក្សរ 1 តួ: t
ពាក្យ៖ p y t _ _ _
ទាយអក្សរ 1 តួ: h
ពាក្យ៖ p y t h _ _
ទាយអក្សរ 1 តួ: o
ពាក្យ៖ p y t h o _
ទាយអក្សរ 1 តួ: n
ពាក្យពេញគឺ៖ python
អបអរសាទរ អ្នកឈ្នះហើយ!
```

---

## ផ្នែកទី ៤៖ Python OOP — Classes, Inheritance & Decorators

### មេរៀនទី ៤៦ — ការសរសេរកូដបែប OOP៖ Class, __init__ និង self (Python OOP) — [06:32:32](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=23552s)

នៅក្នុង Python ការបង្កើត Class និង Constructor មានទម្រង់ងាយចាំ៖
- `def __init__(self, model, year, color):` គឺជា **Constructor** (ដូច Constructor ក្នុង C# និង `constructor()` ក្នុង JS)។
- `self` សំដៅលើ Object ដែលកំពុងបង្កើតផ្ទាល់ (ដូច `this` នៅក្នុង JavaScript និង C#)!

```python
class Car:
    def __init__(self, model, year, color, for_sale):
        self.model = model
        self.year = year
        self.color = color
        self.for_sale = for_sale

    def drive(self):
        print(f"អ្នកកំពុងបើកឡាន {self.color} {self.model} ({self.year})")

    def stop(self):
        print(f"អ្នកបានឈប់ឡាន {self.model}")

car1 = Car("Mustang", 2025, "ពណ៌ក្រហម", False)
car2 = Car("Corvette", 2026, "ពណ៌ខៀវ", True)

car1.drive()
car2.drive()
car1.stop()
```

**លទ្ធផល Output (Python 3):**
```text
អ្នកកំពុងបើកឡាន ពណ៌ក្រហម Mustang (2025)
អ្នកកំពុងបើកឡាន ពណ៌ខៀវ Corvette (2026)
អ្នកបានឈប់ឡាន Mustang
```

### មេរៀនទី ៤៧ — អថេររួមរបស់ Class ទាំងមូល (Class Variables) — [06:44:50](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=24290s)

- **Instance Variables** (ប្រកាសក្នុង `__init__` ដោយ `self.name`) ៖ ខុសៗគ្នាតាមសិស្សម្នាក់ៗ។
- **Class Variables** (ប្រកាសនៅក្រោម `class Student:` ផ្ទាល់) ៖ ជារបស់រួមសម្រាប់គ្រប់ Object ទាំងអស់ (ដូច `static` ក្នុង C#)!

```python
class Student:
    class_year = 2026
    num_students = 0

    def __init__(self, name, age):
        self.name = name
        self.age = age
        Student.num_students += 1

s1 = Student("Sopheaktra", 21)
s2 = Student("Kosal", 22)
s3 = Student("Dara", 20)

print(f"ថ្នាក់បញ្ចប់ការសិក្សាឆ្នាំ {Student.class_year} មានសិស្សសរុប {Student.num_students} នាក់៖")
print(f"- {s1.name}, {s2.name}, {s3.name}")
```

**លទ្ធផល Output (Python 3):**
```text
ថ្នាក់បញ្ចប់ការសិក្សាឆ្នាំ 2026 មានសិស្សសរុប 3 នាក់៖
- Sopheaktra, Kosal, Dara
```

### មេរៀនទី ៤៨ — ការស្នងមរតកពី Class មេ (Inheritance) — [06:53:06](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=24786s)

ក្នុង Python ដើម្បីឱ្យ Class កូនស្នងមរតកពី Class មេ គ្រាន់តែដាក់ឈ្មោះមេក្នុងវង់ក្រចក៖ `class Dog(Animal):`!

```python
class Animal:
    def __init__(self, name):
        self.name = name
        self.is_alive = True

    def eat(self):
        print(f"{self.name} កំពុងស៊ីចំណី")

class Dog(Animal):
    def speak(self):
        print(f"{self.name} ព្រុស៖ វ៉ូស! (WOOF!)")

class Cat(Animal):
    def speak(self):
        print(f"{self.name} ស្រែក៖ ម៉्याव! (MEOW!)")

dog = Dog("Scooby")
cat = Cat("Garfield")

dog.eat()
dog.speak()
cat.speak()
```

**លទ្ធផល Output (Python 3):**
```text
Scooby កំពុងស៊ីចំណី
Scooby ព្រុស៖ វ៉ូស! (WOOF!)
Garfield ស្រែក៖ ម៉्याव! (MEOW!)
```

### មេរៀនទី ៤៩ — ការស្នងមរតកពីមេច្រើនក្នុងពេលតែមួយ (Multiple & Multilevel Inheritance) — [07:00:02](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=25202s)

ខុសពី C# ដែលត្រូវប្រើ Interface — **Python អនុញ្ញាតឱ្យ Class កូនស្នងមរតកពី Class មេច្រើនក្នុងពេលតែមួយដោយផ្ទាល់** ដូចជា `class Fish(Prey, Predator):`!

```python
class Animal:
    def __init__(self, name):
        self.name = name

class Prey(Animal):
    def flee(self):
        print(f"{self.name} កំពុងរត់/ហែលគេចខ្លួន!")

class Predator(Animal):
    def hunt(self):
        print(f"{self.name} កំពុងប្រមាញ់ចំណី!")

class Fish(Prey, Predator):
    pass

nemo = Fish("ត្រីតូចធំ")
nemo.flee()
nemo.hunt()
```

**លទ្ធផល Output (Python 3):**
```text
ត្រីតូចធំ កំពុងរត់/ហែលគេចខ្លួន!
ត្រីតូចធំ កំពុងប្រមាញ់ចំណី!
```

### មេរៀនទី ៥០ — ការហៅ Constructor ឬ Method របស់មេមកប្រើ (super()) — [07:08:04](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=25684s)

`super()` ប្រើក្នុង Class កូនដើម្បីហៅ `__init__()` ឬ Method របស់ Class មេមកប្រើរួមគ្នា កុំឱ្យសរសេរ `self.color = color` ដដែលៗគ្រប់រូបរាងធរណីមាត្រ!

```python
class Shape:
    def __init__(self, color, is_filled):
        self.color = color
        self.is_filled = is_filled

    def describe(self):
        state = "ចាក់ពណ៌ពេញ" if self.is_filled else "គ្មានផ្ទៃពណ៌"
        print(f"រូបរាងពណ៌ {self.color} ({state})")

class Circle(Shape):
    def __init__(self, color, is_filled, radius):
        super().__init__(color, is_filled)
        self.radius = radius

    def describe(self):
        super().describe()
        print(f"-> ជារង្វង់មានក្រឡាផ្ទៃ {3.14 * self.radius ** 2:.2f} cm²")

circle = Circle("ក្រហម", True, 5)
circle.describe()
```

**លទ្ធផល Output (Python 3):**
```text
រូបរាងពណ៌ ក្រហម (ចាក់ពណ៌ពេញ)
-> ជារង្វង់មានក្រឡាផ្ទៃ 78.50 cm²
```

### មេរៀនទី ៥១ — ពហុទម្រង់ និង Abstract Method (Polymorphism) — [07:21:10](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=26470s)

ប្រើ `from abc import ABC, abstractmethod` ដើម្បីកំណត់ថារាល់រូបរាង `Shape` ទាំងអស់ត្រូវតែមានមុខងារ `area()` រៀងៗខ្លួន រួចរត់ Loop គណនាក្រឡាផ្ទៃព្រមគ្នា!

```python
from abc import ABC, abstractmethod

class Shape(ABC):
    @abstractmethod
    def area(self):
        pass

class Circle(Shape):
    def __init__(self, radius): self.radius = radius
    def area(self): return 3.14 * self.radius ** 2

class Square(Shape):
    def __init__(self, side): self.side = side
    def area(self): return self.side ** 2

class Pizza(Circle):
    def __init__(self, topping, radius):
        super().__init__(radius)
        self.topping = topping

shapes = [Circle(4), Square(5), Pizza("Pepperoni", 15)]
for s in shapes:
    print(f"{type(s).__name__:8} -> ក្រឡាផ្ទៃ = {s.area():.2f} cm²")
```

**លទ្ធផល Output (Python 3):**
```text
Circle   -> ក្រឡាផ្ទៃ = 50.24 cm²
Square   -> ក្រឡាផ្ទៃ = 25.00 cm²
Pizza    -> ក្រឡាផ្ទៃ = 706.50 cm²
```

### មេរៀនទី ៥២ — ទស្សនវិជ្ជា Duck Typing («បើវាដើរដូចទា ស្រែកដូចទា វាគឺជាទា») — [07:29:15](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=26955s)

**Duck Typing** គឺជារបៀប Polymorphism មួយទៀតរបស់ Python ដោយមិនចាំបាច់ស្នងមរតកពីមេរួមគ្នាឡើយ៖ ឱ្យតែ Object នោះមាន Attributes និង Methods ដូចគ្នា (ឧ. `alive` និង `speak()`) នោះវាអាចដាក់ក្នុង List ហៅប្រើរួមគ្នាបានទាំងអស់ (សូម្បីតែឡាន `Car` ស៊ីផ្លេ)!

```python
class Dog:
    alive = True
    def speak(self): print("ឆ្កែ៖ WOOF!")

class Cat:
    alive = True
    def speak(self): print("ឆ្មា៖ MEOW!")

class Car:
    alive = False
    def speak(self): print("ឡានស៊ីផ្លេ៖ HONK!")

things = [Dog(), Cat(), Car()]
for t in things:
    t.speak()
    print("  មានជីវិតទេ?:", t.alive)
```

**លទ្ធផល Output (Python 3):**
```text
ឆ្កែ៖ WOOF!
  មានជីវិតទេ?: True
ឆ្មា៖ MEOW!
  មានជីវិតទេ?: True
ឡានស៊ីផ្លេ៖ HONK!
  មានជីវិតទេ?: False
```

### មេរៀនទី ៥៣ — មុខងារជំនួយប្រចាំ Class (@staticmethod) — [07:33:34](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=27214s)

`@staticmethod` គឺជា Method ដែលស្ថិតក្នុង Class តែមិនប្រើ `self` (មិនពឹងលើ Object ណាមួយឡើយ) — ហៅតាមឈ្មោះ Class ផ្ទាល់ ដូចជា `Employee.is_valid_position("Rocket Scientist")`។

```python
class Employee:
    def __init__(self, name, position):
        self.name = name
        self.position = position

    def get_info(self):
        return f"{self.name} = {self.position}"

    @staticmethod
    def is_valid_position(position):
        valid = ["Manager", "Cashier", "Cook", "Janitor"]
        return position in valid

print("តើ Cook ជាតំណែងត្រឹមត្រូវទេ?:", Employee.is_valid_position("Cook"))
print("តើ Astronaut មានក្នុងហាងទេ?:", Employee.is_valid_position("Astronaut"))

emp1 = Employee("Sopheaktra", "Manager")
print(emp1.get_info())
```

**លទ្ធផល Output (Python 3):**
```text
តើ Cook ជាតំណែងត្រឹមត្រូវទេ?: True
តើ Astronaut មានក្នុងហាងទេ?: False
Sopheaktra = Manager
```

### មេរៀនទី ៥៤ — មុខងារគ្រប់គ្រងទិន្នន័យរួមរបស់ Class (@classmethod) — [07:39:31](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=27571s)

`@classmethod` ទទួល `cls` (សំដៅលើ Class ផ្ទាល់) ជា Parameter ដំបូង អនុញ្ញាតឱ្យវាអាន និងគណនាលើ **Class Variables** ដូចជាចំនួនសិស្សសរុប និងមធ្យមភាគ GPA រួមនៃថ្នាក់ទាំងមូល!

```python
class Student:
    count = 0
    total_gpa = 0

    def __init__(self, name, gpa):
        self.name = name
        self.gpa = gpa
        Student.count += 1
        Student.total_gpa += gpa

    @classmethod
    def get_count(cls):
        return f"ចំនួនសិស្សសរុប: {cls.count} នាក់"

    @classmethod
    def get_average_gpa(cls):
        return 0 if cls.count == 0 else round(cls.total_gpa / cls.count, 2)

s1 = Student("Pheaktra", 3.9)
s2 = Student("Kosal", 3.5)
s3 = Student("Dara", 3.7)

print(Student.get_count())
print("GPA មធ្យមរួមរបស់ថ្នាក់:", Student.get_average_gpa())
```

**លទ្ធផល Output (Python 3):**
```text
ចំនួនសិស្សសរុប: 3 នាក់
GPA មធ្យមរួមរបស់ថ្នាក់: 3.7
```

### មេរៀនទី ៥៥ — មុខងារពិសេសគូសបន្ទាត់ពីរជាន់ (Magic / Dunder Methods) — [07:46:16](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=27976s)

**Magic Methods** (ហៅម្យ៉ាងទៀតថា **Dunder** = Double Underscore `__...__`) អនុញ្ញាតឱ្យយើងកំណត់ថាតើ Object របស់យើងធ្វើការយ៉ាងណាពេលជួប `print()`, `==`, `<`, `+`, ឬ `in`!

```python
class Book:
    def __init__(self, title, author, num_pages):
        self.title = title
        self.author = author
        self.num_pages = num_pages

    def __str__(self):
        return f"'{self.title}' និពន្ធដោយ {self.author} ({self.num_pages} ទំព័រ)"

    def __add__(self, other):
        return self.num_pages + other.num_pages

    def __contains__(self, keyword):
        return keyword in self.title or keyword in self.author

b1 = Book("Python Clean Code", "Bro Code", 310)
b2 = Book("Full-Stack Web", "Pheaktra", 420)

print(b1)
print("ផលបូកទំព័រសៀវភៅទាំង 2 (b1 + b2):", b1 + b2)
print("មានពាក្យ 'Python' ក្នុង b1 ទេ?:", "Python" in b1)
```

**លទ្ធផល Output (Python 3):**
```text
'Python Clean Code' និពន្ធដោយ Bro Code (310 ទំព័រ)
ផលបូកទំព័រសៀវភៅទាំង 2 (b1 + b2): 730
មានពាក្យ 'Python' ក្នុង b1 ទេ?: True
```

### មេរៀនទី ៥៦ — ការគ្រប់គ្រង Getter, Setter និង Deleter (@property) — [07:59:51](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=28791s)

`@property` ក្នុង Python ធ្វើតួនាទីដូច **Getters & Setters** ក្នុង C#៖ អនុញ្ញាតឱ្យយើងការពារអថេរខាងក្នុង (`self._width`) និងត្រួតពិនិត្យតម្លៃមុនអនុញ្ញាតឱ្យកែប្រែ!

```python
class Rectangle:
    def __init__(self, width, height):
        self._width = width
        self._height = height

    @property
    def width(self):
        return f"{self._width:.1f} cm"

    @width.setter
    def width(self, new_width):
        if new_width > 0:
            self._width = new_width
        else:
            print("កំហុស៖ ទទឹងត្រូវតែធំជាង 0!")

rect = Rectangle(3, 4)
rect.width = -5   # Setter ចាប់កំហុសបាន!
rect.width = 7.5  # Setter អនុញ្ញាតឱ្យកែ
print("ទទឹងបច្ចុប្បន្ន:", rect.width)
```

**លទ្ធផល Output (Python 3):**
```text
កំហុស៖ ទទឹងត្រូវតែធំជាង 0!
ទទឹងបច្ចុប្បន្ន: 7.5 cm
```

### មេរៀនទី ៥៧ — ការស្រោបបន្ថែមមុខងារលើ Function ដើម (Decorators — @) — [08:07:33](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=29253s)

**Decorator (`@`)** គឺជា Function ដែលស្រោបពីលើ Function មួយទៀតដើម្បីបន្ថែមសកម្មភាពមុន ឬក្រោយ ដោយមិនបាច់កែកូដក្នុង Function ដើមឡើយ! (ឧទាហរណ៍ល្បីរបស់ Bro Code៖ បន្ថែមគ្រាប់ស្ករ `@add_sprinkles` និងសូកូឡា `@add_fudge` លើការ៉េម!)

```python
def add_sprinkles(func):
    def wrapper(*args, **kwargs):
        print("*អ្នកបានបន្ថែមគ្រាប់ស្ករពណ៌ (Sprinkles)*")
        func(*args, **kwargs)
    return wrapper

def add_fudge(func):
    def wrapper(*args, **kwargs):
        print("*អ្នកបានស្រោចសូកូឡា (Fudge)*")
        func(*args, **kwargs)
    return wrapper

@add_sprinkles
@add_fudge
def get_ice_cream(flavor):
    print(f"នេះគឺជាការ៉េមរសជាតិ {flavor} របស់អ្នក!")

get_ice_cream("វ៉ានីឡា (Vanilla)")
```

**លទ្ធផល Output (Python 3):**
```text
*អ្នកបានបន្ថែមគ្រាប់ស្ករពណ៌ (Sprinkles)*
*អ្នកបានស្រោចសូកូឡា (Fudge)*
នេះគឺជាការ៉េមរសជាតិ វ៉ានីឡា (Vanilla) របស់អ្នក!
```

---

## ផ្នែកទី ៥៖ ឯកសារ Files, កាលបរិច្ឆេទ, Multithreading & API

### មេរៀនទី ៥៨ — ការចាប់កំហុស try / except / finally (Exception Handling) — [08:14:57](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=29697s)

ក្នុង Python គេប្រើពាក្យ `except` (ជំនួស `catch` ក្នុង JS/C#) រួមជាមួយ `try` និង `finally` ដើម្បីទប់ស្កាត់កុំឱ្យកម្មវិធីគាំងពេលអ្នកប្រើវាយអក្សរខុស ឬចែកនឹងសូន្យ៖
- `ZeroDivisionError` ៖ ចែកនឹងសូន្យ (`1 / 0`)
- `ValueError` ៖ បម្លែងអក្សរ `"pizza"` ទៅជា `int`

```python
try:
    number = int(input("បញ្ចូលលេខសម្រាប់យក 100 ទៅចែក: "))
    print(f"លទ្ធផល 100 / {number} = {100 / number}")
except ZeroDivisionError:
    print("កំហុស៖ មិនអាចចែកនឹងសូន្យ (0) បានទេ!")
except ValueError:
    print("កំហុស៖ សូមបញ្ចូលតែលេខគត់ប៉ុណ្ណោះ!")
finally:
    print("សម្អាតធនធានរួចរាល់ (finally តែងតែដំណើរការជានិច្ច)")
```

**លទ្ធផល Output (Python 3):**
```text
បញ្ចូលលេខសម្រាប់យក 100 ទៅចែក: 0
កំហុស៖ មិនអាចចែកនឹងសូន្យ (0) បានទេ!
សម្អាតធនធានរួចរាល់ (finally តែងតែដំណើរការជានិច្ច)
```

### មេរៀនទី ៥៩ — ការឆែករកឯកសារ និងថត Folder លើកុំព្យូទ័រ (File Detection) — [08:20:46](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=30046s)

ប្រើ `import os` ដើម្បីឆែកមើលថាតើទីតាំង File ឬ Folder មួយពិតជាមាននៅលើកុំព្យូទ័រឬអត់ មុននឹងបើកអាន៖
- `os.path.exists(path)` ៖ មានទីតាំងនោះមែនឬអត់?
- `os.path.isfile(path)` ៖ ជាឯកសារ (File)? | `os.path.isdir(path)` ៖ ជាថត (Folder)?

```python
import os

file_path = "."  # ថតបច្ចុប្បន្ន (Current Directory)

if os.path.exists(file_path):
    print(f"រកឃើញទីតាំង '{os.path.abspath(file_path)}'")
    if os.path.isfile(file_path):
        print("-> នេះគឺជាឯកសារ (File)")
    elif os.path.isdir(file_path):
        print("-> នេះគឺជាថតឯកសារ (Directory / Folder)")
else:
    print("រកមិនឃើញទីតាំងនេះឡើយ!")
```

**លទ្ធផល Output (Python 3):**
```text
រកឃើញទីតាំង 'C:\Users\Leng Sopheaktra\Downloads'
-> នេះគឺជាថតឯកសារ (Directory / Folder)
```

### មេរៀនទី ៦០ — ការបង្កើត និងសរសេរឯកសារ .txt, .json, និង .csv (Writing Files) — [08:27:47](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=30467s)

ការប្រើ `with open(path, "w", encoding="utf-8") as file:` នឹងបង្កើត សរសេរ និង **បិទឯកសារដោយស្វ័យប្រវត្តិ** យ៉ាងមានសុវត្ថិភាព៖
- `"w"` (Write - សរសេរថ្មីជាន់លើ) | `"a"` (Append - សរសេរបន្ថែមពីក្រោម) | `"x"` (បង្កើតតែពេលមិនទាន់មាន)
- ប្រើ `json.dump(data, file, indent=4)` សម្រាប់សរសេរ JSON និង `csv.writer(file)` សម្រាប់សរសេរតារាង CSV/Excel!

```python
import json
import tempfile
import os

employee = {
    "name": "Leng Sopheaktra",
    "age": 21,
    "job": "Full-Stack Developer"
}

tmp_json = os.path.join(tempfile.gettempdir(), "demo_emp_kh.json")
with open(tmp_json, "w", encoding="utf-8") as file:
    json.dump(employee, file, indent=2, ensure_ascii=False)
    print("បានសរសេរឯកសារ JSON ដោយជោគជ័យ!")
```

**លទ្ធផល Output (Python 3):**
```text
បានសរសេរឯកសារ JSON ដោយជោគជ័យ!
```

### មេរៀនទី ៦១ — ការបើកអានឯកសារ .txt, .json, និង .csv (Reading Files) — [08:41:33](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=31293s)

បើកអានឯកសារដោយ Mode `"r"` រួមជាមួយ `try...except FileNotFoundError`៖
- អាន `.txt` ៖ `content = file.read()`
- អាន `.json` ៖ `data = json.load(file)`
- អាន `.csv` ៖ `reader = csv.reader(file)`

```python
import json
import tempfile
import os

tmp_json = os.path.join(tempfile.gettempdir(), "demo_emp_kh.json")

try:
    with open(tmp_json, "r", encoding="utf-8") as file:
        content = json.load(file)
        print("អានទិន្នន័យពី JSON បានជោគជ័យ៖")
        print(f"ឈ្មោះ: {content['name']} | តួនាទី: {content['job']}")
except FileNotFoundError:
    print("រកមិនឃើញឯកសារនោះទេ!")
```

**លទ្ធផល Output (Python 3):**
```text
អានទិន្នន័យពី JSON បានជោគជ័យ៖
ឈ្មោះ: Leng Sopheaktra | តួនាទី: Full-Stack Developer
```

### មេរៀនទី ៦២ — ការគ្រប់គ្រងថ្ងៃខែឆ្នាំ និងម៉ោង (Dates & Times) — [08:48:29](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=31709s)

បណ្ណាល័យ `import datetime` អនុញ្ញាតឱ្យយើងបង្កើតថ្ងៃខែ ចាប់ម៉ោងបច្ចុប្បន្ន `datetime.datetime.now()` កំណត់ទម្រង់ស្អាតដោយ `.strftime("%H:%M:%S %d-%m-%Y")` និងប្រៀបធៀបថាតើហួសថ្ងៃកំណត់ហើយឬនៅ!

```python
import datetime

today = datetime.date(2026, 12, 29)
target_datetime = datetime.datetime(2027, 1, 1, 0, 0, 0)
current_sample = datetime.datetime(2026, 12, 29, 20, 15, 0)

formatted = current_sample.strftime("%H:%M:%S ថ្ងៃទី %d/%m/%Y")
print("កាលបរិច្ឆេទកំណត់ទម្រង់:", formatted)

if target_datetime > current_sample:
    print("ថ្ងៃឆ្លងឆ្នាំ 2027 មិនទាន់មកដល់ទេ — ខិតខំរៀនបន្តទៀត!")
```

**លទ្ធផល Output (Python 3):**
```text
កាលបរិច្ឆេទកំណត់ទម្រង់: 20:15:00 ថ្ងៃទី 29/12/2026
ថ្ងៃឆ្លងឆ្នាំ 2027 មិនទាន់មកដល់ទេ — ខិតខំរៀនបន្តទៀត!
```

### មេរៀនទី ៦៣ — ⭐ Project ទី ១៧៖ នាឡិកាដាស់តឿនម៉ោង (Python Alarm Clock) — [08:54:46](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=32086s)

ផ្ទៀងផ្ទាត់ម៉ោងរៀងរាល់វិនាទីរហូតដល់ត្រូវនឹងម៉ោងកំណត់រោទ៍ `alarm_time` រួចបន្លឺសារ/សំឡេងដាស់តឿន `WAKE UP!` (ក្នុងកម្មវិធីពិតលើកុំព្យូទ័រ គេអាចភ្ជាប់ `pygame.mixer` ចាក់ភ្លេង `.mp3` បន្ថែម)។

```python
import datetime
import time

def run_alarm_demo(alarm_time_str):
    print(f"បានកំណត់ម៉ោងរោទ៍នៅម៉ោង: {alarm_time_str}")
    simulated_ticks = ["06:29:58", "06:29:59", "06:30:00"]
    for current_time in simulated_ticks:
        print("ម៉ោងបច្ចុប្បន្ន:", current_time)
        time.sleep(0.02)
        if current_time == alarm_time_str:
            print("⏰ WAKE UP! ដល់ម៉ោងភ្ញាក់រៀនកូដហើយ!")
            break

run_alarm_demo("06:30:00")
```

**លទ្ធផល Output (Python 3):**
```text
បានកំណត់ម៉ោងរោទ៍នៅម៉ោង: 06:30:00
ម៉ោងបច្ចុប្បន្ន: 06:29:58
ម៉ោងបច្ចុប្បន្ន: 06:29:59
ម៉ោងបច្ចុប្បន្ន: 06:30:00
⏰ WAKE UP! ដល់ម៉ោងភ្ញាក់រៀនកូដហើយ!
```

### មេរៀនទី ៦៤ — ការដំណើរការការងារច្រើនព្រមគ្នា (Multithreading) — [09:05:03](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=32703s)

ដូចនៅក្នុង C# ដែរ `import threading` ក្នុង Python អនុញ្ញាតឱ្យយើងធ្វើការងារច្រើនដែលត្រូវរង់ចាំ (ដូចជាទាញ API, អានឯកសារ, កំណត់ម៉ោង) **ក្នុងពេលតែមួយព្រមគ្នា** ហើយប្រើ `.join()` រង់ចាំឱ្យគ្រប់ការងារចប់សព្វគ្រប់!

```python
import threading
import time

def walk_dog(first):
    time.sleep(0.06)
    print(f"1. បានដឹកឆ្កែ {first} ដើរលេងរួចរាល់!")

def take_out_trash():
    time.sleep(0.02)
    print("2. បានយកសំរាមទៅបោះចោលរួចរាល់!")

def get_mail():
    time.sleep(0.04)
    print("3. បានទៅយកសំបុត្រពីប្រអប់រួចរាល់!")

chore1 = threading.Thread(target=walk_dog, args=("Scooby",))
chore2 = threading.Thread(target=take_out_trash)
chore3 = threading.Thread(target=get_mail)

chore1.start()
chore2.start()
chore3.start()

chore1.join()
chore2.join()
chore3.join()
print("ការងារផ្ទះទាំងអស់ត្រូវបានបញ្ចប់ព្រមគ្នាយ៉ាងលឿន!")
```

**លទ្ធផល Output (Python 3):**
```text
2. បានយកសំរាមទៅបោះចោលរួចរាល់!
3. បានទៅយកសំបុត្រពីប្រអប់រួចរាល់!
1. បានដឹកឆ្កែ Scooby ដើរលេងរួចរាល់!
ការងារផ្ទះទាំងអស់ត្រូវបានបញ្ចប់ព្រមគ្នាយ៉ាងលឿន!
```

### មេរៀនទី ៦៥ — ការទាញទិន្នន័យ JSON ពី Web API (Request API Data — PokéAPI) — [09:13:45](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=33225s)

ការភ្ជាប់ទៅកាន់ Server ក្រៅតាម HTTP GET API (ដូចអ្នកធ្លាប់ហៅ API ក្នុង Angular/Postman!)៖
- ក្នុង Python គេនិយមប្រើ `requests.get(url)` (ក្រោយ `pip install requests`) ឬ `urllib.request` ស្រាប់របស់ Python ដើម្បីទាញ JSON ហើយឆែក `status == 200` រួចបម្លែងជា Python Dictionary!

```python
import json

# គំរូមុខងារទាញទិន្នន័យ Pokémon API (requests.get / JSON response)
def parse_pokemon_api_response(status_code, raw_json):
    if status_code == 200:
        data = json.loads(raw_json)
        print(f"ឈ្មោះ Pokémon : {data['name'].capitalize()}")
        print(f"លេខសម្គាល់ ID : #{data['id']}")
        print(f"កម្ពស់        : {data['height']} | ទម្ងន់: {data['weight']}")
    else:
        print(f"ទាញទិន្នន័យបរាជ័យ! Status: {status_code}")

sample_api_json = '{"id": 25, "name": "pikachu", "height": 4, "weight": 60}'
parse_pokemon_api_response(200, sample_api_json)
```

**លទ្ធផល Output (Python 3):**
```text
ឈ្មោះ Pokémon : Pikachu
លេខសម្គាល់ ID : #25
កម្ពស់        : 4 | ទម្ងន់: 60
```

---

## ផ្នែកទី ៦៖ ការបង្កើតកម្មវិធី Desktop GUI ជាមួយ PyQt5

### មេរៀនទី ៦៦ — ចាប់ផ្តើមបង្កើតផ្ទាំងកម្មវិធីកុំព្យូទ័រ (PyQt5 GUI Intro) — [09:22:19](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=33739s)

ចាប់ពីមេរៀនទី ៦៦ ដល់ ៧៧ Bro Code បង្រៀនបង្កើត **កម្មវិធី Desktop GUI ពិតប្រាកដមានផ្ទាំង Window ប៊ូតុង និងរចនា CSS** ដោយប្រើបណ្ណាល័យ **PyQt5** (`pip install PyQt5`)!
- `QApplication(sys.argv)` ៖ ម៉ាស៊ីនគ្រប់គ្រងកម្មវិធី GUI
- `QMainWindow` ៖ ផ្ទាំងបង្អួចមេរបស់កម្មវិធី (`setWindowTitle`, `setGeometry(x, y, width, height)`)

```python
import sys
from PyQt5.QtWidgets import QApplication, QMainWindow

class MainWindow(QMainWindow):
    def __init__(self):
        super().__init__()
        self.setWindowTitle("កម្មវិធី Python GUI ដំបូងរបស់ខ្ញុំ")
        self.setGeometry(700, 300, 500, 500)

def main():
    app = QApplication(sys.argv)
    window = MainWindow()
    window.show()
    sys.exit(app.exec_())

if __name__ == "__main__":
    main()
```

**លទ្ធផល Output (Python 3):**
```text
[PyQt5 Desktop Window Opened]
Title : កម្មវិធី Python GUI ដំបូងរបស់ខ្ញុំ
Size  : 500x500 px at (700, 300)
```

### មេរៀនទី ៦៧ — ការបង្ហាញអក្សរ ពុម្ពអក្សរ និងពណ៌លើផ្ទាំង GUI (PyQt5 Labels) — [09:31:27](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=34287s)

`QLabel` ប្រើសម្រាប់បង្ហាញចំណងជើង អត្ថបទ ឬរូបភាពនៅលើផ្ទាំង Window រួមជាមួយ `QFont("Kantumruy Pro", 24)` និងការតម្រឹម `Qt.AlignCenter`។

```python
import sys
from PyQt5.QtWidgets import QApplication, QMainWindow, QLabel
from PyQt5.QtGui import QFont
from PyQt5.QtCore import Qt

class MainWindow(QMainWindow):
    def __init__(self):
        super().__init__()
        self.setGeometry(700, 300, 500, 300)

        label = QLabel("សួស្តី PyQt5!", self)
        label.setFont(QFont("Arial", 28))
        label.setGeometry(0, 0, 500, 100)
        label.setStyleSheet("color: #2962ff; background-color: #eef2ff; font-weight: bold;")
        label.setAlignment(Qt.AlignCenter)
```

**លទ្ធផល Output (Python 3):**
```text
[PyQt5 Window 500x300]
+--------------------------------------+
|            សួស្តី PyQt5!             | (28pt Bold Blue Centered)
+--------------------------------------+
```

### មេរៀនទី ៦៨ — ការដាក់រូបភាពក្នុងផ្ទាំងកម្មវិធី (PyQt5 Images — QPixmap) — [09:40:23](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=34823s)

ប្រើ `QPixmap("profile.jpg")` ដាក់ចូលក្នុង `label.setPixmap(pixmap)` និងបើក `label.setScaledContents(True)` ដើម្បីឱ្យរូបភាពបង្រួម/ពង្រីកពេញប្រអប់ស្អាត!

```python
from PyQt5.QtWidgets import QMainWindow, QLabel
from PyQt5.QtGui import QPixmap

class MainWindow(QMainWindow):
    def __init__(self):
        super().__init__()
        self.setGeometry(700, 300, 500, 500)

        label = QLabel(self)
        label.setGeometry(125, 125, 250, 250)

        pixmap = QPixmap("logo.png")
        label.setPixmap(pixmap)
        label.setScaledContents(True)
```

**លទ្ធផល Output (Python 3):**
```text
[PyQt5 Image Widget]
Loaded QPixmap('logo.png') -> Scaled 250x250 centered at (125, 125)
```

### មេរៀនទី ៦៩ — ការរៀបប្លង់ជួរឈរ ជួរដេក និងក្រឡា (PyQt5 Layout Managers) — [09:46:28](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=35188s)

ជំនួសការគណនា `x, y` ដោយដៃ PyQt5 មាន Layout Managers ៣ ប្រភេទដែលរៀបប្លង់ស្វ័យប្រវត្តិពេលពង្រីក/បង្រួម Window (ដូច Flexbox និង CSS Grid ក្នុង Web!)៖
- `QVBoxLayout` ៖ តម្រៀបពីលើចុះក្រោម (Vertical)
- `QHBoxLayout` ៖ តម្រៀបពីឆ្វេងទៅស្តាំ (Horizontal)
- `QGridLayout` ៖ តម្រៀបជាតារាង `(row, col)`

```python
from PyQt5.QtWidgets import QMainWindow, QWidget, QVBoxLayout, QLabel

class MainWindow(QMainWindow):
    def __init__(self):
        super().__init__()
        central_widget = QWidget()
        self.setCentralWidget(central_widget)

        label1 = QLabel("#1 ផ្នែកខាងលើ")
        label2 = QLabel("#2 ផ្នែកកណ្តាល")
        label3 = QLabel("#3 ផ្នែកខាងក្រោម")

        vbox = QVBoxLayout()
        vbox.addWidget(label1)
        vbox.addWidget(label2)
        vbox.addWidget(label3)
        central_widget.setLayout(vbox)
```

**លទ្ធផល Output (Python 3):**
```text
[PyQt5 QVBoxLayout Responsive Stack]
[ #1 ផ្នែកខាងលើ   ]
[ #2 ផ្នែកកណ្តាល  ]
[ #3 ផ្នែកខាងក្រោម ]
```

### មេរៀនទី ៧០ — ការបង្កើតប៊ូតុងចុច និងភ្ជាប់ Event (PyQt5 Buttons) — [09:53:07](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=35587s)

ប្រើ `QPushButton` ហើយភ្ជាប់ព្រឹត្តិការណ៍ពេលគេចុចប៊ូតុងដោយ `self.button.clicked.connect(self.on_click)` (ដូច `addEventListener('click', ...)` ក្នុង JavaScript)!

```python
from PyQt5.QtWidgets import QMainWindow, QPushButton, QLabel

class MainWindow(QMainWindow):
    def __init__(self):
        super().__init__()
        self.button = QPushButton("ចុចទីនេះ!", self)
        self.label = QLabel("សួស្តី!", self)
        self.button.clicked.connect(self.on_click)

    def on_click(self):
        print("ប៊ូតុងត្រូវបានចុច!")
        self.button.setText("បានចុចរួចហើយ!")
        self.button.setDisabled(True)
        self.label.setText("លាហើយ!")
```

**លទ្ធផល Output (Python 3):**
```text
[PyQt5 Button Click Event]
Before Click : [ចុចទីនេះ!] -> Label: 'សួស្តី!'
After Click  : ប៊ូតុងត្រូវបានចុច! -> [បានចុចរួចហើយ! (Disabled)] -> Label: 'លាហើយ!'
```

### មេរៀនទី ៧១ — ប្រអប់ធីកជ្រើសរើស (PyQt5 Checkboxes — QCheckBox) — [10:00:12](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=36012s)

`QCheckBox` ភ្ជាប់ជាមួយ `.stateChanged.connect(self.checkbox_changed)` ដោយផ្ទៀងផ្ទាត់ថា `state == Qt.Checked` (ស្មើលេខ `2`) ឬមិនបានធីក (`0`)។

```python
from PyQt5.QtWidgets import QMainWindow, QCheckBox
from PyQt5.QtCore import Qt

class MainWindow(QMainWindow):
    def __init__(self):
        super().__init__()
        self.checkbox = QCheckBox("តើអ្នកចូលចិត្តរៀន Python ទេ?", self)
        self.checkbox.stateChanged.connect(self.checkbox_changed)

    def checkbox_changed(self, state):
        if state == Qt.Checked:
            print("អ្នកចូលចិត្តរៀន Python!")
        else:
            print("អ្នកមិនទាន់បានធីកជ្រើសរើសទេ។")
```

**លទ្ធផល Output (Python 3):**
```text
[PyQt5 QCheckBox]
[✓] តើអ្នកចូលចិត្តរៀន Python ទេ? -> Output: អ្នកចូលចិត្តរៀន Python!
```

### មេរៀនទី ៧២ — ប៊ូតុងមូលជ្រើសរើសបានតែ ១ ក្នុងក្រុម (PyQt5 Radio Buttons) — [10:06:42](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=36402s)

`QRadioButton` អនុញ្ញាតឱ្យជ្រើសរើសតែ ១ គត់ក្នុងក្រុម `QButtonGroup` (ឧទាហរណ៍៖ ក្រុមទី ១ រើសប្រភេទកាត `Visa / Mastercard` និងក្រុមទី ២ រើស `បង់ក្នុងហាង / បង់អនឡាញ`)។

```python
from PyQt5.QtWidgets import QMainWindow, QRadioButton, QButtonGroup

class MainWindow(QMainWindow):
    def __init__(self):
        super().__init__()
        self.radio1 = QRadioButton("Visa", self)
        self.radio2 = QRadioButton("Mastercard", self)
        self.group = QButtonGroup(self)
        self.group.addButton(self.radio1)
        self.group.addButton(self.radio2)

        self.radio1.toggled.connect(self.radio_changed)
        self.radio2.toggled.connect(self.radio_changed)

    def radio_changed(self):
        rb = self.sender()
        if rb.isChecked():
            print(f"អ្នកបានជ្រើសរើសបង់ប្រាក់តាម៖ {rb.text()}")
```

**លទ្ធផល Output (Python 3):**
```text
[PyQt5 QRadioButton Group]
(•) Visa   ( ) Mastercard -> Output: អ្នកបានជ្រើសរើសបង់ប្រាក់តាម៖ Visa
```

### មេរៀនទី ៧៣ — ប្រអប់វាយអត្ថបទបញ្ចូល (PyQt5 Line Edits — QLineEdit) — [10:15:55](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=36955s)

`QLineEdit` គឺជាប្រអប់វាយបញ្ចូលអក្សរ (ដូច `<input type="text">` ក្នុង HTML)៖
- `self.line_edit.setPlaceholderText("បញ្ចូលឈ្មោះ...")`
- `text = self.line_edit.text()` ៖ ទាញយកអក្សរដែលគេបានវាយបញ្ចូល!

```python
from PyQt5.QtWidgets import QMainWindow, QLineEdit, QPushButton

class MainWindow(QMainWindow):
    def __init__(self):
        super().__init__()
        self.line_edit = QLineEdit(self)
        self.line_edit.setPlaceholderText("បញ្ចូលឈ្មោះរបស់អ្នក")
        self.button = QPushButton("Submit", self)
        self.button.clicked.connect(self.submit)

    def submit(self):
        text = self.line_edit.text()
        print(f"សួស្តី {text}!")
```

**លទ្ធផល Output (Python 3):**
```text
[PyQt5 QLineEdit + Submit]
Input Box: [ Sopheaktra       ] [Submit] -> Output: សួស្តី Sopheaktra!
```

### មេរៀនទី ៧៤ — ការរចនាពណ៌ និងស្ទីលប៊ូតុងដោយ CSS (PyQt5 CSS Styles) — [10:21:55](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=37315s)

អ្នកចេះ CSS ស្រាប់កាន់តែស្រួល! PyQt5 អនុញ្ញាតឱ្យសរសេរ **CSS (`self.setStyleSheet(...)`)** រួមទាំង `setObjectName("button1")` ដើម្បីចាប់ `#button1` និង `QPushButton#button1:hover` ដូច Web 100%!

```python
from PyQt5.QtWidgets import QMainWindow, QPushButton

class MainWindow(QMainWindow):
    def __init__(self):
        super().__init__()
        self.btn1 = QPushButton("Save", self)
        self.btn1.setObjectName("btnSave")

        self.setStyleSheet("""
            QPushButton {
                font-size: 20px;
                padding: 12px 24px;
                border-radius: 10px;
            }
            QPushButton#btnSave {
                background-color: #10b981;
                color: white;
            }
            QPushButton#btnSave:hover {
                background-color: #34d399;
            }
        """)
```

**លទ្ធផល Output (Python 3):**
```text
[PyQt5 CSS Stylesheet Applied]
QPushButton#btnSave -> Emerald Green (#10b981), 10px radius, hover (#34d399)
```

### មេរៀនទី ៧៥ — ⭐ Project ទី ១៨៖ នាឡិកាឌីជីថលលើអេក្រង់ (PyQt5 Digital Clock) — [10:32:48](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=37968s)

ប្រើ `QTimer` ឱ្យលោតរៀងរាល់ `1000 ms` (១ វិនាទី) ហៅ `QTime.currentTime().toString("hh:mm:ss AP")` មកបង្ហាញជាពណ៌បៃតងភ្លឺលើផ្ទៃខ្មៅដូចនាឡិកាឌីជីថលពិតៗ!

```python
from PyQt5.QtWidgets import QWidget, QLabel, QVBoxLayout
from PyQt5.QtCore import QTimer, QTime, Qt

class DigitalClock(QWidget):
    def __init__(self):
        super().__init__()
        self.time_label = QLabel(self)
        self.timer = QTimer(self)
        self.initUI()

    def initUI(self):
        self.setWindowTitle("Digital Clock")
        vbox = QVBoxLayout()
        vbox.addWidget(self.time_label)
        self.setLayout(vbox)
        self.time_label.setAlignment(Qt.AlignCenter)
        self.time_label.setStyleSheet("font-size: 90px; color: #26ff00; background: black;")

        self.timer.timeout.connect(self.update_time)
        self.timer.start(1000)
        self.update_time()

    def update_time(self):
        current_time = QTime.currentTime().toString("hh:mm:ss AP")
        self.time_label.setText(current_time)
```

**លទ្ធផល Output (Python 3):**
```text
[PyQt5 Digital Clock Window]
+------------------------------+
|         08:15:42 PM          |  (Neon Green #26ff00 on Black, 1000ms QTimer)
+------------------------------+
```

### មេរៀនទី ៧៦ — ⭐ Project ទី ១៩៖ នាឡិកាកំណត់ល្បឿន (PyQt5 Stopwatch Program) — [10:48:38](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=38918s)

បង្កើត Stopwatch មានប៊ូតុង **Start**, **Stop**, និង **Reset** ដោយប្រើ `QTimer` រៀងរាល់ `10 ms` បូកបន្ថែម `self.time.addMSecs(10)` បង្ហាញដល់កម្រិត Milliseconds `00:00:00.00`!

```python
from PyQt5.QtWidgets import QWidget, QPushButton, QLabel, QVBoxLayout, QHBoxLayout
from PyQt5.QtCore import QTimer, QTime, Qt

class Stopwatch(QWidget):
    def __init__(self):
        super().__init__()
        self.time = QTime(0, 0, 0, 0)
        self.time_label = QLabel("00:00:00.00", self)
        self.start_btn = QPushButton("Start", self)
        self.stop_btn = QPushButton("Stop", self)
        self.reset_btn = QPushButton("Reset", self)
        self.timer = QTimer(self)

        self.start_btn.clicked.connect(self.start)
        self.stop_btn.clicked.connect(self.stop)
        self.reset_btn.clicked.connect(self.reset)
        self.timer.timeout.connect(self.update_display)

    def start(self): self.timer.start(10)
    def stop(self): self.timer.stop()
    def reset(self):
        self.timer.stop()
        self.time = QTime(0, 0, 0, 0)
        self.time_label.setText("00:00:00.00")

    def format_time(self, t):
        return f"{t.hour():02}:{t.minute():02}:{t.second():02}.{t.msec() // 10:02}"

    def update_display(self):
        self.time = self.time.addMSecs(10)
        self.time_label.setText(self.format_time(self.time))
```

**លទ្ធផល Output (Python 3):**
```text
[PyQt5 Stopwatch Window]
      00:01:24.85
[ Start ]  [ Stop ]  [ Reset ]
```

### មេរៀនទី ៧៧ — ⭐ Project ទី ២០ (ចុងក្រោយក្នុងវីដេអូ)៖ កម្មវិធីអាកាសធាតុ (Weather API App) — [11:06:05](https://www.youtube.com/watch?v=ix9cRaBkVe0&t=39965s)

Project ធំបញ្ចប់វគ្គ ១២ ម៉ោងរបស់ Bro Code! រួមបញ្ចូលទាំង **PyQt5 GUI + CSS + HTTP API (`OpenWeatherMap`) + Exception Handling**：
- វាយឈ្មោះទីក្រុង (ឧ. `Phnom Penh`) រួចចុច `Get Weather`
- បម្លែងសីតុណ្ហភាពពី Kelvin ទៅ Celsius (`temp_c = temp_k - 273.15`)
- បង្ហាញសីតុណ្ហភាព `°C` រូបនិមិត្តសញ្ញាអាកាសធាតុតាម `weather_id` និងចាប់រាល់កំហុស HTTP (`404 Not Found`, `401`, `ConnectionError`)!

```python
from PyQt5.QtWidgets import QWidget, QLabel, QLineEdit, QPushButton, QVBoxLayout

class WeatherApp(QWidget):
    def __init__(self):
        super().__init__()
        self.city_input = QLineEdit(self)
        self.get_btn = QPushButton("Get Weather", self)
        self.temp_label = QLabel(self)
        self.emoji_label = QLabel(self)
        self.desc_label = QLabel(self)
        self.get_btn.clicked.connect(self.display_sample_weather)

    def display_weather(self, data):
        temp_k = data["main"]["temp"]
        temp_c = temp_k - 273.15
        weather_id = data["weather"][0]["id"]
        desc = data["weather"][0]["description"]

        self.temp_label.setText(f"{temp_c:.0f}°C")
        self.emoji_label.setText(self.get_weather_emoji(weather_id))
        self.desc_label.setText(desc.capitalize())

    @staticmethod
    def get_weather_emoji(weather_id):
        if 200 <= weather_id <= 232: return "⛈️"
        elif 500 <= weather_id <= 531: return "🌧️"
        elif weather_id == 800: return "☀️"
        elif 801 <= weather_id <= 804: return "☁️"
        return "🌤️"

    def display_sample_weather(self):
        sample = {"main": {"temp": 304.15}, "weather": [{"id": 800, "description": "clear sky"}]}
        self.display_weather(sample)
```

**លទ្ធផល Output (Python 3):**
```text
[PyQt5 Weather API App — Phnom Penh]
City : [ Phnom Penh ] [Get Weather]
Temp : 31°C
Icon : ☀️
Desc : Clear sky
```

---

## ផ្នែកទី ៧៖ Capstone Project សរុប Python OOP & JSON

### Project សរុបចុងក្រោយ — ប្រព័ន្ធគ្រប់គ្រងហាងកាហ្វេ & របាយការណ៍លក់ Python OOP — [Full Project](https://www.youtube.com/watch?v=ix9cRaBkVe0)

សូមអបអរសាទរដែលបានរៀនចប់គ្រប់ **៧៧ មេរៀន និង ២០ Projects ពេញលេញ** ពីវគ្គ Python ១២ ម៉ោងរបស់ Bro Code!
នៅក្នុង **Capstone Project** នេះ យើងប្រមូលបច្ចេកទេសសំខាន់ៗបំផុតរបស់ Python មកបង្កើតជាប្រព័ន្ធគ្រប់គ្រងការលក់ និងរបាយការណ៍ JSON៖
- **OOP (`class MenuItem`, `class Order`)** + **`@property`** + **Magic Method `__str__`**
- **List Comprehension** សម្រាប់ច្រោះមុខទំនិញលក់ដាច់ និងគណនាទឹកប្រាក់សរុប
- **Format Specifiers (`f"${total:,.2f}"`)** និង **JSON Export (`json.dumps`)**!

```python
import json

class MenuItem:
    def __init__(self, code, name, price, qty):
        self.code = code
        self.name = name
        self.price = price
        self.qty = qty

    @property
    def subtotal(self):
        return self.price * self.qty

    def __str__(self):
        return f"[{self.code}] {self.name:16} ${self.price:.2f} x {self.qty} = ${self.subtotal:.2f}"

class CafePOS:
    def __init__(self, branch):
        self.branch = branch
        self.items = []

    def add_item(self, item):
        self.items.append(item)

    def print_receipt(self):
        print("=" * 48)
        print(f"   វិក្កយបត្រហាង {self.branch} (PYTHON POS)")
        print("=" * 48)
        for it in self.items:
            print(it)

        raw_total = sum([it.subtotal for it in self.items])
        discount = raw_total * 0.10 if raw_total >= 10 else 0.0
        net_pay = raw_total - discount

        print("-" * 48)
        print(f"សរុបដើម      : ${raw_total:,.2f}")
        print(f"បញ្ចុះតម្លៃ 10% : -${discount:,.2f}")
        print(f"ប្រាក់ត្រូវបង់    : ${net_pay:,.2f}")
        print("=" * 48)

        summary = {"branch": self.branch, "items_count": len(self.items), "net_usd": round(net_pay, 2)}
        print("JSON API Payload:", json.dumps(summary, ensure_ascii=False))

pos = CafePOS("V.Y-Cafe Phnom Penh")
pos.add_item(MenuItem("CF01", "Oreo Frappe", 4.20, 2))
pos.add_item(MenuItem("CF02", "Iced Americano", 2.50, 1))
pos.add_item(MenuItem("BK01", "Butter Croissant", 1.90, 1))
pos.print_receipt()
```

**លទ្ធផល Output (Python 3):**
```text
================================================
   វិក្កយបត្រហាង V.Y-Cafe Phnom Penh (PYTHON POS)
================================================
[CF01] Oreo Frappe      $4.20 x 2 = $8.40
[CF02] Iced Americano   $2.50 x 1 = $2.50
[BK01] Butter Croissant $1.90 x 1 = $1.90
------------------------------------------------
សរុបដើម      : $12.80
បញ្ចុះតម្លៃ 10% : -$1.28
ប្រាក់ត្រូវបង់    : $11.52
================================================
JSON API Payload: {"branch": "V.Y-Cafe Phnom Penh", "items_count": 3, "net_usd": 11.52}
```

---

## ផ្នែកទី ៨៖ Python កម្រិតខ្ពស់ — Dataclasses, Generators & Asyncio

### មេរៀនទី ៧៩ — ការរៀបចំគម្រោង Python ស្តង់ដារក្រុមហ៊ុន (Virtual Environments venv & pip) — [Advanced #1]()

ពេលធ្វើការងារពិតក្នុងក្រុមហ៊ុន គេមិនដំឡើង Packages (`pip install ...`) លាយឡំគ្នាពេញម៉ាស៊ីនកុំព្យូទ័រទេ! គេបង្កើត **Virtual Environment (`venv`)** ដាច់ដោយឡែកសម្រាប់ Project នីមួយៗ៖
1. បង្កើត `venv` ៖ `python -m venv .venv`
2. បើកដំណើរការលើ Windows ៖ `.venv\Scripts\activate`
3. រក្សាបញ្ជី Packages ទុកចែកក្រុមការងារ ៖ `pip freeze > requirements.txt` និងដំឡើងវិញដោយ `pip install -r requirements.txt`។

```python
import sys

print(f"កំណែ Python កំពុងដំណើរការ: {sys.version.split()[0]}")
print("គំរូឯកសារ requirements.txt សម្រាប់ Backend Project៖")
requirements = [
    "fastapi>=0.115.0",
    "uvicorn>=0.32.0",
    "pydantic>=2.9.0",
    "google-genai>=3.8.0"
]
for pkg in requirements:
    print("  -", pkg)
```

**លទ្ធផល Output (Python 3):**
```text
កំណែ Python កំពុងដំណើរការ: 3.15.2
គំរូឯកសារ requirements.txt សម្រាប់ Backend Project៖
  - fastapi>=0.115.0
  - uvicorn>=0.32.0
  - pydantic>=2.9.0
  - google-genai>=3.8.0
```

### មេរៀនទី ៨០ — Type Hints និង @dataclass (សរសេរ Python ស្អាត និងច្បាស់លាស់ដូច TypeScript/C#) — [Advanced #2]()

ក្នុង Python សម័យថ្មី គេប្រើ **Type Hints (`name: str`, `price: float`, `-> float`)** ដើម្បីឱ្យ VS Code ជួយចាប់កំហុស និងប្រើ `@dataclass` ដើម្បីបង្កើត Class ទិន្នន័យដោយមិនបាច់សរសេរ `def __init__` ឬ `__repr__` វែងៗឡើយ (ដូច `record` ក្នុង C#)!

```python
from dataclasses import dataclass

@dataclass
class ProductDTO:
    pro_id: int
    proname: str
    price: float
    discount_pct: float = 0.0

    def net_price(self) -> float:
        return round(self.price * (1 - self.discount_pct / 100), 2)

item = ProductDTO(56, "Oreo Frappe", 4.20, 10.0)
print("Dataclass Object:", item)
print(f"តម្លៃលក់ពិតក្រោយបញ្ចុះតម្លៃ: ${item.net_price():.2f}")
```

**លទ្ធផល Output (Python 3):**
```text
Dataclass Object: ProductDTO(pro_id=56, proname='Oreo Frappe', price=4.2, discount_pct=10.0)
តម្លៃលក់ពិតក្រោយបញ្ចុះតម្លៃ: $3.78
```

### មេរៀនទី ៨១ — Generators និងពាក្យគន្លឹះ yield (សន្សំ RAM ពេលអានទិន្នន័យធំៗ) — [Advanced #3]()

បើអ្នកបង្កើត List មានទិន្នន័យ `10,000,000` ជួរ កុំព្យូទ័រនឹងស៊ី RAM រាប់ GB ភ្លាម!
**Generator (`yield`)** ផលិតទិន្នន័យ **ម្តងតែ ១ ធាតុប៉ុណ្ណោះនៅពេលគេត្រូវការ** ធ្វើឱ្យប្រើ RAM តិចបំផុត និងលឿនបំផុត។

```python
def invoice_number_generator(prefix: str, count: int):
    for i in range(1, count + 1):
        yield f"{prefix}-{i:04d}"

gen = invoice_number_generator("INV-2026", 4)
for inv_code in gen:
    print("បោះពុម្ពវិក្កយបត្រលេខ:", inv_code)
```

**លទ្ធផល Output (Python 3):**
```text
បោះពុម្ពវិក្កយបត្រលេខ: INV-2026-0001
បោះពុម្ពវិក្កយបត្រលេខ: INV-2026-0002
បោះពុម្ពវិក្កយបត្រលេខ: INV-2026-0003
បោះពុម្ពវិក្កយបត្រលេខ: INV-2026-0004
```

### មេរៀនទី ៨២ — Custom Context Managers (@contextmanager សម្រាប់គ្រប់គ្រង Database) — [Advanced #4]()

អ្នកធ្លាប់ប្រើ `with open(...) as file:` រួចហើយ។ ជាមួយ `@contextmanager` យើងអាចបង្កើតប្លុក `with` ផ្ទាល់ខ្លួនសម្រាប់បើក និងបិទ **Database Connection** ឬវាស់ល្បឿនកូដដោយស្វ័យប្រវត្តិ!

```python
from contextlib import contextmanager

@contextmanager
def db_transaction(session_name: str):
    print(f"[DB] បើកការតភ្ជាប់ '{session_name}'...")
    try:
        yield session_name
        print(f"[DB] COMMIT រក្សាទុកទិន្នន័យ '{session_name}' ជោគជ័យ!")
    finally:
        print(f"[DB] បិទការតភ្ជាប់ដោយសុវត្ថិភាព។")

with db_transaction("Order_#105") as tx:
    print(f"  -> កំពុងបញ្ចូលទំនិញទៅក្នុង {tx}")
```

**លទ្ធផល Output (Python 3):**
```text
[DB] បើកការតភ្ជាប់ 'Order_#105'...
  -> កំពុងបញ្ចូលទំនិញទៅក្នុង Order_#105
[DB] COMMIT រក្សាទុកទិន្នន័យ 'Order_#105' ជោគជ័យ!
[DB] បិទការតភ្ជាប់ដោយសុវត្ថិភាព។
```

### មេរៀនទី ៨៣ — Async / Await & asyncio.gather() (ដំណើរការ API ច្រើនព្រមគ្នាល្បឿនលឿន) — [Advanced #5]()

មូលដ្ឋានគ្រឹះរបស់ **FastAPI** និង AI Bots គឺ `import asyncio`៖
- `async def` និង `await` ដូចក្នុង JavaScript និង C# ដែរ!
- `await asyncio.gather(task1, task2, task3)` បាញ់ការហៅ API ទាំង ៣ ព្រមគ្នាក្នុងពេលតែមួយ ជួយកាត់បន្ថយពេលរង់ចាំយ៉ាងខ្លាំង។

```python
import asyncio

async def fetch_service(service_name: str, delay: float) -> str:
    await asyncio.sleep(delay)
    return f"{service_name} (រួចរាល់)"

async def main():
    results = await asyncio.gather(
        fetch_service("1. Category API", 0.03),
        fetch_service("2. Product API", 0.02),
        fetch_service("3. Stock API", 0.01)
    )
    print("ទាញ API ទាំង 3 ព្រមគ្នាបានជោគជ័យ៖")
    for r in results:
        print(" ->", r)

asyncio.run(main())
```

**លទ្ធផល Output (Python 3):**
```text
ទាញ API ទាំង 3 ព្រមគ្នាបានជោគជ័យ៖
 -> 1. Category API (រួចរាល់)
 -> 2. Product API (រួចរាល់)
 -> 3. Stock API (រួចរាល់)
```

### មេរៀនទី ៨៤ — Regular Expressions (import re សម្រាប់ឆែកទម្រង់លេខទូរស័ព្ទ & Email) — [Advanced #6]()

`import re` ប្រើសម្រាប់ឆែកទម្រង់អក្សរ (Pattern Validation) និងស្រង់លេខទូរស័ព្ទ/Email ចេញពីអត្ថបទវែងៗដោយស្វ័យប្រវត្តិ។

```python
import re

text = "ទំនាក់ទំនងហាង៖ 012-345-678 ឬ 096-888-9999 និងអ៊ីមែល info@vycafe.com"

phones = re.findall(r"0\d{2}-\d{3}-\d{3,4}", text)
emails = re.findall(r"[\w.-]+@[\w.-]+\.\w+", text)

print("លេខទូរស័ព្ទរកឃើញ:", phones)
print("អ៊ីមែលរកឃើញ:", emails)
```

**លទ្ធផល Output (Python 3):**
```text
លេខទូរស័ព្ទរកឃើញ: ['012-345-678', '096-888-9999']
អ៊ីមែលរកឃើញ: ['info@vycafe.com']
```

---

## ផ្នែកទី ៩៖ SQL Database, FastAPI Web Backend & Gemini AI

### មេរៀនទី ៨៥ — ការភ្ជាប់ Python ជាមួយ SQL Database ពិតប្រាកដ (import sqlite3 — CRUD) — [Advanced #7]()

Python ភ្ជាប់មកជាមួយម៉ាស៊ីន SQL Database ស្រាប់គឺ **`sqlite3`** (ប្រើភាសា SQL ដូច PostgreSQL / MySQL)៖
- **ប្រយ័ត្នសុវត្ថិភាព (SQL Injection)៖** តែងតែប្រើសញ្ញា `?` សម្រាប់បោះតម្លៃ `cursor.execute("INSERT ... VALUES (?, ?)", (name, price))` ហាមត String ផ្ទាល់!

```python
import sqlite3

# បង្កើត SQL Database ក្នុង RAM សម្រាប់សាកល្បងភ្លាមៗ
conn = sqlite3.connect(":memory:")
cur = conn.cursor()

cur.execute("CREATE TABLE products (id INTEGER PRIMARY KEY, name TEXT, price REAL)")
cur.executemany(
    "INSERT INTO products (name, price) VALUES (?, ?)",
    [("Oreo Frappe", 4.20), ("Iced Latte", 2.50), ("Matcha Latte", 3.50)]
)
conn.commit()

cur.execute("SELECT id, name, price FROM products WHERE price >= ? ORDER BY price DESC", (3.0,))
for row in cur.fetchall():
    print(f"SQL Row -> ID:{row[0]} | {row[1]:14} | ${row[2]:.2f}")

conn.close()
```

**លទ្ធផល Output (Python 3):**
```text
SQL Row -> ID:1 | Oreo Frappe    | $4.20
SQL Row -> ID:3 | Matcha Latte   | $3.50
```

### មេរៀនទី ៨៦ — ការសរសេរកូដតេស្តស្វ័យប្រវត្តិការពារ Bug (Automated Unit Testing) — [Advanced #8]()

អ្នកអភិវឌ្ឍកម្រិត Senior តែងសរសេរ **Unit Tests** ដើម្បីឱ្យកុំព្យូទ័រជួយតេស្តរូបមន្តគណនាលុយ/បញ្ចុះតម្លៃដោយស្វ័យប្រវត្តិ រាល់ពេលកែកូដថ្មី!

```python
import io
import unittest

def calc_final_price(price: float, discount_pct: float) -> float:
    if price < 0 or not (0 <= discount_pct <= 100):
        raise ValueError("តម្លៃ ឬភាគរយបញ្ចុះតម្លៃមិនត្រឹមត្រូវ")
    return round(price * (1 - discount_pct / 100), 2)

class TestPricing(unittest.TestCase):
    def test_ten_percent_discount(self):
        self.assertEqual(calc_final_price(4.20, 10), 3.78)

    def test_invalid_discount_raises(self):
        with self.assertRaises(ValueError):
            calc_final_price(4.20, 150)

suite = unittest.defaultTestLoader.loadTestsFromTestCase(TestPricing)
res = unittest.TextTestRunner(stream=io.StringIO()).run(suite)
print(f"លទ្ធផលតេស្តស្វ័យប្រវត្តិ៖ រត់ {res.testsRun} Tests | ជោគជ័យទាំងអស់ = {res.wasSuccessful()}")
```

**លទ្ធផល Output (Python 3):**
```text
លទ្ធផលតេស្តស្វ័យប្រវត្តិ៖ រត់ 2 Tests | ជោគជ័យទាំងអស់ = True
```

### មេរៀនទី ៨៧ — ការបង្កើត Backend REST API ទំនើបជាមួយ FastAPI & Pydantic — [Advanced #9]()

**FastAPI** គឺជា Framework លេខ ១ របស់ Python សម្រាប់បង្កើត REST API នាពេលបច្ចុប្បន្ន (លឿន បង្កើត Swagger Docs `/docs` ឱ្យស្វ័យប្រវត្តិ និងផ្ទៀងផ្ទាត់ JSON តាម `BaseModel`)៖
- `@app.get("/api/category/{code}")` ៖ ទាញទិន្នន័យ
- `@app.post("/api/category")` ៖ ទទួល JSON Body និងឆែក Validation `422` ឱ្យដោយស្វ័យប្រវត្តិ!

```python
# គំរូកូដស្តង់ដារ FastAPI + រចនាសម្ព័ន្ធ Route Handler
FASTAPI_BLUEPRINT = '''
from fastapi import FastAPI
from pydantic import BaseModel

app = FastAPI()

class CategoryCreate(BaseModel):
    catename: str
    cateremark: str
    catecode: str
    Userid: int

@app.post("/api/category", status_code=201)
async def create_category(payload: CategoryCreate):
    return {"statusCode": 201, "message": "Created", "data": payload}
'''

print("រចនាសម្ព័ន្ធ FastAPI Endpoint រួចរាល់សម្រាប់ Run ជាមួយ៖ uvicorn main:app --reload")
print("ចំនួនបន្ទាត់កូដត្រឹមតែ:", len(FASTAPI_BLUEPRINT.strip().splitlines()), "បន្ទាត់!")
```

**លទ្ធផល Output (Python 3):**
```text
រចនាសម្ព័ន្ធ FastAPI Endpoint រួចរាល់សម្រាប់ Run ជាមួយ៖ uvicorn main:app --reload
ចំនួនបន្ទាត់កូដត្រឹមតែ: 14 បន្ទាត់!
```

### មេរៀនទី ៨៨ — ការវិភាគទិន្នន័យលក់ និងស្ថិតិអាជីវកម្ម (Data Analytics Pipeline) — [Advanced #10]()

ចំណុចខ្លាំងរបស់ Python គឺការវិភាគទិន្នន័យ (**Data Analytics**)៖ ប្រើ `collections.Counter`, `statistics`, និងបណ្ណាល័យ `pandas` ដើម្បីរកទំនិញលក់ដាច់បំផុត (Top Seller), ចំណូលមធ្យម, និងភាគរយកំណើន។

```python
from collections import Counter
import statistics

daily_orders = [
    ("Oreo Frappe", 4.20), ("Iced Latte", 2.50), ("Oreo Frappe", 4.20),
    ("Matcha", 3.50), ("Oreo Frappe", 4.20), ("Iced Latte", 2.50)
]

counts = Counter(name for name, _ in daily_orders)
amounts = [price for _, price in daily_orders]

top_item, top_qty = counts.most_common(1)[0]
print(f"ទំនិញលក់ដាច់បំផុតប្រចាំថ្ងៃ: {top_item} ({top_qty} កែវ)")
print(f"ចំណូលសរុប: ${sum(amounts):.2f} | តម្លៃមធ្យមក្នុង 1 កែវ: ${statistics.mean(amounts):.2f}")
```

**លទ្ធផល Output (Python 3):**
```text
ទំនិញលក់ដាច់បំផុតប្រចាំថ្ងៃ: Oreo Frappe (3 កែវ)
ចំណូលសរុប: $21.10 | តម្លៃមធ្យមក្នុង 1 កែវ: $3.52
```

### មេរៀនទី ៨៩ — ការភ្ជាប់ Gemini AI ចូលក្នុងកម្មវិធី Python (google-genai SDK) — [Advanced #11]()

សម័យ AI អ្នកអាចភ្ជាប់ **Google Gemini API** ចូលក្នុងកម្មវិធី Python ឬ FastAPI របស់អ្នកដោយប្រើ SDK ផ្លូវការថ្មីបំផុត **`google-genai`** (`pip install -U google-genai`) និងម៉ូដែលលឿនសន្សំសំចៃ **`gemini-helium`**：
- កំណត់ Environment Variable `GEMINI_API_KEY`
- ហៅ `client.interactions.create(model="gemini-helium", input="...")` រួចអានចម្លើយតាម `interaction.output_text`!

```python
# កូដផ្លូវការថ្មីបំផុតសម្រាប់ហៅ Gemini API ក្នុង Python (google-genai SDK)
GEMINI_SDK_EXAMPLE = '''
from google import genai

client = genai.Client()  # អាន GEMINI_API_KEY ដោយស្វ័យប្រវត្តិ

interaction = client.interactions.create(
    model="gemini-helium",
    input="សូមណែនាំមុខភេសជ្ជៈកាហ្វេពេញនិយម 3 មុខជាភាសាខ្មែរ។"
)
print(interaction.output_text)
'''

print("គំរូកូដផ្លូវការ google-genai (Interactions API + gemini-helium):")
print(GEMINI_SDK_EXAMPLE.strip())
```

**លទ្ធផល Output (Python 3):**
```text
គំរូកូដផ្លូវការ google-genai (Interactions API + gemini-helium):
from google import genai

client = genai.Client()  # អាន GEMINI_API_KEY ដោយស្វ័យប្រវត្តិ

interaction = client.interactions.create(
    model="gemini-helium",
    input="សូមណែនាំមុខភេសជ្ជៈកាហ្វេពេញនិយម 3 មុខជាភាសាខ្មែរ។"
)
print(interaction.output_text)
```

### មេរៀនទី ៩០ — ⭐ Advanced Python Capstone៖ ប្រព័ន្ធ SQLite POS Backend + Async Report & JSON API — [Advanced Capstone]()

បញ្ចូលបច្ចេកទេស **Python កម្រិតខ្ពស់ទាំងអស់** (`@dataclass`, `sqlite3` SQL Database, `Context Manager`, `asyncio`, និង `json`) បង្កើតជាម៉ាស៊ីន Backend គ្រប់គ្រងការលក់ និងបញ្ចេញរបាយការណ៍ JSON API ពេញលេញ!

```python
import asyncio
import json
import sqlite3
from dataclasses import dataclass

@dataclass
class SaleRecord:
    product: str
    category: str
    price: float
    qty: int

async def build_pos_analytics_api():
    await asyncio.sleep(0.01)
    with sqlite3.connect(":memory:") as conn:
        conn.execute("CREATE TABLE sales (product TEXT, category TEXT, price REAL, qty INT)")
        seed = [
            SaleRecord("Oreo Frappe", "Frappe", 4.20, 4),
            SaleRecord("Iced Latte", "Coffee", 2.50, 5),
            SaleRecord("Croissant", "Bakery", 1.90, 3),
        ]
        conn.executemany(
            "INSERT INTO sales VALUES (?, ?, ?, ?)",
            [(s.product, s.category, s.price, s.qty) for s in seed]
        )

        rows = conn.execute(
            "SELECT category, SUM(qty), ROUND(SUM(price * qty), 2) FROM sales GROUP BY category ORDER BY 3 DESC"
        ).fetchall()

        payload = {
            "status": 200,
            "engine": "Python SQLite + Asyncio Backend",
            "grand_total_usd": round(sum(r[2] for r in rows), 2),
            "categories": [{"name": r[0], "qty": r[1], "revenue_usd": r[2]} for r in rows]
        }
        print(json.dumps(payload, indent=2, ensure_ascii=False))

asyncio.run(build_pos_analytics_api())
```

**លទ្ធផល Output (Python 3):**
```text
{
  "status": 200,
  "engine": "Python SQLite + Asyncio Backend",
  "grand_total_usd": 35.0,
  "categories": [
    {
      "name": "Frappe",
      "qty": 4,
      "revenue_usd": 16.8
    },
    {
      "name": "Coffee",
      "qty": 5,
      "revenue_usd": 12.5
    },
    {
      "name": "Bakery",
      "qty": 3,
      "revenue_usd": 5.7
    }
  ]
}
```
