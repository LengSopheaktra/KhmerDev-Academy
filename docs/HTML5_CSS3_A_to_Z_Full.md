# មេរៀន HTML5 & CSS3 Full Course Beginner to Pro ជាភាសាខ្មែរ (៣៦ មេរៀនពេញ)
> បកប្រែ និងពន្យល់លម្អិតពី **SuperSimpleDev — HTML & CSS Full Course** (`https://www.youtube.com/watch?v=G3e-cpL7ofc`) + **Advanced HTML5 (`<dialog>`, `<details>`, Forms, SVG, Canvas, A11y) & CSS3 Pro (`:has`, Variables, `clamp()`, Animations)**

---

## ផ្នែកទី ១៖ មូលដ្ឋាន HTML5 & CSS3 Basics (#1–#10)

### មេរៀនទី ១ — ស្គាល់ HTML5 និង CSS3 (គ្រោងឆ្អឹង vs សម្លៀកបំពាក់វេបសាយ)

រាល់គេហទំព័រទាំងអស់លើពិភពលោក (រួមទាំង Facebook, YouTube, Angular & Next.js) សុទ្ធតែបង្កើតឡើងពី **HTML5** និង **CSS3**：
- **HTML5 (HyperText Markup Language):** ជា **គ្រោងឆ្អឹង និងខ្លឹមសារ** (អក្សរ, រូបភាព, ប៊ូតុង, Form, Video)។
- **CSS3 (Cascading Style Sheets):** ជា **សម្លៀកបំពាក់ និងរចនា** (ពណ៌, ពុម្ពអក្សរ, គម្លាត, Grid/Flexbox, Animation)។

```mermaid
flowchart LR
  A["HTML5 (Tags: h1, p, button)"] --> B["Browser DOM Tree"]
  C["CSS3 (Colors, Flex, Grid)"] --> B
  B --> D["ទំព័រ Web ស្អាត & Responsive"]
```

សាកចុច **▶ Preview HTML & CSS** ខាងក្រោម ហើយសាកកែអក្សរ ឬពណ៌មើលលទ្ធផលភ្លាមៗ!

```html
<style>
  .hero-card {
    background: linear-gradient(135deg, #2563eb, #7c3aed);
    color: white;
    padding: 20px;
    border-radius: 14px;
    font-family: sans-serif;
  }
  .hero-btn {
    background: #facc15;
    color: #0f172a;
    border: none;
    padding: 10px 18px;
    border-radius: 8px;
    font-weight: bold;
    cursor: pointer;
  }
</style>

<div class="hero-card">
  <h2>សួស្តី HTML5 &amp; CSS3!</h2>
  <p>HTML បង្កើតគ្រោងឆ្អឹង រីឯ CSS តុបតែងពណ៌ និងរូបរាងឱ្យស្អាត។</p>
  <button class="hero-btn">ចាប់ផ្តើមរៀនឥឡូវ</button>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (5 tags): style, div, h2, p, button
CSS Rules (2): .hero-card | .hero-btn
Features Detected: Forms/Controls
```

### មេរៀនទី ២ — មូលដ្ឋាន HTML Tags, Attributes & តំណភ្ជាប់ (`<a>`)

**HTML Element** ភាគច្រើនមាន Opening Tag (`<p>`), Content, និង Closing Tag (`</p>`):
- `<h1>` ដល់ `<h6>` សម្រាប់ចំណងជើង (Heading 1 ធំជាងគេ និងល្អសម្រាប់ SEO)
- `<p>` សម្រាប់កថាខណ្ឌ (Paragraph)
- `<button>` សម្រាប់ប៊ូតុងចុច
- `<a href="URL" target="_blank">` សម្រាប់ Link (Anchor Tag ដែល `href` និង `target` គឺជា **HTML Attributes**)។

```html
<style>
  body { line-height: 1.6; }
  a { color: #2563eb; font-weight: 600; text-decoration: none; }
  a:hover { text-decoration: underline; }
</style>

<h1>KhmerDev Shop</h1>
<p>ទិញកាហ្វេ និងទំនិញអនឡាញជាមួយគុណភាពល្អបំផុត។</p>
<a href="https://academy.lengsopheaktra.site" target="_blank">
  ចូលទៅកាន់ KhmerDev Academy ↗
</a>
<br><br>
<button type="button">បន្ថែមចូលកន្ត្រក (Add to Cart)</button>
```

**DOM & CSS Inspector:**
```text
HTML Elements (7 tags): style, h1, p, a, br, button
CSS Rules (3): body | a | a:hover
Features Detected: Forms/Controls
```

### មេរៀនទី ៣ — មូលដ្ឋាន CSS3 Selectors, ពណ៌ & រចនាប៊ូតុង (YouTube / Tweet)

ក្នុង CSS យើងប្រើ **Selector** ដើម្បីចាប់ Element ហើយប្តូរ Properties របស់វា៖
- `element` (ឧ. `button`) ចាប់គ្រប់ Tag ទាំងអស់
- `.class-name` ចាប់តាម Class (ប្រើញឹកញាប់បំផុត!)
- `#id-name` ចាប់ ID តែមួយគត់

Property សំខាន់ៗសម្រាប់ប៊ូតុង៖ `background-color`, `color`, `border`, `border-radius`, `height`, `width`, `cursor: pointer;`។

```html
<style>
  .btn-sub {
    background-color: rgb(200, 0, 0);
    color: white;
    border: none;
    height: 38px;
    padding: 0 18px;
    border-radius: 4px;
    cursor: pointer;
    font-weight: bold;
    margin-right: 8px;
  }
  .btn-join {
    background-color: white;
    color: rgb(6, 95, 212);
    border: 1.5px solid rgb(6, 95, 212);
    height: 38px;
    padding: 0 16px;
    border-radius: 4px;
    cursor: pointer;
    font-weight: bold;
    margin-right: 8px;
  }
  .btn-tweet {
    background-color: rgb(29, 155, 240);
    color: white;
    border: none;
    height: 38px;
    padding: 0 20px;
    border-radius: 19px;
    font-weight: bold;
    cursor: pointer;
  }
</style>

<button class="btn-sub">SUBSCRIBE</button>
<button class="btn-join">JOIN</button>
<button class="btn-tweet">Tweet</button>
```

**DOM & CSS Inspector:**
```text
HTML Elements (4 tags): style, button
CSS Rules (3): .btn-sub | .btn-join | .btn-tweet
Features Detected: Forms/Controls
```

### មេរៀនទី ៤ — Pseudo-classes (`:hover`, `:active`), `transition` & `box-shadow`

ដើម្បីឱ្យប៊ូតុងមើលទៅមានជីវិតពេល User ដាក់ Mouse លើ ឬចុច៖
- **`:hover`** — កើតឡើងពេលដាក់ Mouse ពីលើ Element
- **`:active`** — កើតឡើងពេលកំពុងចុចសង្កត់
- **`transition: background-color 0.2s, transform 0.15s;`** — ធ្វើឱ្យការផ្លាស់ប្តូរដើរយ៉ាងរលូន (Smooth)
- **`box-shadow: x y blur color;`** — បន្ថែមស្រមោល 3D។

```html
<style>
  .pro-btn {
    background-color: #10b981;
    color: white;
    border: none;
    padding: 12px 24px;
    border-radius: 999px;
    font-size: 15px;
    font-weight: 700;
    cursor: pointer;
    box-shadow: 0 4px 12px rgba(16, 185, 129, 0.35);
    transition: background-color 0.2s ease, transform 0.15s ease, box-shadow 0.2s ease;
  }
  .pro-btn:hover {
    background-color: #059669;
    transform: translateY(-2px);
    box-shadow: 0 8px 18px rgba(16, 185, 129, 0.45);
  }
  .pro-btn:active {
    transform: translateY(1px);
    opacity: 0.85;
  }
</style>

<p>សាកដាក់ Mouse ពីលើ ហើយចុចប៊ូតុងខាងក្រោម៖</p>
<button class="pro-btn">បញ្ជាទិញឥឡូវ ($4.50)</button>
```

**DOM & CSS Inspector:**
```text
HTML Elements (3 tags): style, p, button
CSS Rules (3): .pro-btn | .pro-btn:hover | .pro-btn:active
Features Detected: Transitions/Animations, Forms/Controls
```

### មេរៀនទី ៥ — CSS Box Model (`margin`, `border`, `padding`, `box-sizing: border-box`)

រាល់ Element ទាំងអស់ក្នុង CSS គឺជា **ប្រអប់ (Box)** ដែលមាន ៤ ស្រទាប់ពីក្នុងទៅក្រៅ៖
1. **Content** — អក្សរ ឬរូបភាពខាងក្នុង
2. **`padding`** — គម្លាត **ខាងក្នុង** រវាង Content និង Border
3. **`border`** — ស៊ុមជុំវិញប្រអប់
4. **`margin`** — គម្លាត **ខាងក្រៅ** រុញ Element ផ្សេងឱ្យនៅឆ្ងាយ។

