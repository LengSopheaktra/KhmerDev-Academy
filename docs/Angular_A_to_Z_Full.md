# មេរៀន Angular + TypeScript Full Course A–Z ជាភាសាខ្មែរងាយយល់ (៧៣ មេរៀនពេញ)
> បកប្រែ និងពន្យល់លម្អិតពីវីដេអូ **freeCodeCamp — Angular for Beginners Course (17.5 Hours)** (`https://www.youtube.com/watch?v=3qBXWUpoPHo`) + **Modern Angular 17–19 Signals & POS Capstone**

---

## ផ្នែកទី ១៖ ស្គាល់ Angular, SPA & មូលដ្ឋានគ្រឹះ TypeScript (#1–#6)

### មេរៀនទី ១ — ស្គាល់ Angular Framework និងស្ថាបត្យកម្ម Component (Introduction to Angular)

**Angular** គឺជា Front-End Web Framework ខ្នាតធំផ្លូវការរបស់ក្រុមហ៊ុន **Google** សម្រាប់បង្កើតកម្មវិធីវេបសាយទំនើប (**SPA — Single Page Application**) ដូចជាប្រព័ន្ធ POS, ធនាគារ, និងប្រព័ន្ធគ្រប់គ្រងក្រុមហ៊ុន។

**ហេតុអ្វីក្រុមហ៊ុនធំៗ និងសាលាបង្រៀន Angular?**
- មានរចនាសម្ព័ន្ធស្តង់ដារច្បាស់លាស់គ្រប់យ៉ាងមកជាមួយស្រាប់ (**Routing, HttpClient API, Forms, Dependency Injection, Testing**) មិនបាច់ដើររើសបណ្ណាល័យតូចៗដាក់បញ្ចូលគ្នាដោយខ្លួនឯងទេ។
- បំបែកអេក្រង់វេបសាយជាដុំតូចៗហៅថា **Components** (ឧ. `NavbarComponent`, `CategoryComponent`, `PosComponent`) ដែលផ្នែកនីមួយៗមាន ៣ ឯកសារគូគ្នា៖ `.html` (រូបរាង), `.css` (ពណ៌ស្ទីល), និង `.ts` (ខួរក្បាល TypeScript)។

```mermaid
flowchart LR
  A["AppComponent (មេ)"] --> B["PosComponent (អេក្រង់លក់)"]
  A --> C["CategoryService (ទាញ API)"]
  B --> C
```

```typescript
// គំរូខួរក្បាល Component ក្នុង Angular (TypeScript Class)
class AppComponent {
  appName: string = "ប្រព័ន្ធគ្រប់គ្រងសណ្ឋាគារ & POS (Angular)";
  version: number = 19;

  welcome(): string {
    return `ស្វាគមន៍មកកាន់ ${this.appName} (v${this.version})!`;
  }
}

const app = new AppComponent();
console.log(app.welcome());
```

**លទ្ធផល Output (TypeScript):**
```text
ស្វាគមន៍មកកាន់ ប្រព័ន្ធគ្រប់គ្រងសណ្ឋាគារ & POS (Angular) (v19)!
```

### មេរៀនទី ២ — ហេតុអ្វី Angular ប្រើភាសា TypeScript ជំនួស JavaScript ធម្មតា? (Intro to TypeScript)

**TypeScript (`TS`)** គឺជាភាសាបង្កើតដោយ Microsoft ដែលស្រោបពីលើ JavaScript (**Superset of JS**) ដោយបន្ថែម **Static Types (`: string`, `: number`, `interface`)**៖
- ក្នុង **JS ធម្មតា៖** បើអ្នកច្រឡំដាក់អក្សរ `"ភីហ្សា"` ចូលក្នុងអថេរតម្លៃលុយ `price` កូដនៅតែ Run រហូតដល់គាំងលើអេក្រង់អតិថិជន!
- ក្នុង **TypeScript៖** VS Code នឹងគូសបន្ទាត់ក្រហមប្រាប់កំហុស **មុនពេល Run (Compile-time Type Safety)** ហើយពេល Build ទើបបម្លែង (Transpile) ទៅជា JS ធម្មតាឱ្យ Browser ដំណើរការ។

```typescript
// TypeScript ជួយការពារប្រភេទទិន្នន័យឱ្យច្បាស់លាស់
let productName: string = "Oreo Frappe";
let unitPrice: number = 4.20;
let inStock: boolean = true;

function calcTotal(price: number, qty: number): number {
  return price * qty;
}

console.log(`ទំនិញ: ${productName} | មានក្នុងស្តុក: ${inStock}`);
console.log(`ទិញ 3 កែវ សរុប: $${calcTotal(unitPrice, 3).toFixed(2)}`);
```

**លទ្ធផល Output (TypeScript):**
```text
ទំនិញ: Oreo Frappe | មានក្នុងស្តុក: true
ទិញ 3 កែវ សរុប: $12.60
```

### មេរៀនទី ៣ — គោលការណ៍ SPA (Single Page Application) និងការរៀបចំម៉ាស៊ីន (Local Setup)

**SPA (Single Page Application)** គឺជាវេបសាយដែលផ្ទុកតែទំព័រ `index.html` **តែ ១ គត់**! ពេលអ្នកចុចប្តូរទំព័រពី `/home` ទៅ `/pos` ឬ `/category` Browser **មិនវិល Refresh ទំព័រសឡើងវិញទេ** គឺ Angular គ្រាន់តែផ្លាស់ប្តូរ Component ភ្លាមៗលឿនដូចកម្មវិធីទូរស័ព្ទ។

**ឧបករណ៍ត្រូវដំឡើងលើម៉ាស៊ីន៖**
1. **Node.js (LTS)** និង `npm` (`node -v`, `npm -v`)
2. **Angular CLI** ៖ វាយក្នុង Terminal `npm install -g @angular/cli`
3. ឆែកកំណែ Angular ៖ `ng version`

```typescript
// ត្រាប់តាមរបៀបដែល SPA ប្តូរទំព័រភ្លាមៗដោយមិន Refresh index.html
const routes: Record<string, string> = {
  "/home": "<app-home>ទំព័រដើម</app-home>",
  "/pos": "<app-pos>អេក្រង់លក់ទំនិញ POS</app-pos>",
  "/category": "<app-category>គ្រប់គ្រងប្រភេទទំនិញ</app-category>"
};

function navigateSPA(path: string): void {
  console.log(`ប្តូរ URL ទៅ '${path}' -> បង្ហាញ: ${routes[path]}`);
}

navigateSPA("/home");
navigateSPA("/pos");
```

**លទ្ធផល Output (TypeScript):**
```text
ប្តូរ URL ទៅ '/home' -> បង្ហាញ: <app-home>ទំព័រដើម</app-home>
ប្តូរ URL ទៅ '/pos' -> បង្ហាញ: <app-pos>អេក្រង់លក់ទំនិញ POS</app-pos>
```

### មេរៀនទី ៤ — ប្រភេទទិន្នន័យ និងទម្រង់ Functions ទាំងអស់ក្នុង TypeScript (Data Types & Functions)

ប្រភេទទិន្នន័យសំខាន់ៗក្នុង TypeScript ដែលប្រើប្រចាំថ្ងៃក្នុង Angular៖
- `string`, `number`, `boolean`
- **Array៖** `string[]` ឬ `Array<number>`
- **Tuple & Enum៖** `enum Role { Admin, Cashier }`
- **`any` (មិនគួរប្រើច្រើនទេ!)** ៖ បិទការឆែក Type (ដូច `lsCategory: any;` ក្នុង `pos.ts` របស់អ្នក — ប្រើបានពេលតេស្ត API ដំបូង តែគួរប្តូរទៅ `Category[]` ពេលដឹងទម្រង់ JSON ច្បាស់)។
- **Functions៖** Optional Parameter `(a: number, b?: number)`, Default `(tax = 0.05)`, និង Rest `(...nums: number[])`។

```typescript
let empList: string[] = ["Pheaktra", "Kosal", "Dara"];
let numList: Array<number> = [10, 25, 40, 5];

// ច្រោះ និងបូកលេខដោយ Type-safe Arrow Functions
let highNums = numList.filter((n: number) => n > 15);
let sum = numList.reduce((acc: number, cur: number) => acc + cur, 0);

// Optional Parameter (c?: number)
function addNumbers(a: number, b: number, c?: number): number {
  return c ? a + b + c : a + b;
}

console.log("បុគ្គលិក:", empList.join(", "));
console.log("លេខ > 15:", highNums, "| ផលបូក:", sum);
console.log("បូក 2 តួ:", addNumbers(5, 10), "| បូក 3 តួ:", addNumbers(5, 10, 20));
```

**លទ្ធផល Output (TypeScript):**
```text
បុគ្គលិក: Pheaktra, Kosal, Dara
លេខ > 15: [25,40] | ផលបូក: 80
បូក 2 តួ: 15 | បូក 3 តួ: 35
```

### មេរៀនទី ៥ — Classes, Private (#), Getters/Setters និង Interfaces ក្នុង TypeScript

ក្នុង Angular៖
- **`interface`** ប្រើសម្រាប់កំណត់ទម្រង់ទិន្នន័យ JSON ដែលទទួលពី API (ឧ. `interface Product`, `interface User`, `interface Login`) — វាជួយឱ្យ VS Code លោត Auto-Complete ឈ្មោះ Field មិនឱ្យវាយខុស!
- **`class`** ប្រើសម្រាប់បង្កើត **Components** និង **Services**។

```typescript
interface User {
  id: number;
  name: string;
  email: string;
  age?: number; // ? មានន័យថាមានក៏បាន អត់ក៏បាន (Optional)
}

interface Login {
  login(): User;
}

class Employee implements Login {
  id: number;
  name: string;

  constructor(id: number, name: string) {
    this.id = id;
    this.name = name;
  }

  login(): User {
    return { id: this.id, name: this.name, email: "pheaktra@vycafe.com" };
  }
}

const emp = new Employee(101, "Leng Sopheaktra");
console.log("លទ្ធផល Login តាម Interface User:", emp.login());
```

**លទ្ធផល Output (TypeScript):**
```text
លទ្ធផល Login តាម Interface User: {"id":101,"name":"Leng Sopheaktra","email":"pheaktra@vycafe.com"}
```

### មេរៀនទី ៦ — Decorators (@Component, @Injectable) និងការកំណត់ tsconfig.json

**Decorator (`@...`)** គឺជាស្លាកសម្គាល់ពិសេសនៅពីលើ Class ឬអថេរ ដើម្បីប្រាប់ Angular ថា Class នោះដើរតួជាអ្វី!

> [!WARNING] ចាំកំហុសក្នុងរូបភាព VS Code របស់អ្នកមុននេះទេ?
> មុននេះក្នុង `category-service.ts` មានសរសេរ `@Service()` ហើយ VS Code លោត Error! ព្រោះក្នុង Angular **គ្មាន `@Service()` ទេ** — សម្រាប់ Service គេប្រើ **`@Injectable({ providedIn: 'root' })`** ជានិច្ច!

| Decorator សំខាន់ក្នុង Angular | ប្រើសម្រាប់អ្វី? |
| :--- | :--- |
| `@Component({ selector, templateUrl, ... })` | កំណត់ថា Class នេះជា **ផ្ទាំងអេក្រង់ UI Component** |
| `@Injectable({ providedIn: 'root' })` | កំណត់ថា Class នេះជា **Service** (សម្រាប់ហៅ API / ចែកទិន្នន័យ) |
| `@Input()` / `@Output()` | បញ្ជូនទិន្នន័យរវាង Component មេ និង Component កូន |

```typescript
// ដំណើរការពិតពីក្រោយ Decorator @Component(...) ក្នុង TypeScript
function ComponentMeta(config: { selector: string; template: string }) {
  return function (target: any) {
    target.selector = config.selector;
    target.template = config.template;
  };
}

@ComponentMeta({
  selector: "app-hotel",
  template: "<h1>សូមស្វាគមន៍មកកាន់ Hotel Inventory</h1>"
})
class HotelComponent {}

console.log("Selector របស់ Component:", (HotelComponent as any).selector);
console.log("HTML Template:", (HotelComponent as any).template);
```

**លទ្ធផល Output (TypeScript):**
```text
Selector របស់ Component: app-hotel
HTML Template: <h1>សូមស្វាគមន៍មកកាន់ Hotel Inventory</h1>
```

---

## ផ្នែកទី ២៖ Angular Basics, Data Binding, Directives & Pipes (#7–#10)

### មេរៀនទី ៧ — ការបង្កើត Project (ng new) និង Data Binding ទាំង ៣ ប្រភេទ

បង្កើត Project ថ្មីដោយ `ng new hotelinventoryapp` និងបង្កើត Component ដោយ `ng g c rooms` រួចដំណើរការដោយ `ng serve -o`។

**ក្បួនភ្ជាប់ទិន្នន័យរវាង `.ts` និង `.html` (Data Binding ទាំង ៣)៖**
1. **Interpolation `{{ hotelName }}`** ៖ បង្ហាញអក្សរ/លេខពី `.ts` មកលើ `.html`
2. **Property Binding `[hidden]="hideRooms"` ឬ `[src]="photoUrl"`** ៖ ភ្ជាប់អថេរទៅកាន់ Attribute របស់ HTML
3. **Event Binding `(click)="toggle()"`** ៖ ចាប់ព្រឹត្តិការណ៍ពេលចុចប៊ូតុងពី `.html` មកហៅ Method ក្នុង `.ts`!

