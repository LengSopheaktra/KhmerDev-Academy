# មេរៀន C++ Full Course A–Z + Modern C++20 STL ជាភាសាខ្មែរ (៦៦ មេរៀនពេញ)
> បកប្រែ និងពន្យល់លម្អិតពីវីដេអូ **Bro Code — C++ Full Course for free** (`https://www.youtube.com/watch?v=-TkoO8Z07hI`) + **Modern C++17/20 STL**

---

## ផ្នែកទី ១៖ មូលដ្ឋានគ្រឹះ C++ & ការគណនា (Basics & I/O)

### មេរៀនទី ១ — ស្គាល់ភាសា C++ និងកម្មវិធីដំបូង (C++ Tutorial for Beginners)

**C++ (ស៊ី-ផ្លាស-ផ្លាស)** គឺជាភាសាសរសេរកូដល្បឿនលឿនបំផុតមួយ ដែលនៅពីក្រោយ Game Engines (Unreal Engine), Operating Systems, Web Browsers (Chrome/V8), Database និងប្រព័ន្ធហិរញ្ញវត្ថុ។ ការរៀន C++ ជួយឱ្យអ្នកយល់ច្បាស់ពីរបៀបដែល Memory និង CPU ដំណើរការពិតប្រាកដ!

| ផ្នែកសំខាន់ក្នុង C++ | តួនាទីជាភាសាខ្មែរ |
| :--- | :--- |
| `#include <iostream>` | ហៅបណ្ណាល័យ Input/Output (`std::cout`, `std::cin`) មកប្រើ |
| `int main()` | **ចំណុចចាប់ផ្តើមមេ** — កម្មវិធី C++ គ្រប់យ៉ាងចាប់ផ្តើមរត់ពីទីនេះ |
| `std::cout << "..."` | បង្ហាញអក្សរ ឬតម្លៃចេញទៅអេក្រង់ (ស្មើ `console.log()` ក្នុង JS) |
| `'\n'` ឬ `std::endl` | ចុះបន្ទាត់ថ្មី (`'\n'` លឿនជាង ព្រោះមិន Flush buffer រាល់ដង) |
| `return 0;` | ប្រាប់ប្រព័ន្ធប្រតិបត្តិការថាកម្មវិធីដើរចប់ដោយជោគជ័យ (គ្មាន Error) |

> [!TIP] ចំណុចគួរចាំ
> បន្ទាត់កូដ C++ ស្ទើរតែទាំងអស់ត្រូវបញ្ចប់ដោយ `;` (Semicolon)។ សម្រាប់ Comment ប្រើ `//` (១ បន្ទាត់) ឬ `/* ... */` (ច្រើនបន្ទាត់)។

```mermaid
flowchart LR
  A["សរសេរកូដ .cpp"] --> B["Compiler បំប្លែងជា Machine Code"] --> C["ចាប់ផ្តើមពី main()"] --> D["std::cout បង្ហាញលទ្ធផល"]
```

```cpp
#include <iostream>

int main() {
    // បង្ហាញអត្ថបទ និងចុះបន្ទាត់ដោយ \n ឬ std::endl
    std::cout << "I like pizza!" << '\n';
    std::cout << "It's really good!" << std::endl;
    std::cout << "សួស្តី! ស្វាគមន៍មកកាន់មេរៀន C++ ភាសាខ្មែរ!" << '\n';

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
I like pizza!
It's really good!
សួស្តី! ស្វាគមន៍មកកាន់មេរៀន C++ ភាសាខ្មែរ!
```

### មេរៀនទី ២ — អថេរ និងប្រភេទទិន្នន័យមូលដ្ឋាន (Variables & Data Types)

**Variable** គឺជាប្រអប់ផ្ទុកទិន្នន័យក្នុង RAM។ នៅក្នុង C++ អ្នកត្រូវបញ្ជាក់ **ប្រភេទទិន្នន័យ (Type)** ជាមុន៖

| Data Type | អត្ថន័យជាភាសាខ្មែរ | ឧទាហរណ៍ |
| :--- | :--- | :--- |
| `int` | លេខគត់ (គ្មានក្បៀស) | `int age = 21;` |
| `double` | លេខទសភាគ (មានក្បៀស) | `double price = 10.99;` |
| `char` | តួអក្សរ **១ តួ** (ប្រើ `' '`) | `char grade = 'A';` |
| `bool` | តម្លៃ `true` (1) ឬ `false` (0) | `bool student = true;` |
| `std::string` | អត្ថបទ ឬប្រយោគ (ប្រើ `" "`) | `std::string name = "Sopheaktra";` |

```cpp
#include <iostream>
#include <string>

int main() {
    // លេខគត់ (int)
    int age = 21;
    int year = 2026;

    // លេខទសភាគ (double)
    double price = 10.99;
    double gpa = 3.85;

    // តួអក្សរតែ ១ តួ (char)
    char grade = 'A';
    char currency = '$';

    // Boolean (true = 1, false = 0)
    bool forSale = true;

    // អត្ថបទ (std::string)
    std::string name = "Sopheaktra";
    std::string food = "Amok";

    std::cout << "Hello " << name << '\n';
    std::cout << "Age: " << age << ", Year: " << year << '\n';
    std::cout << "Price: " << currency << price << " (GPA " << gpa << ")\n";
    std::cout << "Grade: " << grade << ", ForSale: " << forSale << ", Food: " << food << '\n';

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Hello Sopheaktra
Age: 21, Year: 2026
Price: $10.99 (GPA 3.85)
Grade: A, ForSale: 1, Food: Amok
```

### មេរៀនទី ៣ — តម្លៃថេរមិនអាចកែប្រែបាន (const Keyword)

Keyword `const` បញ្ជាក់ថាអថេរនោះជា **Read-Only** — ពេលកំណត់តម្លៃហើយ អ្នកណាក៏មិនអាចកែតម្លៃវាទៀតដែរ (បើសាកល្បងកែ Compiler នឹង Error ភ្លាម)។ ជាទម្លាប់ល្អ ឈ្មោះអថេរ `const` គេតែងសរសេរជាអក្សរធំទាំងអស់ ដូចជា `PI`, `LIGHT_SPEED`។

```cpp
#include <iostream>

int main() {
    const double PI = 3.14159;
    const int LIGHT_SPEED = 299792458;
    const int WIDTH = 1920;

    // PI = 4.20;  <-- Error! កែតម្លៃ const មិនបានទេ
    double radius = 10;
    double circumference = 2 * PI * radius;

    std::cout << "Circumference: " << circumference << " cm\n";
    std::cout << "Light Speed: " << LIGHT_SPEED << " m/s\n";
    std::cout << "Screen Width: " << WIDTH << " px\n";

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Circumference: 62.8318 cm
Light Speed: 299792458 m/s
Screen Width: 1920 px
```

### មេរៀនទី ៤ — ការបែងចែកដែនឈ្មោះ (Namespaces)

**Namespace** ជួយការពារការជាន់ឈ្មោះអថេរ ឬ Function ក្នុងគម្រោងធំៗ (ឧទាហរណ៍៖ អថេរ `x` នៅក្នុង `first::x` និង `second::x` អាចមានតម្លៃខុសគ្នាដោយមិនឈ្លោះគ្នា)។ សញ្ញា `::` ហៅថា **Scope Resolution Operator**។

> [!WARNING] ប្រយ័ត្នជាមួយ `using namespace std;`
> អ្នកចាប់ផ្តើមខ្លះសរសេរ `using namespace std;` ដើម្បីកុំឱ្យសរសេរ `std::` ច្រើនដង ប៉ុន្តែក្នុងគម្រោងធំវាអាចជាន់ឈ្មោះជាមួយ Standard Library (`std::count`, `std::max`...)។ ការប្រើ `using std::cout;` ឬ `std::string;` គឺស្អាត និងសុវត្ថិភាពជាង។

```cpp
#include <iostream>

namespace first {
    int x = 1;
}
namespace second {
    int x = 2;
}

int main() {
    int x = 0;

    std::cout << "Local x = " << x << '\n';
    std::cout << "first::x = " << first::x << '\n';
    std::cout << "second::x = " << second::x << '\n';

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Local x = 0
first::x = 1
second::x = 2
```

### មេរៀនទី ៥ — ឈ្មោះកាត់ប្រភេទទិន្នន័យ (typedef & using)

`typedef` និង `using` ប្រើសម្រាប់បង្កើត **ឈ្មោះហៅក្រៅ (Alias)** ឱ្យប្រភេទទិន្នន័យដែលមានឈ្មោះវែងៗ ដើម្បីឱ្យកូដខ្លី និងងាយអាន។ នៅសម័យ C++ ទំនើប គេនិយមប្រើ `using text_t = std::string;` ច្រើនជាង `typedef` ព្រោះវាងាយអាន និងប្រើជាមួយ Templates បាន។

```cpp
#include <iostream>
#include <string>

// បង្កើតឈ្មោះហៅក្រៅ (Type Aliases)
typedef int number_t;
using text_t = std::string;

int main() {
    text_t firstName = "Bro";
    number_t age = 21;

    std::cout << "Name: " << firstName << '\n';
    std::cout << "Age: " << age << '\n';

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Name: Bro
Age: 21
```