> [!TIP] ច្បាប់មាសរបស់ Senior Dev
> ត្រូវដាក់ `box-sizing: border-box;` ជានិច្ច ដើម្បីកុំឱ្យ `padding` និង `border` បន្ថែមទំហំ `width` លើសការកំណត់!

```html
<style>
  .box-demo {
    box-sizing: border-box;
    width: 280px;
    background: #eff6ff;
    border: 4px solid #3b82f6;
    padding: 18px 22px;
    margin: 14px auto;
    border-radius: 10px;
    text-align: center;
  }
  .box-demo strong { color: #1d4ed8; }
</style>

<div class="box-demo">
  <strong>CSS Box Model</strong><br>
  Width 280px (បូករួម Padding + Border ដោយសារ border-box)
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (4 tags): style, div, strong, br
CSS Rules (2): .box-demo | .box-demo strong
Features Detected: Standard HTML5 Markup
```

### មេរៀនទី ៦ — រចនាអក្សរ (`font-family`, `line-height`, `font-weight`, `<span>`)

ការរចនាអក្សរឱ្យងាយអានដូចគេហទំព័រអាជីពប្រើ Properties ទាំងនេះ៖
- `font-family` — ជ្រើសពុម្ពអក្សរ (ឧ. `'Kantumruy Pro', Arial, sans-serif`)
- `font-size` & `font-weight` — ទំហំ និងកម្រាស់អក្សរ (`400`, `600`, `700`)
- `line-height` — គម្លាតបន្ទាត់ (ដាក់ `1.5` ដល់ `1.7` ដើម្បីឱ្យស្រួលអាន ជាពិសេសអក្សរខ្មែរ)
- `<span>` — ប្រើសម្រាប់រចនាពាក្យមួយដុំនៅក្នុងបន្ទាត់តែមួយដោយមិនចុះបន្ទាត់។

```html
<style>
  .article-title {
    font-size: 20px;
    font-weight: 800;
    line-height: 1.4;
    margin: 0 0 6px;
    color: #0f172a;
  }
  .article-meta { font-size: 13px; color: #64748b; margin-bottom: 12px; }
  .article-body { font-size: 15px; line-height: 1.65; color: #334155; }
  .badge-new {
    background: #fef3c7;
    color: #b45309;
    padding: 2px 8px;
    border-radius: 999px;
    font-weight: 700;
    font-size: 12px;
  }
</style>

<h3 class="article-title">មេរៀន HTML5 &amp; CSS3 Pro <span class="badge-new">NEW</span></h3>
<div class="article-meta">3.4M views &middot; 6 months ago &middot; KhmerDev</div>
<p class="article-body">ការកំណត់ <strong>line-height: 1.65</strong> ជួយឱ្យកថាខណ្ឌមានខ្យល់ដកដង្ហើម និងអានមិនឈឺភ្នែក។</p>
```

**DOM & CSS Inspector:**
```text
HTML Elements (6 tags): style, h3, span, div, p, strong
CSS Rules (4): .article-title | .article-meta | .article-body | .badge-new
Features Detected: Standard HTML5 Markup
```

### មេរៀនទី ៧ — រចនាសម្ព័ន្ធឯកសារ HTML5 ពេញលេញ (`<!DOCTYPE>`, `<head>`, `<meta>`)

ឯកសារ HTML5 ត្រឹមត្រូវតាមស្តង់ដារត្រូវចាប់ផ្តើមពី `<!DOCTYPE html>` និងបែងចែកជា ២ ផ្នែក៖
1. **`<head>`** — ព័ត៌មានបច្ចេកទេស (`<meta charset="UTF-8">` សម្រាប់អក្សរខ្មែរ, `<meta name="viewport" ...>` សម្រាប់ Mobile, `<title>`, និង Link CSS/Fonts)។
2. **`<body>`** — អ្វីៗគ្រប់យ៉ាងដែល User មើលឃើញលើអេក្រង់។

*(គន្លឹះ VS Code៖ វាយសញ្ញា `!` រួចចុច `Tab` / `Enter` ដើម្បីបង្កើតគ្រោង HTML5 ភ្លាមៗ!)*

```html
<!DOCTYPE html>
<html lang="km">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>KhmerDev App</title>
  <style>
    .status-box {
      border-left: 4px solid #2563eb;
      background: #eff6ff;
      padding: 12px 16px;
      border-radius: 0 8px 8px 0;
    }
  </style>
</head>
<body>
  <div class="status-box">
    <strong>HTML5 Boilerplate Ready!</strong><br>
    មាន UTF-8 (ស្គាល់អក្សរខ្មែរ) និង Viewport (ស្គាល់ទំហំទូរសព្ទ)។
  </div>
</body>
</html>
```

**DOM & CSS Inspector:**
```text
HTML Elements (10 tags): html, head, meta, title, style, body, div, strong, br
CSS Rules (1): .status-box
Features Detected: Standard HTML5 Markup
```

### មេរៀនទី ៨ — រូបភាព (`<img>`, `object-fit`) & ប្រអប់ស្វែងរក (`<input>`)

ពេលដាក់រូបភាពក្នុងទំហំថេរ (ឧ. Avatar រាងមូល ឬ Product Card) បញ្ហាញឹកញាប់គឺ **រូបទាញខូចរាង**៖
- **`object-fit: cover;`** — កាត់រូបឱ្យពេញប្រអប់ស្អាតដោយមិនខូចសមាមាត្រ!
- **`border-radius: 50%;`** — ធ្វើឱ្យរូបភាពការ៉េក្លាយជារាងមូល (Avatar)
- **`<input type="search" placeholder="ស្វែងរក...">`** — បង្កើតប្រអប់វាយអក្សរ/ស្វែងរក។

```html
<style>
  .profile-row { display: flex; align-items: center; gap: 12px; }
  .avatar-box {
    width: 64px; height: 64px; border-radius: 50%;
    background: linear-gradient(135deg, #f97316, #ec4899);
    display: flex; align-items: center; justify-content: center;
    color: white; font-weight: 800; font-size: 22px;
    border: 3px solid #fed7aa;
  }
  .search-input {
    padding: 10px 14px;
    border-radius: 999px;
    border: 1.5px solid #cbd5e1;
    font-size: 14px;
    width: 220px;
    outline: none;
  }
  .search-input:focus { border-color: #2563eb; box-shadow: 0 0 0 3px rgba(37,99,235,.15); }
</style>

<div class="profile-row">
  <div class="avatar-box">KD</div>
  <input class="search-input" type="search" placeholder="ស្វែងរកកាហ្វេ ឬមេរៀន...">
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (4 tags): style, div, input
CSS Rules (4): .profile-row | .avatar-box | .search-input | .search-input:focus
Features Detected: Flexbox, Forms/Controls
```

### មេរៀនទី ៩ — CSS `display` (`block`, `inline`, `inline-block`) & `<div>` Containers

គ្រប់ HTML Element មាន `display` ដើមខុសៗគ្នា៖
1. **`block`** (`<p>`, `<div>`, `<h1>`): យកទទឹង ១ ជួរពេញ ហើយរុញ Element បន្ទាប់ចុះក្រោម។
2. **`inline`** (`<span>`, `<a>`, `<strong>`): យកទទឹងតែប៉ុនខ្លឹមសារ ហើយមិនអាចកំណត់ `width`/`height` បានទេ។
3. **`inline-block`**: ឈរទន្ទឹមគ្នាបានផង និងកំណត់ `width`/`height` បានផង!
- **`<div>`** គឺជាប្រអប់ដាក់ផ្តុំ Elements ច្រើនចូលគ្នាជា Card ឬ Container មួយ។

```html
<style>
  .inline-badge {
    display: inline-block;
    width: 135px;
    padding: 12px;
    margin-right: 10px;
    border-radius: 10px;
    border: 1px solid #cbd5e1;
    background: #f8fafc;
    vertical-align: top;
  }
  .inline-badge h4 { margin: 0 0 6px; color: #0f172a; }
  .inline-badge p { margin: 0; font-size: 13px; color: #64748b; }
</style>

<div class="inline-badge">
  <h4>☕ Iced Latte</h4>
  <p>តម្លៃ $2.50</p>
</div>
<div class="inline-badge">
  <h4>🍫 Oreo Frappe</h4>
  <p>តម្លៃ $4.20</p>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (7 tags): style, div, h4, p
CSS Rules (3): .inline-badge | .inline-badge h4 | .inline-badge p
Features Detected: Standard HTML5 Markup
```

### មេរៀនទី ១០ — បច្ចេកទេសបំបែក Layout (Nested Vertical & Horizontal Boxes)