```html
<!-- rooms.component.html -->
<h1>ស្វាគមន៍មកកាន់ {{ hotelName }}</h1>
<div [hidden]="hideRooms">ចំនួនបន្ទប់៖ {{ numberOfRooms }}</div>
<button (click)="toggle()">បិទ/បើក បន្ទប់</button>
```

```typescript
class RoomsComponent {
  hotelName: string = "Angkor Palace Hotel";
  numberOfRooms: number = 25;
  hideRooms: boolean = false;

  toggle(): void {
    this.hideRooms = !this.hideRooms;
    console.log(`ចុចប៊ូតុង (click)="toggle()" -> hideRooms = ${this.hideRooms}`);
  }
}

const comp = new RoomsComponent();
console.log(`Interpolation {{ hotelName }} => ${comp.hotelName}`);
comp.toggle();
comp.toggle();
```

**លទ្ធផល Output (TypeScript):**
```text
Interpolation {{ hotelName }} => Angkor Palace Hotel
ចុចប៊ូតុង (click)="toggle()" -> hideRooms = true
ចុចប៊ូតុង (click)="toggle()" -> hideRooms = false
```

### មេរៀនទី ៨ — Built-in Directives (*ngIf, *ngFor, *ngSwitch, ngClass, ngStyle)

**Directives** គឺជាបញ្ជាពិសេសដាក់ក្នុង HTML ដើម្បីបង្ហាញ លាក់ ឬរត់ Loop បង្កើតតារាង/Cards ដោយស្វ័យប្រវត្តិ៖
- **`*ngIf="rooms.availableRooms > 0"`** ៖ បើលក្ខខណ្ឌពិតទើបបង្ហាញ HTML នោះលើអេក្រង់!
- **`*ngFor="let room of roomList; let i = index"`** ៖ រត់ Loop បង្កើតជួរតារាង ឬ Product Cards គ្រប់ធាតុក្នុង Array!
- **`[ngClass]="even ? 'even-row' : 'odd-row'"`** និង **`[ngStyle]="{ color: room.price > 100 ? 'red' : 'green' }"`**។

```html
<!-- ឧទាហរណ៍ក្នុង pos.html ឬ rooms.html -->
<div *ngIf="roomList.length > 0">
  <div *ngFor="let r of roomList; let i = index">
    {{ i + 1 }}. {{ r.roomType }} - ${{ r.price }}
  </div>
</div>
```

```typescript
interface RoomList {
  roomNumber: number;
  roomType: string;
  price: number;
}

const roomList: RoomList[] = [
  { roomNumber: 101, roomType: "Deluxe Room", price: 65 },
  { roomNumber: 102, roomType: "Private Suite", price: 150 },
  { roomNumber: 103, roomType: "Family Suite", price: 120 }
];

// ត្រាប់តាម *ngIf និង *ngFor let r of roomList; let i = index
if (roomList.length > 0) {
  roomList.forEach((r, i) => {
    const badge = i % 2 === 0 ? "[ជួរគូ]" : "[ជួរសេស]";
    console.log(`${badge} #${r.roomNumber} ${r.roomType} -> $${r.price}`);
  });
}
```

**លទ្ធផល Output (TypeScript):**
```text
[ជួរគូ] #101 Deluxe Room -> $65
[ជួរសេស] #102 Private Suite -> $150
[ជួរគូ] #103 Family Suite -> $120
```

### មេរៀនទី ៩ — Built-in Pipes៖ បម្លែងទម្រង់ថ្ងៃខែ លុយ និងអក្សរក្នុង HTML (| date, | currency, | json)

**Pipe (`|`)** ប្រើក្នុង HTML `{{ value | pipeName }}` ដើម្បីរៀបទម្រង់ទិន្នន័យឱ្យស្អាតដោយមិនបាច់កែទិន្នន័យដើមក្នុង `.ts`៖

| Pipe ក្នុង HTML | ឧទាហរណ៍ការសរសេរ | លទ្ធផលបង្ហាញលើអេក្រង់ |
| :--- | :--- | :--- |
| `uppercase` / `lowercase` / `titlecase` | `{{ 'deluxe room' | titlecase }}` | `Deluxe Room` |
| `currency` | `{{ 4.2 | currency:'USD' }}` | `$4.20` |
| `date` | `{{ checkinTime | date:'dd/MMM/yyyy' }}` | `29/Dec/2026` |
| `number` / `percent` | `{{ 0.15 | percent }}` | `15%` |
| `slice` / `json` | `{{ product | json }}` | បង្ហាញ JSON សម្រាប់ Debug! |

```typescript
const room = {
  type: "deluxe ocean suite",
  price: 125.5,
  discount: 0.1,
  checkin: new Date("2026-12-29T14:00:00Z")
};

// ត្រាប់តាមលទ្ធផលរបស់ Angular Built-in Pipes
const titleCase = room.type.replace(/\b\w/g, (c) => c.toUpperCase());
const currencyUSD = `$${room.price.toFixed(2)}`;
const percentPipe = `${room.discount * 100}%`;

console.log("titlecase pipe :", titleCase);
console.log("currency pipe  :", currencyUSD);
console.log("percent pipe   :", percentPipe);
console.log("json pipe      :", JSON.stringify(room));
```

**លទ្ធផល Output (TypeScript):**
```text
titlecase pipe : Deluxe Ocean Suite
currency pipe  : $125.50
percent pipe   : 10%
json pipe      : {"type":"deluxe ocean suite","price":125.5,"discount":0.1,"checkin":"2026-12-29T14:00:00.000Z"}
```

### មេរៀនទី ១០ — ការបញ្ចូល Bootstrap CSS ឬ Tailwind ទៅក្នុង Angular (angular.json / styles.css)

ដើម្បីរចនាតារាង និងប៊ូតុងឱ្យស្អាតរហ័សដោយ **Bootstrap** ក្នុង Angular៖
1. ដំឡើងតាម Terminal៖ `npm install bootstrap`
2. បើកឯកសារ **`angular.json`** ស្វែងរកប្រអប់ `"styles": [ ... ]` រួចបន្ថែម៖
   `"node_modules/bootstrap/dist/css/bootstrap.min.css"` (ឬ `@import "bootstrap/dist/css/bootstrap.min.css";` ក្នុង `src/styles.css`)
3. បិទហើយបើក `ng serve` ម្តងទៀត រួចប្រើ Class ដូចជា `class="table table-striped"`, `class="btn btn-primary"` បានភ្លាម!

```typescript
const angularJsonStyles = [
  "node_modules/bootstrap/dist/css/bootstrap.min.css",
  "src/styles.css"
];

console.log("បានភ្ជាប់ Global Styles ក្នុង angular.json:", angularJsonStyles);
```

**លទ្ធផល Output (TypeScript):**
```text
បានភ្ជាប់ Global Styles ក្នុង angular.json: ["node_modules/bootstrap/dist/css/bootstrap.min.css","src/styles.css"]
```

---

## ផ្នែកទី ៣៖ Lifecycle Hooks & ទំនាក់ទំនងរវាង Components (#11–#15)

### មេរៀនទី ១១ — ngOnInit និងការបោះទិន្នន័យរវាង មេ ↔ កូន ដោយ @Input() និង @Output()

មេរៀនសំខាន់បំផុតមួយក្នុង Angular៖
1. **`ngOnInit(): void`** ៖ ដំណើរការស្វ័យប្រវត្តិពេល Component ចាប់ផ្តើមបង្ហាញ — **កន្លែងស្តង់ដារសម្រាប់ហៅ API** (ដូច `this.loadCategory(); this.bindProduct();` ក្នុង `pos.ts` របស់អ្នក!)។
2. **`@Input()` (មេ ➔ កូន)៖** Component មេ បោះបញ្ជីទំនិញឱ្យ Component កូនបង្ហាញ `<app-rooms-list [rooms]="roomList"></app-rooms-list>`។
3. **`@Output()` + `EventEmitter` (កូន ➔ មេ)៖** ពេលគេចុចរើសទំនិញក្នុង Component កូន វាបាញ់ទិន្នន័យត្រឡប់ទៅមេវិញ `(selectedRoom)="selectRoom($event)"`!

```typescript
// ត្រាប់តាមលំហូរ Parent <-> Child Component (@Input & @Output)
class RoomsListChildComponent {
  rooms: string[] = []; // @Input()
  onSelectCallback?: (room: string) => void; // @Output() EventEmitter

  selectRoom(room: string): void {
    if (this.onSelectCallback) this.onSelectCallback(room);
  }
}

class RoomsParentComponent {
  ngOnInit(): void {
    const child = new RoomsListChildComponent();
    child.rooms = ["Deluxe 101", "VIP Suite 202"]; // បោះតាម [rooms]="..."
    child.onSelectCallback = (picked) => {
      console.log("Parent ទទួលបានបន្ទប់ដែលកូនបានចុចរើស:", picked);
    };
    child.selectRoom(child.rooms[1]);
  }
}

new RoomsParentComponent().ngOnInit();
```

**លទ្ធផល Output (TypeScript):**
```text
Parent ទទួលបានបន្ទប់ដែលកូនបានចុចរើស: VIP Suite 202
```

### មេរៀនទី ១២ — ChangeDetectionStrategy.OnPush និង ngOnChanges(SimpleChanges)

- **`ngOnChanges(changes: SimpleChanges)`** ៖ ដំណើរការរាល់ពេលតម្លៃ `@Input()` ផ្លាស់ប្តូរថ្មី (អាចឆែក `changes['title'].previousValue` និង `currentValue`)។
- **`ChangeDetectionStrategy.OnPush`** ៖ បង្កើនល្បឿន Angular ឱ្យលឿនខ្លាំង ដោយប្រាប់ Component កូនថាកុំគូរអេក្រង់ឡើងវិញផ្តេសផ្តាស លុះត្រាតែ `@Input()` ប្តូរទៅជា **Array/Object ថ្មី** (`this.roomList = [...this.roomList, newRoom]` — ហាមប្រើ `.push()` ទទេ)!

```typescript
let roomList = ["Room 101", "Room 102"];

// ប្រើ Spread (...) បង្កើត Reference ថ្មី ដើម្បីឱ្យ OnPush និង ngOnChanges ចាប់ដឹងភ្លាម!
const prevRef = roomList;
roomList = [...roomList, "Room 103"];

console.log("តើ Reference ប្តូរថ្មីសម្រាប់ OnPush ទេ?:", prevRef !== roomList);
console.log("បញ្ជីថ្មី:", roomList);
```

**លទ្ធផល Output (TypeScript):**
```text
តើ Reference ប្តូរថ្មីសម្រាប់ OnPush ទេ?: true
បញ្ជីថ្មី: ["Room 101","Room 102","Room 103"]
```

### មេរៀនទី ១៣ — ngDoCheck Lifecycle Hook (ការតាមដានការផ្លាស់ប្តូរផ្ទាល់ខ្លួន)

`ngDoCheck()` លោតដំណើរការ **រាល់ពេលមានព្រឹត្តិការណ៍អ្វីមួយកើតឡើងលើអេក្រង់ទាំងមូល** (ចុចប៊ូតុង វាយអក្សរ ទទួល API)។
- **ប្រយ័ត្ន៖** កុំដាក់កូដគណនាធ្ងន់ៗក្នុង `ngDoCheck()` ឱ្យសោះ ព្រោះវាហៅញឹកញាប់ណាស់ និងធ្វើឱ្យវេបសាយយឺត! មិនគួរប្រើ `ngChanges` និង `ngDoCheck` លើរឿងដូចគ្នាឡើយ។

```typescript
let checkCount = 0;
function ngDoCheck(): void {
  checkCount++;
  console.log(`ngDoCheck() ត្រូវបានហៅលើកទី #${checkCount}`);
}

ngDoCheck();
ngDoCheck();
```

**លទ្ធផល Output (TypeScript):**
```text
ngDoCheck() ត្រូវបានហៅលើកទី #1
ngDoCheck() ត្រូវបានហៅលើកទី #2
```

### មេរៀនទី ១៤ — @ViewChild, @ViewChildren និង ngAfterViewInit

ពេលយើងចង់ចាប់យក Component កូន ឬធាតុ HTML `<div #nameInput>` មកបញ្ជាដោយផ្ទាល់ក្នុង `.ts` គេប្រើ **`@ViewChild`**៖
- នៅពេល `ngOnInit` ដំណើរការ ផ្ទាំង HTML កូនមិនទាន់គូរចប់ទេ ដូច្នេះ `@ViewChild` អាចនៅទទេ (`undefined` បើ `static: false`)។
- ត្រូវរង់ចាំដល់ **`ngAfterViewInit()`** ទើបអាចបញ្ជា ឬកែតម្លៃរបស់ `@ViewChild` បានដោយសុវត្ថិភាព 100%!

```typescript
class HeaderComponent {
  title: string = "";
}

class ParentViewDemo {
  headerComp = new HeaderComponent(); // @ViewChild(HeaderComponent)

  ngAfterViewInit(): void {
    this.headerComp.title = "Angkor Hotel & Resort";
    console.log("ngAfterViewInit កំណត់ចំណងជើង Header ជោគជ័យ:", this.headerComp.title);
  }
}

new ParentViewDemo().ngAfterViewInit();
```

**លទ្ធផល Output (TypeScript):**
```text
ngAfterViewInit កំណត់ចំណងជើង Header ជោគជ័យ: Angkor Hotel & Resort
```

### មេរៀនទី ១៥ — Content Projection (<ng-content>), AfterContentInit និង ngOnDestroy