### មេរៀនទី ៦ — ប្រមាណវិធីគណិតវិទ្យា (Arithmetic Operators)

C++ គាំទ្រប្រមាណវិធី `+`, `-`, `*`, `/`, `%` (រកសំណល់), `++`, `--` និងទម្រង់កាត់ `+=`, `-=`, `*=`, `/=` តាមលំដាប់គណិតវិទ្យា (PEMDAS: វង់ក្រចក → គុណ/ចែក/សំណល់ → បូក/ដក)។

> [!WARNING] ប្រយ័ត្នការចែកលេខគត់ (`int / int`)
> ប្រសិនបើ `20 / 3` សុទ្ធតែជា `int` នោះ C++ នឹងកាត់ក្បៀសចោលសល់តែ `6`! បើចង់បានក្បៀស (`6.6667`) ត្រូវឱ្យលេខណាមួយជា `double` ដូចជា `20 / 3.0`។

```cpp
#include <iostream>

int main() {
    int students = 20;
    students += 2;   // 22
    students++;      // 23
    students -= 3;   // 20

    int remainder = students % 3; // សំណល់នៃ 20 / 3 = 2
    double exactDiv = students / 3.0;
    int calc = 6 - 5 + 4 * 3 / 2; // 6 - 5 + 6 = 7

    std::cout << "Students: " << students << '\n';
    std::cout << "Remainder: " << remainder << '\n';
    std::cout << "Exact division: " << exactDiv << '\n';
    std::cout << "PEMDAS calc: " << calc << '\n';

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Students: 20
Remainder: 2
Exact division: 6.66667
PEMDAS calc: 7
```

### មេរៀនទី ៧ — ការបម្លែងប្រភេទទិន្នន័យ (Type Conversion)

ការបម្លែងប្រភេទទិន្នន័យមាន ២ របៀប៖
1. **Implicit (ដោយស្វ័យប្រវត្តិ)៖** ឧទាហរណ៍ `char x = 100;` បម្លែងលេខ ASCII `100` ទៅជាអក្សរ `'d'`។
2. **Explicit (បញ្ជាក់ដោយផ្ទាល់)៖** ប្រើ `(double)questions` ឬ `static_cast<double>(questions)` មុនពេលចែក ដើម្បីកុំឱ្យបាត់លេខទសភាគពេលគណនាភាគរយ!

```cpp
#include <iostream>

int main() {
    // 1. Implicit ASCII conversion
    char letter = 100; // ASCII 100 = 'd'
    std::cout << "ASCII 100 is: " << letter << '\n';

    // 2. Explicit conversion ដើម្បីគណនាភាគរយឱ្យត្រឹមត្រូវ
    int correct = 8;
    int questions = 10;
    double score = correct / static_cast<double>(questions) * 100;

    std::cout << "Score: " << score << "%\n";
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
ASCII 100 is: d
Score: 80%
```

### មេរៀនទី ៨ — ទទួលទិន្នន័យពីអ្នកប្រើប្រាស់ (cin & getline)

ដើម្បីទទួលទិន្នន័យពីអ្នកប្រើប្រាស់ C++ ប្រើ `std::cin >> variable`។ ប៉ុន្តែមានចំណុចសំខាន់ ២ ត្រូវដឹង៖
- `std::cin >> name` ឈប់អានភ្លាមពេលជួប **ដកឃ្លា (Space)**! បើចង់អានឈ្មោះពេញមានដកឃ្លា ត្រូវប្រើ `std::getline(std::cin >> std::ws, fullName)`។
- `std::ws` ជួយលាងសម្អាតសញ្ញា Newline `\n` ដែលសេសសល់ពី `std::cin >>` លើកមុន កុំឱ្យ `getline` រំលង!

```cpp
#include <iostream>
#include <string>

int main() {
    std::string fullName;
    int age;

    std::cout << "What's your age? ";
    std::cin >> age;

    std::cout << "What's your full name? ";
    std::getline(std::cin >> std::ws, fullName);

    std::cout << "Hello " << fullName << "\n";
    std::cout << "You are " << age << " years old\n";

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
What's your age? What's your full name? Hello Leng Sopheaktra
You are 22 years old
```

### មេរៀនទី ៩ — អនុគមន៍គណិតវិទ្យាសំខាន់ៗ (<cmath>)

បណ្ណាល័យ `<cmath>` (រួមជាមួយ `<algorithm>` សម្រាប់ `std::max`, `std::min`) ផ្តល់នូវ Function គណិតវិទ្យាសំខាន់ៗ៖ `pow(base, exp)`, `sqrt(x)`, `abs(x)`, `round(x)`, `ceil(x)` (បង្គត់ឡើង), និង `floor(x)` (បង្គត់ចុះ)។

```cpp
#include <iostream>
#include <cmath>
#include <algorithm>

int main() {
    double x = 3.14;
    double y = 4;

    std::cout << "max(3.14, 4): " << std::max(x, y) << '\n';
    std::cout << "min(3.14, 4): " << std::min(x, y) << '\n';
    std::cout << "pow(2, 4): " << std::pow(2, 4) << '\n';
    std::cout << "sqrt(9): " << std::sqrt(9) << '\n';
    std::cout << "abs(-3): " << std::abs(-3) << '\n';
    std::cout << "round(3.14): " << std::round(x) << '\n';
    std::cout << "ceil(3.14): " << std::ceil(x) << '\n';
    std::cout << "floor(3.99): " << std::floor(3.99) << '\n';

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
max(3.14, 4): 4
min(3.14, 4): 3.14
pow(2, 4): 16
sqrt(9): 3
abs(-3): 3
round(3.14): 3
ceil(3.14): 4
floor(3.99): 3
```

### លំហាត់ទី ១០ — កម្មវិធីគណនាជ្រុងអ៊ីប៉ូតេនុស (Hypotenuse Calculator)

អនុវត្តផ្ទាល់ដោយប្រើរូបមន្តពីតាគ័រ `c = √(a² + b²)` ជាមួយ `std::sqrt` និង `std::pow`។

```cpp
#include <iostream>
#include <cmath>

int main() {
    double a, b, c;

    std::cout << "Enter side A: ";
    std::cin >> a;
    std::cout << "Enter side B: ";
    std::cin >> b;

    c = std::sqrt(std::pow(a, 2) + std::pow(b, 2));
    std::cout << "Side C (Hypotenuse) = " << c << '\n';

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Enter side A: Enter side B: Side C (Hypotenuse) = 5
```

---

## ផ្នែកទី ២៖ លក្ខខណ្ឌ & Loops (Control Flow)

### មេរៀនទី ១១ — លក្ខខណ្ឌ if / else if / else

`if` ពិនិត្យលក្ខខណ្ឌពីលើចុះក្រោម។ ប្រសិនបើលក្ខខណ្ឌមួយពិត (`true`) វាដំណើរការប្លុកនោះរួចរំលង `else if`/`else` ខាងក្រោមទាំងអស់។ ប្រយ័ត្នលំដាប់លក្ខខណ្ឌ៖ លក្ខខណ្ឌធំ ឬពិសេសជាង (ដូចជា `age >= 100`) ត្រូវដាក់នៅខាងលើ `age >= 18`!

```cpp
#include <iostream>

int main() {
    int age;
    std::cout << "Enter your age: ";
    std::cin >> age;

    if (age >= 100) {
        std::cout << "You are too old to enter this site!\n";
    } else if (age >= 18) {
        std::cout << "Welcome to the site!\n";
    } else if (age < 0) {
        std::cout << "You haven't been born yet!\n";
    } else {
        std::cout << "You are not old enough to enter!\n";
    }

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Enter your age: Welcome to the site!
```

### មេរៀនទី ១២ — ជម្រើសច្រើនករណី (switch Statement)

`switch` គឺជាជម្រើសស្អាតជាង `else if` ច្រើនជាន់ ពេលអ្នកប្រៀបធៀបតម្លៃ `int`, `char`, ឬ `enum` ទៅនឹងករណីជាក់លាក់។ កុំភ្លេចដាក់ `break;` ចុងករណីនីមួយៗ កុំឱ្យកូដធ្លាក់រត់ចូលករណីបន្ទាប់!

```cpp
#include <iostream>

int main() {
    char grade;
    std::cout << "What letter grade? (A-F): ";
    std::cin >> grade;

    switch (grade) {
        case 'A':
            std::cout << "You did great!\n";
            break;
        case 'B':
            std::cout << "You did good!\n";
            break;
        case 'C':
            std::cout << "You did okay!\n";
            break;
        case 'D':
            std::cout << "You did not do good!\n";
            break;
        case 'F':
            std::cout << "YOU FAILED!\n";
            break;
        default:
            std::cout << "Please only enter a letter grade (A-F)\n";
    }

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
What letter grade? (A-F): You did great!
```

### លំហាត់ទី ១៣ — ម៉ាស៊ីនគិតលេខលើ Console (Console Calculator)