**គន្លឹះធំបំផុតដើម្បីបម្លែង Design ទៅជាកូដ HTML/CSS (ដូច Pro):**
មុនសរសេរកូដ សូមចែក UI ជាប្រអប់ៗ៖
- **Vertical Layout:** ប្រអប់ដាក់ពីលើចុះក្រោម (ឧ. រូប thumbnail លើ + ព័ត៌មានខាងក្រោម)
- **Horizontal Layout:** ប្រអប់ឈរទន្ទឹមគ្នាពីឆ្វេងទៅស្តាំ (ឧ. Avatar ខាងឆ្វេង + ចំណងជើងខាងស្តាំ)។

សាកមើលកាតវីដេអូដែលផ្គុំពី Nested Boxes ទាំង ២ នេះ៖

```html
<style>
  .video-card {
    width: 280px;
    border: 1px solid #e2e8f0;
    border-radius: 12px;
    overflow: hidden;
    box-shadow: 0 2px 10px rgba(0,0,0,0.06);
  }
  .thumb {
    height: 120px;
    background: linear-gradient(135deg, #0f172a, #1d4ed8);
    color: white; display: flex; align-items: center; justify-content: center;
    font-weight: 800; font-size: 16px;
  }
  .info-row { display: flex; gap: 10px; padding: 12px; }
  .ch-pic {
    width: 38px; height: 38px; border-radius: 50%; flex-shrink: 0;
    background: #ea580c; color: white; font-weight: 800;
    display: flex; align-items: center; justify-content: center;
  }
  .v-title { font-weight: 700; font-size: 14px; margin: 0 0 4px; color: #0f172a; }
  .v-sub { font-size: 12px; color: #64748b; margin: 0; }
</style>

<div class="video-card">
  <div class="thumb">HTML &amp; CSS Pro Tutorial</div>
  <div class="info-row">
    <div class="ch-pic">SS</div>
    <div>
      <p class="v-title">រៀនបំបែក Layout ឱ្យដូចអ្នកអាជីព</p>
      <p class="v-sub">KhmerDev &middot; 120K views</p>
    </div>
  </div>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (8 tags): style, div, p
CSS Rules (6): .video-card | .thumb | .info-row | .ch-pic | .v-title | .v-sub
Features Detected: Flexbox
```

---

## ផ្នែកទី ២៖ Modern Layouts — CSS Grid, Flexbox & Position (#11–#20)

### មេរៀនទី ១១ — CSS Grid (`display: grid`, `grid-template-columns`, `1fr`, `gap`)

**CSS Grid** ល្អបំផុតសម្រាប់រៀបចំតារាង Card ច្រើនជួរឈរ និងជួរដេកស្មើគ្នា៖
- `display: grid;`
- `grid-template-columns: 1fr 1fr 1fr;` (`1fr` = ចំណែកស្មើគ្នានៃទទឹងដែលនៅសល់)
- `column-gap` / `row-gap` ឬ `gap: 14px;` — គម្លាតរវាងប្រអប់។

```html
<style>
  .grid-3 {
    display: grid;
    grid-template-columns: 1fr 2fr 1fr;
    gap: 12px;
  }
  .g-item {
    background: #dbeafe;
    border: 1px solid #93c5fd;
    color: #1e40af;
    padding: 16px;
    border-radius: 8px;
    font-weight: 700;
    text-align: center;
  }
</style>

<div class="grid-3">
  <div class="g-item">1fr (25%)</div>
  <div class="g-item">2fr (50%)</div>
  <div class="g-item">1fr (25%)</div>
  <div class="g-item">Row 2 Col 1</div>
  <div class="g-item">Row 2 Col 2</div>
  <div class="g-item">Row 2 Col 3</div>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (8 tags): style, div
CSS Rules (2): .grid-3 | .g-item
Features Detected: CSS Grid
```

### មេរៀនទី ១២ — Responsive Grid ស្វ័យប្រវត្តិ (`repeat(auto-fit, minmax(150px, 1fr))`)

ជំនួសការសរសេរ Media Query ច្រើនបន្ទាត់ ក្នុង CSS Grid Pro អ្នកអាចសរសេរ **១ បន្ទាត់គត់** ដើម្បីឱ្យ Product Cards បត់បែនចំនួនជួរឈរស្វ័យប្រវត្តិតាមទំហំអេក្រង់៖
`grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));`

```html
<style>
  .pos-grid {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(135px, 1fr));
    gap: 12px;
  }
  .drink-card {
    background: #ffffff;
    border: 1px solid #e2e8f0;
    border-radius: 12px;
    padding: 14px;
    text-align: center;
    box-shadow: 0 2px 6px rgba(0,0,0,0.04);
  }
  .drink-price { color: #16a34a; font-weight: 800; margin-top: 4px; }
</style>

<div class="pos-grid">
  <div class="drink-card"><div>☕ Latte</div><div class="drink-price">$2.50</div></div>
  <div class="drink-card"><div>🧋 Matcha</div><div class="drink-price">$3.50</div></div>
  <div class="drink-card"><div>🍫 Oreo Frappe</div><div class="drink-price">$4.20</div></div>
  <div class="drink-card"><div>🥐 Croissant</div><div class="drink-price">$1.90</div></div>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (14 tags): style, div
CSS Rules (3): .pos-grid | .drink-card | .drink-price
Features Detected: CSS Grid
```

### មេរៀនទី ១៣ — CSS Flexbox (`display: flex`, `justify-content`, `align-items`, `flex: 1`)

**Flexbox** ល្អបំផុតសម្រាប់រៀប Elements ១ ជួរ (Navbar, Toolbar, Card Header) ដែលមានទំហំបត់បែន៖
- `justify-content` — តម្រឹមតាមជួរ **ដេក** (`flex-start`, `center`, `space-between`)
- `align-items` — តម្រឹមតាមជួរ **ឈរ** (`stretch`, `center`, `flex-end`)
- `flex: 1;` — ពង្រីកប្រអប់កណ្តាលឱ្យយកចន្លោះដែលនៅសល់ទាំងអស់។

```html
<style>
  .flex-bar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 12px;
    background: #0f172a;
    color: white;
    padding: 12px 16px;
    border-radius: 10px;
  }
  .flex-grow {
    flex: 1;
    background: #1e293b;
    padding: 8px 12px;
    border-radius: 6px;
    color: #94a3b8;
    font-size: 13px;
  }
  .flex-btn {
    background: #3b82f6; color: white; border: none;
    padding: 8px 14px; border-radius: 6px; font-weight: 700;
  }
</style>

<div class="flex-bar">
  <strong>KhmerDev</strong>
  <div class="flex-grow">flex: 1 (ពង្រីកពេញចន្លោះកណ្តាល)</div>
  <button class="flex-btn">Sign In</button>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (5 tags): style, div, strong, button
CSS Rules (3): .flex-bar | .flex-grow | .flex-btn
Features Detected: Flexbox, Forms/Controls
```

### មេរៀនទី ១៤ — Nested Flexbox (ដាក់ Flexbox ក្នុង Flexbox ដើម្បីបង្កើត Header YouTube)

Header របស់ YouTube, Facebook ឬ Web App ធំៗប្រើ **Nested Flexbox**：
- ប្រអប់មេ `header` (`display: flex; justify-content: space-between;`)
  - ផ្នែកឆ្វេង (`flex`, `flex-shrink: 0`)៖ Hamburger Icon + Logo
  - ផ្នែកកណ្តាល (`flex: 1; max-width: 420px;`)៖ Search Box + Button
  - ផ្នែកស្តាំ (`flex`, `gap: 10px;`)៖ Notification + User Profile។

```html
<style>
  .yt-header {
    display: flex; align-items: center; justify-content: space-between;
    gap: 12px; padding: 10px 14px;
    border: 1px solid #e2e8f0; border-radius: 10px; background: #fff;
  }
  .yt-left, .yt-right { display: flex; align-items: center; gap: 8px; flex-shrink: 0; }
  .yt-center { display: flex; flex: 1; max-width: 280px; }
  .yt-center input {
    flex: 1; min-width: 0; padding: 7px 12px;
    border: 1px solid #cbd5e1; border-radius: 20px 0 0 20px; outline: none;
  }
  .yt-center button {
    padding: 7px 12px; border: 1px solid #cbd5e1; border-left: none;
    background: #f1f5f9; border-radius: 0 20px 20px 0; cursor: pointer;
  }
  .yt-logo { background: #ef4444; color: #fff; padding: 3px 8px; border-radius: 6px; font-weight: 800; font-size: 12px; }
</style>

<header class="yt-header">
  <div class="yt-left"><span>☰</span><span class="yt-logo">YouTube KH</span></div>
  <div class="yt-center"><input placeholder="Search..."><button>🔍</button></div>
  <div class="yt-right"><span>🔔</span><span>👤</span></div>
</header>
```