- **`<ng-content></ng-content>`** ៖ អនុញ្ញាតឱ្យយើងស៊ក HTML ផ្សេងៗចូលទៅខាងក្នុង Component ស៊ុមរួមមួយ (ដូចជា `<app-card> ...ស៊កអ្វីក៏បាន... </app-card>`) និងអាចកំណត់ទីតាំងតាម `<ng-content select="app-rooms"></ng-content>`។
- **`ngOnDestroy()`** ៖ ដំណើរការមុនពេល Component ត្រូវបានបិទ/លុបចេញពីអេក្រង់ — **សំខាន់បំផុតសម្រាប់ផ្តាច់ Subscription (`subscription.unsubscribe()`) និង `clearInterval` កុំឱ្យលេចធ្លាយ RAM (Memory Leak)!**

```typescript
class PosSessionComponent {
  private activeSub: boolean = true;

  ngOnDestroy(): void {
    this.activeSub = false;
    console.log("ngOnDestroy(): បានផ្តាច់ API Subscription រួចរាល់ (ការពារ Memory Leak)!");
  }
}

const session = new PosSessionComponent();
session.ngOnDestroy();
```

**លទ្ធផល Output (TypeScript):**
```text
ngOnDestroy(): បានផ្តាច់ API Subscription រួចរាល់ (ការពារ Memory Leak)!
```

---

## ផ្នែកទី ៤៖ Dependency Injection (DI) & Services (#16–#18)

### មេរៀនទី ១៦ — ស្វែងយល់ស៊ីជម្រៅពី Dependency Injection (DI) និង Angular Services

ក្នុង Angular **Component មិនគួរសរសេរកូដទាញ API ឬរក្សាទិន្នន័យធំៗដោយផ្ទាល់ទេ** — តួនាទីនោះជារបស់ **Service** (`ng g s services/rooms` ឬ `CategoryService`)!
- ពេលដាក់ `@Injectable({ providedIn: 'root' })` Angular នឹងបង្កើត Object តែ **១ រួមគ្នា (Singleton)** សម្រាប់កម្មវិធីទាំងមូល។
- **ហាមសរសេរ `const srv = new CategoryService()` ដោយដៃ!** គ្រាន់តែប្រកាសក្នុង `constructor(private cateService: CategoryService)` នោះប្រព័ន្ធ **Dependency Injection (DI)** របស់ Angular នឹងចាក់បញ្ចូលឱ្យដោយស្វ័យប្រវត្តិ!

```typescript
class RoomsService {
  getRooms(): string[] {
    return ["Deluxe 101", "Suite 201", "Presidential 301"];
  }
}

class RoomsViewComponent {
  roomList: string[] = [];
  // Angular DI ចាក់បញ្ចូល RoomsService តាម Constructor ស្វ័យប្រវត្តិ
  constructor(private roomsService: RoomsService) {
    this.roomList = this.roomsService.getRooms();
  }
}

const injected = new RoomsViewComponent(new RoomsService());
console.log("ទាញបន្ទប់តាម DI Service:", injected.roomList);
```

**លទ្ធផល Output (TypeScript):**
```text
ទាញបន្ទប់តាម DI Service: ["Deluxe 101","Suite 201","Presidential 301"]
```

### មេរៀនទី ១៧ — DI Resolution Modifiers (@Self, @SkipSelf, @Optional, @Host)

Decorators កម្រិតខ្ពស់សម្រាប់បញ្ជាថាតើ Angular ត្រូវទៅរក Service ពីទីណា៖
- **`@Optional()`** ៖ បើរក Service នោះមិនឃើញ កុំលោត Error គាំងកម្មវិធីអី ឱ្យតម្លៃ `null` មកបានហើយ (ឧ. `LoggerService?`)។
- **`@Self()`** ៖ រកតែក្នុង `providers: [...]` របស់ Component ខ្លួនឯងប៉ុណ្ណោះ មិនឡើងទៅរកនៅមេទេ។
- **`@SkipSelf()`** ៖ រំលងខ្លួនឯង ទៅរក Service ពីមេខាងលើតែម្តង។
- **`@Host()`** ៖ រកត្រឹមកម្រិត Host Component នៃ `<ng-content>`។

```typescript
class LoggerService {
  log(msg: string): void { console.log("[LOGGER]:", msg); }
}

function runWithOptionalLogger(logger: LoggerService | null): void {
  // ប្រើ Optional Chaining ?. ដូចពេលដាក់ @Optional() private logger?: LoggerService
  logger?.log("Service មានវត្តមាន!");
  if (!logger) console.log("គ្មាន LoggerService ក៏កម្មវិធីនៅតែដំណើរការធម្មតា (@Optional)!");
}

runWithOptionalLogger(null);
runWithOptionalLogger(new LoggerService());
```

**លទ្ធផល Output (TypeScript):**
```text
គ្មាន LoggerService ក៏កម្មវិធីនៅតែដំណើរការធម្មតា (@Optional)!
[LOGGER]: Service មានវត្តមាន!
```

### មេរៀនទី ១៨ — Value Providers និង InjectionToken (ចាក់បញ្ចូល API URL & localStorage)

ចុះបើយើងចង់ចាក់បញ្ចូល **Object កំណត់រចនាសម្ព័ន្ធ (ដូចជា `apiEndpoint: "https://mouyriel.com/api"`)** ឬ `localStorage` តាមរយៈ DI (ដែលមិនមែនជា Class)?
គេបង្កើត **`new InjectionToken<AppConfig>('app.config')`** រួចផ្គត់ផ្គង់តាម `{ provide: APP_SERVICE_CONFIG, useValue: APP_CONFIG }` ហើយទទួលយកដោយ `@Inject(APP_SERVICE_CONFIG)`!

```typescript
interface AppConfig {
  apiEndpoint: string;
}

const APP_CONFIG: AppConfig = {
  apiEndpoint: "https://mouyriel.com/api"
};

class ApiService {
  constructor(private config: AppConfig) {
    console.log("បានទទួល API URL តាម Value Provider:", this.config.apiEndpoint);
  }
}

new ApiService(APP_CONFIG);
```

**លទ្ធផល Output (TypeScript):**
```text
បានទទួល API URL តាម Value Provider: https://mouyriel.com/api
```

---

## ផ្នែកទី ៥៖ HttpClient, REST API & RxJS Observables (#19–#29)

### មេរៀនទី ១៩ — ការបើកដំណើរការ HttpClient សម្រាប់ហៅ API (HttpClientModule vs provideHttpClient)

មុនពេលអាចប្រើ `constructor(private http: HttpClient)` ក្នុង Service របស់អ្នកបាន អ្នក **ដាច់ខាតត្រូវបើកមុខងារ HTTP ជាមុនសិន**៖
- **ក្នុង Angular ជំនាន់ Module (ក្នុងវីដេអូ)៖** បន្ថែម `HttpClientModule` ចូលក្នុង `imports: [BrowserModule, HttpClientModule]` នៃ `app.module.ts`។
- **ក្នុង Angular សម័យថ្មី Standalone (ដូចក្នុង `SW20Final/src/app/app.config.ts` របស់អ្នក!)៖** បន្ថែម **`provideHttpClient()`** ចូលក្នុង `providers: [provideRouter(routes), provideHttpClient()]`!

```typescript
// ការកំណត់ក្នុង src/app/app.config.ts នៃ Angular សម័យថ្មី
const appConfig = {
  providers: ["provideRouter(routes)", "provideHttpClient()"]
};

console.log("បានបើកដំណើរការ HttpClient រួចរាល់:", appConfig.providers);
```

**លទ្ធផល Output (TypeScript):**
```text
បានបើកដំណើរការ HttpClient រួចរាល់: ["provideRouter(routes)","provideHttpClient()"]
```

### មេរៀនទី ២០ — HttpService, RxJS Observables និងការទាញទិន្នន័យ HTTP GET

មុខងារ `this.http.get<Product[]>(url)` ក្នុង Angular **មិនដំណើរការបាញ់ទៅ Server ភ្លាមទេ** ដរាបណាគ្មានអ្នកណាចុច **`.subscribe()`** លើវា! (ព្រោះវាបោះមកវិញជា **RxJS `Observable` Stream**)។
នេះគឺជាលំហូរកូដដូចគ្នាបេះបិទនឹង `CategoryService` និង `pos.ts` នៅសាលារបស់អ្នក៖

```typescript
// ប្រើ Mini-RxJS Observable ដែលមានស្រាប់ក្នុង Sandbox នេះ!
interface Category {
  cateid: number;
  catename: string;
}

function getCategoriesApi(): Observable<Category[]> {
  return of([
    { cateid: 1, catename: "Coffee" },
    { cateid: 2, catename: "Frappe" }
  ]);
}

getCategoriesApi().subscribe({
  next: (data) => console.log("HTTP GET ទទួលបានទិន្នន័យ:", data),
  error: (err) => console.log("HTTP Error:", err)
});
```

**លទ្ធផល Output (TypeScript):**
```text
HTTP GET ទទួលបានទិន្នន័យ: [{"cateid":1,"catename":"Coffee"},{"cateid":2,"catename":"Frappe"}]
```

### មេរៀនទី ២១ — យល់ច្បាស់ពី RxJS Observable និង Observer (next, error, complete)

ហេតុអ្វី Angular ប្រើ **RxJS `Observable`** ជំនួស `Promise`?
- `Promise` បោះតម្លៃបានតែ **១ ដងគត់** រួចចប់។
- **`Observable`** គឺជា «បំពង់បង្ហូរទិន្នន័យ (Stream)» ដែលអាចបញ្ជូនទិន្នន័យមកជាបន្តបន្ទាប់ (`observer.next(1)`, `next(2)`, `next(3)`), អាចប្រាប់ពេលចប់ (`observer.complete()`), ចាប់កំហុស (`observer.error(...)`), និង **អាចបោះបង់ចោលកណ្តាលទី (`unsubscribe()`)** បានទៀតផង!

```typescript
const stream = new Observable<number>((observer) => {
  observer.next(10);
  observer.next(20);
  observer.next(30);
  observer.complete();
});

stream.subscribe({
  next: (val) => console.log("ទទួលបានតម្លៃពី Stream:", val),
  complete: () => console.log("Stream បានបញ្ចប់ដោយជោគជ័យ (complete)!")
});
```

**លទ្ធផល Output (TypeScript):**
```text
ទទួលបានតម្លៃពី Stream: 10
ទទួលបានតម្លៃពី Stream: 20
ទទួលបានតម្លៃពី Stream: 30
Stream បានបញ្ចប់ដោយជោគជ័យ (complete)!
```

### មេរៀនទី ២២ — ការបន្ថែម កែប្រែ និងលុបទិន្នន័យ API (HTTP POST, PUT និង DELETE)

ប្រតិបត្តិការ CRUD ពេញលេញជាមួយ `HttpClient` ក្នុង Angular Service៖
- **បន្ថែមថ្មី (`POST`)៖** `this.http.post<Room>(url, newRoom)`
- **កែប្រែ (`PUT`)៖** `this.http.put<Room>(`${url}/${room.id}`, updatedRoom)`
- **លុបចោល (`DELETE`)៖** `this.http.delete(`${url}/${id}`)`

```typescript
let serverRooms = [
  { id: 1, name: "Deluxe 101" },
  { id: 2, name: "Suite 202" }
];

// 1. POST (បន្ថែមថ្មី)
serverRooms = [...serverRooms, { id: 3, name: "Ocean View 303" }];
console.log("ក្រោយ POST:", serverRooms);

// 2. PUT (កែ ID = 2)
serverRooms = serverRooms.map((r) => (r.id === 2 ? { ...r, name: "VIP Suite 202" } : r));
console.log("ក្រោយ PUT ID=2:", serverRooms);

// 3. DELETE (លុប ID = 1)
serverRooms = serverRooms.filter((r) => r.id !== 1);
console.log("ក្រោយ DELETE ID=1:", serverRooms);
```

**លទ្ធផល Output (TypeScript):**
```text
ក្រោយ POST: [{"id":1,"name":"Deluxe 101"},{"id":2,"name":"Suite 202"},{"id":3,"name":"Ocean View 303"}]
ក្រោយ PUT ID=2: [{"id":1,"name":"Deluxe 101"},{"id":2,"name":"VIP Suite 202"},{"id":3,"name":"Ocean View 303"}]
ក្រោយ DELETE ID=1: [{"id":2,"name":"VIP Suite 202"},{"id":3,"name":"Ocean View 303"}]
```

### មេរៀនទី ២៣ — HttpRequest & HttpEventType (តាមដានភាគរយ % ពេល Upload/Download ឯកសារធំៗ)

ពេលទាញយករូបភាពរាប់ពាន់សន្លឹក ឬ Upload វីដេអូធំៗ យើងប្រើ `new HttpRequest('GET', url, { reportProgress: true })` ដើម្បីតាមដានព្រឹត្តិការណ៍ `HttpEventType`៖
- `Sent` (បានផ្ញើសំណើ) ➔ `DownloadProgress` (`loaded / total` គណនា `%` Progress Bar!) ➔ `Response` (ទទួលទិន្នន័យពេញលេញ)។

```typescript
const events = [
  { type: "Sent", loaded: 0, total: 1000 },
  { type: "DownloadProgress", loaded: 450, total: 1000 },
  { type: "DownloadProgress", loaded: 1000, total: 1000 },
  { type: "Response", body: "ទិន្នន័យរូបភាពទាំងអស់រួចរាល់!" }
];

events.forEach((ev) => {
  if (ev.type === "DownloadProgress") {
    const pct = Math.round(((ev.loaded || 0) / (ev.total || 1)) * 100);
    console.log(`កំពុងទាញយក... ${pct}% (${ev.loaded}/${ev.total} KB)`);
  } else if (ev.type === "Response") {
    console.log("បញ្ចប់:", ev.body);
  }
});
```