ប្រើ `switch` ដើម្បីជ្រើសប្រមាណវិធី `+`, `-`, `*`, `/` រវាងលេខ ២ ខ្ទង់ និងត្រួតពិនិត្យករណីចែកនឹង `0`។

```cpp
#include <iostream>

int main() {
    char op;
    double num1, num2, result;

    std::cout << "Enter operator (+ - * /): ";
    std::cin >> op;
    std::cout << "Enter #1 and #2: ";
    std::cin >> num1 >> num2;

    switch (op) {
        case '+':
            result = num1 + num2;
            std::cout << "Result: " << result << '\n';
            break;
        case '-':
            result = num1 - num2;
            std::cout << "Result: " << result << '\n';
            break;
        case '*':
            result = num1 * num2;
            std::cout << "Result: " << result << '\n';
            break;
        case '/':
            if (num2 == 0) std::cout << "Cannot divide by zero!\n";
            else std::cout << "Result: " << (num1 / num2) << '\n';
            break;
        default:
            std::cout << "That wasn't a valid operator!\n";
    }

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Enter operator (+ - * /): Enter #1 and #2: Result: 60
```

### មេរៀនទី ១៤ — លក្ខខណ្ឌខ្លី ១ បន្ទាត់ (Ternary Operator ?:)

ទម្រង់ `condition ? exprIfTrue : exprIfFalse;` ជំនួសឱ្យ `if/else` សាមញ្ញៗក្នុង ១ បន្ទាត់យ៉ាងស្អាត។

```cpp
#include <iostream>

int main() {
    int grade = 75;
    grade >= 60 ? std::cout << "You pass!\n" : std::cout << "You fail!\n";

    int number = 9;
    std::cout << number << " is " << (number % 2 == 1 ? "ODD" : "EVEN") << '\n';

    bool hungry = true;
    std::cout << (hungry ? "You are hungry" : "You are full") << '\n';

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
You pass!
9 is ODD
You are hungry
```

### មេរៀនទី ១៥ — ឈ្នាប់តក្កវិទ្យា (&&, ||, !)

ឈ្នាប់តក្កវិទ្យាទាំង ៣ ក្នុង C++៖
- `&&` (AND)៖ ពិតលុះត្រាតែលក្ខខណ្ឌ **ទាំងពីរពិត**
- `||` (OR)៖ ពិតបើលក្ខខណ្ឌ **ណាមួយពិត**
- `!` (NOT)៖ ត្រឡប់តម្លៃ Boolean (`!true` → `false`)

```cpp
#include <iostream>

int main() {
    int temp = 22;
    bool sunny = true;

    if (temp > 0 && temp < 30) {
        std::cout << "The temperature is good!\n";
    } else {
        std::cout << "The temperature is bad!\n";
    }

    if (temp <= 0 || temp >= 35) {
        std::cout << "Extreme weather!\n";
    } else {
        std::cout << "Comfortable weather!\n";
    }

    if (!sunny) {
        std::cout << "It is cloudy outside!\n";
    } else {
        std::cout << "It is sunny outside!\n";
    }

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
The temperature is good!
Comfortable weather!
It is sunny outside!
```

### លំហាត់ទី ១៦ — កម្មវិធីបម្លែងសីតុណ្ហភាព (C ↔ F)

អនុវត្តលក្ខខណ្ឌ `if/else` និង `||` ដើម្បីបម្លែងសីតុណ្ហភាពរវាង **Celsius (`C`)** និង **Fahrenheit (`F`)**។

```cpp
#include <iostream>

int main() {
    double temp;
    char unit;

    std::cout << "Convert to what unit (F or C)? ";
    std::cin >> unit;

    if (unit == 'F' || unit == 'f') {
        std::cout << "Enter temperature in Celsius: ";
        std::cin >> temp;
        temp = (1.8 * temp) + 32.0;
        std::cout << "Temperature is: " << temp << " F\n";
    } else if (unit == 'C' || unit == 'c') {
        std::cout << "Enter temperature in Fahrenheit: ";
        std::cin >> temp;
        temp = (temp - 32.0) / 1.8;
        std::cout << "Temperature is: " << temp << " C\n";
    } else {
        std::cout << "Please enter only C or F!\n";
    }

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Convert to what unit (F or C)? Enter temperature in Celsius: Temperature is: 86 F
```

### មេរៀនទី ១៧ — អនុគមន៍មានប្រយោជន៍របស់ String (String Methods)

`std::string` មាន Method សំខាន់ៗជាច្រើនដូចជា `.length()`, `.empty()`, `.append()`, `.at(idx)`, `.insert(idx, str)`, `.find('ch')`, `.erase(start, len)` និង `.clear()`។

```cpp
#include <iostream>
#include <string>

int main() {
    std::string name = "Sopheaktra";

    if (name.empty()) {
        std::cout << "You didn't enter your name\n";
    } else {
        std::cout << "Length: " << name.length() << '\n';
        std::cout << "First char: " << name.at(0) << '\n';
    }

    name.append("@gmail.com");
    std::cout << "Email: " << name << '\n';
    std::cout << "@ position: " << name.find('@') << '\n';

    name.erase(10, 10); // លុប @gmail.com ចេញវិញ
    name.insert(0, "Mr. ");
    std::cout << "Formatted: " << name << '\n';

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Length: 10
First char: S
Email: Sopheaktra@gmail.com
@ position: 10
Formatted: Mr. Sopheaktra
```

### មេរៀនទី ១៨ — រង្វិលជុំ while (While Loops)

`while` រត់កូដដដែលៗ **ដរាបណាលក្ខខណ្ឌពិត (`true`)**។ វាស័ក្តិសមបំផុតសម្រាប់ផ្ទៀងផ្ទាត់ Input ពីអ្នកប្រើប្រាស់ កុំឱ្យទុកទទេ (Empty)។

```cpp
#include <iostream>
#include <string>

int main() {
    std::string name;

    while (name.empty()) {
        std::cout << "Enter your name: ";
        std::getline(std::cin, name);
    }

    std::cout << "Hello " << name << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Enter your name: Enter your name: Hello Pheaktra
```

### មេរៀនទី ១៩ — រង្វិលជុំ do-while (Do-While Loops)

`do { ... } while(condition);` ដំណើរការកូដខាងក្នុង **យ៉ាងតិច ១ ដងសិន** ទើបឆែកលក្ខខណ្ឌខាងក្រោម (កុំភ្លេច `;` ចុងបញ្ចប់ `while(...)`)។

```cpp
#include <iostream>

int main() {
    int number;

    do {
        std::cout << "Enter a positive #: ";
        std::cin >> number;
    } while (number < 0);

    std::cout << "The # is: " << number << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Enter a positive #: Enter a positive #: The # is: 7
```

### មេរៀនទី ២០ — រង្វិលជុំ for (For Loops)

`for(init; condition; update)` រត់ Loop តាមចំនួនជុំជាក់លាក់ (ដូចជា រាប់ឡើង ១–៥ ឬរាប់ថយក្រោយ)។

```cpp
#include <iostream>

int main() {
    for (int i = 1; i <= 5; i++) {
        std::cout << i << '\n';
    }
    std::cout << "HAPPY NEW YEAR!\n";

    // រាប់ថយក្រោយម្តង ២
    for (int j = 10; j >= 2; j -= 2) {
        std::cout << j << " ";
    }
    std::cout << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
1
2
3
4
5
HAPPY NEW YEAR!
10 8 6 4 2
```

### មេរៀនទី ២១ — ការផ្តាច់ និងរំលង Loop (break & continue)

- `break;` ៖ បញ្ឈប់ និងចាកចេញពី Loop ភ្លាមៗ។
- `continue;` ៖ រំលងជុំបច្ចុប្បន្ន ហើយបន្តទៅជុំបន្ទាប់។

```cpp
#include <iostream>

int main() {
    for (int i = 1; i <= 10; i++) {
        if (i == 4) continue; // រំលងលេខ 4
        if (i == 8) break;    // ឈប់ត្រឹមលេខ 8
        std::cout << i << " ";
    }
    std::cout << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
1 2 3 5 6 7
```

### មេរៀនទី ២២ — Loop ត្រួតក្នុង Loop (Nested Loops)

**Nested Loop** គឺ Loop មួយនៅក្នុង Loop មួយទៀត — ឧទាហរណ៍ Loop ខាងក្រៅគូរជួរដេក (Rows) និង Loop ខាងក្នុងគូរជួរឈរ (Columns)។

```cpp
#include <iostream>

int main() {
    int rows = 3;
    int columns = 5;
    char symbol = '*';

    for (int i = 1; i <= rows; i++) {
        for (int j = 1; j <= columns; j++) {
            std::cout << symbol << ' ';
        }
        std::cout << '\n';
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
* * * * * 
* * * * * 
* * * * *
```

### មេរៀនទី ២៣ — បង្កើតលេខចៃដន្យ (Random Number Generator)

ប្រើ `srand(time(NULL))` ដើម្បីចាក់គ្រាប់ពូជពេលវេលា (Seed) រួចហៅ `(rand() % 6) + 1` ដើម្បីចាប់លេខចៃដន្យពី ១ ដល់ ៦ (ដូចគ្រាប់ឡុកឡាក់)។

