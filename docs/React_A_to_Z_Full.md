# មេរៀន React.js Beginner to Pro & React 19 + TypeScript ជាភាសាខ្មែរ (៤០ មេរៀនពេញ)
> បកប្រែ និងពន្យល់លម្អិតពី **SuperSimpleDev — React Tutorial Full Course (11.5h)** (`https://www.youtube.com/watch?v=TtPXvEcE11E`) + **React 19, TypeScript, Hooks, TanStack Query, Auth & AI**

---

## ផ្នែកទី ១៖ មូលដ្ឋាន React, JSX, Components & Props (#1–#10)

### មេរៀនទី ១ — ស្គាល់ React.js (ហេតុអ្វីក្រុមហ៊ុនធំៗប្រើ React? Virtual DOM vs Vanilla JS)

**React.js** គឺជា Library JavaScript លេខ ១ របស់ Meta (Facebook) សម្រាប់បង្កើត User Interface (UI) ដែលបែងចែកទំព័រ Web ជាផ្នែកតូចៗហៅថា **Components** (ដូចតុក្កតា Lego)។

| លក្ខណៈ | Vanilla JS (HTML+DOM) | React.js (Declarative UI) |
| :--- | :--- | :--- |
| **របៀបកែ UI** | សរសេរ `document.querySelector()` ម្តងមួយៗ | ប្តូរ State ➔ React Update DOM ដោយស្វ័យប្រវត្តិ |
| **ល្បឿន** | កែ DOM ផ្ទាល់អាចយឺតពេលទិន្នន័យច្រើន | ប្រើ **Virtual DOM** ប្រៀបធៀប (Diffing) កែតែចំណុចប្រែប្រួល |
| **ការប្រើឡើងវិញ** | ពិបាក Copy-Paste HTML | សរសេរ `<ProductCard />` ១ ដង ប្រើបានរាប់រយកន្លែង |

```mermaid
flowchart LR
  A["JSX Component (<App />)"] --> B["Virtual DOM Tree"]
  B -- "Diffing (រកតែចំណុចប្តូរ)" --> C["Real Browser DOM"]
```

```tsx
function WelcomeBanner() {
  const stack = "React 19 + Vite";
  return (
    <div style={{ padding: "12px", borderRadius: "10px", background: "#eff6ff" }}>
      <h2>សួស្តី React.js! 🚀</h2>
      <p>បង្កើត UI ដោយ Components ជាមួយ {stack}</p>
    </div>
  );
}

const out = render(<WelcomeBanner />);
console.log("Rendered HTML:", out);
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Rendered HTML: <div style="padding:12px;border-radius:10px;background:#eff6ff"><h2>សួស្តី React.js! 🚀</h2><p>បង្កើត UI ដោយ Components ជាមួយ React 19 + Vite</p></div>
```

### មេរៀនទី ២ — ចាប់ផ្តើម React ដំបូង (`createRoot`, `render()` & Elements)

រាល់កម្មវិធី React ទាំងអស់ចាប់ផ្តើមដោយការចាប់ `<div id="root"></div>` នៅក្នុង HTML ហើយប្រើ **`createRoot(container).render(...)`** ដើម្បីបង្ហាញ React Element ទៅលើអេក្រង់។
- **`React`** ទទួលខុសត្រូវលើការបង្កើត UI & State
- **`ReactDOM`** (`createRoot`) ទទួលខុសត្រូវលើការគូរ UI ចូល Browser DOM។

```tsx
const container = { id: "root" };
const buttonEl = (
  <button className="buy-btn" type="button">
    ទិញកាហ្វេ ($2.50)
  </button>
);

const root = createRoot(container);
const html = root.render(buttonEl);
console.log("Mounted into #root:", html);
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Mounted into #root: <button class="buy-btn" type="button">ទិញកាហ្វេ ($2.50)</button>
```

### មេរៀនទី ៣ — ច្បាប់ JSX (`{expression}`, `className`, Self-closing & Fragment `<>...</>`)

**JSX (JavaScript XML)** អនុញ្ញាតឱ្យសរសេរ HTML នៅក្នុង JavaScript ដោយផ្ទាល់ ប៉ុន្តែមានច្បាប់សំខាន់ ៤ យ៉ាង៖
1. ត្រូវ Return **Root Element តែ ១ គត់** (ប្រើ Fragment **`<>...</>`** ដើម្បីរុំដោយមិនបង្កើត `<div>` លើស)
2. ប្រើ **`className`** ជំនួស `class`
3. ដាក់ **`{...}`** ដើម្បីសរសេរ JavaScript Expression (គណនាលេខ, អថេរ)
4. គ្រប់ Tag ត្រូវបិទជានិច្ច ឧ. `<img />`, `<input />`, `<br />`!

```tsx
function PosReceiptHeader() {
  const shopName = "KhmerDev Café";
  const price = 4.20;
  const qty = 2;

  return (
    <>
      <h3 className="shop-title">{shopName}</h3>
      <p>សរុប ({qty} កែវ): ${(price * qty).toFixed(2)}</p>
      <hr />
    </>
  );
}

console.log(render(<PosReceiptHeader />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<h3 class="shop-title">KhmerDev Café</h3><p>សរុប (2 កែវ): $8.40</p><hr>
```

### មេរៀនទី ៤ — បង្កើត Components (`PascalCase`) & ផ្គុំ Components ចូលគ្នា

**Component** គឺជា JavaScript Function ដែល Return JSX ហើយឈ្មោះ **ត្រូវតែផ្តើមដោយអក្សរធំ (`PascalCase`)** ឧ. `<ChatInput />`, `<App />` (បើដាក់អក្សរតូច React ស្មានថាជា HTML Tag ធម្មតា!)។
អ្នកអាចបំបែកទំព័រធំមួយទៅជា Components តូចៗដាច់ពីគ្នា រួចយកមកដាក់ចូល `<App />`។

```tsx
function ChatInput() {
  return (
    <div className="chat-bar">
      <input placeholder="សួរ AI Chatbot..." />
      <button>ផ្ញើ</button>
    </div>
  );
}

function ChatMessage() {
  return <p>🤖 AI: សួស្តី! តើអ្នកចង់រៀន React ផ្នែកណា?</p>;
}

function App() {
  return (
    <main>
      <ChatMessage />
      <ChatInput />
    </main>
  );
}

console.log(render(<App />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<main><p>🤖 AI: សួស្តី! តើអ្នកចង់រៀន React ផ្នែកណា?</p><div class="chat-bar"><input placeholder="សួរ AI Chatbot..."><button>ផ្ញើ</button></div></main>
```

### មេរៀនទី ៥ — ផ្ទេរទិន្នន័យចូល Component តាម `props` & Object Destructuring

**Props (Properties)** គឺជា Arguments ដែល Parent បញ្ជូនចូល Child Component ដើម្បីឱ្យ Component ១ អាចបង្ហាញទិន្នន័យខុសៗគ្នា៖
- Parent ហៅ៖ `<ChatMsg sender="bot" text="សួស្តី!" />`
- Child ទទួលដោយ Destructuring៖ `function ChatMsg({ sender, text, badge = "OK" })` (Props គឺ Read-only ហាមកែផ្ទាល់!)។