**លទ្ធផល Output (TypeScript):**
```text
កំពុងទាញយក... 45% (450/1000 KB)
កំពុងទាញយក... 100% (1000/1000 KB)
បញ្ចប់: ទិន្នន័យរូបភាពទាំងអស់រួចរាល់!
```

### មេរៀនទី ២៤ — RxJS shareReplay(1)៖ Cache ទិន្នន័យ API កុំឱ្យហៅ Server ស្ទួនៗច្រើនដង!

បើមាន Components ៣ ផ្សេងគ្នាហៅ `getCategories()` ដូចគ្នា តាមធម្មតា Angular នឹងបាញ់ HTTP Request ទៅ Server **៣ ដងស្ទួនគ្នា**!
គ្រាន់តែដាក់ **`.pipe(shareReplay(1))`** នៅក្នុង Service៖ Angular នឹងហៅ Server **តែ ១ ដងគត់** រួចរក្សាទុកលទ្ធផលក្នុង Cache ចែកឱ្យគ្រប់ Components ទាំងអស់ភ្លាមៗ!

```typescript
let serverCallCount = 0;
const getRooms$ = new Observable<string[]>((obs) => {
  serverCallCount++;
  obs.next(["Coffee", "Tea", "Bakery"]);
}).pipe(shareReplay(1));

getRooms$.subscribe((d) => console.log("Component ទី 1 ទទួល:", d));
getRooms$.subscribe((d) => console.log("Component ទី 2 ទទួលពី Cache:", d));
console.log("ចំនួនដងដែលបានហៅទៅ Server ពិតប្រាកដ:", serverCallCount);
```

**លទ្ធផល Output (TypeScript):**
```text
Component ទី 1 ទទួល: ["Coffee","Tea","Bakery"]
Component ទី 2 ទទួលពី Cache: ["Coffee","Tea","Bakery"]
ចំនួនដងដែលបានហៅទៅ Server ពិតប្រាកដ: 1
```

### មេរៀនទី ២៥ — Async Pipe (| async)៖ បង្ហាញ Observable ក្នុង HTML ដោយមិនបាច់ .subscribe()!

ក្បាច់សរសេរកូដស្អាតបំផុតរបស់អ្នកជំនាញ Angular៖ ជំនួសឱ្យការសរសេរ `.subscribe()` ក្នុង `.ts` ហើយភ័យភ្លេច `unsubscribe()` ក្នុង `ngOnDestroy` — យើងទុកអថេរជា `rooms$ = this.roomsService.getRooms$;` រួចប្រើ **`| async`** នៅក្នុង HTML ផ្ទាល់!

```html
<!-- Async Pipe ជួយទាំង subscribe និង unsubscribe ដោយស្វ័យប្រវត្តិ 100%! -->
<div *ngIf="rooms$ | async as rooms">
  <div *ngFor="let r of rooms">{{ r.name }}</div>
</div>
```

```typescript
const rooms$ = of(["Deluxe Room", "Executive Suite"]);

// ត្រាប់តាមដំណើរការរបស់ | async pipe ក្នុង HTML Template
rooms$.subscribe((unwrappedRooms) => {
  console.log("Async Pipe បកយកទិន្នន័យបង្ហាញលើ HTML ស្វ័យប្រវត្តិ:", unwrappedRooms);
});
```

**លទ្ធផល Output (TypeScript):**
```text
Async Pipe បកយកទិន្នន័យបង្ហាញលើ HTML ស្វ័យប្រវត្តិ: ["Deluxe Room","Executive Suite"]
```

### មេរៀនទី ២៦ — RxJS catchError Operator៖ ចាប់កំហុស API ដោយសុវត្ថិភាពមិនឱ្យបាក់អេក្រង់

ពេលប្រើ `| async` ប្រសិនបើ Server គាំង (`500` ឬដាច់អ៊ីនធឺណិត) យើងប្រើ **`catchError((err) => { ...; return of([]); })`** នៅក្នុង `.pipe(...)` ដើម្បីបង្ហាញសារប្រាប់អ្នកប្រើ និងបោះបញ្ជីទទេ `[]` ជំនួស កុំឱ្យទំព័រវេបសាយគាំង!

```typescript
const failingApi$ = new Observable<string[]>((obs) => {
  obs.error(new Error("503 Service Unavailable"));
}).pipe(
  catchError((err) => {
    console.log("ចាប់កំហុស API បានដោយសុវត្ថិភាព:", err.message);
    return of(["ទិន្នន័យបម្រុង (Fallback Menu)"]);
  })
);

failingApi$.subscribe((data) => console.log("អេក្រង់នៅតែដំណើរការជាមួយ:", data));
```

**លទ្ធផល Output (TypeScript):**
```text
ចាប់កំហុស API បានដោយសុវត្ថិភាព: 503 Service Unavailable
អេក្រង់នៅតែដំណើរការជាមួយ: ["ទិន្នន័យបម្រុង (Fallback Menu)"]
```

### មេរៀនទី ២៧ — RxJS map Operator៖ កែច្នៃ ឬរាប់ចំនួនទិន្នន័យនៅក្នុង Stream

**RxJS `map(...)`** នៅក្នុង `.pipe(map(rooms => rooms.length))` អនុញ្ញាតឱ្យយើងបម្លែងទិន្នន័យពី API (ឧ. ស្រង់យក `res.data ?? []` ឬរាប់ចំនួនទំនិញសរុប) មុនពេលទិន្នន័យហូរទៅដល់ Component!

```typescript
const apiStream$ = of({
  success: true,
  data: [
    { name: "Oreo Frappe", price: 4.2 },
    { name: "Iced Latte", price: 2.5 }
  ]
});

const count$ = apiStream$.pipe(map((res) => res.data.length));
const names$ = apiStream$.pipe(map((res) => res.data.map((p) => p.name.toUpperCase())));

count$.subscribe((c) => console.log("ចំនួនទំនិញសរុបតាម RxJS map:", c));
names$.subscribe((n) => console.log("ឈ្មោះទំនិញអក្សរធំ:", n));
```

**លទ្ធផល Output (TypeScript):**
```text
ចំនួនទំនិញសរុបតាម RxJS map: 2
ឈ្មោះទំនិញអក្សរធំ: ["OREO FRAPPE","ICED LATTE"]
```

### មេរៀនទី ២៨ — HTTP Interceptor៖ ភ្ជាប់ JWT Token / API Key ទៅគ្រប់ Request ដោយស្វ័យប្រវត្តិ!

ជំនួសឱ្យការសរសេរភ្ជាប់ `HttpHeaders` (`Authorization: Bearer <token>`) ដោយដៃគ្រប់ៗកន្លែងទាំង ៥០ API calls — **HTTP Interceptor** ឈរចាំនៅកណ្តាលផ្លូវ ហើយចម្លង Request (`request.clone({ headers: ... })`) បិទភ្ជាប់ Token ឱ្យ **គ្រប់ Request ទាំងអស់ដោយស្វ័យប្រវត្តិ**!

```typescript
interface SimpleHttpReq {
  url: string;
  headers: Record<string, string>;
}

function authInterceptor(req: SimpleHttpReq): SimpleHttpReq {
  // request.clone({ setHeaders: ... })
  return {
    ...req,
    headers: { ...req.headers, Authorization: "Bearer eyJhbGciOi_JWT_TOKEN", "X-Api-Key": "KH-2026" }
  };
}

const outgoing = authInterceptor({ url: "https://mouyriel.com/api/product", headers: {} });
console.log("Request ក្រោយឆ្លងកាត់ Interceptor:", outgoing);
```

**លទ្ធផល Output (TypeScript):**
```text
Request ក្រោយឆ្លងកាត់ Interceptor: {"url":"https://mouyriel.com/api/product","headers":{"Authorization":"Bearer eyJhbGciOi_JWT_TOKEN","X-Api-Key":"KH-2026"}}
```

### មេរៀនទី ២៩ — APP_INITIALIZER៖ ទាញការកំណត់ config.json មុនពេលកម្មវិធីបើកអេក្រង់ដំបូង

**`APP_INITIALIZER`** ប្រើសម្រាប់បង្ខំឱ្យ Angular រង់ចាំទាញឯកសារកំណត់សំខាន់ៗ (ដូចជា `assets/config.json`, ភាសាខ្មែរ/អង់គ្លេស, ឬសិទ្ធិ User) ឱ្យចប់សព្វគ្រប់សិន មុននឹងចាប់ផ្តើមបើកផ្ទាំង `AppComponent`!

```typescript
function initAppFactory(): () => string {
  return () => "បានផ្ទុក config.json (Theme: Light, Currency: USD/KHR) រួចរាល់មុនបើក App!";
}

const bootResult = initAppFactory()();
console.log("[APP_INITIALIZER]:", bootResult);
```

**លទ្ធផល Output (TypeScript):**
```text
[APP_INITIALIZER]: បានផ្ទុក config.json (Theme: Light, Currency: USD/KHR) រួចរាល់មុនបើក App!
```

---

## ផ្នែកទី ៦៖ Angular Routing & Template-Driven Forms (#30–#37)

### មេរៀនទី ៣០ — Angular Router, Default Route និង <router-outlet>

ការកំណត់ផ្លូវប្តូរទំព័រក្នុង `app.routes.ts` (ឬ `app-routing.module.ts`)៖
- `{ path: 'rooms', component: RoomsComponent }`
- **Default Route៖** `{ path: '', redirectTo: '/rooms', pathMatch: 'full' }` (បើចូលវេបសាយទទេ `/` ឱ្យបញ្ជូនទៅ `/rooms` ស្វ័យប្រវត្តិ)
- នៅក្នុង `app.component.html` ដាក់ **`<router-outlet></router-outlet>`** (កន្លែងសម្រាប់បង្ហាញទំព័រតាម URL) និងប្រើ **`routerLink="/rooms"`** ជំនួស `href` (ព្រោះ `href` ធ្វើឱ្យ Refresh ទំព័រសឡើងវិញ)!

```typescript
const appRoutes = [
  { path: "", redirectTo: "/pos", pathMatch: "full" },
  { path: "pos", component: "PosComponent" },
  { path: "category", component: "CategoryComponent" },
  { path: "product", component: "ProductComponent" }
];

function resolveRoute(urlPath: string): string {
  if (urlPath === "") return "Redirect -> /pos (PosComponent)";
  const hit = appRoutes.find((r) => r.path === urlPath);
  return hit ? `បង្ហាញ ${hit.component} ក្នុង <router-outlet>` : "404 Not Found";
}

console.log("បើក '/'        =>", resolveRoute(""));
console.log("ចុច 'category' =>", resolveRoute("category"));
```

**លទ្ធផល Output (TypeScript):**
```text
បើក '/'        => Redirect -> /pos (PosComponent)
ចុច 'category' => បង្ហាញ CategoryComponent ក្នុង <router-outlet>
```

### មេរៀនទី ៣១ — ការដំឡើង Angular Material UI និងបង្កើត Sidebar Navigation ស្វ័យប្រវត្តិ

**Angular Material** គឺជាបណ្ណាល័យ UI ផ្លូវការរបស់ក្រុម Google ដែលមាន Sidebar, Table, Dialog, Datepicker ស្អាតស្រាប់៖
1. វាយ `ng add @angular/material`
2. បង្កើត Sidebar Menu ស្វ័យប្រវត្តិត្រឹម ១ វិនាទីដោយ CLI Schematic៖
   `ng generate @angular/material:navigation app-nav`!

```typescript
const materialMenu = [
  { icon: "point_of_sale", label: "ប្រព័ន្ធលក់ POS", link: "/pos" },
  { icon: "category", label: "ប្រភេទទំនិញ", link: "/category" },
  { icon: "inventory_2", label: "បញ្ជីផលិតផល", link: "/product" }
];

materialMenu.forEach((m) => console.log(`[MatNavList] ${m.label} -> routerLink="${m.link}"`));
```

**លទ្ធផល Output (TypeScript):**
```text
[MatNavList] ប្រព័ន្ធលក់ POS -> routerLink="/pos"
[MatNavList] ប្រភេទទំនិញ -> routerLink="/category"
[MatNavList] បញ្ជីផលិតផល -> routerLink="/product"
```

### មេរៀនទី ៣២ — Wildcard Route (** សម្រាប់ 404), Dynamic Route (:id) និង ActivatedRoute

- **Dynamic Route (`rooms/:id`)៖** សម្រាប់បើកទំព័រលម្អិតតាមលេខសម្គាល់ ដូចជា `/rooms/105` ឬ `/booking/56`។
- **Wildcard Route (`{ path: '**', component: NotfoundComponent }`)៖** **ត្រូវដាក់នៅខាងក្រោមគេបង្អស់ជានិច្ច!** សម្រាប់ចាប់រាល់ URL ដែលគេវាយខុស បង្ហាញទំព័រ `404 Page Not Found`។

```typescript
function matchDynamicUrl(url: string): string {
  const m = url.match(/^\/rooms\/(\d+)$/);
  if (m) return `ActivatedRoute ចាប់បានប៉ារ៉ាម៉ែត្រ id = ${m[1]}`;
  return "Wildcard (**) -> បង្ហាញទំព័រ 404 NotfoundComponent";
}

console.log("/rooms/205 =>", matchDynamicUrl("/rooms/205"));
console.log("/wrong-url =>", matchDynamicUrl("/wrong-url"));
```

**លទ្ធផល Output (TypeScript):**
```text
/rooms/205 => ActivatedRoute ចាប់បានប៉ារ៉ាម៉ែត្រ id = 205
/wrong-url => Wildcard (**) -> បង្ហាញទំព័រ 404 NotfoundComponent
```