```cpp
#include <iostream>
#include <ctime>
#include <cstdlib>

int main() {
    std::srand(static_cast<unsigned int>(std::time(nullptr)));

    int dice1 = (std::rand() % 6) + 1;
    int dice2 = (std::rand() % 6) + 1;
    int dice3 = (std::rand() % 6) + 1;

    std::cout << "Dice 1: " << dice1 << '\n';
    std::cout << "Dice 2: " << dice2 << '\n';
    std::cout << "Dice 3: " << dice3 << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Dice 1: 3
Dice 2: 5
Dice 3: 6
```

### លំហាត់ទី ២៤ — កម្មវិធីចាប់រង្វាន់ចៃដន្យ (Random Event Generator)

ផ្សំ `rand()` ជាមួយ `switch` ដើម្បីចាប់រង្វាន់ Random Event ចំនួន ៥ ប្រភេទ។

```cpp
#include <iostream>
#include <ctime>
#include <cstdlib>

int main() {
    std::srand(static_cast<unsigned int>(std::time(nullptr)));
    int randNum = std::rand() % 5 + 1;

    switch (randNum) {
        case 1: std::cout << "You win a bumper sticker!\n"; break;
        case 2: std::cout << "You win a t-shirt!\n"; break;
        case 3: std::cout << "You win a free lunch!\n"; break;
        case 4: std::cout << "You win a gift card!\n"; break;
        case 5: std::cout << "You win concert tickets!\n"; break;
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
You win concert tickets!
```

### លំហាត់ទី ២៥ — ហ្គេមទាយលេខ (Number Guessing Game)

ហ្គេមទាយលេខបុរាណដោយប្រើ `do-while` loop និងលក្ខខណ្ឌប្រាប់ថាខ្ពស់ពេក ឬទាបពេក រហូតទាយត្រូវ!

```cpp
#include <iostream>

int main() {
    const int num = 42; // លេខសម្ងាត់ឧទាហរណ៍
    int guess = 0;
    int tries = 0;

    std::cout << "****** NUMBER GUESSING GAME ******\n";
    do {
        std::cout << "Enter a guess (1-100): ";
        std::cin >> guess;
        tries++;

        if (guess > num) {
            std::cout << "Too high!\n";
        } else if (guess < num) {
            std::cout << "Too low!\n";
        } else {
            std::cout << "CORRECT! # of tries: " << tries << '\n';
        }
    } while (guess != num);

    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
****** NUMBER GUESSING GAME ******
Enter a guess (1-100): Too high!
Enter a guess (1-100): Too low!
Enter a guess (1-100): CORRECT! # of tries: 3
```

---

## ផ្នែកទី ៣៖ អនុគមន៍ & អថេរ (Functions & Scope)

### មេរៀនទី ២៦ — បង្កើតអនុគមន៍ផ្ទាល់ខ្លួន (User Defined Functions)

**Function** គឺជាប្លុកកូដដែលអាចហៅប្រើឡើងវិញបានច្រើនដង។ នៅក្នុង C++ អ្នកត្រូវប្រកាស **Function Prototype** នៅលើ `main()` (ឬសរសេរ Function នៅលើ `main()`) ដើម្បីឱ្យ Compiler ស្គាល់វាជាមុន!

```mermaid
flowchart LR
  A["ប្រកាស Prototype លើ main()"] --> B["main() ហៅ happyBirthday(name, age)"] --> C["ដំណើរការកូដក្នុង Function"]
```

```cpp
#include <iostream>
#include <string>

// Function Declaration (Prototype)
void happyBirthday(std::string name, int age);

int main() {
    std::string name = "Sopheaktra";
    int age = 22;

    happyBirthday(name, age);
    return 0;
}

void happyBirthday(std::string name, int age) {
    std::cout << "Happy Birthday to " << name << "!\n";
    std::cout << "You are " << age << " years old!\n";
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Happy Birthday to Sopheaktra!
You are 22 years old!
```

### មេរៀនទី ២៧ — ការបោះតម្លៃត្រឡប់ (return Keyword)

បើ Function មិនប្រើ `void` ទេ (ឧទាហរណ៍ `double`, `std::string`) វាត្រូវតែប្រើ `return value;` ដើម្បីបញ្ជូនលទ្ធផលត្រឡប់ទៅកន្លែងហៅវិញ។

```cpp
#include <iostream>
#include <string>

double square(double length) {
    return length * length;
}

double cube(double length) {
    return length * length * length;
}

std::string concatStrings(std::string first, std::string last) {
    return first + " " + last;
}

int main() {
    double length = 6.0;
    std::cout << "Area: " << square(length) << " cm^2\n";
    std::cout << "Volume: " << cube(length) << " cm^3\n";
    std::cout << "Full name: " << concatStrings("Leng", "Sopheaktra") << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Area: 36 cm^2
Volume: 216 cm^3
Full name: Leng Sopheaktra
```

### មេរៀនទី ២៨ — អនុគមន៍ឈ្មោះដូចគ្នា (Overloaded Functions)

នៅក្នុង C++ អ្នកអាចបង្កើត Function **ឈ្មោះដូចគ្នា** បាន ឱ្យតែចំនួន ឬប្រភេទ Parameters ខុសគ្នា (ហៅថា Function Signature)។

```cpp
#include <iostream>
#include <string>

void bakePizza() {
    std::cout << "Here is your pizza!\n";
}
void bakePizza(std::string topping1) {
    std::cout << "Here is your " << topping1 << " pizza!\n";
}
void bakePizza(std::string topping1, std::string topping2) {
    std::cout << "Here is your " << topping1 << " and " << topping2 << " pizza!\n";
}

int main() {
    bakePizza();
    bakePizza("pepperoni");
    bakePizza("pepperoni", "mushroom");
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Here is your pizza!
Here is your pepperoni pizza!
Here is your pepperoni and mushroom pizza!
```

### មេរៀនទី ២៩ — ដែនកំណត់របស់អថេរ (Local vs Global Scope)

- **Local Variable:** ប្រកាសក្នុង `{ ... }` ប្រើបានតែក្នុងប្លុកនោះ។
- **Global Variable:** ប្រកាសក្រៅ `main()` ប្រើបានគ្រប់ Function។ ប្រើសញ្ញា `::myNum` ដើម្បីហៅ Global variable ពេលមានឈ្មោះដូច Local variable។

```cpp
#include <iostream>

int myNum = 3; // Global variable

void printNum() {
    int myNum = 2; // Local inside printNum
    std::cout << "Inside printNum local: " << myNum << '\n';
    std::cout << "Inside printNum global ::myNum: " << ::myNum << '\n';
}

int main() {
    int myNum = 1; // Local inside main
    std::cout << "Inside main local: " << myNum << '\n';
    std::cout << "Inside main global ::myNum: " << ::myNum << '\n';
    printNum();
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Inside main local: 1
Inside main global ::myNum: 3
Inside printNum local: 2
Inside printNum global ::myNum: 3
```

### លំហាត់ទី ៣០ — កម្មវិធីគ្រប់គ្រងគណនីធនាគារ (Banking System)

ផ្សំ Functions (`showBalance`, `deposit`, `withdraw`), `switch`, និង `std::setprecision(2)` បង្កើតកម្មវិធីធនាគារខ្នាតតូច។

```cpp
#include <iostream>
#include <iomanip>

void showBalance(double balance) {
    std::cout << "Your balance is: $" << std::fixed << std::setprecision(2) << balance << '\n';
}
double deposit(double amount) {
    if (amount > 0) return amount;
    std::cout << "That's not a valid amount!\n";
    return 0;
}
double withdraw(double balance, double amount) {
    if (amount > balance) { std::cout << "Insufficient funds!\n"; return 0; }
    if (amount < 0) { std::cout << "Invalid amount!\n"; return 0; }
    return amount;
}

int main() {
    double balance = 100.00;
    int choice = 0;

    do {
        std::cout << "1. Balance | 2. Deposit | 3. Withdraw | 4. Exit => ";
        if (!(std::cin >> choice)) break;
        switch (choice) {
            case 1: showBalance(balance); break;
            case 2: {
                double amt; std::cin >> amt;
                balance += deposit(amt);
                showBalance(balance);
                break;
            }
            case 3: {
                double amt; std::cin >> amt;
                balance -= withdraw(balance, amt);
                showBalance(balance);
                break;
            }
            case 4: std::cout << "Thanks for visiting!\n"; break;
            default: std::cout << "Invalid choice\n";
        }
    } while (choice != 4);
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
1. Balance | 2. Deposit | 3. Withdraw | 4. Exit => Your balance is: $100.00
1. Balance | 2. Deposit | 3. Withdraw | 4. Exit => Your balance is: $150.00
1. Balance | 2. Deposit | 3. Withdraw | 4. Exit => Your balance is: $120.00
1. Balance | 2. Deposit | 3. Withdraw | 4. Exit => Thanks for visiting!
```

### លំហាត់ទី ៣១ — ហ្គេម ប៉ាវ ស៊ីង ស៊ុង (Rock Paper Scissors)