```tsx
function ProductCard({ name, price, discount = 0 }) {
  const finalPrice = (price * (1 - discount / 100)).toFixed(2);
  return (
    <div className="p-card">
      <strong>{name}</strong>
      <span> — ${finalPrice}</span>
      {discount > 0 && <small> (-{discount}%)</small>}
    </div>
  );
}

function Menu() {
  return (
    <div>
      <ProductCard name="Oreo Frappe" price={4.20} discount={10} />
      <ProductCard name="Iced Latte" price={2.50} />
    </div>
  );
}

console.log(render(<Menu />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<div><div class="p-card"><strong>Oreo Frappe</strong><span> — $3.78</span><small> (-10%)</small></div><div class="p-card"><strong>Iced Latte</strong><span> — $2.50</span></div></div>
```

### មេរៀនទី ៦ — Conditional Rendering (`&&`, Ternary `? :` & Guard Return)

ក្នុង JSX មិនអាចសរសេរ `if/else` ផ្ទាល់ក្នុង `{}` បានទេ គេប្រើ ៣ របៀបនេះ៖
1. **Ternary `? :`** ➔ `{isLoggedIn ? <Dashboard /> : <LoginBtn />}`
2. **Logical `&&` (Guard Operator)** ➔ `{unread > 0 && <span>{unread}</span>}` *(ចំណាំ៖ ដាក់ `unread > 0` កុំឱ្យ React ព្រីនលេខ `0`!)*
3. **Early Return** ➔ `if (!user) return <p>Loading...</p>;` មុន JSX។

```tsx
function StockStatus({ name, stock, isAdmin }) {
  return (
    <div>
      <strong>{name}: </strong>
      {stock > 0 ? <span>មានក្នុងស្តុក ({stock})</span> : <span>អស់ស្តុក ❌</span>}
      {isAdmin && <button>កែតម្លៃ</button>}
    </div>
  );
}

console.log(render(
  <>
    <StockStatus name="Matcha Latte" stock={12} isAdmin={true} />
    <StockStatus name="Croissant" stock={0} isAdmin={false} />
  </>
));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<div><strong>Matcha Latte: </strong><span>មានក្នុងស្តុក (12)</span><button>កែតម្លៃ</button></div><div><strong>Croissant: </strong><span>អស់ស្តុក ❌</span></div>
```

### មេរៀនទី ៧ — បង្ហាញបញ្ជីទិន្នន័យដោយ `.map()` & ហេតុអ្វីត្រូវមាន `key={item.id}`

ដើម្បីបង្ហាញ Array នៃទំនិញ ឬសារ Chat លើ UI យើងប្រើ **`array.map(...)`**：
- ធាតុនីមួយៗក្នុង `.map()` ត្រូវមាន **`key={item.id}`** ជា ID មិនស្ទួនគ្នា ដើម្បីឱ្យ React Virtual DOM ដឹងថាជួរណាត្រូវបន្ថែម លុប ឬប្តូរទីតាំងបានលឿន និងត្រឹមត្រូវ (ជៀសវាងប្រើ `index` ជា `key` បើបញ្ជីអាចលុប/តម្រៀបបាន!)។

```tsx
function MenuList() {
  const drinks = [
    { id: "d1", title: "Iced Americano", price: 2.00 },
    { id: "d2", title: "Oreo Frappe", price: 4.20 },
    { id: "d3", title: "Brown Sugar Boba", price: 3.50 }
  ];

  return (
    <ul>
      {drinks.map((d) => (
        <li key={d.id}>
          {d.title} - ${d.price.toFixed(2)}
        </li>
      ))}
    </ul>
  );
}

console.log(render(<MenuList />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<ul><li>Iced Americano - $2.00</li><li>Oreo Frappe - $4.20</li><li>Brown Sugar Boba - $3.50</li></ul>
```

### មេរៀនទី ៨ — ប្រើ `props.children` ដើម្បីបង្កើត Wrapper Card & Layout Components

នៅពេលអ្នកសរសេរ `<Card>...អ្វីៗនៅខាងក្នុង...</Card>` ខ្លឹមសារខាងក្នុងទាំងអស់នឹងត្រូវបញ្ជូនទៅជា **`children`** prop!
វិធីនេះមានប្រយោជន៍ខ្លាំងសម្រាប់បង្កើត `<Modal>`, `<Card>`, និង `<PageLayout>`។

```tsx
function Card({ title, children }) {
  return (
    <section className="card">
      <h4>{title}</h4>
      <div className="card-body">{children}</div>
    </section>
  );
}

console.log(render(
  <Card title="ព័ត៌មានបញ្ជាទិញ">
    <p>អតិថិជន: Sokha</p>
    <button>បោះពុម្ពវិក្កយបត្រ</button>
  </Card>
));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<section class="card"><h4>ព័ត៌មានបញ្ជាទិញ</h4><div class="card-body"><p>អតិថិជន: Sokha</p><button>បោះពុម្ពវិក្កយបត្រ</button></div></section>
```

### មេរៀនទី ៩ — គ្រប់គ្រង Events (`onClick`, `onChange`, `onKeyDown`, `e.preventDefault()`)

Event ក្នុង React សរសេរជា `camelCase` (`onClick`, `onChange`, `onSubmit`, `onKeyDown`) ហើយត្រូវបោះ **Function Reference** មិនមែនហៅ `()` ភ្លាមទេ៖
- ត្រូវ៖ `<button onClick={handleAdd}>` ឬ `<button onClick={() => handleAdd(id)}>`
- ខុស៖ `<button onClick={handleAdd()}>` *(វានឹងរត់ភ្លាមពេល Render!)*

```tsx
function OrderActions() {
  const handleOrder = (item) => {
    console.log("Clicked order button for:", item);
  };
  const onEnterKey = (key) => {
    if (key === "Enter") console.log("Submitted via Enter key!");
  };

  handleOrder("Oreo Frappe");
  onEnterKey("Enter");
  return <button onClick={() => handleOrder("Iced Latte")}>បញ្ជាទិញ</button>;
}

console.log("UI:", render(<OrderActions />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Clicked order button for: Oreo Frappe
Submitted via Enter key!
UI: <button>បញ្ជាទិញ</button>
```

### មេរៀនទី ១០ — ⭐ Mini Project ១៖ ផ្គុំ Chatbot Layout (`<ChatMessages>` + `<ChatInput>`)

អនុវត្តផ្គុំ Components ទាំងអស់ដែលបានរៀន៖
`App` ➔ បង្ហាញ `ChatMessages` (ប្រើ `.map()` & Props) + `ChatInput`!

```tsx
function ChatBubble({ message, sender }) {
  return (
    <div className={sender === "user" ? "msg-user" : "msg-bot"}>
      <strong>{sender === "user" ? "👤 You" : "🤖 Bot"}:</strong> {message}
    </div>
  );
}

function ChatApp() {
  const messages = [
    { id: 1, text: "សួស្តី! ថ្ងៃនេះថ្ងៃអ្វី?", sender: "user" },
    { id: 2, text: "សួស្តី! តើខ្ញុំអាចជួយអ្វីបាន?", sender: "bot" }
  ];
  return (
    <div className="chat-container">
      {messages.map((m) => (
        <ChatBubble key={m.id} message={m.text} sender={m.sender} />
      ))}
    </div>
  );
}

console.log(render(<ChatApp />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<div class="chat-container"><div class="msg-user"><strong>👤 You:</strong> សួស្តី! ថ្ងៃនេះថ្ងៃអ្វី?</div><div class="msg-bot"><strong>🤖 Bot:</strong> សួស្តី! តើខ្ញុំអាចជួយអ្វីបាន?</div></div>
```