### មេរៀនទី ៣៣ — ការអានតម្លៃ URL តាម ActivatedRoute paramMap Observable

ហេតុអ្វីក្នុង Angular គេណែនាំឱ្យប្រើ **`this.route.paramMap.pipe(map(p => p.get('id')))`** ជំនួស `route.snapshot.params['id']`?
- ព្រោះបើអ្នកកំពុងឈរលើ `/rooms/101` ហើយចុចប៊ូតុងប្តូរទៅ `/rooms/102` Component ដដែលមិនបង្កើតថ្មីទេ — មានតែ `paramMap` Observable ប៉ុណ្ណោះដែលចាប់ដឹងការប្តូរលេខ `101` ➔ `102` ភ្លាមៗ!

```typescript
const paramMap$ = of(new Map([["roomid", "308"]]));
const roomId$ = paramMap$.pipe(map((params) => params.get("roomid")));

roomId$.subscribe((id) => console.log("ទាញបាន roomid តាម paramMap Stream:", id));
```

**លទ្ធផល Output (TypeScript):**
```text
ទាញបាន roomid តាម paramMap Stream: 308
```

### មេរៀនទី ៣៤ — Template-Driven Forms និង Two-Way Data Binding [(ngModel)]

Angular មានរបៀបធ្វើ Form ចំនួន ២ គឺ **Template-Driven Forms** (ប្រើ `FormsModule` ស្រួលសម្រាប់ Form តូចៗដូច Login / Add Category) និង **Reactive Forms**។
- **`[(ngModel)]="room.roomType"`** (ហៅថា **Banana in a Box `[()]`**) គឺជា **Two-Way Binding**៖ ពេលវាយអក្សរក្នុងប្រអប់ HTML អថេរក្នុង `.ts` ប្តូរភ្លាម ហើយបើកែអថេរក្នុង `.ts` អក្សរក្នុងប្រអប់ HTML ក៏ប្តូរតាមភ្លាមដែរ!

```typescript
// ត្រាប់តាម Two-Way Binding [(ngModel)] និងការ Submit ngForm
const categoryModel = {
  catename: "Coffee",
  cateremark: "កាហ្វេ",
  catecode: "Pheaktra",
  Userid: 1
};

function onSubmitCategoryForm(formValue: typeof categoryModel): void {
  console.log("ចុច Submit Form ផ្ញើទៅ API:", JSON.stringify(formValue));
}

onSubmitCategoryForm(categoryModel);
```

**លទ្ធផល Output (TypeScript):**
```text
ចុច Submit Form ផ្ញើទៅ API: {"catename":"Coffee","cateremark":"កាហ្វេ","catecode":"Pheaktra","Userid":1}
```

### មេរៀនទី ៣៥ — ការដាក់លក្ខខណ្ឌត្រួតពិនិត្យក្នុង HTML Form (Template Form Validation)

យើងអាចដាក់ Attributes ត្រួតពិនិត្យក្នុង `<input>` ដូចជា `required`, `minlength="3"`, `maxlength="20"`, `email`, `pattern="..."` និងចាប់យកស្ថានភាពកំហុសតាម `#nameCtrl="ngModel"` និងបិទប៊ូតុង `[disabled]="roomsForm.invalid"`!

```html
<input name="catename" [(ngModel)]="cate.name" required minlength="3" #nameCtrl="ngModel" />
<div *ngIf="nameCtrl.dirty && nameCtrl.errors?.['minlength']">
  ឈ្មោះប្រភេទត្រូវមានយ៉ាងតិច 3 តួអក្សរ!
</div>
<button [disabled]="myForm.invalid">រក្សាទុក</button>
```

```typescript
function validateTemplateInput(val: string): string {
  if (!val) return "Invalid (required): សូមបញ្ចូលឈ្មោះទំនិញ!";
  if (val.length < 3) return "Invalid (minlength=3): ត្រូវមានយ៉ាងតិច 3 តួអក្សរ!";
  return "Valid: អនុញ្ញាតឱ្យចុចប៊ូតុង Submit!";
}

console.log("វាយ 'AB'     =>", validateTemplateInput("AB"));
console.log("វាយ 'Coffee' =>", validateTemplateInput("Coffee"));
```

**លទ្ធផល Output (TypeScript):**
```text
វាយ 'AB'     => Invalid (minlength=3): ត្រូវមានយ៉ាងតិច 3 តួអក្សរ!
វាយ 'Coffee' => Valid: អនុញ្ញាតឱ្យចុចប៊ូតុង Submit!
```

### មេរៀនទី ៣៦ — ស្ថានភាព Pristine vs Dirty, Touched និងការសម្អាត Form (resetForm)

ពាក្យបច្ចេកទេស ៤ របស់ Angular Form ដែលត្រូវយល់ឱ្យច្បាស់៖
- **`pristine` (`true`)** ៖ ប្រអប់នៅស្អាតដើម អ្នកប្រើមិនទាន់បានវាយកែអ្វីសោះ។
- **`dirty` (`true`)** ៖ អ្នកប្រើបានវាយ ឬកែតម្លៃក្នុងប្រអប់នោះហើយ។
- **`touched`** ៖ អ្នកប្រើបានចុចចូលប្រអប់នោះ រួចចុចចេញទៅក្រៅ (Blur)។
- **`roomsForm.resetForm({ price: 0 })`** ៖ សម្អាតប្រអប់ទាំងអស់ក្រោយរក្សាទុកជោគជ័យ និងត្រឡប់ស្ថានភាពទៅជា `pristine` វិញ!

```typescript
let formState = { value: "Oreo Frappe", pristine: false, dirty: true, touched: true };
console.log("មុនពេល Reset:", formState);

// ក្រោយហៅ roomsForm.resetForm({ value: '' })
formState = { value: "", pristine: true, dirty: false, touched: false };
console.log("ក្រោយពេល resetForm():", formState);
```

**លទ្ធផល Output (TypeScript):**
```text
មុនពេល Reset: {"value":"Oreo Frappe","pristine":false,"dirty":true,"touched":true}
ក្រោយពេល resetForm(): {"value":"","pristine":true,"dirty":false,"touched":false}
```

### មេរៀនទី ៣៧ — Custom Directives (បង្កើត Attribute ផ្ទាល់ខ្លួន) និង Custom Form Validator

យើងអាចបង្កើត **Custom Directive** (`ng g d hover`) ដោយប្រើ `@Directive({ selector: '[appHover]' })` និង **`@HostListener('mouseenter')`** ដើម្បីប្តូរពណ៌ប្រអប់ស្វ័យប្រវត្តិពេលដាក់ Mouse ពីលើ ព្រមទាំងអនុវត្ត Interface `Validator` សម្រាប់ឆែកច្បាប់ផ្ទាល់ខ្លួន (ឧ. ហាមដាក់ពាក្យ `"test"` ក្នុង Email)!

```typescript
// ត្រាប់តាម Custom Email Validator Directive (ហាមមានពាក្យ 'test')
function customEmailValidator(value: string): Record<string, boolean> | null {
  if (value.includes("test")) {
    return { invalidEmail: true };
  }
  return null; // null ក្នុង Angular Validator មានន័យថា ត្រឹមត្រូវ (Valid)!
}

console.log("ឆែក 'test@abc.com'     =>", customEmailValidator("test@abc.com"));
console.log("ឆែក 'pheaktra@abc.com' =>", customEmailValidator("pheaktra@abc.com"));
```

**លទ្ធផល Output (TypeScript):**
```text
ឆែក 'test@abc.com'     => {"invalidEmail":true}
ឆែក 'pheaktra@abc.com' => null
```

---

## ផ្នែកទី ៧៖ Advanced Routing, Lazy Loading & Route Guards (#38–#48)

### មេរៀនទី ៣៨ — ការបញ្ជាប្តូរទំព័រក្នុងកូដ TypeScript ដោយ Router Service (router.navigate)

ជំនួសឱ្យការប្រើ `routerLink` ក្នុង HTML ពេលខ្លះយើងត្រូវការប្តូរទំព័រ **ក្រោយពេល Login ជោគជ័យ ឬក្រោយរក្សាទុកទិន្នន័យចូល API រួច**៖
- Inject `constructor(private router: Router)`
- ហៅ **`this.router.navigate(['/rooms', roomId])`** ឬ `this.router.navigateByUrl('/pos')`!

```typescript
class RouterService {
  navigate(commands: any[]): void {
    console.log("Router កំពុងប្តូរទំព័រទៅ URL:", commands.join("/"));
  }
}

class LoginComponent {
  constructor(private router: RouterService) {}

  onLoginSuccess(role: string): void {
    console.log("Login ជោគជ័យ! Role =", role);
    this.router.navigate(["/rooms", 101]);
  }
}

new LoginComponent(new RouterService()).onLoginSuccess("Admin");
```

**លទ្ធផល Output (TypeScript):**
```text
Login ជោគជ័យ! Role = Admin
Router កំពុងប្តូរទំព័រទៅ URL: /rooms/101
```

### មេរៀនទី ៣៩ — ការបែងចែក Feature Module និង Routing Module (Feature & Routing Module)

នៅក្នុង Project ធំៗ គេមិនដាក់ Components ទាំង ៥០ ចូលក្នុង `app-routing.module.ts` តែមួយទេ៖
- បង្កើត Feature Module ដោយ `ng g m rooms --routing`
- ប្រើ `RouterModule.forRoot(routes)` **តែ ១ ដងគត់ក្នុង App મេ** និងប្រើ **`RouterModule.forChild(routes)`** សម្រាប់ Feature Modules កូនៗ (`RoomsRoutingModule`, `PosRoutingModule`)!

```typescript
const rootRoutes = [
  { path: "login", module: "AppModule (forRoot)" },
  { path: "rooms", module: "RoomsModule (forChild)" },
  { path: "booking", module: "BookingModule (forChild)" }
];

rootRoutes.forEach((r) => console.log(`Route '/${r.path}' -> ${r.module}`));
```

**លទ្ធផល Output (TypeScript):**
```text
Route '/login' -> AppModule (forRoot)
Route '/rooms' -> RoomsModule (forChild)
Route '/booking' -> BookingModule (forChild)
```

### មេរៀនទី ៤០ — ទំព័រកូននៅក្នុងទំព័រមេ (Nested & Child Routes — children: [...])

**Nested / Child Routes** អនុញ្ញាតឱ្យបើក Component កូននៅខាងក្នុង `<router-outlet>` របស់ទំព័រមេ (ឧ. ខាងឆ្វេងជាតារាងបន្ទប់ `/rooms` ហើយពេលចុចលើបន្ទប់ ១០១ វាបង្ហាញព័ត៌មានលម្អិត `/rooms/101` នៅខាងស្តាំដោយមិនបាត់តារាងដើម)!

```typescript
const roomsRoutes = {
  path: "rooms",
  component: "RoomsComponent",
  children: [
    { path: "add", component: "RoomsAddComponent" },
    { path: ":id", component: "RoomsBookingComponent" }
  ]
};

console.log("ផ្លូវមេ:", roomsRoutes.path);
roomsRoutes.children.forEach((c) => console.log(`  └─ Child URL: /${roomsRoutes.path}/${c.path} -> ${c.component}`));
```

**លទ្ធផល Output (TypeScript):**
```text
ផ្លូវមេ: rooms
  └─ Child URL: /rooms/add -> RoomsAddComponent
  └─ Child URL: /rooms/:id -> RoomsBookingComponent
```

### មេរៀនទី ៤១ — បង្កើនល្បឿនបើកវេបសាយដោយ Lazy Loading (loadChildren / loadComponent)

តាមធម្មតា (Eager Loading) Angular ទាញយកកូដ JavaScript ទាំងអស់មកម្តងពេលបើកវេបសាយដំបូង ធ្វើឱ្យផ្ទុកយឺត។
**Lazy Loading** ប្រើ **`loadChildren: () => import('./rooms/rooms.module').then(m => m.RoomsModule)`** (ឬ `loadComponent` ក្នុង Standalone)៖ ទាល់តែអ្នកប្រើចុចចូល URL `/booking` ទើប Browser ទាញកូដទំព័រ Booking មកប្រើ!

```typescript
async function lazyLoadFeature(path: string): Promise<void> {
  console.log(`កំពុងបើក URL '${path}' -> ទើបចាប់ផ្តើមទាញ Chunk Bundle...`);
  const chunk = await Promise.resolve({ module: "BookingModule", sizeKB: 42 });
  console.log(`ទាញ ${chunk.module} (${chunk.sizeKB} KB) រួចរាល់!`);
}

lazyLoadFeature("/booking/101");
```

**លទ្ធផល Output (TypeScript):**
```text
កំពុងបើក URL '/booking/101' -> ទើបចាប់ផ្តើមទាញ Chunk Bundle...
ទាញ BookingModule (42 KB) រួចរាល់!
```

### មេរៀនទី ៤២ — បង្កើត Lazy Loaded Route ស្វ័យប្រវត្តិដោយ Angular CLI

ជំនួសឱ្យការសរសេរ Route ដោយដៃ អ្នកអាចបង្កើត Feature ថ្មីព្រមជាមួយ Lazy Loading ក្នុង `app-routing` ដោយ Command តែ ១ បន្ទាត់៖
`ng generate module booking --route=booking --routing --module=app`
CLI នឹងបង្កើត Module, Routing, Component និងភ្ជាប់ `loadChildren` ចូល `app-routing` ឱ្យស្រេច!