បង្កើតហ្គេម Rock-Paper-Scissors ដោយបែងចែកកូដជា Functions ស្អាតៗ (`showChoice`, `chooseWinner`)។

```cpp
#include <iostream>

void showChoice(char choice) {
    if (choice == 'r') std::cout << "Rock\n";
    else if (choice == 'p') std::cout << "Paper\n";
    else std::cout << "Scissors\n";
}

void chooseWinner(char player, char computer) {
    if (player == computer) std::cout << "It's a tie!\n";
    else if ((player == 'r' && computer == 's') ||
             (player == 'p' && computer == 'r') ||
             (player == 's' && computer == 'p'))
        std::cout << "You WIN!\n";
    else
        std::cout << "You LOSE!\n";
}

int main() {
    char player = 'r';
    char computer = 's';
    std::cout << "Your choice: "; showChoice(player);
    std::cout << "Computer's choice: "; showChoice(computer);
    chooseWinner(player, computer);
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Your choice: Rock
Computer's choice: Scissors
You WIN!
```

---

## ផ្នែកទី ៤៖ Array & Algorithms (Arrays & Sorting)

### មេរៀនទី ៣២ — រចនាសម្ព័ន្ធទិន្នន័យ Array (Arrays)

**Array** គឺជាបញ្ជីផ្ទុកទិន្នន័យ **ប្រភេទដូចគ្នា** ជាប់ៗគ្នាក្នុង Memory ដោយ Index ចាប់ផ្តើមពី `0`។

```cpp
#include <iostream>
#include <string>

int main() {
    std::string cars[] = {"Corvette", "Mustang", "Camry"};
    cars[0] = "Camaro";

    std::cout << cars[0] << '\n';
    std::cout << cars[1] << '\n';
    std::cout << cars[2] << '\n';

    double prices[3];
    prices[0] = 5.00;
    prices[1] = 7.50;
    prices[2] = 9.99;
    std::cout << "Total price[0] = $" << prices[0] << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Camaro
Mustang
Camry
Total price[0] = $5
```

### មេរៀនទី ៣៣ — រកទំហំ Byte និងចំនួនធាតុ (sizeof Operator)

`sizeof(x)` ប្រាប់ពីទំហំ **Bytes** ក្នុង Memory (ឧ. `int` = 4 bytes, `double` = 8 bytes)។ ដើម្បីរកចំនួនធាតុសរុបក្នុង Array ប្រើរូបមន្ត `sizeof(arr) / sizeof(arr[0])`!

```cpp
#include <iostream>
#include <string>

int main() {
    double gpa = 3.5;
    char grades[] = {'A', 'B', 'C', 'D', 'F'};
    std::string students[] = {"Spongebob", "Patrick", "Squidward", "Sandy"};

    std::cout << "sizeof(gpa): " << sizeof(gpa) << " bytes\n";
    std::cout << "Grades count: " << sizeof(grades) / sizeof(char) << " items\n";
    std::cout << "Students count: " << sizeof(students) / sizeof(std::string) << " students\n";
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
sizeof(gpa): 8 bytes
Grades count: 5 items
Students count: 4 students
```

### មេរៀនទី ៣៤ — រត់ឆ្លងកាត់គ្រប់ធាតុក្នុង Array (Iterate Array)

ប្រើ `for` loop ជាមួយ `sizeof(arr)/sizeof(arr[0])` ដើម្បីបង្ហាញគ្រប់ធាតុក្នុង Array ដោយស្វ័យប្រវត្តិ បើទោះបីជាអ្នកបន្ថែម ឬដកធាតុពេលក្រោយក៏ដោយ។

```cpp
#include <iostream>
#include <string>

int main() {
    std::string students[] = {"Spongebob", "Patrick", "Squidward", "Sandy"};
    int n = sizeof(students) / sizeof(students[0]);

    for (int i = 0; i < n; i++) {
        std::cout << (i + 1) << ". " << students[i] << '\n';
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
1. Spongebob
2. Patrick
3. Squidward
4. Sandy
```

### មេរៀនទី ៣៥ — Range-Based For Loop (Foreach Loop)

ទម្រង់ខ្លី `for (const auto& item : array)` ងាយអានជាង `for` ធម្មតា ពេលអ្នកត្រូវការអានធាតុម្តងមួយៗពីដើមដល់ចប់។

```cpp
#include <iostream>
#include <string>

int main() {
    std::string students[] = {"Spongebob", "Patrick", "Squidward", "Sandy"};
    int grades[] = {65, 72, 81, 93};

    for (const std::string& student : students) {
        std::cout << student << '\n';
    }
    for (int grade : grades) {
        std::cout << "Grade: " << grade << '\n';
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Spongebob
Patrick
Squidward
Sandy
Grade: 65
Grade: 72
Grade: 81
Grade: 93
```

### មេរៀនទី ៣៦ — បញ្ជូន Array ចូលទៅក្នុង Function

ពេលបញ្ជូន Array ធម្មតាចូល Function វាបំប្លែងជា **Pointer** (ហៅថា Array Decay) ដូច្នេះក្នុង Function `sizeof(prices)` លែងដឹងប្រវែងដើមហើយ! អ្នកត្រូវតែបញ្ជូន `int size` ជា Parameter ទី ២ ជានិច្ច។

```cpp
#include <iostream>

double getTotal(double prices[], int size) {
    double total = 0;
    for (int i = 0; i < size; i++) {
        total += prices[i];
    }
    return total;
}

int main() {
    double prices[] = {49.99, 15.05, 75.00, 9.99};
    int size = sizeof(prices) / sizeof(prices[0]);
    double total = getTotal(prices, size);

    std::cout << "Total: $" << total << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Total: $150.03
```

### មេរៀនទី ៣៧ — ស្វែងរកធាតុក្នុង Array (Linear Search)

ក្បួនដោះស្រាយ **Linear Search** រត់ឆែកពី Index `0` រហូតដល់ចុង — បើជួបបោះ Index ចេញ (`return i;`) បើអត់ជួបទេបោះ `-1`។

```cpp
#include <iostream>

int searchArray(int array[], int size, int element) {
    for (int i = 0; i < size; i++) {
        if (array[i] == element) return i;
    }
    return -1;
}

int main() {
    int numbers[] = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10};
    int size = sizeof(numbers) / sizeof(numbers[0]);
    int myNum = 7;

    int index = searchArray(numbers, size, myNum);
    if (index != -1) std::cout << myNum << " is at index " << index << '\n';
    else std::cout << myNum << " is not in the array\n";
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
7 is at index 6
```

### មេរៀនទី ៣៨ — តម្រៀបលំដាប់ Array (Bubble Sort)

**Bubble Sort** ប្រៀបធៀបធាតុ ២ នៅជាប់គ្នា រួចប្តូរទីតាំង (`swap`) រហូតតម្រៀបពីតូចទៅធំរួចរាល់។

```cpp
#include <iostream>

void sortArray(int array[], int size) {
    int temp;
    for (int i = 0; i < size - 1; i++) {
        for (int j = 0; j < size - i - 1; j++) {
            if (array[j] > array[j + 1]) {
                temp = array[j];
                array[j] = array[j + 1];
                array[j + 1] = temp;
            }
        }
    }
}

int main() {
    int numbers[] = {10, 1, 9, 2, 8, 3, 7, 4, 6, 5};
    int size = sizeof(numbers) / sizeof(numbers[0]);
    sortArray(numbers, size);

    for (int n : numbers) std::cout << n << " ";
    std::cout << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
1 2 3 4 5 6 7 8 9 10
```

### មេរៀនទី ៣៩ — បំពេញតម្លៃដដែលៗដោយ std::fill()

`std::fill(begin, end, value)` បំពេញតម្លៃដដែលៗចូលក្នុងចន្លោះ Array យ៉ាងលឿន (ដូចជាបំពេញ `"pizza"`, `"hamburger"`, `"hotdog"`)។

```cpp
#include <iostream>
#include <algorithm>
#include <string>

int main() {
    const int SIZE = 6;
    std::string foods[SIZE];

    std::fill(foods, foods + (SIZE / 3), "pizza");
    std::fill(foods + (SIZE / 3), foods + (SIZE / 3) * 2, "hamburger");
    std::fill(foods + (SIZE / 3) * 2, foods + SIZE, "hotdog");

    for (const std::string& food : foods) {
        std::cout << food << '\n';
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
pizza
pizza
hamburger
hamburger
hotdog
hotdog
```

### មេរៀនទី ៤០ — បំពេញ Array ពីការបញ្ចូលរបស់អ្នកប្រើ

ប្រើ Loop ដើម្បីឱ្យអ្នកប្រើវាយបញ្ចូលទិន្នន័យចូល Array និងអាចវាយ `'q'` ដើម្បីឈប់មុនពេលពេញ។