---

## ផ្នែកទី ២៖ State, Hooks & Interactive Projects (#11–#20)

### មេរៀនទី ១១ — `useState()` Hook & របៀប React Re-render UI ស្វ័យប្រវត្តិ

អថេរធម្មតា (`let count = 0`) ពេលប្តូរតម្លៃ **React មិន Update អេក្រង់ទេ**។ ដើម្បីឱ្យ UI ប្តូរតាមទិន្នន័យ ត្រូវប្រើ **`useState`**：
`const [count, setCount] = useState(0);`
- `count` = តម្លៃ State បច្ចុប្បន្ន
- `setCount(newValue)` = Function ប្តូរ State និងបញ្ជាឱ្យ React Re-render Component ថ្មី!

```tsx
let triggerPlus;
function Counter() {
  const [count, setCount] = useState(1);
  triggerPlus = () => setCount(count + 1);
  return <button>ចំនួនទំនិញក្នុងកន្ត្រក: {count}</button>;
}

console.log("Render 1:", render(<Counter />));
triggerPlus();
console.log("Render 2 (after setCount):", render(<Counter />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Render 1: <button>ចំនួនទំនិញក្នុងកន្ត្រក: 1</button>
Render 2 (after setCount): <button>ចំនួនទំនិញក្នុងកន្ត្រក: 2</button>
```

### មេរៀនទី ១២ — Updater Function (`setCount(prev => prev + 1)`) & State Batching

បើអ្នកហៅ `setCount(count + 1)` ៣ ដងជាប់គ្នាក្នុង Event តែមួយ `count` នៅតែជាតម្លៃចាស់ ដូច្នេះវាកើនតែ `+1` ប៉ុណ្ណោះ!
**ដំណោះស្រាយ Pro:** ប្រើ Callback Function **`setCount(prev => prev + 1)`** ដើម្បីយកតម្លៃ State ចុងក្រោយពិតប្រាកដមកគណនា!

```tsx
let addThree;
function ScoreCounter() {
  const [score, setScore] = useState(10);
  addThree = () => {
    setScore((prev) => prev + 1);
    setScore((prev) => prev + 1);
    setScore((prev) => prev + 1);
  };
  return <span>ពិន្ទុសរុប: {score}</span>;
}

console.log("Initial:", render(<ScoreCounter />));
addThree();
console.log("After 3x updater:", render(<ScoreCounter />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Initial: <span>ពិន្ទុសរុប: 10</span>
After 3x updater: <span>ពិន្ទុសរុប: 13</span>
```

### មេរៀនទី ១៣ — កែ Array & Object State ដោយមិន Mutation (`...spread`, `.filter`, `.map`)

**ច្បាប់ដាច់ខាតរបស់ React:** ហាមប្រើ `cart.push(...)` ឬ `user.name = "..."` លើ State ផ្ទាល់ ព្រោះ React ពិនិត្យ Reference (បើ Reference ដដែល UI មិន Update ទេ!)៖
- **បន្ថែមក្នុង Array:** `setItems(prev => [...prev, newItem])`
- **លុបចេញពី Array:** `setItems(prev => prev.filter(x => x.id !== id))`
- **កែធាតុក្នុង Array:** `setItems(prev => prev.map(x => x.id === id ? { ...x, qty: x.qty + 1 } : x))`

```tsx
let addDrink, removeDrink;
function CartState() {
  const [cart, setCart] = useState([{ id: 1, name: "Latte", qty: 1 }]);
  addDrink = () => setCart((prev) => [...prev, { id: 2, name: "Oreo Frappe", qty: 1 }]);
  removeDrink = (id) => setCart((prev) => prev.filter((item) => item.id !== id));
  return <p>Items ({cart.length}): {cart.map((c) => c.name).join(", ")}</p>;
}

console.log("Start:", render(<CartState />));
addDrink();
console.log("After Add:", render(<CartState />));
removeDrink(1);
console.log("After Filter Remove:", render(<CartState />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Start: <p>Items (1): Latte</p>
After Add: <p>Items (2): Latte, Oreo Frappe</p>
After Filter Remove: <p>Items (1): Oreo Frappe</p>
```

### មេរៀនទី ១៤ — Controlled Inputs (`value={text}` + `onChange`) & Multi-field Form

**Controlled Component** មានន័យថា React State ជាអ្នកគ្រប់គ្រងតម្លៃ `<input>` ១០០%៖
`<input value={inputText} onChange={(e) => setInputText(e.target.value)} />`
អត្ថប្រយោជន៍៖ អាច Clear Input (`setInputText("")`) ភ្លាមក្រោយចុច Send ឬ Validate អក្សរពេលកំពុងវាយ!

```tsx
let simulateTyping, simulateSubmit;
function SearchBar() {
  const [query, setQuery] = useState("");
  simulateTyping = (val) => setQuery(val);
  simulateSubmit = () => {
    console.log("Searching for:", query);
    setQuery(""); // Clear input cleanly
  };
  return <input value={query} placeholder="វាយឈ្មោះទំនិញ..." />;
}

console.log("Empty:", render(<SearchBar />));
simulateTyping("Matcha");
console.log("Typed:", render(<SearchBar />));
simulateSubmit();
console.log("Cleared:", render(<SearchBar />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Empty: <input value="" placeholder="វាយឈ្មោះទំនិញ...">
Typed: <input value="Matcha" placeholder="វាយឈ្មោះទំនិញ...">
Searching for: Matcha
Cleared: <input value="" placeholder="វាយឈ្មោះទំនិញ...">
```

### មេរៀនទី ១៥ — ការដាក់ CSS ក្នុង React (External CSS, CSS Modules, Dynamic `className` & `style`)

វិធីដាក់ CSS និយមបំផុត ៣ ក្នុង React + Vite៖
1. **CSS File ធម្មតា** (`import './ChatMessage.css'`)
2. **CSS Modules** (`import styles from './Button.module.css'`) — ការពារកុំឱ្យឈ្មោះ Class ជាន់គ្នា
3. **Conditional Class / Inline Object:** `className={isActive ? 'btn active' : 'btn'}` និង `style={{ color: '#2563eb' }}`។

```tsx
function StatusBadge({ paid }) {
  const boxStyle = {
    backgroundColor: paid ? "#dcfce7" : "#fee2e2",
    color: paid ? "#166534" : "#991b1b",
    padding: "6px 12px",
    borderRadius: "999px"
  };
  return <span style={boxStyle}>{paid ? "✔ Paid (ABA KHQR)" : "⏳ Unpaid"}</span>;
}

console.log(render(
  <>
    <StatusBadge paid={true} />
    <StatusBadge paid={false} />
  </>
));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<span style="background-color:#dcfce7;color:#166534;padding:6px 12px;border-radius:999px">✔ Paid (ABA KHQR)</span><span style="background-color:#fee2e2;color:#991b1b;padding:6px 12px;border-radius:999px">⏳ Unpaid</span>
```