```typescript
const cliCmd = "ng g m booking --route=booking --routing --module=app";
console.log("Command CLI បង្កើត Lazy Module:", cliCmd);
```

**លទ្ធផល Output (TypeScript):**
```text
Command CLI បង្កើត Lazy Module: ng g m booking --route=booking --routing --module=app
```

### មេរៀនទី ៤៣ — ភាពខុសគ្នារវាង providedIn: 'root' និង providedIn: 'any'

- **`providedIn: 'root'`** ៖ បង្កើត Service **តែ ១ Instance រួមគ្នា** សម្រាប់ Eager និង Lazy Modules ទាំងអស់។
- **`providedIn: 'any'`** (សម្រាប់ Angular ជំនាន់ចាស់) ៖ បង្កើត Service ផ្សេងដាច់ដោយឡែកសម្រាប់ Lazy Loaded Module នីមួយៗ (ឧ. ConfigService ដែលមានតម្លៃខុសគ្នាតាមផ្នែកនីមួយៗ)។

```typescript
const rootSvcId = "Singleton#1";
const lazyModuleASvcId = "LazyInstance#A";
console.log("providedIn: 'root' -> Shared ID:", rootSvcId);
console.log("providedIn: 'any'  -> Lazy Module A ID:", lazyModuleASvcId);
```

**លទ្ធផល Output (TypeScript):**
```text
providedIn: 'root' -> Shared ID: Singleton#1
providedIn: 'any'  -> Lazy Module A ID: LazyInstance#A
```

### មេរៀនទី ៤៤ — ស្វែងយល់ពី Router Events (NavigationStart, NavigationEnd, ResolveStart)

រាល់ពេលប្តូរទំព័រក្នុង Angular Router បញ្ចេញព្រឹត្តិការណ៍តាមលំដាប់៖
`NavigationStart` ➔ `GuardsCheckStart` ➔ `ResolveStart` ➔ `NavigationEnd` (ឬ `NavigationError`)។

```typescript
const routerEvents = ["NavigationStart", "GuardsCheckStart", "ResolveStart", "NavigationEnd"];
routerEvents.forEach((ev, idx) => console.log(`ជំហាន ${idx + 1}: ${ev}`));
```

**លទ្ធផល Output (TypeScript):**
```text
ជំហាន 1: NavigationStart
ជំហាន 2: GuardsCheckStart
ជំហាន 3: ResolveStart
ជំហាន 4: NavigationEnd
```

### មេរៀនទី ៤៥ — ការស្តាប់ Router Events (បង្ហាញ Loading Spinner ពេលប្តូរទំព័រ)

ប្រើ `this.router.events.pipe(filter(e => e instanceof NavigationStart))` ដើម្បីបង្ហាញ Loading Spinner ពេលចាប់ផ្តើមប្តូរទំព័រ និងបិទវិញនៅពេល `NavigationEnd`!

```typescript
const events$ = of(
  { type: "NavigationStart", url: "/booking" },
  { type: "NavigationEnd", url: "/booking" }
);

events$.subscribe((ev) => {
  if (ev.type === "NavigationStart") console.log("Spinner: ON (កំពុងបើក " + ev.url + ")");
  if (ev.type === "NavigationEnd") console.log("Spinner: OFF (បើកទំព័ររួចរាល់!)");
});
```

**លទ្ធផល Output (TypeScript):**
```text
Spinner: ON (កំពុងបើក /booking)
Spinner: OFF (បើកទំព័ររួចរាល់!)
```

### មេរៀនទី ៤៦ — Route Guard: CanActivate (ការពារទំព័រកុំឱ្យអ្នកមិនទាន់ Login ចូលបាន!)

**`CanActivate` Guard** គឺជា «សន្តិសុខយាមទ្វារ» មុនឱ្យបើកទំព័រ `/rooms` ឬ `/pos`៖
- បើ `loginService.isLoggedIn` ជា `true` ➔ Return `true` (អនុញ្ញាតឱ្យចូល)។
- បើ `false` ➔ បញ្ជូនត្រឡប់ទៅ `/login` (`this.router.navigate(['/login'])`) ហើយ Return `false`!

```typescript
function canActivateRoute(isLoggedIn: boolean): boolean {
  if (isLoggedIn) {
    console.log("CanActivate Guard => true (អនុញ្ញាតឱ្យចូលប្រព័ន្ធ POS)");
    return true;
  }
  console.log("CanActivate Guard => false (បញ្ជូនទៅទំព័រ /login!)");
  return false;
}

canActivateRoute(false);
canActivateRoute(true);
```

**លទ្ធផល Output (TypeScript):**
```text
CanActivate Guard => false (បញ្ជូនទៅទំព័រ /login!)
CanActivate Guard => true (អនុញ្ញាតឱ្យចូលប្រព័ន្ធ POS)
```

### មេរៀនទី ៤៧ — Route Guard: CanActivateChild (ការពារគ្រប់ទំព័រកូនរបស់ Feature មួយ)

**`CanActivateChild`** ការពាររាល់ Child Routes ទាំងអស់នៅខាងក្រោម Route មេ (ឧ. អនុញ្ញាតឱ្យមើលតារាង `/rooms` តែហាមអ្នកប្រើធម្មតាបើកទំព័រកូន `/rooms/add` បើមិនមែនជា `isAdmin`!)។

```typescript
function canActivateChild(role: string, childPath: string): boolean {
  const allowed = role === "Admin";
  console.log(`ចូល Child '${childPath}' (Role=${role}) => ${allowed ? "អនុញ្ញាត" : "បដិសេធ! ត្រូវតែជា Admin"}`);
  return allowed;
}

canActivateChild("User", "/rooms/add");
canActivateChild("Admin", "/rooms/add");
```

**លទ្ធផល Output (TypeScript):**
```text
ចូល Child '/rooms/add' (Role=User)=> បដិសេធ! ត្រូវតែជា Admin
ចូល Child '/rooms/add' (Role=Admin)=> អនុញ្ញាត
```

### មេរៀនទី ៤៨ — Route Guard: CanLoad / CanMatch (ហាមមិនឱ្យទាញ Lazy Chunk មកកុំព្យូទ័រ)

ខុសពី `CanActivate` (ដែលទាញកូដទំព័រនោះមក Browser រួចហើយទើបបិទមិនឱ្យបើក) — **`CanLoad` (ឬ `canMatch` ក្នុង Angular ថ្មី)** នឹង **មិនឱ្យ Browser ទាញ Bundle ឯកសារនោះមកសោះឡើយ** ប្រសិនបើ User គ្មានសិទ្ធិ Login!

```typescript
function canLoadModule(isLoggedIn: boolean, moduleName: string): boolean {
  if (!isLoggedIn) {
    console.log(`CanLoad => false: រារាំងការទាញ ${moduleName} Chunk (សន្សំ Bandwidth & សុវត្ថិភាព)`);
    return false;
  }
  console.log(`CanLoad => true: ទាញ ${moduleName} មកបើក!`);
  return true;
}

canLoadModule(false, "AdminFinanceModule");
```

**លទ្ធផល Output (TypeScript):**
```text
CanLoad => false: រារាំងការទាញ AdminFinanceModule Chunk (សន្សំ Bandwidth & សុវត្ថិភាព)
```

---

## ផ្នែកទី ៨៖ Reactive Forms កម្រិតខ្ពស់ (#49–#59)

### មេរៀនទី ៤៩ — ណែនាំ Reactive Forms: FormBuilder, FormGroup & FormControl

សម្រាប់ Form ធំៗ និងស្មុគស្មាញក្នុងការងារពិត គេប្រើ **Reactive Forms (`ReactiveFormsModule`)** ព្រោះតម្លៃ និងលក្ខខណ្ឌទាំងអស់ត្រូវបានគ្រប់គ្រងនៅក្នុង `.ts` ងាយស្រួលតេស្ត និងបត់បែន!
- Inject `constructor(private fb: FormBuilder)`
- បង្កើត Form៖ `this.bookingForm = this.fb.group({ roomId: [''], guestEmail: [''] })`
- ភ្ជាប់ទៅ HTML៖ `<form [formGroup]="bookingForm" (ngSubmit)="addBooking()">` និង `<input formControlName="guestEmail" />`

```typescript
interface FormCtrl { value: any; valid: boolean; }

function createGroup(fields: Record<string, any>): Record<string, FormCtrl> {
  const grp: Record<string, FormCtrl> = {};
  Object.keys(fields).forEach((k) => (grp[k] = { value: fields[k], valid: true }));
  return grp;
}

const bookingForm = createGroup({ roomId: "205", guestName: "Pheaktra", guestEmail: "pheaktra@vy.com" });
console.log("តម្លៃក្នុង Reactive FormGroup:", bookingForm);
```

**លទ្ធផល Output (TypeScript):**
```text
តម្លៃក្នុង Reactive FormGroup: {"roomId":{"value":"205","valid":true},"guestName":{"value":"Pheaktra","valid":true},"guestEmail":{"value":"pheaktra@vy.com","valid":true}}
```

### មេរៀនទី ៥០ — ការប្រើ Reactive Forms ជាមួយ Angular Material Input & Datepicker

ប្រើ `<mat-form-field appearance="outline">`, `<input matInput formControlName="guestName" />`, `<mat-datepicker>`, និង `<mat-expansion-panel>` ដើម្បីឱ្យ Form កក់បន្ទប់សណ្ឋាគារស្អាតដូចប្រព័ន្ធ Enterprise!

```typescript
const bookingPayload = {
  roomId: "Suite-301",
  checkinDate: "2026-12-30",
  checkoutDate: "2027-01-02",
  guestName: "Leng Sopheaktra"
};

console.log("ទិន្នន័យកក់បន្ទប់ Material Form:", bookingPayload);
```

**លទ្ធផល Output (TypeScript):**
```text
ទិន្នន័យកក់បន្ទប់ Material Form: {"roomId":"Suite-301","checkinDate":"2026-12-30","checkoutDate":"2027-01-02","guestName":"Leng Sopheaktra"}
```

### មេរៀនទី ៥១ — Nested FormGroup៖ FormGroup នៅក្នុង FormGroup (address: { city, zip })

ពេល JSON របស់ API មាន Object ក្នុង Object ដូចជា `address: { addressLine1, city, state }` យើងបង្កើត Nested `address: this.fb.group({ ... })` នៅក្នុង `bookingForm` ហើយភ្ជាប់ក្នុង HTML ដោយ **`formGroupName="address"`**!

```typescript
const bookingWithAddress = {
  guestName: "Sopheaktra",
  address: {
    addressLine1: "St. 271",
    city: "Phnom Penh",
    country: "Cambodia",
    zipCode: "12000"
  }
};

console.log("Nested FormGroup JSON ផ្ញើទៅ Backend:", JSON.stringify(bookingWithAddress, null, 2));
```

**លទ្ធផល Output (TypeScript):**
```text
Nested FormGroup JSON ផ្ញើទៅ Backend: {
  "guestName": "Sopheaktra",
  "address": {
    "addressLine1": "St. 271",
    "city": "Phnom Penh",
    "country": "Cambodia",
    "zipCode": "12000"
  }
}
```

### មេរៀនទី ៥២ — Dynamic Forms ដោយ FormArray (ចុចប៊ូតុង + បន្ថែមឈ្មោះភ្ញៀវច្រើននាក់)

**`FormArray` (`this.fb.array([...])`)** ប្រើសម្រាប់បង្កើតជួរ Input ដែលអាចចុចប៊ូតុង **«បន្ថែមភ្ញៀវ» (`guests.push(...)`)** ឬ **«លុបភ្ញៀវ» (`guests.removeAt(i)`)** បានគ្មានដែនកំណត់!

```typescript
const guests: Array<{ guestName: string; age: number }> = [
  { guestName: "Pheaktra", age: 21 }
];

// addGuest() -> FormArray.push(...)
guests.push({ guestName: "Kosal", age: 22 });
guests.push({ guestName: "Dara", age: 20 });
console.log("ក្រោយ addGuest (FormArray):", guests);

// removeGuest(1) -> FormArray.removeAt(1)
guests.splice(1, 1);
console.log("ក្រោយលុបជួរទី 1:", guests);
```

**លទ្ធផល Output (TypeScript):**
```text
ក្រោយ addGuest (FormArray): [{"guestName":"Pheaktra","age":21},{"guestName":"Kosal","age":22},{"guestName":"Dara","age":20}]
ក្រោយលុបជួរទី 1: [{"guestName":"Pheaktra","age":21},{"guestName":"Dara","age":20}]
```

### មេរៀនទី ៥៣ — Built-in Validators ក្នុង Reactive Forms (Validators.required, minLength, email)

ដាក់ច្បាប់ផ្ទៀងផ្ទាត់ភ្លាមៗក្នុង `FormBuilder`៖
`guestName: ['', [Validators.required, Validators.minLength(5)]]`
`guestEmail: ['', [Validators.required, Validators.email]]`
- **ពិសេស៖** ប្រើ `{ updateOn: 'blur' }` បើចង់ឱ្យវាលោត Error តែពេលគេវាយហើយចុចចេញ (កុំឱ្យលោតក្រហមភ្លាមៗពេលទើបវាយអក្សរ ១ តួ)!

```typescript
function validateGuest(name: string, email: string): string[] {
  const errs: string[] = [];
  if (!name || name.length < 5) errs.push("guestName ត្រូវមានយ៉ាងតិច 5 តួ");
  if (!email.includes("@")) errs.push("guestEmail មិនត្រឹមត្រូវតាមទម្រង់ Email");
  return errs;
}

console.log("តេស្តខុស:", validateGuest("Ali", "badmail"));
console.log("តេស្តត្រូវ:", validateGuest("Sopheaktra", "p@vy.com"));
```