```cpp
#include <iostream>
#include <string>

int main() {
    std::string foods[5];
    int size = sizeof(foods) / sizeof(foods[0]);
    std::string temp;

    for (int i = 0; i < size; i++) {
        std::cout << "Enter food #" << i + 1 << " (or 'q' to quit): ";
        std::getline(std::cin, temp);
        if (temp == "q") break;
        foods[i] = temp;
    }

    std::cout << "You like the following food:\n";
    for (int i = 0; i < size && !foods[i].empty(); i++) {
        std::cout << "- " << foods[i] << '\n';
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Enter food #1 (or 'q' to quit): Enter food #2 (or 'q' to quit): Enter food #3 (or 'q' to quit): Enter food #4 (or 'q' to quit): You like the following food:
- Amok
- Lok Lak
- Bai Sach Chrouk
```

### មេរៀនទី ៤១ — Array ២ វិមាត្រ (2D / Multidimensional Arrays)

**2D Array** គឺជាតារាងមាន **Rows (ជួរដេក)** និង **Columns (ជួរឈរ)** ដូចជា `cars[rows][columns]`។ ពេលប្រកាសត្រូវបញ្ជាក់ចំនួន Columns ជានិច្ច។

```cpp
#include <iostream>
#include <string>

int main() {
    std::string cars[][3] = {
        {"Mustang", "Escape", "F-150"},
        {"Corvette", "Equinox", "Silverado"},
        {"Challenger", "Durango", "Ram 1500"}
    };

    int rows = sizeof(cars) / sizeof(cars[0]);
    int cols = sizeof(cars[0]) / sizeof(cars[0][0]);

    for (int i = 0; i < rows; i++) {
        for (int j = 0; j < cols; j++) {
            std::cout << cars[i][j] << "  ";
        }
        std::cout << '\n';
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Mustang  Escape  F-150  
Corvette  Equinox  Silverado  
Challenger  Durango  Ram 1500
```

### លំហាត់ទី ៤២ — កម្មវិធីសំណួរចម្លើយ C++ (Quiz Game)

ប្រើ 1D Array សម្រាប់សំណួរ និង 2D Array សម្រាប់ជម្រើស A–D រួចគិតពិន្ទុភាគរយសរុប។

```cpp
#include <iostream>
#include <string>
#include <cctype>

int main() {
    std::string questions[] = {
        "1. What year was C++ created?",
        "2. Who invented C++?"
    };
    std::string options[][4] = {
        {"A. 1969", "B. 1975", "C. 1985", "D. 1989"},
        {"A. Guido van Rossum", "B. Bjarne Stroustrup", "C. John Carmack", "D. Mark Zuckerberg"}
    };
    char answerKey[] = {'C', 'B'};
    int size = sizeof(questions) / sizeof(questions[0]);
    int score = 0;
    char guess;

    for (int i = 0; i < size; i++) {
        std::cout << questions[i] << '\n';
        for (int j = 0; j < 4; j++) std::cout << options[i][j] << "  ";
        std::cout << "\nAnswer: ";
        std::cin >> guess;
        guess = static_cast<char>(std::toupper(guess));
        if (guess == answerKey[i]) {
            std::cout << "CORRECT!\n";
            score++;
        } else {
            std::cout << "WRONG! Answer: " << answerKey[i] << '\n';
        }
    }
    std::cout << "SCORE: " << (score / static_cast<double>(size)) * 100 << "%\n";
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
1. What year was C++ created?
A. 1969  B. 1975  C. 1985  D. 1989  
Answer: CORRECT!
2. Who invented C++?
A. Guido van Rossum  B. Bjarne Stroustrup  C. John Carmack  D. Mark Zuckerberg  
Answer: CORRECT!
SCORE: 100%
```

---

## ផ្នែកទី ៥៖ Memory, References & Pointers

### មេរៀនទី ៤៣ — អាសយដ្ឋានក្នុង Memory (& Address-of Operator)

**Memory Address** គឺជាទីតាំងក្នុង RAM ដែលអថេររស់នៅ។ ប្រើសញ្ញា `&variable` ដើម្បីមើលអាសយដ្ឋាន Hexadecimal របស់វា!

```cpp
#include <iostream>
#include <string>

int main() {
    std::string name = "Sopheaktra";
    int age = 21;
    bool student = true;

    std::cout << "Address of name: " << &name << '\n';
    std::cout << "Address of age: " << &age << '\n';
    std::cout << "Address of student: " << &student << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Address of name: 0x7ffcec78bfa0
Address of age: 0x7ffcec78bf9c
Address of student: 0x7ffcec78bf9b
```

### មេរៀនទី ៤៤ — Pass by Value ទល់នឹង Pass by Reference (&)

- **Pass by Value:** បញ្ជូន **ច្បាប់ចម្លង (Copy)** — កែក្នុង Function មិនប៉ះពាល់អថេរដើមទេ។
- **Pass by Reference (`std::string& x`):** បញ្ជូន **អាសយដ្ឋានដើមផ្ទាល់** — កែក្នុង Function ប្តូរអថេរដើមភ្លាម (ដូចឧទាហរណ៍ប្តូរទឹកក្នុងកែវ Swap)។

```cpp
#include <iostream>
#include <string>

void swapValues(std::string& x, std::string& y) {
    std::string temp = x;
    x = y;
    y = temp;
}

int main() {
    std::string x = "Kool-Aid";
    std::string y = "Water";

    swapValues(x, y);
    std::cout << "X: " << x << '\n';
    std::cout << "Y: " << y << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
X: Water
Y: Kool-Aid
```

### មេរៀនទី ៤៥ — ប៉ារ៉ាម៉ែត្រ const (Const Reference Parameters)

ការផ្សំ `const std::string& name` មានប្រយោជន៍ ២៖ **លឿន** (មិនបាច់ Copy String ធំៗ) និង **សុវត្ថិភាព** (ការពារកុំឱ្យ Function កែតម្លៃដើមដោយអចេតនា)។

```cpp
#include <iostream>
#include <string>

void printInfo(const std::string& name, const int age) {
    // name = "Hacker"; <-- Error! ព្រោះមាន const
    std::cout << "Name: " << name << ", Age: " << age << '\n';
}

int main() {
    std::string name = "Sopheaktra";
    int age = 22;
    printInfo(name, age);
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Name: Sopheaktra, Age: 22
```

### លំហាត់ទី ៤៦ — ផ្ទៀងផ្ទាត់លេខកាតធនាគារ (Luhn Algorithm)

អនុវត្ត **Luhn Algorithm** ដើម្បីត្រួតពិនិត្យលេខ Credit Card ថាសុពលភាព (`sum % 10 == 0`) ឬអត់។

```cpp
#include <iostream>
#include <string>

int getDigit(const int number) {
    return number % 10 + (number / 10 % 10);
}
int sumOddDigits(const std::string& cardNumber) {
    int sum = 0;
    for (int i = static_cast<int>(cardNumber.size()) - 1; i >= 0; i -= 2) {
        sum += cardNumber[i] - '0';
    }
    return sum;
}
int sumEvenDigits(const std::string& cardNumber) {
    int sum = 0;
    for (int i = static_cast<int>(cardNumber.size()) - 2; i >= 0; i -= 2) {
        sum += getDigit((cardNumber[i] - '0') * 2);
    }
    return sum;
}

int main() {
    std::string cardNumber = "4532015112830366";
    int result = sumEvenDigits(cardNumber) + sumOddDigits(cardNumber);

    std::cout << cardNumber << " -> " << (result % 10 == 0 ? "VALID card!" : "INVALID card!") << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
4532015112830366 -> VALID card!
```

### មេរៀនទី ៤៧ — ស្វែងយល់អំពី Pointers (* និង &)

**Pointer** គឺជាអថេរពិសេសដែល **ផ្ទុកអាសយដ្ឋាន Memory របស់អថេរមួយទៀត**!
- `&` (**Address-of operator**): ទាញយកអាសយដ្ឋាន។
- `*` (**Dereference operator**): បើកមើលតម្លៃនៅអាសយដ្ឋាននោះ!

```cpp
#include <iostream>
#include <string>

int main() {
    std::string name = "Sopheaktra";
    int age = 21;
    std::string freePizzas[3] = {"pizza1", "pizza2", "pizza3"};

    std::string* pName = &name;
    int* pAge = &age;
    std::string* pFreePizzas = freePizzas; // Array ខ្លួនឯងជាអាសយដ្ឋានស្រាប់

    std::cout << "pName address: " << pName << " -> value: " << *pName << '\n';
    std::cout << "pAge address: " << pAge << " -> value: " << *pAge << '\n';
    std::cout << "First pizza via pointer: " << *pFreePizzas << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
pName address: 0x7ffd3e296590 -> value: Sopheaktra
pAge address: 0x7ffd3e29658c -> value: 21
First pizza via pointer: pizza1
```

### មេរៀនទី ៤៨ — Null Pointer (nullptr) ការពារ Crash

Pointer ដែលមិនទាន់ចង្អុលទៅអាសយដ្ឋានណាមួយត្រូវកំណត់ជា `nullptr` ជានិច្ច! មុននឹងប្រើ `*pointer` ត្រូវឆែក `if (pointer == nullptr)` សិន ដើម្បីការពារកម្មវិធី Crash (Segmentation Fault)។

```cpp
#include <iostream>

int main() {
    int* pointer = nullptr;
    int x = 123;
    pointer = &x;

    if (pointer == nullptr) {
        std::cout << "Address was NOT assigned!\n";
    } else {
        std::cout << "Address assigned -> *pointer = " << *pointer << '\n';
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Address assigned -> *pointer = 123
```