**DOM & CSS Inspector:**
```text
HTML Elements (11 tags): style, header, div, span, input, button
CSS Rules (6): .yt-header | .yt-left, .yt-right | .yt-center | .yt-center input | .yt-center button | .yt-logo
Features Detected: Semantic HTML5, Flexbox, Forms/Controls
```

### មេរៀនទី ១៥ — CSS `position: fixed` និង `position: sticky` (ជាប់អេក្រង់ពេល Scroll)

ដើម្បីឱ្យ Navbar ឬ Sidebar ជាប់នៅលើអេក្រង់ជានិច្ចពេល User Scroll ចុះក្រោម៖
- **`position: fixed; top: 0; left: 0; right: 0;`** — ជាប់នឹង Browser Viewport (ត្រូវដាក់ `padding-top` លើ Content កុំឱ្យ Header បាំង!)
- **`position: sticky; top: 0;`** — ដើរតាម Scroll ដំបូង រួចជាប់ពេលដល់គែមលើ (ងាយស្រួលជាង `fixed` ព្រោះមិនបាំង Content!)
- **`z-index: 100;`** — កំណត់ស្រទាប់នៅពីលើគេ។

```html
<style>
  .scroll-box {
    height: 165px; overflow-y: auto;
    border: 1px solid #cbd5e1; border-radius: 10px;
  }
  .sticky-nav {
    position: sticky; top: 0; z-index: 10;
    background: #1e293b; color: white;
    padding: 10px 14px; font-weight: 700;
  }
  .scroll-content { padding: 12px 14px; line-height: 1.8; color: #334155; }
</style>

<div class="scroll-box">
  <div class="sticky-nav">📌 Sticky Header (សាក Scroll ចុះក្រោម!)</div>
  <div class="scroll-content">
    បន្ទាត់ទី ១ — ខ្លឹមសារវេបសាយ...<br>
    បន្ទាត់ទី ២ — Sticky Header នៅជាប់ខាងលើជានិច្ច!<br>
    បន្ទាត់ទី ៣ — ងាយស្រួលសម្រាប់ Table Header និង Navbar.<br>
    បន្ទាត់ទី ៤ — Scroll មើលទៀត...<br>
    បន្ទាត់ទី ៥ — ចប់កថាខណ្ឌ!
  </div>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (8 tags): style, div, br
CSS Rules (3): .scroll-box | .sticky-nav | .scroll-content
Features Detected: CSS Position
```

### មេរៀនទី ១៦ — `position: relative` + `absolute` (ដាក់ស្លាកនាទី & Notification Badge)

ច្បាប់សំខាន់បំផុតក្នុង CSS Position៖
- ដាក់ **`position: relative;`** លើ **ប្រអប់មេ (Parent)**
- ដាក់ **`position: absolute; top: ...; right: ...;`** លើ **ប្រអប់កូន (Child)**!

ប្រើសម្រាប់៖ ដាក់លេខ Notification ក្រហមលើកណ្តឹង 🔔, ដាក់នាទី `14:20` នៅជ្រុងក្រោមស្តាំនៃ Video Thumbnail, ឬ Badge `"NEW"` លើផលិតផល។

```html
<style>
  .rel-row { display: flex; align-items: center; gap: 28px; padding: 12px; }
  .bell-wrap { position: relative; font-size: 28px; cursor: pointer; }
  .bell-badge {
    position: absolute; top: -4px; right: -6px;
    background: #ef4444; color: white; font-size: 11px; font-weight: 800;
    padding: 2px 6px; border-radius: 999px; border: 2px solid white;
  }
  .video-thumb {
    position: relative; width: 200px; height: 110px; border-radius: 10px;
    background: linear-gradient(135deg, #0ea5e9, #6366f1); color: white;
    display: flex; align-items: center; justify-content: center; font-weight: 700;
  }
  .video-time {
    position: absolute; bottom: 8px; right: 8px;
    background: rgba(0,0,0,0.82); color: white;
    font-size: 12px; font-weight: 700; padding: 2px 6px; border-radius: 4px;
  }
</style>

<div class="rel-row">
  <div class="bell-wrap">🔔<span class="bell-badge">5</span></div>
  <div class="video-thumb">
    Video Thumbnail
    <span class="video-time">14:20</span>
  </div>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (6 tags): style, div, span
CSS Rules (5): .rel-row | .bell-wrap | .bell-badge | .video-thumb | .video-time
Features Detected: Flexbox, CSS Position
```

### មេរៀនទី ១៧ — ⭐ Mini Project៖ គម្រោងក្លូន YouTube Video Grid ពេញលេញ

ឥឡូវយើងផ្គុំចំណេះដឹងទាំងអស់ពីមេរៀន #1–#16 ចូលគ្នា៖
- **Header:** Nested Flexbox (`justify-content: space-between`)
- **Video Grid:** `grid-template-columns: repeat(auto-fit, minmax(190px, 1fr))`
- **Thumbnail Time:** `position: relative` + `position: absolute`!

```html
<style>
  .mini-yt { font-family: sans-serif; }
  .mini-bar {
    display: flex; justify-content: space-between; align-items: center;
    padding: 8px 12px; background: #f8fafc; border-bottom: 1px solid #e2e8f0; margin-bottom: 12px;
  }
  .mini-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 12px; }
  .yt-item { border: 1px solid #e2e8f0; border-radius: 10px; overflow: hidden; background: #fff; }
  .yt-pic {
    position: relative; height: 95px; background: #1e293b; color: #f8fafc;
    display: flex; align-items: center; justify-content: center; font-weight: 700;
  }
  .yt-dur {
    position: absolute; bottom: 6px; right: 6px; background: rgba(0,0,0,0.85);
    color: #fff; font-size: 11px; padding: 2px 5px; border-radius: 4px;
  }
  .yt-meta { padding: 8px 10px; font-size: 13px; }
  .yt-meta strong { display: block; margin-bottom: 3px; }
  .yt-meta span { color: #64748b; font-size: 12px; }
</style>

<div class="mini-yt">
  <div class="mini-bar"><strong>▶ YouTube Clone</strong><span>🔔 3</span></div>
  <div class="mini-grid">
    <div class="yt-item">
      <div class="yt-pic">HTML5 Pro<span class="yt-dur">6:31:20</span></div>
      <div class="yt-meta"><strong>HTML &amp; CSS Beginner to Pro</strong><span>SuperSimpleDev &middot; 12M</span></div>
    </div>
    <div class="yt-item">
      <div class="yt-pic">C# + MongoDB<span class="yt-dur">45:10</span></div>
      <div class="yt-meta"><strong>Full-Stack POS System</strong><span>KhmerDev &middot; 48K</span></div>
    </div>
  </div>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (18 tags): style, div, strong, span
CSS Rules (9): .mini-yt | .mini-bar | .mini-grid | .yt-item | .yt-pic | .yt-dur | .yt-meta | .yt-meta strong ...
Features Detected: CSS Grid, Flexbox, CSS Position
```

### មេរៀនទី ១៨ — CSS Tips បន្ថែម (`opacity` Tooltip, `:focus`, `:nth-child`, `white-space`)

បច្ចេកទេស CSS តូចៗតែមានប្រយោជន៍ខ្លាំងក្នុងការងារពិត៖
- **Tooltip ដោយមិនបាច់ JS:** ដាក់ `opacity: 0; pointer-events: none;` លើ Tooltip ហើយបង្ហាញ `opacity: 1;` ពេល Parent `:hover`
- **`white-space: nowrap;`** — ការពារកុំឱ្យអក្សរលើប៊ូតុងចុះជា ២ ជួរ
- **`:nth-child(even)`** — លាបពណ៌ឆ្លាស់គ្នាលើជួរតារាង។

```html
<style>
  .tip-wrap { position: relative; display: inline-block; margin-top: 28px; }
  .tip-btn {
    background: #6366f1; color: white; border: none; padding: 10px 18px;
    border-radius: 8px; font-weight: 700; cursor: pointer; white-space: nowrap;
  }
  .tip-box {
    position: absolute; bottom: 120%; left: 50%; transform: translateX(-50%);
    background: #0f172a; color: white; font-size: 12px; white-space: nowrap;
    padding: 5px 10px; border-radius: 6px;
    opacity: 0; pointer-events: none; transition: opacity 0.2s;
  }
  .tip-wrap:hover .tip-box { opacity: 1; }
</style>

<div class="tip-wrap">
  <button class="tip-btn">ដាក់ Mouse លើដើម្បីមើល Tooltip</button>
  <div class="tip-box">✨ បង្កើតដោយ CSS សុទ្ធ 100%!</div>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (4 tags): style, div, button
CSS Rules (4): .tip-wrap | .tip-btn | .tip-box | .tip-wrap:hover .tip-box
Features Detected: CSS Position, Transitions/Animations, Forms/Controls
```