### មេរៀនទី ១៦ — `useEffect()` Hook (Lifecycle, Dependency Array `[]`, និង Cleanup Function)

**`useEffect`** ប្រើសម្រាប់ Side Effects (ហៅ Backend API, Timer, `localStorage`, Auto-Scroll) ក្រោយពេល Component Render រួច៖
- **`useEffect(fn, [])`** — រត់ **តែ ១ ដងគត់** ពេល Component បង្ហាញដំបូង (Mount)
- **`useEffect(fn, [query])`** — រត់រាល់ពេល `query` ផ្លាស់ប្តូរ
- **`return () => clearInterval(id)`** — Cleanup ពេល Component បិទ (Unmount) ដើម្បីកុំឱ្យ Memory Leak!

```tsx
function ProductLoader() {
  const [status, setStatus] = useState("Ready");

  useEffect(() => {
    console.log("useEffect mounted -> Fetching GET /api/products...");
    return () => console.log("Cleanup on unmount");
  }, []);

  return <div>API Status: {status}</div>;
}

console.log(render(<ProductLoader />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
useEffect mounted -> Fetching GET /api/products...
<div>API Status: Ready</div>
```

### មេរៀនទី ១៧ — `useRef()` Hook (ចាប់ HTML DOM Element ផ្ទាល់ & Auto-Scroll Chatbot)

**`useRef(null)`** ផ្តល់ Object `{ current: ... }` ដែល **មិនបណ្តាលឱ្យ Re-render** ពេលតម្លៃប្តូរ!
គេប្រើ `useRef` ជាពិសេសសម្រាប់៖
1. ចាប់ HTML Element ផ្ទាល់ (`inputRef.current.focus()` ឬ `chatEndRef.current.scrollTop = ...`)
2. រក្សា Timer ID (`intervalRef.current`) ទុក Clear។

```tsx
function ChatScrollBox() {
  const scrollRef = useRef({ scrollTop: 0, scrollHeight: 420 });
  const renderCount = useRef(0);
  renderCount.current += 1;

  useEffect(() => {
    scrollRef.current.scrollTop = scrollRef.current.scrollHeight;
    console.log("Auto-scrolled chat to bottom:", scrollRef.current.scrollTop);
  }, []);

  return <div ref={scrollRef}>Render Count: {renderCount.current}</div>;
}

console.log(render(<ChatScrollBox />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Auto-scrolled chat to bottom: 420
<div>Render Count: 1</div>
```

### មេរៀនទី ១៨ — Lifting State Up (ចែករំលែក State រវាង Child Components ២)

ប្រសិនបើ `<ChatInput />` ត្រូវបន្ថែមសារ ហើយ `<ChatMessages />` ត្រូវបង្ហាញសារទាំងនោះ យើងត្រូវ **"លើក State ឡើងលើ" (Lift State Up)** ទៅទុកក្នុង Parent `<App />` រួចបញ្ជូន `messages` និង `onSend` ចុះតាម Props!

```tsx
function SearchInput({ value }) {
  return <input value={value} placeholder="Search..." />;
}
function ProductCount({ items, filter }) {
  const matched = items.filter((i) => i.toLowerCase().includes(filter.toLowerCase()));
  return <span>លទ្ធផល: {matched.length} ({matched.join(", ")})</span>;
}

function ShopApp() {
  const [filter] = useState("frappe");
  const menu = ["Oreo Frappe", "Iced Latte", "Matcha Frappe"];
  return (
    <div>
      <SearchInput value={filter} />
      <ProductCount items={menu} filter={filter} />
    </div>
  );
}

console.log(render(<ShopApp />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<div><input value="frappe" placeholder="Search..."><span>លទ្ធផល: 2 (Oreo Frappe, Matcha Frappe)</span></div>
```

### មេរៀនទី ១៩ — បង្កើត Project React អាជីពដោយ **Vite** (`npm create vite@latest` & ES Modules)

ក្នុងការងារពិត គេមិនសរសេរ React ក្នុង HTML ១ សន្លឹកទេ គេប្រើ **Vite** (លឿនខ្លាំង ជាមួយ Hot Reload & Bundle Production)៖
```bash-ref
npm create vite@latest my-react-app -- --template react
cd my-react-app
npm install
npm run dev
```
- `src/main.jsx` — ចំណុចចាប់ផ្តើម `createRoot(document.getElementById('root')).render(<App />)`
- `src/components/` — ទុក Components ដោយប្រើ `export default` និង `import`។

```tsx
const viteProjectStructure = {
  bundler: "Vite 6 + React 19",
  scripts: { dev: "vite", build: "vite build", preview: "vite preview" },
  folders: ["src/components/", "src/pages/", "src/hooks/", "src/services/api.js"]
};

console.log("Vite React Structure:", viteProjectStructure);
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Vite React Structure: {"bundler":"Vite 6 + React 19","scripts":{"dev":"vite","build":"vite build","preview":"vite preview"},"folders":["src/components/","src/pages/","src/hooks/","src/services/api.js"]}
```

### មេរៀនទី ២០ — ⭐ Mini Project ២៖ បញ្ចប់កម្មវិធី Chatbot មាន State, Reply & Auto-Scroll

ផ្គុំ `useState`, Lifting State Up, `.map()`, និង Smart Bot Response ដើម្បីឱ្យ Chatbot ឆ្លើយតបភ្លាមៗពេល User ផ្ញើសារ!

```tsx
let sendUserMsg;
function ChatbotApp() {
  const [msgs, setMsgs] = useState([
    { id: "m1", sender: "bot", text: "សួស្តី! សួរអ្វីក៏បាន (ឧ. 'hello', 'price')" }
  ]);
  sendUserMsg = (txt) => {
    const reply = txt.toLowerCase().includes("price") ? "វគ្គសិក្សា Free 100%!" : "បាទ ខ្ញុំយល់ហើយ!";
    setMsgs((prev) => [
      ...prev,
      { id: "u" + prev.length, sender: "user", text: txt },
      { id: "b" + prev.length, sender: "bot", text: reply }
    ]);
  };
  return (
    <div className="chatbot">
      {msgs.map((m) => <p key={m.id}><b>{m.sender}:</b> {m.text}</p>)}
    </div>
  );
}

render(<ChatbotApp />);
sendUserMsg("What is the price?");
console.log(render(<ChatbotApp />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<div class="chatbot"><p><b>bot:</b> សួស្តី! សួរអ្វីក៏បាន (ឧ. 'hello', 'price')</p><p><b>user:</b> What is the price?</p><p><b>bot:</b> វគ្គសិក្សា Free 100%!</p></div>
```

---

## ផ្នែកទី ៣៖ React Router, Backend API, Vitest & Deploy (#21–#30)

### មេរៀនទី ២១ — React Router (`BrowserRouter`, `Routes`, `Route`, `<Link>` & `useNavigate`)

React គឺជា **SPA (Single Page Application)**។ ដើម្បីប្តូរទំព័រ (`/`, `/checkout`, `/orders`) ដោយ **មិន Refresh Browser** គេដំឡើង `react-router-dom`៖
- **`<Link to="/checkout">`** — ប្តូរ URL រលូនជំនួស `<a href>`
- **`<Routes>` + `<Route path="/checkout" element={<CheckoutPage />} />`** — ផ្គូផ្គង URL ជាមួយ Page Component!