**លទ្ធផល Output (TypeScript):**
```text
តេស្តខុស: ["guestName ត្រូវមានយ៉ាងតិច 5 តួ","guestEmail មិនត្រឹមត្រូវតាមទម្រង់ Email"]
តេស្តត្រូវ: []
```

### មេរៀនទី ៥៤ — ការសម្អាត Reactive Form និងអានទិន្នន័យបិទ Disable (getRawValue & reset)

- `this.bookingForm.value` ៖ មិនរាប់បញ្ចូល Field ណាដែលត្រូវបាន `{ disabled: true }` (ដូច `roomId`) ទេ។
- **`this.bookingForm.getRawValue()`** ៖ ទាញយកតម្លៃ **ទាំងអស់រួមទាំង Field ដែល Disabled** ដើម្បីផ្ញើទៅ API!
- `this.bookingForm.reset({ roomId: '2', guestName: '' })` ៖ សម្អាត Form ក្រោយ Submit។

```typescript
const formWithDisabled = {
  roomId: { value: "205", disabled: true },
  guestName: { value: "Sopheaktra", disabled: false }
};

const rawValue = { roomId: formWithDisabled.roomId.value, guestName: formWithDisabled.guestName.value };
console.log("getRawValue() ទាញបានទាំង Disabled roomId:", rawValue);
```

**លទ្ធផល Output (TypeScript):**
```text
getRawValue() ទាញបានទាំង Disabled roomId: {"roomId":"205","guestName":"Sopheaktra"}
```

### មេរៀនទី ៥៥ — Control-Level Validation & Error Messages ក្នុង Angular Material

ចាប់យកកំហុសជាក់លាក់របស់ Control នីមួយៗក្នុង HTML ដោយ `<mat-error *ngIf="bookingForm.get('guestEmail')?.hasError('email')">` ដើម្បីបង្ហាញសារប្រាប់អ្នកប្រើចំចំណុច!

```typescript
const controlErrors: Record<string, boolean> = { required: false, minlength: true };
if (controlErrors["minlength"]) {
  console.log("<mat-error>: សូមបញ្ចូលយ៉ាងតិច 5 តួអក្សរ!");
}
```

**លទ្ធផល Output (TypeScript):**
```text
<mat-error>: សូមបញ្ចូលយ៉ាងតិច 5 តួអក្សរ!
```

### មេរៀនទី ៥៦ — ការបញ្ចូលទិន្នន័យ Edit ចូល Form ដោយ setValue() និង patchValue()

ពេលចុចប៊ូតុង **Edit** ដើម្បីយកទិន្នន័យចាស់មកបង្ហាញក្នុង Form៖
- **`setValue({...})`** ៖ បង្ខំឱ្យអ្នកដាក់ **គ្រប់ Fields ទាំងអស់ 100%** (បើខ្វះ ១ Field វានឹង Error!)។
- **`patchValue({ guestEmail: 'new@mail.com' })`** ៖ អាចកែតែ **១ ឬ ២ Fields ដែលត្រូវការ** ដោយមិនបាច់ដាក់គ្រប់ Fields ទេ — **ងាយប្រើជាង និងពេញនិយមជាង!**

```typescript
let bookingData = { roomId: "101", guestName: "Sopheaktra", guestEmail: "old@mail.com" };
// ប្រើ patchValue កែតែ guestEmail ១ ប៉ុណ្ណោះ
const patch = { guestEmail: "pheaktra.dev@gmail.com" };
bookingData = { ...bookingData, ...patch };
console.log("ក្រោយ patchValue():", bookingData);
```

**លទ្ធផល Output (TypeScript):**
```text
ក្រោយ patchValue(): {"roomId":"101","guestName":"Sopheaktra","guestEmail":"pheaktra.dev@gmail.com"}
```

### មេរៀនទី ៥៧ — valueChanges Observable & updateOn ('change' | 'blur' | 'submit')

`this.bookingForm.valueChanges` គឺជា **RxJS Observable** ដែលបាញ់ទិន្នន័យមករាល់ពេលអ្នកប្រើវាយកែក្នុង Form (ល្អបំផុតសម្រាប់ **Auto-Save Draft** ឬ Search Bar ជាមួយ `debounceTime` និង `updateOn: 'blur'`)!

```typescript
const valueChanges$ = of(
  { guestName: "Ph" },
  { guestName: "Pheaktra" }
);

valueChanges$.subscribe((val) => console.log("valueChanges Observable បាញ់ទិន្នន័យថ្មី:", val));
```

**លទ្ធផល Output (TypeScript):**
```text
valueChanges Observable បាញ់ទិន្នន័យថ្មី: {"guestName":"Ph"}
valueChanges Observable បាញ់ទិន្នន័យថ្មី: {"guestName":"Pheaktra"}
```

### មេរៀនទី ៥៨ — RxJS switchMap / mergeMap / exhaustMap ជាមួយ Form valueChanges

ពេល `valueChanges` ហៅ API ស្វែងរកទំនិញរាល់ពេលវាយអក្សរ ត្រូវប្រើ Operators ត្រឹមត្រូវ (ជំនួសការដាក់ `.subscribe()` ក្នុង `.subscribe()`)៖
- **`switchMap`** ៖ បោះបង់ API Request ចាស់ភ្លាម យកតែពាក្យ Search ចុងក្រោយបំផុត (**ល្អបំផុតសម្រាប់ប្រអប់ Search!**)
- **`mergeMap`** ៖ រត់ទាញគ្រប់ Request ទាំងអស់ព្រមគ្នា
- **`exhaustMap`** ៖ រង់ចាំ Request មុនចប់សិន ទើបព្រមទទួលការចុចថ្មី (ការពារចុច Submit បង់លុយផ្ទួនៗ ២ ដង!)

```typescript
const searchInputs = ["O", "Or", "Oreo Frappe"];
const latestOnly = searchInputs[searchInputs.length - 1];
console.log("switchMap លុប Request មុនៗ ហើយបាញ់ API តែពាក្យចុងក្រោយ:", latestOnly);
```

**លទ្ធផល Output (TypeScript):**
```text
switchMap លុប Request មុនៗ ហើយបាញ់ API តែពាក្យចុងក្រោយ: Oreo Frappe
```

### មេរៀនទី ៥៩ — Custom Validator ក្នុង Reactive Forms (ហាមដាក់តួអក្សរពិសេស & ឆែកថ្ងៃ Check-out > Check-in)

យើងអាចសរសេរ Class/Function **`CustomValidator`** ផ្ទាល់ខ្លួនសម្រាប់ Reactive Forms៖
1. Control Validator ៖ ហាមដាក់តួអក្សរ `*` ឬពាក្យ `test` ក្នុងឈ្មោះ។
2. Cross-Field Form Validator ៖ ប្រៀបធៀបថ្ងៃ `checkoutDate` និង `checkinDate` — បើ Check-out មុន Check-in ត្រូវបង្ហាញ Error `{ invalidDate: true }`!

```typescript
function validateDates(checkin: string, checkout: string): { invalidDate: boolean } | null {
  const d1 = new Date(checkin).getTime();
  const d2 = new Date(checkout).getTime();
  if (d2 <= d1) return { invalidDate: true };
  return null;
}

console.log("ករណីថ្ងៃខុស (Dec 30 -> Dec 28):", validateDates("2026-12-30", "2026-12-28"));
console.log("ករណីថ្ងៃត្រូវ (Dec 30 -> Jan 02):", validateDates("2026-12-30", "2027-01-02"));
```

**លទ្ធផល Output (TypeScript):**
```text
ករណីថ្ងៃខុស (Dec 30 -> Dec 28): {"invalidDate":true}
ករណីថ្ងៃត្រូវ (Dec 30 -> Jan 02): null
```

---

## ផ្នែកទី ៩៖ Guards កម្រិតខ្ពស់, Custom Pipe, Testing & CI/CD Deploy (#60–#68)

### មេរៀនទី ៦០ — CanDeactivate Guard (សួរបញ្ជាក់មុនចាកចេញពី Form ដែលមិនទាន់ Save)

**`CanDeactivate`** ការពារអ្នកប្រើកុំឱ្យច្រឡំចុចប្តូរទំព័រ ខណៈពេលកំពុងវាយ Form មិនទាន់បានចុច Submit (`pristine === false`)!
- បើ Form នៅស្អាត (`pristine: true`) ➔ ឱ្យចេញធម្មតា។
- បើកែហើយមិនទាន់ Save ➔ លោតសារ Confirm ឬ MatSnackBar សួរបញ្ជាក់សិន!

```typescript
function canDeactivateForm(isPristine: boolean, userConfirmed: boolean): boolean {
  if (isPristine) return true;
  console.log("ព្រមាន៖ អ្នកមានទិន្នន័យមិនទាន់បានរក្សាទុក! ចង់ចាកចេញមែនទេ?");
  return userConfirmed;
}

console.log("Form កែហើយ តែមិនព្រមចេញ =>", canDeactivateForm(false, false));
console.log("Form ស្អាតគ្មានកែអ្វី =>", canDeactivateForm(true, false));
```

**លទ្ធផល Output (TypeScript):**
```text
ព្រមាន៖ អ្នកមានទិន្នន័យមិនទាន់បានរក្សាទុក! ចង់ចាកចេញមែនទេ?
Form កែហើយ តែមិនព្រមចេញ => false
Form ស្អាតគ្មានកែអ្វី => true
```

### មេរៀនទី ៦១ — ការបង្កើត Custom Pipe ផ្ទាល់ខ្លួន (`ng g p filter` — ច្រោះតាមតម្លៃបន្ទប់)

បង្កើត Custom Pipe ដោយ `@Pipe({ name: 'filter' })` អនុវត្ត `PipeTransform` ជាមួយ `transform(rooms, price)` ដើម្បីច្រោះតារាងបន្ទប់ភ្លាមៗក្នុង HTML៖ `rooms | filter : priceFilter`!

```typescript
class FilterPricePipe {
  transform(rooms: Array<{ name: string; price: number }>, maxPrice: number) {
    return rooms.filter((r) => r.price <= maxPrice);
  }
}

const pipe = new FilterPricePipe();
const allRooms = [
  { name: "Standard", price: 45 },
  { name: "Deluxe", price: 80 },
  { name: "VIP Suite", price: 180 }
];

console.log("ប្រើ Custom Pipe | filter:100 =>", pipe.transform(allRooms, 100));
```

**លទ្ធផល Output (TypeScript):**
```text
ប្រើ Custom Pipe | filter:100 => [{"name":"Standard","price":45},{"name":"Deluxe","price":80}]
```

### មេរៀនទី ៦២ — Resolve Guard (Pre-fetch ទិន្នន័យពី API មុនពេលបើកទំព័រឱ្យឃើញ)

**`Resolve` Guard** ទាញយកទិន្នន័យពី API ឱ្យរួចរាល់ជាមុនសិន មុននឹង Angular បើកបង្ហាញផ្ទាំង Component នៅលើអេក្រង់ — ជួយកុំឱ្យអ្នកប្រើឃើញអេក្រង់ទទេរលោងរង់ចាំទិន្នន័យ!

```typescript
function roomResolver(): Observable<string[]> {
  return of(["Room 101 (Ready)", "Room 102 (Ready)"]);
}

roomResolver().subscribe((resolvedData) => {
  console.log("Resolve Guard ទាញទិន្នន័យរួចរាល់មុនបើកទំព័រ:", resolvedData);
});
```

**លទ្ធផល Output (TypeScript):**
```text
Resolve Guard ទាញទិន្នន័យរួចរាល់មុនបើកទំព័រ: ["Room 101 (Ready)","Room 102 (Ready)"]
```

### មេរៀនទី ៦៣ — Global Error Handling (`implements ErrorHandler` — ចាប់គ្រប់ Errors ទូទាំង App)

បង្កើត Class `GlobalErrorHandler implements ErrorHandler` រួចចុះឈ្មោះ `{ provide: ErrorHandler, useClass: GlobalErrorHandler }` ដើម្បីចាប់យករាល់ Error ដែលកើតឡើងគ្រប់ទំព័រផ្ញើទៅកាន់ Error Log Server!

```typescript
class GlobalErrorHandler {
  handleError(error: any): void {
    console.log("[GLOBAL ERROR HANDLER] ចាប់បានកំហុស & បញ្ជូន Log:", error.message || error);
  }
}

new GlobalErrorHandler().handleError(new Error("Cannot read properties of undefined"));
```

**លទ្ធផល Output (TypeScript):**
```text
[GLOBAL ERROR HANDLER] ចាប់បានកំហុស & បញ្ជូន Log: Cannot read properties of undefined
```

### មេរៀនទី ៦៤ — ការតេស្តកូដស្វ័យប្រវត្តិក្នុង Angular (Testing Basics: Jasmine & Karma / ng test)

រាល់ Component និង Service ដែលបង្កើតដោយ Angular CLI តែងមានឯកសារ `.spec.ts` មកជាមួយ (ដូច `category-service.spec.ts` ក្នុង Project របស់អ្នក!)។
- ប្រើ **`Jasmine`** (`describe`, `it`, `expect(...).toBe(...)`) និង Run ដោយ **`ng test`** នៅលើ Karma!

```typescript
function addTest(a: number, b: number): number { return a + b; }
const expected = 5;
const actual = addTest(2, 3);
console.log(`Jasmine expect(add(2,3)).toBe(5) => ${actual === expected ? "PASS ✓" : "FAIL ✗"}`);
```