### មេរៀនទី ១៩ — Responsive Design & `@media` Queries (Desktop ➔ Tablet ➔ Mobile)

គេហទំព័រអាជីពត្រូវតែស្អាតទាំងលើ **កុំព្យូទ័រ, iPad, និងទូរសព្ទ**៖
- `@media (max-width: 768px) { ... }` — ចាប់ផ្តើមអនុវត្តពេលអេក្រង់តូចជាង 768px
- ឬបែប **Mobile-First:** សរសេរ Style សម្រាប់ទូរសព្ទជាមុន រួចប្រើ `@media (min-width: 768px)` ពង្រីកជួរឈរសម្រាប់ Desktop!

```html
<style>
  .resp-grid {
    display: grid;
    grid-template-columns: repeat(3, 1fr);
    gap: 10px;
  }
  .resp-card {
    background: #ecfdf5; border: 1px solid #6ee7b7;
    padding: 14px; border-radius: 8px; text-align: center; font-weight: 700;
  }
  @media (max-width: 520px) {
    .resp-grid { grid-template-columns: 1fr; }
    .resp-card { background: #fef3c7; border-color: #fcd34d; }
  }
</style>

<div class="resp-grid">
  <div class="resp-card">Col 1 (Desktop 3 / Mobile 1)</div>
  <div class="resp-card">Col 2 (Responsive @media)</div>
  <div class="resp-card">Col 3 (Binds cleanly)</div>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (5 tags): style, div
CSS Rules (4): .resp-grid | .resp-card | .resp-grid | .resp-card
Features Detected: CSS Grid, Responsive @media
```

### មេរៀនទី ២០ — HTML5 Lists (`<ul>`, `<ol>`) & តារាងទិន្នន័យ (`<table>`, `<thead>`, `<tbody>`)

សម្រាប់បង្ហាញវិក្កយបត្រ POS ឬបញ្ជីបុគ្គលិក គេប្រើ `<table>`:
- `<thead>` ➔ ក្បាលតារាង (`<th>`)
- `<tbody>` ➔ ទិន្នន័យ (`<tr>`, `<td>`)
- `border-collapse: collapse;` ធ្វើឱ្យបន្ទាត់តារាងរួមជាស៊ុមតែ ១ ស្អាត!

```html
<style>
  .pos-tbl { width: 100%; border-collapse: collapse; font-size: 14px; }
  .pos-tbl th, .pos-tbl td { padding: 10px 12px; border-bottom: 1px solid #e2e8f0; text-align: left; }
  .pos-tbl thead { background: #0f172a; color: white; }
  .pos-tbl tbody tr:nth-child(even) { background: #f8fafc; }
  .pos-tbl tbody tr:hover { background: #eff6ff; }
</style>

<table class="pos-tbl">
  <thead>
    <tr><th>#</th><th>មុខទំនិញ</th><th>ចំនួន</th><th>តម្លៃសរុប</th></tr>
  </thead>
  <tbody>
    <tr><td>1</td><td>Oreo Frappe</td><td>2</td><td>$8.40</td></tr>
    <tr><td>2</td><td>Iced Latte</td><td>1</td><td>$2.50</td></tr>
    <tr><td>3</td><td>Croissant</td><td>3</td><td>$5.70</td></tr>
  </tbody>
</table>
```

**DOM & CSS Inspector:**
```text
HTML Elements (24 tags): style, table, thead, tr, th, tbody, td
CSS Rules (5): .pos-tbl | .pos-tbl th, .pos-tbl td | .pos-tbl thead | .pos-tbl tbody tr:nth-child(even) | .pos-tbl tbody tr:hover
Features Detected: Standard HTML5 Markup
```

---

## ផ្នែកទី ៣៖ HTML5 Advance — Semantic, Forms, Dialog & Media (#21–#28)

### មេរៀនទី ២១ — Semantic HTML5 (`<header>`, `<nav>`, `<main>`, `<article>`, `<footer>`) & SEO

ជំនួសការប្រើ `<div>` គ្រប់កន្លែង (ដែលគេហៅថា Div Soup), **HTML5 Semantic Tags** ប្រាប់ Google (SEO) និង Screen Reader ថាផ្នែកនីមួយៗជាអ្វី៖
- `<header>` ➔ ក្បាលទំព័រ, `<nav>` ➔ ម៉ឺនុយ, `<main>` ➔ ខ្លឹមសារសំខាន់បំផុត
- `<section>` / `<article>` ➔ ផ្នែក ឬអត្ថបទឯករាជ្យ, `<aside>` ➔ Sidebar, `<footer>` ➔ បាតទំព័រ។

```html
<style>
  .sem-wrap { border: 1px solid #cbd5e1; border-radius: 10px; overflow: hidden; font-size: 13px; }
  .sem-wrap header { background: #1e293b; color: white; padding: 10px 14px; font-weight: 700; }
  .sem-wrap nav { background: #334155; color: #e2e8f0; padding: 6px 14px; font-size: 12px; }
  .sem-wrap main { padding: 12px 14px; background: #fff; }
  .sem-wrap article { background: #f8fafc; padding: 10px; border-left: 3px solid #2563eb; border-radius: 4px; }
  .sem-wrap footer { background: #f1f5f9; padding: 8px 14px; color: #64748b; text-align: center; }
</style>

<div class="sem-wrap">
  <header>&lt;header&gt; KhmerDev News</header>
  <nav>&lt;nav&gt; Home &middot; Courses &middot; Contact</nav>
  <main>
    <article><strong>&lt;article&gt;</strong> Semantic HTML ជួយឱ្យ Google ស្គាល់អត្ថបទលឿន និងជាប់ SEO ខ្ពស់!</article>
  </main>
  <footer>&lt;footer&gt; &copy; 2026 KhmerDev Academy</footer>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (8 tags): style, div, header, nav, main, article, strong, footer
CSS Rules (6): .sem-wrap | .sem-wrap header | .sem-wrap nav | .sem-wrap main | .sem-wrap article | .sem-wrap footer
Features Detected: Semantic HTML5
```

### មេរៀនទី ២២ — HTML5 Forms កម្រិតខ្ពស់ (`<form>`, `required`, `pattern`, `:valid/:invalid`)

HTML5 មានប្រភេទ Input និង Validation ភ្ជាប់មកស្រេចដោយមិនចាំបាច់សរសេរ JS វែង៖
- `type="email"`, `type="number"`, `type="date"`, `type="password"`
- `required`, `minlength="6"`, `min="0"`, `pattern="[0-9]+"`
- Pseudo-classes **`input:valid`** និង **`input:invalid`** ប្តូរពណ៌ស៊ុមស្វ័យប្រវត្តិ!

```html
<style>
  .pro-form { display: grid; gap: 10px; max-width: 340px; }
  .pro-form label { font-size: 13px; font-weight: 700; display: grid; gap: 4px; }
  .pro-form input, .pro-form select {
    padding: 9px 12px; border: 1.5px solid #cbd5e1; border-radius: 8px; outline: none;
  }
  .pro-form input:focus:valid { border-color: #16a34a; }
  .pro-form input:focus:invalid { border-color: #ef4444; }
  .pro-form button {
    background: #2563eb; color: white; border: none; padding: 10px;
    border-radius: 8px; font-weight: 700; cursor: pointer;
  }
</style>

<form class="pro-form" onsubmit="event.preventDefault(); alert('Form ត្រឹមត្រូវ!')">
  <label>អ៊ីមែល (Email):
    <input type="email" required placeholder="dev@khmer.com">
  </label>
  <label>តម្លៃទំនិញ ($):
    <input type="number" min="0.5" step="0.5" value="2.50" required>
  </label>
  <label>ប្រភេទ (Category):
    <select><option>Coffee</option><option>Frappe</option></select>
  </label>
  <button type="submit">រក្សាទុកទិន្នន័យ</button>
</form>
```

**DOM & CSS Inspector:**
```text
HTML Elements (11 tags): style, form, label, input, select, option, button
CSS Rules (6): .pro-form | .pro-form label | .pro-form input, .pro-form select | .pro-form input:focus:valid | .pro-form input:focus:invalid | .pro-form button
Features Detected: CSS Grid, Forms/Controls
```

### មេរៀនទី ២៣ — HTML5 `<details>` / `<summary>` Accordion & `<dialog>` Popup (សម័យថ្មី!)

HTML5 ជំនាន់ថ្មីមាន UI Components ស្រេចក្នុង Browser ដោយស្ទើរមិនបាច់ Library៖
1. **`<details>` + `<summary>`** — បង្កើត Dropdown FAQ បើក/បិទដោយ **CSS/HTML សុទ្ធ 0% JS**!
2. **`<dialog>`** — បង្កើត Popup Modal ផ្លូវការ ជាមួយ `::backdrop` ធ្វើឱ្យផ្ទៃខាងក្រោយស្រអាប់។