```tsx
function RouterSimulator({ currentPath }) {
  const routes = {
    "/": () => <h2>🏠 HomePage (ទំព័រទំនិញ)</h2>,
    "/checkout": () => <h2>🛒 CheckoutPage (គិតលុយ)</h2>,
    "/orders": () => <h2>📦 OrdersPage (ប្រវត្តិបញ្ជាទិញ)</h2>
  };
  const ActivePage = routes[currentPath] || (() => <h2>404 Not Found</h2>);
  return (
    <nav>
      <a href="#/">Home</a> | <a href="#/checkout">Checkout</a> | <a href="#/orders">Orders</a>
      <ActivePage />
    </nav>
  );
}

console.log("Route /:", render(<RouterSimulator currentPath="/" />));
console.log("Route /checkout:", render(<RouterSimulator currentPath="/checkout" />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Route /: <nav><a href="#/">Home</a> | <a href="#/checkout">Checkout</a> | <a href="#/orders">Orders</a><h2>🏠 HomePage (ទំព័រទំនិញ)</h2></nav>
Route /checkout: <nav><a href="#/">Home</a> | <a href="#/checkout">Checkout</a> | <a href="#/orders">Orders</a><h2>🛒 CheckoutPage (គិតលុយ)</h2></nav>
```

### មេរៀនទី ២២ — Dynamic URL (`/product/:id`), `useParams()` & `useSearchParams()`

ពេលចុចលើទំនិញនីមួយៗ URL ប្រែជា `/product/prod_105` ឬ `/shop?category=coffee`៖
- `<Route path="/product/:id" element={<ProductDetail />} />`
- `const { id } = useParams();` — ទាញ ID ពី URL
- `const [searchParams] = useSearchParams();` — ទាញ `?category=coffee`។

```tsx
function ProductDetail({ routeId, queryCategory }) {
  return (
    <article>
      <h3>ព័ត៌មានលម្អិតទំនិញ #{routeId}</h3>
      <p>Category Filter: {queryCategory || "ទាំងអស់"}</p>
    </article>
  );
}

console.log(render(<ProductDetail routeId="67a9f" queryCategory="frappe" />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<article><h3>ព័ត៌មានលម្អិតទំនិញ #67a9f</h3><p>Category Filter: frappe</p></article>
```

### មេរៀនទី ២៣ — ទាញទិន្នន័យពី Backend API (`useEffect` + `async/await` + Loading & Error State)