### លំហាត់ទី ៤៩ — ហ្គេម XO (Tic Tac Toe ប្រើ Pointer + Array)

បញ្ចូលក្តារ 9 ក្រឡាជា Array រួចបញ្ជូន `char* spaces` ចូលទៅក្នុង Functions ដើម្បីគូរក្តារ ដាក់កូន និងរកអ្នកឈ្នះ។

```cpp
#include <iostream>

void drawBoard(const char* spaces) {
    std::cout << " " << spaces[0] << " | " << spaces[1] << " | " << spaces[2] << "\n";
    std::cout << "---|---|---\n";
    std::cout << " " << spaces[3] << " | " << spaces[4] << " | " << spaces[5] << "\n";
    std::cout << "---|---|---\n";
    std::cout << " " << spaces[6] << " | " << spaces[7] << " | " << spaces[8] << "\n";
}

bool checkWin(const char* s, char player) {
    const int wins[8][3] = {{0,1,2},{3,4,5},{6,7,8},{0,3,6},{1,4,7},{2,5,8},{0,4,8},{2,4,6}};
    for (auto& w : wins) {
        if (s[w[0]] == player && s[w[1]] == player && s[w[2]] == player) return true;
    }
    return false;
}

int main() {
    char spaces[9] = {'X', 'O', 'X', ' ', 'X', 'O', ' ', ' ', 'X'};
    drawBoard(spaces);
    std::cout << (checkWin(spaces, 'X') ? "Player X WINS!\n" : "No winner yet\n");
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
 X | O | X
---|---|---
   | X | O
---|---|---
   |   | X
Player X WINS!
```

### មេរៀនទី ៥០ — ការគ្រប់គ្រង Heap Memory (new & delete)

ប្រើ `new` ដើម្បីកក់ Memory លើ **Heap** ពេលកំពុងរត់កម្មវិធី (Runtime) និង **ដាច់ខាតត្រូវហៅ `delete` ឬ `delete[]`** ពេលលែងប្រើ ដើម្បីការពារ Memory Leak!

```cpp
#include <iostream>

int main() {
    int* pNum = new int(21);
    std::cout << "Heap value: " << *pNum << " at " << pNum << '\n';
    delete pNum; // សម្អាត Memory វិញ

    int size = 3;
    char* pGrades = new char[size]{'A', 'B', 'A'};
    for (int i = 0; i < size; i++) {
        std::cout << pGrades[i] << ' ';
    }
    std::cout << '\n';
    delete[] pGrades; // ប្រើ delete[] សម្រាប់ Array!
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Heap value: 21 at 0xb97d2b0
A B A
```

---

## ផ្នែកទី ៦៖ Templates, Structs, Enums & OOP

### មេរៀនទី ៥១ — អនុគមន៍ហៅខ្លួនឯង (Recursion & Factorial)

**Recursion** គឺពេល Function ហៅខ្លួនឯងឡើងវិញរហូតដល់ចំណុចបញ្ឈប់ (**Base Case**) ដើម្បីកុំឱ្យក្លាយជា Infinite Loop។

```cpp
#include <iostream>

int factorial(int num) {
    if (num <= 1) return 1; // Base case
    return num * factorial(num - 1);
}

int main() {
    std::cout << "5! = " << factorial(5) << '\n';
    std::cout << "10! = " << factorial(10) << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
5! = 120
10! = 3628800
```

### មេរៀនទី ៥២ — អនុគមន៍គំរូ (Function Templates)

**Function Template** អនុញ្ញាតឱ្យសរសេរ Function តែ ១ ប៉ុន្តែទទួលបានគ្រប់ប្រភេទទិន្នន័យ (`int`, `double`, `char`) ដោយស្វ័យប្រវត្តិ!

```cpp
#include <iostream>

template <typename T, typename U>
auto maxVal(T x, U y) {
    return (x > y) ? x : y;
}

int main() {
    std::cout << "max(1, 2): " << maxVal(1, 2) << '\n';
    std::cout << "max(1.5, 2.8): " << maxVal(1.5, 2.8) << '\n';
    std::cout << "max('1', '9'): " << maxVal('1', '9') << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
max(1, 2): 2
max(1.5, 2.8): 2.8
max('1', '9'): 9
```

### មេរៀនទី ៥៣ — រចនាសម្ព័ន្ធ Struct (Structs)

`struct` ប្រមូលផ្តុំអថេរច្រើនប្រភេទខុសគ្នា (ដូចជា `name`, `gpa`, `enrolled`) ចូលទៅក្នុងឈ្មោះតែមួយ។

```cpp
#include <iostream>
#include <string>

struct Student {
    std::string name;
    double gpa;
    bool enrolled = true; // Default value
};

int main() {
    Student s1{"Spongebob", 3.2, true};
    Student s2{"Patrick", 2.1, false};

    std::cout << s1.name << " | GPA: " << s1.gpa << " | Enrolled: " << s1.enrolled << '\n';
    std::cout << s2.name << " | GPA: " << s2.gpa << " | Enrolled: " << s2.enrolled << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Spongebob | GPA: 3.2 | Enrolled: 1
Patrick | GPA: 2.1 | Enrolled: 0
```

### មេរៀនទី ៥៤ — បញ្ជូន Struct ចូល Function (By Value vs Reference)

បើចង់ **អាន** ប្រើ `const Car& car` ដើម្បីកុំឱ្យ Copy។ បើចង់ **កែទិន្នន័យ Struct ដើម** ត្រូវបញ្ជូនជា Reference `Car& car`!

```cpp
#include <iostream>
#include <string>

struct Car {
    std::string model;
    int year;
    std::string color;
};

void paintCar(Car& car, const std::string& newColor) {
    car.color = newColor;
}

void printCar(const Car& car) {
    std::cout << car.year << " " << car.model << " (" << car.color << ")\n";
}

int main() {
    Car car1{"Mustang", 2023, "Red"};
    paintCar(car1, "Gold");
    printCar(car1);
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
2023 Mustang (Gold)
```

### មេរៀនទី ៥៥ — បញ្ជីតម្លៃថេរ Enum (Enums)

`enum` ភ្ជាប់ឈ្មោះងាយអានទៅនឹងតម្លៃលេខគត់ (ឧ. `sunday = 0`, `monday = 1`) ដើម្បីប្រើជាមួយ `switch` បានយ៉ាងស្អាត។

```cpp
#include <iostream>

enum Day { sunday = 0, monday = 1, tuesday = 2, friday = 5 };

int main() {
    Day today = friday;
    switch (today) {
        case sunday: std::cout << "It is Sunday!\n"; break;
        case monday: std::cout << "It is Monday!\n"; break;
        case friday: std::cout << "It is Friday! Almost weekend!\n"; break;
        default: std::cout << "Another day\n";
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
It is Friday! Almost weekend!
```

### មេរៀនទី ៥៦ — កម្មវិធីតម្រង់ទិស Object (Classes & Objects)

**Class** គឺជាប្លង់គំរូ (Blueprint) ដែលមានទាំង **Attributes (លក្ខណៈសម្បត្តិ)** និង **Methods (សកម្មភាព)**។ ចំណែក **Object** គឺជាតួអង្គពិតដែលបង្កើតចេញពី Class នោះ។

```cpp
#include <iostream>
#include <string>

class Human {
public:
    std::string name;
    std::string occupation;
    int age = 0;

    void work() {
        std::cout << name << " is coding as a " << occupation << "!\n";
    }
};

int main() {
    Human h1;
    h1.name = "Sopheaktra";
    h1.occupation = "Software Engineer";
    h1.age = 22;

    std::cout << h1.name << " (" << h1.age << ")\n";
    h1.work();
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Sopheaktra (22)
Sopheaktra is coding as a Software Engineer!
```

### មេរៀនទី ៥៧ — មេតូដចាប់ផ្តើម Constructor

**Constructor** មានឈ្មោះដូច Class ហើយត្រូវបានហៅ **ដោយស្វ័យប្រវត្តិ** ពេលបង្កើត Object ថ្មី ដើម្បីផ្តល់តម្លៃដំបូងឱ្យ Attributes ។

```cpp
#include <iostream>
#include <string>

class Student {
public:
    std::string name;
    int age;
    double gpa;

    Student(std::string name, int age, double gpa)
        : name(std::move(name)), age(age), gpa(gpa) {}
};

int main() {
    Student s1("Spongebob", 25, 3.2);
    Student s2("Sandy", 21, 4.0);

    std::cout << s1.name << " (GPA " << s1.gpa << ")\n";
    std::cout << s2.name << " (GPA " << s2.gpa << ")\n";
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Spongebob (GPA 3.2)
Sandy (GPA 4)
```

### មេរៀនទី ៥៨ — Constructor ច្រើនទម្រង់ (Constructor Overloading)

Class មួយអាចមាន Constructor ច្រើនទម្រង់ (ឧ. ១ មិនបាច់បញ្ជូនអ្វី ឬបញ្ជូន Topping 1, ឬ Topping 2) ដូច Overload Function ដែរ។