```html
<style>
  details.faq {
    border: 1px solid #cbd5e1; border-radius: 10px; padding: 10px 14px;
    background: #f8fafc; margin-bottom: 10px;
  }
  details.faq summary { font-weight: 700; cursor: pointer; color: #0f172a; }
  details.faq[open] { background: #eff6ff; border-color: #93c5fd; }
  dialog::backdrop { background: rgba(15, 23, 42, 0.55); backdrop-filter: blur(3px); }
  dialog { border: none; border-radius: 12px; padding: 18px 22px; box-shadow: 0 20px 40px rgba(0,0,0,0.25); }
</style>

<details class="faq" open>
  <summary>តើ HTML5 &lt;details&gt; ត្រូវការ JavaScript ទេ?</summary>
  <p style="margin:8px 0 0;color:#334155;">អត់ទេ! Browser គ្រប់គ្រងការបើក-បិទដោយស្វ័យប្រវត្តិ។</p>
</details>

<dialog id="demoDlg">
  <h3 style="margin-top:0;">Native HTML5 Modal</h3>
  <p>នេះគឺជា &lt;dialog&gt; Tag ផ្លូវការរបស់ HTML5!</p>
  <button onclick="demoDlg.close()">បិទ Modal</button>
</dialog>
<button onclick="demoDlg.showModal()">បើក Modal (&lt;dialog&gt;)</button>
```

**DOM & CSS Inspector:**
```text
HTML Elements (9 tags): style, details, summary, p, dialog, h3, button
CSS Rules (5): details.faq | details.faq summary | details.faq[open] | dialog::backdrop | dialog
Features Detected: Forms/Controls, HTML5 Rich/Media
```

### មេរៀនទី ២៤ — HTML5 Media (`<picture>`, `<audio>`, `<video>`, `loading='lazy'`)

HTML5 បន្ថែម Tag សម្រាប់ Media និង Performance៖
- `<video controls muted loop playsinline poster="...">`
- `<audio controls>`
- **`<picture>`** + `<source media="(min-width: 800px)" srcset="...">` — ឱ្យ Browser ទាញរូបតូចលើទូរសព្ទ និងរូបធំលើ Desktop ជួយ Web ដើរលឿន!
- **`loading="lazy"`** លើ `<img>` — មិនទាញរូបភាពខាងក្រោមទំព័ររហូតដល់ User Scroll ទៅដល់។

```html
<style>
  .media-card {
    border: 1px solid #e2e8f0; border-radius: 12px; padding: 14px; background: #fff;
  }
  .tag-pill {
    display: inline-block; background: #e0f2fe; color: #0369a1;
    padding: 3px 9px; border-radius: 6px; font-size: 12px; font-weight: 700; margin: 3px;
  }
</style>

<div class="media-card">
  <h4 style="margin:0 0 8px;">HTML5 Media &amp; Performance Attributes</h4>
  <span class="tag-pill">&lt;video controls playsinline&gt;</span>
  <span class="tag-pill">&lt;audio controls&gt;</span>
  <span class="tag-pill">&lt;picture&gt; Responsive</span>
  <span class="tag-pill">loading="lazy"</span>
  <figure style="margin:12px 0 0;padding:10px;background:#f8fafc;border-radius:8px;">
    <audio controls style="width:100%;"></audio>
    <figcaption style="font-size:12px;color:#64748b;margin-top:6px;">
      &lt;figure&gt; &amp; &lt;figcaption&gt; សម្រាប់ភ្ជាប់ Caption មេឌៀ!
    </figcaption>
  </figure>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (10 tags): style, div, h4, span, figure, audio, figcaption
CSS Rules (2): .media-card | .tag-pill
Features Detected: HTML5 Rich/Media
```

### មេរៀនទី ២៥ — Inline `<svg>` Vector Icons & ការប្តូរពណ៌តាម `currentColor`

រូបភាព PNG អាចព្រិលពេលពង្រីក ប៉ុន្តែ **SVG (Scalable Vector Graphics)** ច្បាស់ឥតខ្ចោះគ្រប់ទំហំ និងទំហំ File តូចជាងគេបំផុត!
គន្លឹះ Pro៖ ដាក់ `fill="currentColor"` ឬ `stroke="currentColor"` ក្នុង SVG នោះវានឹងយកពណ៌តាម `color` របស់ CSS (ប្តូរពណ៌ពេល `:hover` ងាយស្រួល)!

```html
<style>
  .svg-btn {
    display: inline-flex; align-items: center; gap: 8px;
    padding: 10px 18px; border-radius: 10px; border: 1.5px solid #e2e8f0;
    background: #fff; color: #334155; font-weight: 700; cursor: pointer;
    transition: all 0.2s;
  }
  .svg-btn:hover { color: #ef4444; border-color: #fca5a5; background: #fef2f2; }
</style>

<button class="svg-btn">
  <svg width="20" height="20" viewBox="0 0 24 24" fill="currentColor">
    <path d="M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z"/>
  </svg>
  ចូលចិត្ត (Hover ប្តូរពណ៌ SVG!)
</button>
```

**DOM & CSS Inspector:**
```text
HTML Elements (4 tags): style, button, svg, path
CSS Rules (2): .svg-btn | .svg-btn:hover
Features Detected: Transitions/Animations, Forms/Controls, HTML5 Rich/Media
```

### មេរៀនទី ២៦ — HTML5 `<canvas>` Drawing & `data-*` Custom Attributes

HTML5 ផ្តល់ជូន **`<canvas>`** សម្រាប់គូរ Chart, Signature, Game និង **`data-*`** (`data-price="4.20"`) សម្រាប់បង្កប់ទិន្នន័យលើ HTML Element ឱ្យ JS ឬ CSS `attr()` អានយកទៅប្រើ!

```html
<div data-badge="HTML5 Canvas" style="margin-bottom:8px;font-weight:700;">
  គូរក្រាហ្វិកលើ &lt;canvas&gt; (300x100):
</div>
<canvas id="myCvs" width="300" height="100" style="border:1px solid #cbd5e1;border-radius:10px;"></canvas>
<script>
  const ctx = document.getElementById("myCvs").getContext("2d");
  const grad = ctx.createLinearGradient(0, 0, 300, 0);
  grad.addColorStop(0, "#2563eb");
  grad.addColorStop(1, "#10b981");
  ctx.fillStyle = grad;
  ctx.fillRect(15, 20, 120, 60);
  ctx.fillStyle = "#0f172a";
  ctx.font = "bold 15px sans-serif";
  ctx.fillText("HTML5 Canvas Ready!", 148, 55);
</script>
```

**DOM & CSS Inspector:**
```text
HTML Elements (3 tags): div, canvas, script
CSS Rules (0): (inline / none)
Features Detected: HTML5 Rich/Media
```

### មេរៀនទី ២៧ — Accessibility (A11y): `alt`, `<label for>`, `aria-label` & `:focus-visible`

**Web Accessibility (A11y)** ធ្វើឱ្យគ្រប់គ្នា (រួមទាំងអ្នកប្រើ Keyboard Tab និង Screen Reader) ប្រើ Web របស់អ្នកបានស្រួល និងបង្កើនពិន្ទុ Google Lighthouse ដល់ **100/100**：
- ដាក់ `alt="..."` លើ `<img>` ជានិច្ច
- ភ្ជាប់ `<label for="email">` ជាមួយ `<input id="email">`
- ដាក់ `aria-label="Close"` លើប៊ូតុងដែលមានតែ Icon
- ប្រើ **`:focus-visible`** ដើម្បីបង្ហាញស៊ុម Focus តែពេលចុច Keyboard `Tab`។

```html
<style>
  .a11y-btn {
    padding: 10px 16px; border-radius: 8px; border: none;
    background: #0f172a; color: white; font-weight: 700; cursor: pointer;
  }
  .a11y-btn:focus-visible { outline: 3px solid #f59e0b; outline-offset: 3px; }
</style>

<label for="khName" style="font-weight:700;display:block;margin-bottom:6px;">
  ឈ្មោះគណនី (ចុចលើ Label នេះ ➔ Focus ចូល Input!):
</label>
<input id="khName" type="text" placeholder="Sok Dara" style="padding:8px 12px;border-radius:6px;border:1px solid #cbd5e1;margin-right:8px;">
<button class="a11y-btn" aria-label="Save user profile">រក្សាទុក</button>
```

**DOM & CSS Inspector:**
```text
HTML Elements (4 tags): style, label, input, button
CSS Rules (2): .a11y-btn | .a11y-btn:focus-visible
Features Detected: Forms/Controls
```