ពេលហៅ Backend API (C# / Node.js) ក្នុង React ត្រូវគ្រប់គ្រង **3 States ជានិច្ច**：
1. `isLoading` (`true`/`false`) — បង្ហាញ Spinner ពេលកំពុងទាញ
2. `error` — បង្ហាញសារកំហុសបើ Server ដាច់
3. `data` — ទិន្នន័យដែលទទួលបាន!
*(ចំណាំ៖ ដាក់ `async` Function ខាងក្នុង `useEffect`, កុំដាក់ `useEffect(async () => ...)` ផ្ទាល់!)*

```tsx
function ProductFetcher() {
  const [state, setState] = useState({ loading: true, error: null, data: [] });

  useEffect(() => {
    // ក្លែងធ្វើការទាញ JSON ពី C# / Node Backend API
    const apiData = [
      { id: 1, name: "Oreo Frappe", price: 4.20 },
      { id: 2, name: "Iced Latte", price: 2.50 }
    ];
    setState({ loading: false, error: null, data: apiData });
  }, []);

  if (state.loading) return <p>កំពុងទាញទិន្នន័យ...</p>;
  return (
    <ul>
      {state.data.map((p) => <li key={p.id}>{p.name}: ${p.price.toFixed(2)}</li>)}
    </ul>
  );
}

render(<ProductFetcher />);
console.log("After fetch:", render(<ProductFetcher />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
After fetch: <ul><li>Oreo Frappe: $4.20</li><li>Iced Latte: $2.50</li></ul>
```

### មេរៀនទី ២៤ — គម្រោង Ecommerce៖ ទាញ Products, Cart & Format តម្លៃ (cents ➔ USD)

នៅក្នុងប្រព័ន្ធ Ecommerce / POS អាជីព តម្លៃទំនិញក្នុង Database ច្រើនទុកជា **Cents** (`1090` = `$10.90`) ដើម្បីជៀសវាង Error ក្បៀស Floating Point (`0.1 + 0.2 = 0.30000000004`)!
បង្កើត Helper `formatMoney(cents)`៖ `(cents / 100).toFixed(2)`។

```tsx
function formatMoney(cents) {
  return "$" + (cents / 100).toFixed(2);
}

function EcommerceGrid() {
  const catalog = [
    { id: "e1", name: "Mechanical Keyboard", priceCents: 4999, rating: 4.8 },
    { id: "e2", name: "Wireless Mouse", priceCents: 1850, rating: 4.6 }
  ];
  return (
    <div className="eco-grid">
      {catalog.map((p) => (
        <div key={p.id}>
          <strong>{p.name}</strong> — {formatMoney(p.priceCents)} (★ {p.rating})
        </div>
      ))}
    </div>
  );
}

console.log(render(<EcommerceGrid />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<div class="eco-grid"><div><strong>Mechanical Keyboard</strong> — $49.99 (★ 4.8)</div><div><strong>Wireless Mouse</strong> — $18.50 (★ 4.6)</div></div>
```

### មេរៀនទី ២៥ — Data Mutation (`POST`, `PUT`, `DELETE`) & Refresh UI ក្រោយ Backend Save

នៅពេល User ចុច **Add to Cart**, **Update Quantity**, ឬ **Delete**:
1. ផ្ញើ HTTP `POST / PUT / DELETE` ទៅ Backend API (`axios.post(...)`)
2. រួចហៅ `await loadCart()` (ឬ Update Local State) ដើម្បីឱ្យ UI ស៊ីគ្នាជាមួយ Database ១០០%!

```tsx
let postNewItem, deleteItem;
function CartMutationDemo() {
  const [items, setItems] = useState([{ id: "c1", name: "Socks", qty: 2 }]);

  postNewItem = (name) => {
    console.log("POST /api/cart-items ->", name);
    setItems((prev) => [...prev, { id: "c" + (prev.length + 1), name, qty: 1 }]);
  };
  deleteItem = (id) => {
    console.log("DELETE /api/cart-items/" + id);
    setItems((prev) => prev.filter((x) => x.id !== id));
  };

  return <div>Cart ({items.length}): {items.map((x) => `${x.name}x${x.qty}`).join(" | ")}</div>;
}

render(<CartMutationDemo />);
postNewItem("T-Shirt");
console.log("After POST:", render(<CartMutationDemo />));
deleteItem("c1");
console.log("After DELETE:", render(<CartMutationDemo />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
POST /api/cart-items -> T-Shirt
After POST: <div>Cart (2): Socksx2 | T-Shirtx1</div>
DELETE /api/cart-items/c1
After DELETE: <div>Cart (1): T-Shirtx1</div>
```

### មេរៀនទី ២៦ — បង្កើត Custom Hooks (`useLocalStorage`, `useDebounce`) ប្រើឡើងវិញគ្រប់ទំព័រ

**Custom Hook** គឺជា JavaScript Function ដែលផ្តើមដោយពាក្យ **`use...`** និងហៅ Hooks របស់ React ខាងក្នុង (ដូចជា `useState`, `useEffect`) ដើម្បីចែករំលែក Logic ដោយមិនចម្លងកូដ!

```tsx
function useCounter(initial = 0, step = 1) {
  const [val, setVal] = useState(initial);
  const inc = () => setVal((v) => v + step);
  const dec = () => setVal((v) => Math.max(0, v - step));
  return { val, inc, dec };
}

let plusOne;
function PosQtyControl() {
  const qty = useCounter(1, 1);
  plusOne = qty.inc;
  return <span>ចំនួន: {qty.val}</span>;
}

console.log("Init:", render(<PosQtyControl />));
plusOne();
console.log("After custom hook inc():", render(<PosQtyControl />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Init: <span>ចំនួន: 1</span>
After custom hook inc(): <span>ចំនួន: 2</span>
```

### មេរៀនទី ២៧ — Automated Testing ក្នុង React ជាមួយ **Vitest** (`describe`, `it`, `expect`)

ក្រុមហ៊ុនធំៗសរសេរ Automated Tests ដើម្បីធានាថា កូដថ្មីមិនធ្វើឱ្យមុខងារចាស់ខូច៖
- `vitest` — Test Runner លឿនខ្លាំងសម្រាប់ Vite
- `@testing-library/react` — តេស្ត UI Components ដូច User ចុចពិតៗ!
សាក Run Unit Test + Component Render Test ខាងក្រោម៖

```tsx
function formatMoney(cents) {
  return "$" + (cents / 100).toFixed(2);
}
function ProductTile({ name, cents }) {
  return <div className="tile">{name} - {formatMoney(cents)}</div>;
}

describe("Ecommerce Vitest Suite", () => {
  it("formats cents into USD string accurately", () => {
    expect(formatMoney(1999)).toBe("$19.99");
    expect(formatMoney(0)).toBe("$0.00");
  });

  it("renders ProductTile with formatted price", () => {
    const html = render(<ProductTile name="Oreo Frappe" cents={420} />);
    expect(html).toContain("Oreo Frappe - $4.20");
  });
});
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
[Test Suite] Ecommerce Vitest Suite
  ✔ PASS: formats cents into USD string accurately
  ✔ PASS: renders ProductTile with formatted price
```

### មេរៀនទី ២៨ — `npm run build` & របៀប Deploy React ឡើង Internet (Vercel / Cloudflare / AWS)

ពេលសរសេររួច ដើម្បីដាក់ React ឡើង Internet ត្រូវបម្លែងកូដ JSX/TSX ទៅជា Static HTML/CSS/JS តូចៗក្នុង Folder `dist/` ដោយ **`npm run build`**៖
1. **Vercel (ងាយស្រួលបំផុត):** Push ទៅ GitHub ➔ Import Project ➔ បន្ថែម `vercel.json` rewrite `/(.*) -> /index.html` សម្រាប់ React Router!
2. **AWS S3 + CloudFront / EC2:** Upload Folder `dist/` ឬ Run Backend + React Static files។

```tsx
const deployChecklist = {
  buildCommand: "npm run build",
  outputFolder: "dist",
  spaFallbackRewrite: { source: "/(.*)", destination: "/index.html" },
  hostingOptions: ["Vercel (Zero-config)", "Cloudflare Pages", "AWS S3 + CloudFront"]
};

console.log("React Production Deploy Checklist:", deployChecklist);
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
React Production Deploy Checklist: {"buildCommand":"npm run build","outputFolder":"dist","spaFallbackRewrite":{"source":"/(.*)","destination":"/index.html"},"hostingOptions":["Vercel (Zero-config)","Cloudflare Pages","AWS S3 + CloudFront"]}
```

### មេរៀនទី ២៩ — មុខងារថ្មីៗក្នុង **React 19** (`useActionState`, `useOptimistic`, Ref as Prop)

**React 19** ធ្វើឱ្យការសរសេរ Form, Loading និង Optimistic UI កាន់តែខ្លីស្អាត៖
1. **Ref ជា Prop ផ្ទាល់៖** មិនបាច់រុំ `forwardRef(...)` ទៀតទេ!
2. **`useActionState`** — គ្រប់គ្រង Form Submission, Error & `isPending` ដោយស្វ័យប្រវត្តិ
3. **`useOptimistic`** — បង្ហាញ UI ថ្មីភ្លាមៗមុន Backend API ឆ្លើយត្រឡប់មកវិញ!

```tsx
function SaveOrderForm() {
  const [state, submitAction, isPending] = useActionState(
    (prev) => ({ ...prev, saved: true }),
    { saved: false }
  );
  const [optItems] = useOptimistic(["Latte", "Croissant (Sending...)"]);

  return (
    <div>
      <p>Optimistic Preview: {optItems.join(", ")}</p>
      <button disabled={isPending}>{isPending ? "Saving..." : "Submit Order"}</button>
    </div>
  );
}

console.log(render(<SaveOrderForm />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<div><p>Optimistic Preview: Latte, Croissant (Sending...)</p><button>Submit Order</button></div>
```

### មេរៀនទី ៣០ — ⭐ Mini Project ៣៖ Ecommerce Cart & Delivery Checkout Calculator

សាកល្បងគណនា Payment Summary ក្នុង Ecommerce Checkout៖ តម្លៃទំនិញ + ថ្លៃដឹកជញ្ជូន + ពន្ធ 10% (`useMemo` សម្រាប់ប្រសិទ្ធភាពខ្ពស់)!

```tsx
function CheckoutSummary({ cart }) {
  const summary = useMemo(() => {
    const subtotalCents = cart.reduce((s, x) => s + x.priceCents * x.qty, 0);
    const shippingCents = subtotalCents >= 3000 ? 0 : 250;
    const taxCents = Math.round(subtotalCents * 0.1);
    return {
      subtotal: (subtotalCents / 100).toFixed(2),
      shipping: (shippingCents / 100).toFixed(2),
      tax: (taxCents / 100).toFixed(2),
      total: ((subtotalCents + shippingCents + taxCents) / 100).toFixed(2)
    };
  }, [cart]);

  return (
    <div className="summary">
      <p>Subtotal: ${summary.subtotal} | Ship: ${summary.shipping} | Tax: ${summary.tax}</p>
      <strong>Total: ${summary.total}</strong>
    </div>
  );
}

console.log(render(<CheckoutSummary cart={[{ priceCents: 1500, qty: 2 }]} />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<div class="summary"><p>Subtotal: $30.00 | Ship: $0.00 | Tax: $3.00</p><strong>Total: $33.00</strong></div>
```

---

## ផ្នែកទី ៤៖ React Pro — TypeScript, Context, Performance & AI (#31–#40)

### មេរៀនទី ៣១ — **TypeScript ជាមួយ React (`.tsx`)**: Typing Props, `useState<T>` & Events

ក្រុមហ៊ុន 90%+ ប្រើ **React + TypeScript (`.tsx`)** ដើម្បីចាប់ Bug មុនពេល Run៖
- កំណត់ `interface ProductProps { id: string; name: string; price: number; }`
- កំណត់ Generic លើ State៖ `const [cart, setCart] = useState<CartItem[]>([]);`
- Event Type៖ `(e: React.ChangeEvent<HTMLInputElement>) => ...`។

```tsx
interface DrinkProps {
  name: string;
  price: number;
  inStock?: boolean;
}

function TypedDrinkCard({ name, price, inStock = true }: DrinkProps) {
  const [qty, setQty] = useState<number>(1);
  return (
    <div>
      <strong>{name}</strong> (${price.toFixed(2)}) x {qty} [{inStock ? "Ready" : "Out"}]
    </div>
  );
}

console.log(render(<TypedDrinkCard name="Matcha Cream" price={3.80} />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<div><strong>Matcha Cream</strong> ($3.80) x 1 [Ready]</div>
```

### មេរៀនទី ៣២ — `createContext` & `useContext()` (ចែករំលែក User / Theme ដោយគ្មាន Prop Drilling)

បើ `<App>` ត្រូវផ្ញើ `user` ឬ `theme` កាត់តាម ៥–៦ ស្រទាប់ (`A -> B -> C -> D`) វាពិបាកណាស់ (**Prop Drilling**)។
ប្រើ **`createContext` + `useContext`** ដើម្បីឱ្យ Component នៅជ្រៅប៉ុណ្ណាក៏ទាញទិន្នន័យបានដោយផ្ទាល់!

```tsx
const ThemeContext = createContext({ mode: "light", brand: "#2563eb" });

function NavbarLogo() {
  const theme = useContext(ThemeContext);
  return <span style={{ color: theme.brand }}>KhmerDev ({theme.mode})</span>;
}

function App() {
  return (
    <ThemeContext.Provider value={{ mode: "dark", brand: "#38bdf8" }}>
      <header><NavbarLogo /></header>
    </ThemeContext.Provider>
  );
}

console.log(render(<App />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<header><span style="color:#38bdf8">KhmerDev (dark)</span></header>
```

### មេរៀនទី ៣៣ — `useReducer()` Pattern (គ្រប់គ្រង State ស្មុគស្មាញដូច POS Cart Actions)

នៅពេល State មាន Actions ច្រើន (`ADD_ITEM`, `REMOVE_ITEM`, `APPLY_DISCOUNT`, `CLEAR_CART`) ប្រើ **`useReducer(reducer, initialState)`** ស្អាត និងងាយ Test ជាង `useState` ច្រើនដង!

```tsx
function cartReducer(state, action) {
  switch (action.type) {
    case "ADD":
      return [...state, action.item];
    case "CLEAR":
      return [];
    default:
      return state;
  }
}

let dispatchAction;
function PosReducerCart() {
  const [cart, dispatch] = useReducer(cartReducer, [{ name: "Latte", price: 2.5 }]);
  dispatchAction = dispatch;
  const total = cart.reduce((s, i) => s + i.price, 0);
  return <div>Items: {cart.length} | Total: ${total.toFixed(2)}</div>;
}

console.log("Init:", render(<PosReducerCart />));
dispatchAction({ type: "ADD", item: { name: "Oreo Frappe", price: 4.2 } });
console.log("After dispatch ADD:", render(<PosReducerCart />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Init: <div>Items: 1 | Total: $2.50</div>
After dispatch ADD: <div>Items: 2 | Total: $6.70</div>
```

### មេរៀនទី ៣៤ — បង្កើនល្បឿន React: `React.memo`, `useMemo`, `useCallback` & `lazy/Suspense`

បច្ចេកទេសបង្កើនល្បឿនកម្មវិធី React ធំៗ៖
- **`useMemo(() => heavyFilter(), [items, q])`** — រក្សាទុកលទ្ធផលគណនា កុំឱ្យគណនាឡើងវិញពេលមិនចាំបាច់
- **`useCallback(fn, [])`** — រក្សា Reference Function ឱ្យនៅដដែល
- **`memo(Component)`** — រំលងការ Re-render បើ Props មិនផ្លាស់ប្តូរ
- **`lazy(() => import('./AdminPage'))`** — ទាញ Code ទំព័រ Admin តែពេល User ចុចចូល (Code Splitting)!

```tsx
const HeavyRow = memo(function HeavyRow({ name, price }) {
  return <li>{name}: ${price}</li>;
});

function FastCatalog({ q }) {
  const raw = [
    { id: 1, name: "Oreo Frappe", price: 4.2 },
    { id: 2, name: "Iced Latte", price: 2.5 },
    { id: 3, name: "Matcha Frappe", price: 3.8 }
  ];
  const filtered = useMemo(() => raw.filter((x) => x.name.toLowerCase().includes(q)), [q]);
  return <ul>{filtered.map((x) => <HeavyRow key={x.id} name={x.name} price={x.price} />)}</ul>;
}

console.log(render(<FastCatalog q="frappe" />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<ul><li>Oreo Frappe: $4.2</li><li>Matcha Frappe: $3.8</li></ul>
```

### មេរៀនទី ៣៥ — Modern Data Fetching: **TanStack Query** (`useQuery`, Cache & Auto Refetch)

ក្នុងគម្រោងអាជីព ជំនួសការសរសេរ `useEffect + fetch` ដដែលៗគ្រប់ទំព័រ គេប្រើ **`@tanstack/react-query`** (`useQuery`, `useMutation`)៖
- **Caching ស្វ័យប្រវត្តិ** (បើកទំព័រម្តងទៀតបង្ហាញទិន្នន័យភ្លាមមិនបាច់រង់ចាំ Loading!)
- **Auto Refetch** & **`invalidateQueries(['products'])`** ក្រោយ `POST`/`DELETE`។

```tsx
function fakeUseQuery(key, fetcher) {
  const cache = { products: [{ id: 1, name: "Americano", price: 2.0 }] };
  return { data: cache[key] || fetcher(), isLoading: false, isStale: false };
}

function ProductsWithQuery() {
  const { data, isLoading } = fakeUseQuery("products", () => []);
  if (isLoading) return <p>Loading...</p>;
  return <div>Cached Query Items: {data.map((p) => p.name).join(", ")}</div>;
}

console.log(render(<ProductsWithQuery />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<div>Cached Query Items: Americano</div>
```

### មេរៀនទី ៣៦ — Form Validation កម្រិតអាជីព (`React Hook Form` + `Zod` Schema Pattern)

សម្រាប់ Form ធំៗ (ចុះឈ្មោះ, បន្ថែមទំនិញ POS, Checkout) គេប្រើ **React Hook Form + Zod**：
1. មិនធ្វើឱ្យ Form Re-render រាល់ពេលចុច Keyboard ១ តួ
2. កំណត់ Rule Validation នៅ ១ កន្លែង (`z.object({ email: z.string().email(), price: z.number().positive() })`)។

```tsx
function validateProductForm(form) {
  const errors = {};
  if (!form.proname || form.proname.trim().length < 2) errors.proname = "ឈ្មោះត្រូវមានយ៉ាងតិច ២ តួ";
  if (Number(form.price) <= 0) errors.price = "តម្លៃត្រូវធំជាង 0";
  return { ok: Object.keys(errors).length === 0, errors };
}

const r1 = validateProductForm({ proname: "", price: -1 });
const r2 = validateProductForm({ proname: "Oreo Frappe", price: 4.2 });
console.log("Invalid Form:", r1);
console.log("Valid Form:", r2);
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Invalid Form: {"ok":false,"errors":{"proname":"ឈ្មោះត្រូវមានយ៉ាងតិច ២ តួ","price":"តម្លៃត្រូវធំជាង 0"}}
Valid Form: {"ok":true,"errors":{}}
```

### មេរៀនទី ៣៧ — Security & Login System: `AuthContext`, JWT Token & `<ProtectedRoute>`

ដើម្បីការពារទំព័រ `/admin` ឬ `/pos` កុំឱ្យអ្នកមិនទាន់ Login ចូលបាន៖
1. បង្កើត `AuthContext` រក្សាទុក `user` និង `token`
2. បង្កើត `<ProtectedRoute>{children}</ProtectedRoute>`៖ បើគ្មាន `user` ➔ បញ្ជូនទៅ `/login` (`<Navigate to="/login" replace />`)
3. ភ្ជាប់ Header `Authorization: Bearer ${token}` រាល់ពេលហៅ C#/Node API!

```tsx
function ProtectedRoute({ user, requiredRole, children }) {
  if (!user) return <div>🔒 Redirecting to /login...</div>;
  if (requiredRole && user.role !== requiredRole) return <div>⛔ 403 Forbidden (Admin Only)</div>;
  return <>{children}</>;
}

console.log("Guest:", render(<ProtectedRoute user={null}>Dashboard</ProtectedRoute>));
console.log("Cashier:", render(<ProtectedRoute user={{ role: "cashier" }} requiredRole="admin">Admin</ProtectedRoute>));
console.log("Admin:", render(<ProtectedRoute user={{ role: "admin" }} requiredRole="admin"><div>✔ POS Admin Panel</div></ProtectedRoute>));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Guest: <div>🔒 Redirecting to /login...</div>
Cashier: <div>⛔ 403 Forbidden (Admin Only)</div>
Admin: <div>✔ POS Admin Panel</div>
```

### មេរៀនទី ៣៨ — **AI with React**: បង្កើត Streaming AI Chat & ហៅ API ដោយសុវត្ថិភាព

**ច្បាប់សុវត្ថិភាព AI សំខាន់បំផុត:**
**កុំដាក់ Gemini / OpenAI API Key ក្នុង React (`VITE_API_KEY`) ឱ្យសោះ!** ព្រោះអ្នកណាក៏មើលឃើញក្នុង Browser Network/JS Bundle!
របៀបត្រឹមត្រូវ៖
`React UI` ➔ `POST /api/ai/chat` (C# / Node.js / Next.js Backend ទុក API Key សម្ងាត់) ➔ Stream តួអក្សរមក React ម្តងមួយដុំ!

```tsx
let appendToken;
function AiStreamBox() {
  const [answer, setAnswer] = useState("");
  appendToken = (chunk) => setAnswer((prev) => prev + chunk);
  return <div className="ai-bubble">🤖 {answer || "Thinking..."}</div>;
}

render(<AiStreamBox />);
appendToken("សួស្តី! ");
appendToken("នេះជាចម្លើយ Streaming ពី AI Backend!");
console.log(render(<AiStreamBox />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<div class="ai-bubble">🤖 សួស្តី! នេះជាចម្លើយ Streaming ពី AI Backend!</div>
```

### មេរៀនទី ៣៩ — ភ្ជាប់ **React Frontend** ជាមួយ **C# Web API (:5155) + MongoDB**

ដូចគ្នានឹង Angular ដែរ React ហៅ C# Backend API (`http://localhost:5155/api/product`) តាម `fetch` ឬ `axios` (ហើយ C# ត្រូវបើក CORS ឱ្យ Port របស់ Vite `http://localhost:5173`)!
- C# CORS: `.WithOrigins("http://localhost:5173")`
- React `api.js`: `fetch('http://localhost:5155/api/product').then(r => r.json())`

```tsx
async function fetchPosProducts() {
  const csharpApiResponse = {
    success: true,
    data: [
      { id: "67a1", proname: "Oreo Frappe", price: 4.20 },
      { id: "67a2", proname: "Iced Latte", price: 2.50 }
    ]
  };
  return Array.isArray(csharpApiResponse) ? csharpApiResponse : csharpApiResponse.data;
}

function PosConnectPreview() {
  const list = [
    { id: "67a1", proname: "Oreo Frappe", price: 4.20 },
    { id: "67a2", proname: "Iced Latte", price: 2.50 }
  ];
  return (
    <div>
      <h4>React (:5173) ➔ C# API (:5155) ➔ MongoDB</h4>
      {list.map((p) => <span key={p.id}>[{p.proname} ${p.price.toFixed(2)}] </span>)}
    </div>
  );
}

console.log(render(<PosConnectPreview />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
<div><h4>React (:5173) ➔ C# API (:5155) ➔ MongoDB</h4><span>[Oreo Frappe $4.20] </span><span>[Iced Latte $2.50] </span></div>
```

### មេរៀនទី ៤០ — ⭐ **Capstone Project**: ប្រព័ន្ធ Khmer POS + Cart Reducer + Typed Components

**អបអរសាទរ! អ្នកបានបញ្ចប់វគ្គ React.js Beginner to Pro ទាំង ៤០ មេរៀន!**
ខាងក្រោមជា Capstone Mini POS App ដែលផ្គុំ **TypeScript Props + `useReducer` Cart + `useMemo` Tax/Total + Interactive Menu List** ចូលគ្នាជាកម្មវិធី React ពេញលេញ!

```tsx
interface MenuItem { id: string; name: string; price: number; }

function posReducer(state, action) {
  if (action.type === "ADD") return [...state, action.item];
  if (action.type === "RESET") return [];
  return state;
}

let addToPosCart;
function KhmerPosCapstone() {
  const menu: MenuItem[] = [
    { id: "1", name: "Oreo Frappe", price: 4.20 },
    { id: "2", name: "Iced Latte", price: 2.50 }
  ];
  const [cart, dispatch] = useReducer(posReducer, [menu[0]]);
  addToPosCart = (item) => dispatch({ type: "ADD", item });

  const totalUsd = useMemo(() => cart.reduce((s, x) => s + x.price, 0), [cart]);
  const totalKhr = Math.round(totalUsd * 4050);

  return (
    <section className="capstone-pos">
      <h3>☕ KhmerDev React 19 POS</h3>
      <p>Menu: {menu.map((m) => m.name).join(" | ")}</p>
      <strong>Cart ({cart.length} items): ${totalUsd.toFixed(2)} ({totalKhr} ៛)</strong>
    </section>
  );
}

console.log("Initial POS:", render(<KhmerPosCapstone />));
addToPosCart({ id: "2", name: "Iced Latte", price: 2.50 });
console.log("After Customer Order:", render(<KhmerPosCapstone />));
```

**លទ្ធផលពិត (React 19 Runtime):**
```text
Initial POS: <section class="capstone-pos"><h3>☕ KhmerDev React 19 POS</h3><p>Menu: Oreo Frappe | Iced Latte</p><strong>Cart (1 items): $4.20 (17010 ៛)</strong></section>
After Customer Order: <section class="capstone-pos"><h3>☕ KhmerDev React 19 POS</h3><p>Menu: Oreo Frappe | Iced Latte</p><strong>Cart (2 items): $6.70 (27135 ៛)</strong></section>
```