```cpp
#include <iostream>
#include <string>

class Pizza {
public:
    std::string topping1;
    std::string topping2;

    Pizza() = default;
    Pizza(std::string t1) : topping1(std::move(t1)) {}
    Pizza(std::string t1, std::string t2) : topping1(std::move(t1)), topping2(std::move(t2)) {}
};

int main() {
    Pizza p1("Pepperoni");
    Pizza p2("Mushrooms", "Peppers");
    std::cout << "P1: " << p1.topping1 << '\n';
    std::cout << "P2: " << p2.topping1 << " + " << p2.topping2 << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
P1: Pepperoni
P2: Mushrooms + Peppers
```

### មេរៀនទី ៥៩ — ការពារទិន្នន័យដោយ Getters & Setters (Encapsulation)

លាក់ទិន្នន័យសំខាន់ក្នុង `private:` កុំឱ្យអ្នកខាងក្រៅកែខុសក្បួន រួចប្រើ `getTemperature()` (អាន) និង `setTemperature()` (ត្រួតពិនិត្យលក្ខខណ្ឌមុនកែ)។

```cpp
#include <iostream>

class Stove {
private:
    int temperature = 0;

public:
    int getTemperature() const { return temperature; }
    void setTemperature(int temp) {
        if (temp < 0) temperature = 0;
        else if (temp > 10) temperature = 10;
        else temperature = temp;
    }
};

int main() {
    Stove stove;
    stove.setTemperature(99); // ត្រូវបានការពារត្រឹម 10!
    std::cout << "Stove temp setting: " << stove.getTemperature() << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Stove temp setting: 10
```

### មេរៀនទី ៦០ — ការស្នងមរតក Class (Inheritance)

**Inheritance** អនុញ្ញាតឱ្យ Child Class (`Dog`, `Cat`) ស្នងយក Attributes និង Methods ទាំងអស់ពី Parent Class (`Animal`) ដោយមិនបាច់សរសេរឡើងវិញ។

```cpp
#include <iostream>

class Animal {
public:
    bool alive = true;
    void eat() const { std::cout << "This animal is eating\n"; }
};

class Dog : public Animal {
public:
    void bark() const { std::cout << "The dog goes woof!\n"; }
};

int main() {
    Dog dog;
    std::cout << "Alive: " << dog.alive << '\n';
    dog.eat();
    dog.bark();
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Alive: 1
This animal is eating
The dog goes woof!
```

---

## ផ្នែកទី ៧៖ Modern C++17/20 & STL (Advanced)

### មេរៀនទី ៦១ — បញ្ជីបត់បែនទំហំ (std::vector)

នៅក្នុង Modern C++ គេប្រើ `std::vector<T>` ជំនួស Array ធម្មតា ព្រោះវាបន្ថែមធាតុ `.push_back()` និងពង្រីកទំហំ Memory ដោយស្វ័យប្រវត្តិ (ដូច `List<T>` ក្នុង C# ឬ Array ក្នុង JS)។

```cpp
#include <iostream>
#include <vector>
#include <string>

int main() {
    std::vector<std::string> menu = {"Espresso", "Latte"};
    menu.push_back("Oreo Frappe");

    std::cout << "Menu size: " << menu.size() << '\n';
    for (const auto& item : menu) {
        std::cout << "- " << item << '\n';
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Menu size: 3
- Espresso
- Latte
- Oreo Frappe
```

### មេរៀនទី ៦២ — តារាង Hash Table ល្បឿនលឿន (std::unordered_map)

`std::unordered_map<Key, Value>` ស្វែងរកតម្លៃតាម Key ក្នុងល្បឿន `O(1)` ដូច `Map` ក្នុង JS ឬ `Dictionary` ក្នុង C# ។

```cpp
#include <iostream>
#include <unordered_map>
#include <string>

int main() {
    std::unordered_map<std::string, double> prices = {
        {"Coffee", 2.50},
        {"Matcha", 3.80}
    };
    prices["Oreo Frappe"] = 4.20;

    for (const auto& [name, price] : prices) {
        std::cout << name << ": $" << price << '\n';
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Oreo Frappe: $4.2
Matcha: $3.8
Coffee: $2.5
```

### មេរៀនទី ៦៣ — Pointer ឆ្លាតវៃសម្អាតដោយស្វ័យប្រវត្តិ (std::unique_ptr)

ជំនួសឱ្យការប្រើ `new` និង `delete` ដោយដៃ Modern C++ ប្រើ `std::make_unique<T>(...)` — ពេលផុត Scope វាសម្អាត Memory ដោយស្វ័យប្រវត្តិ (RAII) គ្មានថ្ងៃភ្លេច Leak Memory!

```cpp
#include <iostream>
#include <memory>
#include <string>

struct Product {
    std::string name;
    double price;
    ~Product() { std::cout << "Auto destroyed: " << name << '\n'; }
};

int main() {
    auto item = std::make_unique<Product>(Product{"Oreo Frappe", 4.20});
    std::cout << "Product: " << item->name << " ($" << item->price << ")\n";
    return 0; // item ត្រូវលុបដោយស្វ័យប្រវត្តិត្រង់នេះ
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Auto destroyed: Oreo Frappe
Product: Oreo Frappe ($4.2)
Auto destroyed: Oreo Frappe
```

### មេរៀនទី ៦៤ — Lambda Functions & ការតម្រៀបទំនើប (<algorithm>)

**Lambda `[](params){ ... }`** គឺជាអនុគមន៍ខ្លីៗគ្មានឈ្មោះ សម្រាប់បញ្ជូនចូល `std::sort`, `std::count_if` ដូច Arrow Function ក្នុង JavaScript ។

```cpp
#include <iostream>
#include <vector>
#include <algorithm>

int main() {
    std::vector<int> scores = {72, 95, 64, 88, 91};

    // តម្រៀបពីធំទៅតូចដោយ Lambda
    std::sort(scores.begin(), scores.end(), [](int a, int b) { return a > b; });

    int high = std::count_if(scores.begin(), scores.end(), [](int s) { return s >= 90; });
    for (int s : scores) std::cout << s << " ";
    std::cout << "\nScores >= 90: " << high << '\n';
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
95 91 88 72 64 
Scores >= 90: 2
```

### មេរៀនទី ៦៥ — Polymorphism & virtual / override

ប្រើ `virtual` លើ Parent Class និង `override` លើ Child Class ដើម្បីឱ្យ Pointer/Reference ប្រភេទ Base (`Shape*`) ហៅ Method របស់ Subclass (`Circle`, `Square`) បានត្រឹមត្រូវនៅ Runtime!

```cpp
#include <iostream>
#include <memory>
#include <vector>

class Shape {
public:
    virtual double area() const = 0; // Pure virtual
    virtual ~Shape() = default;
};

class Circle : public Shape {
    double r;
public:
    explicit Circle(double r) : r(r) {}
    double area() const override { return 3.14159 * r * r; }
};

class Square : public Shape {
    double s;
public:
    explicit Square(double s) : s(s) {}
    double area() const override { return s * s; }
};

int main() {
    std::vector<std::unique_ptr<Shape>> shapes;
    shapes.push_back(std::make_unique<Circle>(5));
    shapes.push_back(std::make_unique<Square>(4));

    for (const auto& sh : shapes) {
        std::cout << "Area = " << sh->area() << '\n';
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Area = 78.5397
Area = 16
```

### Capstone #66 — ប្រព័ន្ធគិតលុយ POS ក្នុង Modern C++20 (STL + std::optional + Exceptions)

គម្រោងបញ្ចប់វគ្គ៖ ផ្សំ `struct`, `std::vector`, `std::optional`, `try/catch` Exception Handling និងការបញ្ចុះតម្លៃគិតវិក្កយបត្រ POS ខ្នាតតូចជា C++20!

```cpp
#include <iostream>
#include <vector>
#include <optional>
#include <stdexcept>
#include <iomanip>
#include <string>

struct Product {
    int id;
    std::string name;
    double price;
    double discountPct;
};

std::optional<Product> findProduct(const std::vector<Product>& db, int id) {
    for (const auto& p : db) {
        if (p.id == id) return p;
    }
    return std::nullopt;
}

int main() {
    std::vector<Product> catalog = {
        {56, "Oreo Frappe", 4.20, 10.0},
        {57, "Iced Latte", 3.50, 0.0}
    };

    try {
        int qty = 2;
        if (qty <= 0) throw std::invalid_argument("Quantity must be > 0");
        auto found = findProduct(catalog, 56);
        if (found) {
            double net = found->price * (1.0 - found->discountPct / 100.0);
            double total = net * qty;
            std::cout << "Item: " << found->name << " x" << qty << "\n";
            std::cout << "Total after " << found->discountPct << "% off: $"
                      << std::fixed << std::setprecision(2) << total << '\n';
        }
    } catch (const std::exception& ex) {
        std::cout << "Error: " << ex.what() << '\n';
    }
    return 0;
}
```

**លទ្ធផល Output (GCC 14.2 C++20):**
```text
Item: Oreo Frappe x2
Total after 10% off: $7.56
```