### មេរៀនទី ២៨ — Modern CSS Selectors (`:is()`, `:has()`, Attribute `[data-*]`)

CSS3 សម័យថ្មីមាន Selector ដ៏ខ្លាំងដែលពីមុនត្រូវប្រើ JavaScript៖
- **`:has()` ("Parent Selector"):** រចនាប្រអប់មេ ប្រសិនបើខាងក្នុងមាន Checkbox Checked ឬមាន Error (`card:has(input:checked)`)!
- **`:is(h1, h2, h3)`:** សរសេរ Selector ច្រើនឱ្យខ្លី។

```html
<style>
  .plan-card {
    display: flex; align-items: center; gap: 10px;
    padding: 12px 16px; border: 2px solid #e2e8f0; border-radius: 10px;
    margin-bottom: 8px; cursor: pointer; transition: all 0.2s;
  }
  .plan-card:has(input:checked) {
    border-color: #2563eb;
    background: #eff6ff;
    box-shadow: 0 4px 12px rgba(37, 99, 235, 0.15);
  }
</style>

<label class="plan-card">
  <input type="radio" name="plan" checked>
  <span><strong>Pro Plan</strong> — ប្តូរពណ៌ Parent ស្វ័យប្រវត្តិដោយ <code>:has(input:checked)</code>!</span>
</label>
<label class="plan-card">
  <input type="radio" name="plan">
  <span><strong>Basic Plan</strong> — សាកចុចរើសមួយនេះមើល!</span>
</label>
```

**DOM & CSS Inspector:**
```text
HTML Elements (10 tags): style, label, input, span, strong, code
CSS Rules (2): .plan-card | .plan-card:has(input:checked)
Features Detected: Flexbox, Transitions/Animations, Forms/Controls
```

---

## ផ្នែកទី ៤៖ CSS3 Pro — Variables, Animations, Architecture & Projects (#29–#36)

### មេរៀនទី ២៩ — CSS Variables (`--primary`, `var()`) & ប្រព័ន្ធ Theme Dark/Light Mode

**CSS Custom Properties (`--var`)** អនុញ្ញាតឱ្យអ្នកកំណត់ Design Tokens (ពណ៌មេ, គម្លាត, Border Radius) នៅ `:root` តែ ១ កន្លែង ហើយប្តូរ Theme ទាំងមូលបានភ្លាមៗ៖
`:root { --brand: #2563eb; --surface: #ffffff; }`
`[data-theme="dark"] { --brand: #60a5fa; --surface: #0f172a; }`

```html
<style>
  .theme-demo {
    --bg: #f8fafc; --fg: #0f172a; --accent: #2563eb;
    background: var(--bg); color: var(--fg);
    padding: 16px; border-radius: 12px; border: 1px solid #cbd5e1;
    transition: all 0.25s;
  }
  .theme-demo.dark {
    --bg: #0f172a; --fg: #f8fafc; --accent: #38bdf8;
    border-color: #334155;
  }
  .theme-btn {
    background: var(--accent); color: #fff; border: none;
    padding: 8px 14px; border-radius: 8px; font-weight: 700; cursor: pointer;
  }
</style>

<div class="theme-demo" id="tBox">
  <h3 style="margin-top:0;">CSS Variables Theme</h3>
  <p>ប្តូរពណ៌ទាំងមូលតាម <code>var(--bg)</code> និង <code>var(--fg)</code>!</p>
  <button class="theme-btn" onclick="tBox.classList.toggle('dark')">🌓 ប្តូរ Light / Dark Mode</button>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (7 tags): style, div, h3, p, code, button
CSS Rules (3): .theme-demo | .theme-demo.dark | .theme-btn
Features Detected: Transitions/Animations, CSS Variables, Forms/Controls
```

### មេរៀនទី ៣០ — ឯកតា CSS Pro (`px`, `rem`, `em`, `vh`) និង `clamp(min, val, max)`

ការជ្រើសឯកតាខុសធ្វើឱ្យ Web ខូចទ្រង់ទ្រាយលើអេក្រង់ធំ/តូច៖
- **`px`** — ទំហំថេរ (ល្អសម្រាប់ Border 1px, Shadow)
- **`rem`** — អាស្រ័យលើ Root `html` font-size (ល្អបំផុតសម្រាប់ Font & Spacing!)
- **`clamp(18px, 4vw, 36px)`** — Fluid Typography៖ អក្សររីករួមស្វ័យប្រវត្តិរវាង 18px ដល់ 36px តាមទំហំអេក្រង់!

```html
<style>
  .fluid-title {
    font-size: clamp(18px, 3.5vw, 32px);
    font-weight: 800;
    color: #1e3a8a;
    margin: 0 0 8px;
  }
  .rem-box { font-size: 1rem; padding: 1.1rem; background: #eff6ff; border-radius: 0.75rem; }
</style>

<div class="rem-box">
  <div class="fluid-title">Fluid Heading ដោយ clamp(18px, 3.5vw, 32px)</div>
  <p style="margin:0;">កថាខណ្ឌប្រើ <code>1rem</code> និង Padding <code>1.1rem</code> ស្មើស្អាត!</p>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (6 tags): style, div, p, code
CSS Rules (2): .fluid-title | .rem-box
Features Detected: Standard HTML5 Markup
```

### មេរៀនទី ៣១ — CSS Functions (`calc()`, `linear-gradient()`, `backdrop-filter: blur()`)

CSS3 មាន Functions គណិតវិទ្យា និង Effects កម្រិតខ្ពស់៖
- `width: calc(100% - 260px);` — ដកទទឹង Sidebar ពី 100% ដោយផ្ទាល់
- `linear-gradient(135deg, #2563eb, #9333ea)` — លាយពណ៌ដេញជម្រាល
- **`backdrop-filter: blur(10px);`** — Effect កញ្ចក់ព្រិល (Glassmorphism) ដូច iOS/macOS!

```html
<style>
  .glass-scene {
    background: linear-gradient(135deg, #2563eb, #ec4899, #f59e0b);
    padding: 24px; border-radius: 14px;
  }
  .glass-card {
    background: rgba(255, 255, 255, 0.22);
    backdrop-filter: blur(12px);
    -webkit-backdrop-filter: blur(12px);
    border: 1px solid rgba(255, 255, 255, 0.45);
    color: white; padding: 16px; border-radius: 12px;
  }
</style>

<div class="glass-scene">
  <div class="glass-card">
    <h3 style="margin:0 0 6px;">✨ Glassmorphism UI</h3>
    <p style="margin:0;">ប្រើ <code>backdrop-filter: blur(12px)</code> លើ Gradient ផ្ទៃក្រោយ!</p>
  </div>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (6 tags): style, div, h3, p, code
CSS Rules (2): .glass-scene | .glass-card
Features Detected: Standard HTML5 Markup
```

### មេរៀនទី ៣២ — CSS `transform` (`scale`, `rotate`, `translate`) & `@keyframes` Animations

ដើម្បីបង្កើតចលនា Animation រលូន 60 FPS (Loading Spinner, Pulse Badge, Floating Card)៖
- `transform` (`translateY()`, `scale()`, `rotate()`) ប្រើ GPU Acceleration រលូនបំផុត!
- `@keyframes` កំណត់ចលនាពី `0%` ដល់ `100%` រួចហៅតាម `animation: spin 1s linear infinite;`។

```html
<style>
  @keyframes spin { to { transform: rotate(360deg); } }
  @keyframes float { 0%, 100% { transform: translateY(0); } 50% { transform: translateY(-6px); } }
  .anim-row { display: flex; align-items: center; gap: 20px; padding: 12px; }
  .spinner {
    width: 36px; height: 36px; border-radius: 50%;
    border: 4px solid #e2e8f0; border-top-color: #2563eb;
    animation: spin 0.9s linear infinite;
  }
  .float-pill {
    background: #7c3aed; color: white; padding: 10px 18px; border-radius: 999px;
    font-weight: 700; animation: float 2s ease-in-out infinite;
  }
</style>

<div class="anim-row">
  <div class="spinner" title="Loading..."></div>
  <div class="float-pill">🚀 Floating Animation 60fps</div>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (4 tags): style, div
CSS Rules (6): to | 0%, 100% | 50% | .anim-row | .spinner | .float-pill
Features Detected: Flexbox, Transitions/Animations
```

### មេរៀនទី ៣៣ — CSS `aspect-ratio`, `scroll-snap-type` (Carousel រុញដោយ CSS សុទ្ធ!)

ចង់ធ្វើ **Carousel Slide (អូសកាតឆ្វេងស្តាំ)** ដោយមិនបាច់ Library ដូច Swiper ទេ? ប្រើ CSS Scroll Snap：
- `overflow-x: auto; scroll-snap-type: x mandatory;` លើ Container
- `scroll-snap-align: start;` លើ Slide នីមួយៗ
- `aspect-ratio: 16 / 9;` ចាក់សោរសមាមាត្រប្រអប់ដោយស្វ័យប្រវត្តិ!