**លទ្ធផល Output (TypeScript):**
```text
Jasmine expect(add(2,3)).toBe(5)=> PASS ✓
```

### មេរៀនទី ៦៥ — សរសេរ Unit Test ដំបូង (First Test: CalculatorService)

សរសេរ Test Case ផ្ទៀងផ្ទាត់ Service គណនាលេខ៖ `describe('CalculatorService', () => { it('should add 2 numbers', ...) })` ដើម្បីប្រាកដថាមិនមានអ្នកណាកែកូដធ្វើឱ្យខូចរូបមន្តឡើយ!

```typescript
class CalculatorService {
  add = (a: number, b: number) => a + b;
  subtract = (a: number, b: number) => a - b;
}

const calc = new CalculatorService();
console.log("Test add(2, 2) === 4      :", calc.add(2, 2) === 4 ? "PASS ✓" : "FAIL");
console.log("Test subtract(5, 2) === 3 :", calc.subtract(5, 2) === 3 ? "PASS ✓" : "FAIL");
```

**លទ្ធផល Output (TypeScript):**
```text
Test add(2, 2) === 4      : PASS ✓
Test subtract(5, 2) === 3 : PASS ✓
```

### មេរៀនទី ៦៦ — ការតេស្ត Component និង Service ដោយ TestBed

ក្នុង Angular គេប្រើ **`TestBed.configureTestingModule({ declarations: [...], providers: [...] })`** ដើម្បីសាកល្បង Component, Inject Service ក្លែងក្លាយ, និងចាប់ HTML DOM (`fixture.detectChanges()`) ដោយមិនបាច់បើក Server!

```typescript
const mockTestBed = { component: "RoomsComponent", created: true, titleText: "Hotel Inventory" };
console.log("TestBed.createComponent => created:", mockTestBed.created, "| title:", mockTestBed.titleText);
```

**លទ្ធផល Output (TypeScript):**
```text
TestBed.createComponent => created: true | title: Hotel Inventory
```

### មេរៀនទី ៦៧ — Build Production (ng build) និង Deploy វេបសាយឡើង Netlify / Vercel

ពេលធ្វើវេបសាយ Angular រួចរាល់ យើងមិនយក Folder `src` ធំរាប់រយ MB ទៅបង្ហោះទេ៖
1. វាយ **`ng build`** (Angular បង្ហាប់កូដចេញជាឯកសារ HTML/CSS/JS ស្អាតនៅក្នុង Folder `dist/.../browser`)។
2. ដាក់ File `_redirects` (`/* /index.html 200`) ដើម្បីឱ្យ SPA Routing ដើរគ្រប់ URL ពេល Refresh!
3. Deploy ឡើង **Netlify** ឬ **Vercel** ដោយឥតគិតថ្លៃ!

```typescript
const buildStats = { command: "ng build", outputDir: "dist/hotelinventoryapp/browser", bundleSizeKB: 245 };
console.log("Production Build Output:", buildStats);
```

**លទ្ធផល Output (TypeScript):**
```text
Production Build Output: {"command":"ng build","outputDir":"dist/hotelinventoryapp/browser","bundleSizeKB":245}
```

### មេរៀនទី ៦៨ — ស្វ័យប្រវត្តិកម្ម CI/CD ដោយ GitHub Actions (Build, Test & Deploy ស្វ័យប្រវត្តិ)

នៅមេរៀនចុងក្រោយក្នុងវីដេអូ ១៧.៥ ម៉ោង Bro/Santosh បង្ហាញពីការបង្កើត `.github/workflows/ci.yml`៖
រាល់ពេលអ្នក `git push` កូដឡើង GitHub ➔ GitHub នឹងបើកម៉ាស៊ីន Ubuntu ដោយស្វ័យប្រវត្តិ ➔ `npm ci` ➔ `ng test` ➔ `ng build` ➔ Deploy ឡើង Netlify ដោយមិនបាច់ធ្វើដោយដៃឡើយ!

```typescript
const workflowSteps = [
  "1. actions/checkout@v4",
  "2. npm ci (ដំឡើង Packages)",
  "3. npx ng test --watch=false --browsers=ChromeHeadless",
  "4. npx ng build",
  "5. Deploy dist/ ទៅ Netlify / Vercel ស្វ័យប្រវត្តិ!"
];
workflowSteps.forEach((s) => console.log(s));
```

**លទ្ធផល Output (TypeScript):**
```text
1. actions/checkout@v4
2. npm ci (ដំឡើង Packages)
3. npx ng test --watch=false --browsers=ChromeHeadless
4. npx ng build
5. Deploy dist/ ទៅ Netlify / Vercel ស្វ័យប្រវត្តិ!
```

---

## ផ្នែកទី ១០៖ Angular សម័យថ្មី (Signals, @for, Standalone & POS Capstone)

### មេរៀនទី ៦៩ — Angular Signals (signal(), computed(), effect() — អនាគតនៃ Angular!)

ចាប់ពី Angular 17–19+ មក Angular មានមុខងារ **Signals** ដែលលឿន និងងាយស្រួលជាង RxJS BehaviorSubject៖
- **`count = signal(1)`** ៖ បង្កើតតម្លៃ Reactive (អានដោយ `count()`, កែដោយ `count.set(5)` ឬ `count.update(v => v + 1)`)
- **`total = computed(() => price() * qty())`** ៖ គណនាតម្លៃថ្មីដោយស្វ័យប្រវត្តិរាល់ពេល `price` ឬ `qty` ផ្លាស់ប្តូរ!

```typescript
function makeSignal<T>(init: T) {
  let val = init;
  const fn = () => val;
  fn.set = (next: T) => { val = next; };
  fn.update = (updater: (cur: T) => T) => { val = updater(val); };
  return fn;
}

const price = makeSignal(4.20);
const qty = makeSignal(1);
const subTotal = () => (price() * qty()).toFixed(2); // computed(() => price() * qty())

console.log(`ដើម (qty=${qty()}): $${subTotal()}`);
qty.update((q) => q + 2);
console.log(`ក្រោយចុច +2 (qty=${qty()}): $${subTotal()}`);
```

**លទ្ធផល Output (TypeScript):**
```text
ដើម (qty=1): $4.20
ក្រោយចុច +2 (qty=3): $12.60
```

### មេរៀនទី ៧០ — New Control Flow Syntax ក្នុង Angular 17+ (@if, @for, @switch, @defer)

ក្នុង Angular សម័យថ្មី អ្នកអាចសរសេរ **`@if` និង `@for`** ក្នុង `.html` បានដោយផ្ទាល់ស្អាតជាង `*ngIf` / `*ngFor` ចាស់ ហើយ `@for` មាន `track item.pro_id` ជួយបង្កើនល្បឿន Render តារាងទ្វេដង!

```html
@if (lsProduct.length > 0) {
  @for (item of lsProduct; track item.pro_id) {
    <div class="card">{{ item.proname }} - ${{ item.price }}</div>
  }
} @else {
  <p>កំពុងទាញទិន្នន័យ...</p>
}
```

```typescript
const lsProduct = [
  { pro_id: 56, proname: "Oreo Frappe", price: 4.20 },
  { pro_id: 57, proname: "Iced Latte", price: 2.50 }
];

if (lsProduct.length > 0) {
  lsProduct.forEach((p) => console.log(`@for track #${p.pro_id}: ${p.proname} ($${p.price.toFixed(2)})`));
}
```

**លទ្ធផល Output (TypeScript):**
```text
@for track #56: Oreo Frappe ($4.20)
@for track #57: Iced Latte ($2.50)
```

### មេរៀនទី ៧១ — Standalone Components (គ្មាន NgModule) & inject() Function

ក្នុង Project `SW20Final` របស់អ្នកនៅសាលា គឺប្រើ **Standalone Components**៖
- គ្មាន `app.module.ts` ទៀតទេ! Component នីមួយៗ Import អ្វីដែលខ្លួនត្រូវការ (`imports: [CommonModule, FormsModule]`) ដោយផ្ទាល់ក្នុង `@Component({ ... })`។
- ប្រើ **`private cateService = inject(CategoryService);`** ជំនួស `constructor(...)` បានយ៉ាងខ្លីស្អាត (ក៏ជាអ្វីដែល `category-service.ts` ក្នុងរូបភាព VS Code របស់អ្នកបានណែនាំដែរ!)។

```typescript
// របៀប inject() សម័យថ្មីក្នុង Angular 17–19+
class CategoryService {
  GetApiCategory() { return ["Coffee", "Frappe", "Tea"]; }
}

function inject<T>(Svc: new () => T): T { return new Svc(); }

class PosStandaloneComponent {
  private cateService = inject(CategoryService);

  ngOnInit(): void {
    console.log("ប្រើ inject() ទាញ Categories:", this.cateService.GetApiCategory());
  }
}

new PosStandaloneComponent().ngOnInit();
```

**លទ្ធផល Output (TypeScript):**
```text
ប្រើ inject() ទាញ Categories: ["Coffee","Frappe","Tea"]
```

### មេរៀនទី ៧២ — ការភ្ជាប់ Angular ទៅ Backend API ពិតប្រាកដ (Environments & CORS Fix)

ពេលភ្ជាប់ Angular (`http://localhost:4200`) ទៅ API ខាងក្រៅ (ដូច `https://mouyriel.com/api` ឬ C#/.NET Backend)៖
1. ដាក់ Base URL ក្នុង `environments/environment.ts` (`apiUrl: 'https://mouyriel.com/api'`)។
2. បើជួប **CORS Error** ពេល Run Localhost៖ បង្កើត `proxy.conf.json` បង្វែរ `/api` ទៅ Backend ហើយ Run ដោយ `ng serve --proxy-config proxy.conf.json` (ឬបើក `Access-Control-Allow-Origin` នៅ Backend)!

```typescript
const environment = {
  production: false,
  apiUrl: "https://mouyriel.com/api",
  cateCode: "Pheaktra"
};

console.log(`Category Endpoint: ${environment.apiUrl}/category/${environment.cateCode}`);
console.log(`Product Endpoint : ${environment.apiUrl}/product/choronai`);
```

**លទ្ធផល Output (TypeScript):**
```text
Category Endpoint: https://mouyriel.com/api/category/Pheaktra
Product Endpoint : https://mouyriel.com/api/product/choronai
```

### មេរៀនទី ៧៣ — ⭐ Angular Full-Stack Capstone៖ ប្រព័ន្ធ POS (CategoryService + ProductService + Cart)

**Capstone Project** បញ្ចប់វគ្គ Angular ទាំង ៧៣ មេរៀន! រួមបញ្ចូលកូដ `SW20Final` របស់អ្នកជាមួយស្តង់ដារ Angular ពេញលេញ៖
1. `CategoryService` + `ProductService` (`@Injectable`, `Observable`, `.pipe(map, catchError)`)
2. `PosComponent.ngOnInit()` ហៅ `loadCategory()` & `bindProduct()`
3. ច្រោះផលិតផលតាម Category + បន្ថែមចូល Cart + គណនាវិក្កយបត្រសរុបជា `$` និង `៛`!

```typescript
interface CategoryDto { cateid: number; catename: string; }
interface ProductDto { pro_id: number; cateid: number; proname: string; price: number; discount: number; }

class PosApiService {
  getCategories(): Observable<{ success: boolean; data: CategoryDto[] }> {
    return of({ success: true, data: [{ cateid: 163, catename: "Frappe" }, { cateid: 164, catename: "Coffee" }] });
  }
  getProducts(): Observable<{ success: boolean; data: ProductDto[] }> {
    return of({
      success: true,
      data: [
        { pro_id: 56, cateid: 163, proname: "Oreo Frappe", price: 4.20, discount: 10 },
        { pro_id: 57, cateid: 164, proname: "Iced Latte", price: 2.50, discount: 0 }
      ]
    });
  }
}

class PosComponent {
  lsCategory: CategoryDto[] = [];
  lsProduct: ProductDto[] = [];
  cart: Array<ProductDto & { qty: number }> = [];

  constructor(private api: PosApiService) {}

  ngOnInit(): void {
    this.api.getCategories().pipe(map((r) => r.data ?? [])).subscribe((d) => (this.lsCategory = d));
    this.api.getProducts().pipe(map((r) => r.data ?? [])).subscribe((d) => (this.lsProduct = d));
    console.log("Categories:", this.lsCategory.map((c) => c.catename));
    console.log("Products  :", this.lsProduct.map((p) => p.proname));
  }

  addToCart(proId: number, qty: number): void {
    const prod = this.lsProduct.find((p) => p.pro_id === proId);
    if (prod) this.cart = [...this.cart, { ...prod, qty }];
  }

  printBill(): void {
    const total = this.cart.reduce((s, x) => s + x.price * (1 - x.discount / 100) * x.qty, 0);
    console.log("=== វិក្កយបត្រ ANGULAR POS ===");
    this.cart.forEach((c) => console.log(`${c.proname} x${c.qty} (-${c.discount}%)`));
    console.log(`សរុបត្រូវបង់: $${total.toFixed(2)} (${(Math.round(total * 4050 / 100) * 100).toLocaleString()} ៛)`);
  }
}

const pos = new PosComponent(new PosApiService());
pos.ngOnInit();
pos.addToCart(56, 2);
pos.addToCart(57, 1);
pos.printBill();
```

**លទ្ធផល Output (TypeScript):**
```text
Categories: ["Frappe","Coffee"]
Products  : ["Oreo Frappe","Iced Latte"]
=== វិក្កយបត្រ ANGULAR POS ===
Oreo Frappe x2 (-10%)
Iced Latte x1 (-0%)
សរុបត្រូវបង់: $10.06 (40,700 ៛)
```