```html
<style>
  .snap-track {
    display: flex; gap: 12px; overflow-x: auto;
    scroll-snap-type: x mandatory; padding-bottom: 8px;
  }
  .snap-slide {
    flex: 0 0 210px; aspect-ratio: 16 / 9; scroll-snap-align: start;
    border-radius: 12px; color: white; font-weight: 800;
    display: flex; align-items: center; justify-content: center;
  }
</style>

<div class="snap-track">
  <div class="snap-slide" style="background:#2563eb;">Slide 1 (16:9)</div>
  <div class="snap-slide" style="background:#059669;">Slide 2 (អូសសាក)</div>
  <div class="snap-slide" style="background:#ea580c;">Slide 3 (Snap!)</div>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (5 tags): style, div
CSS Rules (2): .snap-track | .snap-slide
Features Detected: Flexbox
```

### មេរៀនទី ៣៤ — របៀបរៀបចំ CSS អាជីព៖ BEM Architecture & Utility Classes (Tailwind Style)

ពេលគម្រោងធំឡើង (ដូច POS ឬ SaaS) មានវិធីរៀបចំ CSS ២ យ៉ាងដែលក្រុមហ៊ុននិយមប្រើ៖
1. **BEM (`Block__Element--Modifier`)** — ឧ. `.card`, `.card__title`, `.card--featured`
2. **Utility Classes (គំនិត Tailwind CSS):** បង្កើត Class តូចៗសម្រាប់ប្រើឡើងវិញ (`.flex`, `.gap-2`, `.p-4`, `.rounded-lg`, `.font-bold`)។

```html
<style>
  .flex { display: flex; } .items-center { align-items: center; } .gap-3 { gap: 12px; }
  .p-4 { padding: 16px; } .rounded-xl { border-radius: 12px; }
  .border { border: 1px solid #e2e8f0; } .bg-soft { background: #f8fafc; }
  .btn { padding: 8px 14px; border-radius: 8px; border: none; font-weight: 700; cursor: pointer; }
  .btn--primary { background: #2563eb; color: #fff; }
</style>

<div class="flex items-center gap-3 p-4 rounded-xl border bg-soft">
  <div style="flex:1;"><strong>BEM + Utility Mindset</strong><div style="font-size:13px;color:#64748b;">រៀនគំនិតនេះហើយ ចូល Tailwind CSS ងាយស្រួលបំផុត!</div></div>
  <button class="btn btn--primary">Action</button>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (6 tags): style, div, strong, button
CSS Rules (9): .flex | .items-center | .gap-3 | .p-4 | .rounded-xl | .border | .bg-soft | .btn ...
Features Detected: Flexbox, Forms/Controls
```

### មេរៀនទី ៣៥ — ⭐ Mini Project៖ បង្កើត SaaS Pricing Cards ស្អាតកម្រិត Commercial

អនុវត្តផ្ទាល់ដោយបង្កើតតារាងតម្លៃ **SaaS Pricing Table** មាន Highlight Card, Badge `Popular`, Hover Elevation, និង Grid Responsive!

```html
<style>
  .pricing { display: grid; grid-template-columns: repeat(auto-fit, minmax(195px, 1fr)); gap: 14px; }
  .p-card {
    position: relative; border: 1.5px solid #e2e8f0; border-radius: 14px;
    padding: 18px; background: #fff; transition: transform 0.2s;
  }
  .p-card:hover { transform: translateY(-4px); }
  .p-card.pro { border-color: #2563eb; background: #eff6ff; }
  .p-pop {
    position: absolute; top: -10px; right: 14px; background: #2563eb; color: #fff;
    font-size: 11px; font-weight: 800; padding: 3px 10px; border-radius: 999px;
  }
  .p-amt { font-size: 26px; font-weight: 800; margin: 8px 0; color: #0f172a; }
  .p-btn { width: 100%; padding: 9px; border-radius: 8px; border: none; background: #0f172a; color: #fff; font-weight: 700; cursor: pointer; }
  .p-card.pro .p-btn { background: #2563eb; }
</style>

<div class="pricing">
  <div class="p-card">
    <strong>Starter</strong>
    <div class="p-amt">$0 <small style="font-size:13px;color:#64748b;">/ខែ</small></div>
    <p style="font-size:13px;color:#475569;">✔ ១ គម្រោង &middot; Static Host</p>
    <button class="p-btn">ចាប់ផ្តើម</button>
  </div>
  <div class="p-card pro">
    <span class="p-pop">POPULAR</span>
    <strong>Pro Full-Stack</strong>
    <div class="p-amt">$12 <small style="font-size:13px;color:#64748b;">/ខែ</small></div>
    <p style="font-size:13px;color:#1e40af;">✔ Unlimited API &amp; Custom Domain</p>
    <button class="p-btn">ជ្រើស Pro</button>
  </div>
</div>
```

**DOM & CSS Inspector:**
```text
HTML Elements (15 tags): style, div, strong, small, p, button, span
CSS Rules (8): .pricing | .p-card | .p-card:hover | .p-card.pro | .p-pop | .p-amt | .p-btn | .p-card.pro .p-btn
Features Detected: CSS Grid, CSS Position, Transitions/Animations, Forms/Controls
```

### មេរៀនទី ៣៦ — ⭐ Capstone Project៖ រចនា Dashboard POS & Menu Grid ពេញលេញ (HTML5 + CSS3 Pro)

**គម្រោងបញ្ចប់វគ្គ HTML5 & CSS3 (Beginner to Pro)!**
យើងផ្គុំ Semantic HTML5 + CSS Variables + Sticky Header + Responsive Auto-Fit Grid + `position: relative/absolute` Discount Badge ដើម្បីបានអេក្រង់ **Khmer Café POS** ដ៏ស្អាតមួយដែលរួចរាល់សម្រាប់យកទៅដាក់ក្នុង Angular ឬ Next.js!

```html
<style>
  .pos-app {
    --brand: #ea580c; --bg: #f8fafc;
    background: var(--bg); border: 1px solid #cbd5e1; border-radius: 14px; overflow: hidden;
  }
  .pos-top {
    display: flex; justify-content: space-between; align-items: center;
    background: #0f172a; color: white; padding: 12px 16px;
  }
  .pos-body { display: grid; grid-template-columns: repeat(auto-fit, minmax(150px, 1fr)); gap: 12px; padding: 14px; }
  .item-box {
    position: relative; background: white; border: 1px solid #e2e8f0; border-radius: 12px;
    padding: 14px; text-align: center; transition: transform 0.15s, box-shadow 0.15s;
  }
  .item-box:hover { transform: translateY(-2px); box-shadow: 0 8px 18px rgba(0,0,0,0.06); }
  .off-tag {
    position: absolute; top: 8px; right: 8px; background: #ef4444; color: #fff;
    font-size: 11px; font-weight: 800; padding: 2px 7px; border-radius: 999px;
  }
  .add-cart {
    margin-top: 8px; width: 100%; border: none; padding: 7px; border-radius: 8px;
    background: var(--brand); color: white; font-weight: 700; cursor: pointer;
  }
</style>

<section class="pos-app">
  <header class="pos-top">
    <strong>☕ Khmer Café POS</strong>
    <span style="font-size:13px;color:#cbd5e1;">HTML5 + CSS3 Pro</span>
  </header>
  <main class="pos-body">
    <article class="item-box">
      <span class="off-tag">-10%</span>
      <div style="font-size:28px;">🥤</div>
      <strong>Oreo Frappe</strong>
      <div style="color:#16a34a;font-weight:800;">$3.78</div>
      <button class="add-cart">+ បន្ថែម</button>
    </article>
    <article class="item-box">
      <div style="font-size:28px;">☕</div>
      <strong>Iced Latte</strong>
      <div style="color:#16a34a;font-weight:800;">$2.50</div>
      <button class="add-cart">+ បន្ថែម</button>
    </article>
    <article class="item-box">
      <span class="off-tag">HOT</span>
      <div style="font-size:28px;">🍵</div>
      <strong>Matcha Cream</strong>
      <div style="color:#16a34a;font-weight:800;">$3.80</div>
      <button class="add-cart">+ បន្ថែម</button>
    </article>
  </main>
</section>
```

**DOM & CSS Inspector:**
```text
HTML Elements (23 tags): style, section, header, strong, span, main, article, div, button
CSS Rules (7): .pos-app | .pos-top | .pos-body | .item-box | .item-box:hover | .off-tag | .add-cart
Features Detected: Semantic HTML5, CSS Grid, Flexbox, CSS Position, Transitions/Animations, CSS Variables, Forms/Controls
```
