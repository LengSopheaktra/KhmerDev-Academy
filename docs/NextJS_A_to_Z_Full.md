# មេរៀន Next.js 16 Full-Stack + MongoDB A–Z ជាភាសាខ្មែរ (៣០ មេរៀនពេញ)
> បកប្រែ និងពន្យល់លម្អិតពីវីដេអូ **PedroTech — NextJS 16 Full Course 2026 | Job Application Tracker w/ MongoDB** (`https://www.youtube.com/watch?v=vCIsrOGNhas`)

---

## ផ្នែកទី ១៖ មូលដ្ឋាន Next.js 16 App Router & UI

### មេរៀនទី ១ — ស្គាល់ Next.js 16 Full-Stack Framework & រចនាសម្ព័ន្ធគម្រោង

**Next.js 16** គឺជា Full-Stack React Framework កំពូលសម្រាប់បង្កើតវេបសាយល្បឿនលឿន, SEO ល្អ (Server-Side Rendering) និងអាចសរសេរទាំង **Frontend UI** និង **Backend API / Database** នៅក្នុង Project តែមួយ!

| អត្ថប្រយោជន៍ Next.js 16 | ពន្យល់ជាភាសាខ្មែរ |
| :--- | :--- |
| **App Router (`app/`)** | បង្កើត Folder & `page.tsx` គឺក្លាយជា URL Route ដោយស្វ័យប្រវត្តិ |
| **Server Components** | កូដរត់លើ Server (ទាញ MongoDB ផ្ទាល់) គ្មានបញ្ជូនកូដសម្ងាត់ទៅ Browser |
| **Server Actions** | ហៅ Function Backend (`'use server'`) ពី Form ផ្ទាល់ មិនបាច់បង្កើត API ច្រើន |
| **Turbopack & Tailwind v4** | Compile កូដលឿន និងរចនា UI ទំនើបដូច Dashboard ពិតៗ |

```mermaid
flowchart LR
  A["npx create-next-app@latest"] --> B["App Router (app/)"] --> C["Server Components + MongoDB"] --> D["Deploy លើ Vercel"]
```

```typescript
interface NextAppInfo {
  framework: string;
  router: string;
  database: string;
  styling: string;
}

const appConfig: NextAppInfo = {
  framework: "Next.js 16 (React 19 + Turbopack)",
  router: "App Router (app/)",
  database: "MongoDB + Mongoose",
  styling: "Tailwind CSS v4 + TypeScript",
};

console.log("Framework:", appConfig.framework);
console.log("Stack:", appConfig.router, "+", appConfig.database);
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Framework: Next.js 16 (React 19 + Turbopack)
Stack: App Router (app/) + MongoDB + Mongoose
```

### មេរៀនទី ២ — ការបង្កើត URL តាម Folder (File-Based Routing)

ក្នុង Next.js App Router គ្រប់ **Folder** គឺជាផ្នែកមួយនៃ URL ហើយឯកសារ `page.tsx` ជាអ្នកបង្ហាញទំព័រ៖
- `app/page.tsx` ➔ `/` (ទំព័រដើម Landing Page)
- `app/dashboard/page.tsx` ➔ `/dashboard` (ទំព័រគ្រប់គ្រងការដាក់ពាក្យការងារ)
- `app/sign-in/page.tsx` ➔ `/sign-in` និង `app/sign-up/page.tsx` ➔ `/sign-up`

```typescript
const appRoutes: Record<string, string> = {
  "app/page.tsx": "/",
  "app/sign-in/page.tsx": "/sign-in",
  "app/sign-up/page.tsx": "/sign-up",
  "app/dashboard/page.tsx": "/dashboard",
};

function resolveRoute(filePath: string): string {
  return appRoutes[filePath] || "404 Not Found";
}

console.log("Landing:", resolveRoute("app/page.tsx"));
console.log("Dashboard:", resolveRoute("app/dashboard/page.tsx"));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Landing: /
Dashboard: /dashboard
```

### មេរៀនទី ៣ — បង្កើត Landing Page ស្អាតជាមួយ Tailwind CSS

នៅនាទី `06:20` PedroTech បង្កើតទំព័រដើម **Job Application Tracker** ដែលមាន Navbar, Hero Headline, ប៊ូតុង **Start for Free** និង Preview Tabs បង្ហាញមុខងារកម្មវិធី។

```typescript
interface HeroProps {
  title: string;
  ctaText: string;
  features: string[];
}

function HomePageHero(props: HeroProps): string {
  return `<h1>${props.title}</h1> | CTA: [${props.ctaText}] | Tabs: ${props.features.join(", ")}`;
}

const rendered = HomePageHero({
  title: "A better way to track your job application.",
  ctaText: "Start for Free ->",
  features: ["Organize Applications", "Get Hired", "Manage Boards"],
});

console.log("Landing Page:", rendered);
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Landing Page: <h1>A better way to track your job application.</h1> | CTA: [Start for Free ->] | Tabs: Organize Applications, Get Hired, Manage Boards
```

### មេរៀនទី ៤ — RootLayout (app/layout.tsx), Google Fonts & Metadata SEO

`app/layout.tsx` គឺជាសំបកមេ (`<html>` និង `<body>`) ដែលរុំជុំវិញគ្រប់ទំព័រទាំងអស់ ដូច្នេះ `<Navbar />`, `Kantumruy Pro` / `Geist` Font និង `export const metadata` សម្រាប់ Google SEO ត្រូវដាក់នៅទីនេះ។

```typescript
interface Metadata {
  title: string;
  description: string;
}

const metadata: Metadata = {
  title: "JobTrackr — Job Application Tracker",
  description: "Track job applications with Next.js 16 & MongoDB",
};

function RootLayout(children: string): string {
  return `<html lang="km"><Navbar />${children}</html>`;
}

console.log("SEO Title:", metadata.title);
console.log(RootLayout("<main>Dashboard Content</main>"));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
SEO Title: JobTrackr — Job Application Tracker
<html lang="km"><Navbar /><main>Dashboard Content</main></html>
```

### មេរៀនទី ៥ — Server Component ទល់នឹង Client Component ('use client')

នៅក្នុង Next.js 16 **Component ទាំងអស់ជា Server Component ជាលំនាំដើម**!
- **Server Component (Default)៖** ភ្ជាប់ MongoDB ផ្ទាល់, មិនបន្ទុក JS ទៅ Browser ឡើយ។
- **Client Component (`'use client'`)៖** ប្រើតែពេលត្រូវការ `useState`, `useEffect`, ឬ Event ចុច `onClick` / Drag & Drop ប៉ុណ្ណោះ!

```typescript
// ការប្រៀបធៀបកន្លែងរត់របស់ Component ទាំង ២
function inspectComponent(hasHooksOrOnClick: boolean): string {
  if (hasHooksOrOnClick) {
    return "'use client' -> រត់ក្នុង Browser (អាចប្រើ useState, onClick, Drag & Drop)";
  }
  return "Server Component (Default) -> រត់លើ Server (អាន MongoDB ផ្ទាល់, លឿន & សុវត្ថិភាព)";
}

console.log("DashboardPage:", inspectComponent(false));
console.log("ImageTabs:", inspectComponent(true));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
DashboardPage: Server Component (Default) -> រត់លើ Server (អាន MongoDB ផ្ទាល់, លឿន & សុវត្ថិភាព)
ImageTabs: 'use client' -> រត់ក្នុង Browser (អាចប្រើ useState, onClick, Drag & Drop)
```

### មេរៀនទី ៦ — ការប្តូរទំព័រដោយ <Link> និង useRouter()

កុំប្រើ `<a href="/dashboard">` ធម្មតាព្រោះវា Reload ពេញ Page! ប្រើ `<Link href="/dashboard">` សម្រាប់ប្តូរទំព័រភ្លាមៗ (Prefetch ទុកជាមុន) និង `useRouter().push('/dashboard')` បន្ទាប់ពី Login ជោគជ័យ។

```typescript
const historyStack: string[] = ["/"];

function navigateLink(href: string): void {
  historyStack.push(href);
  console.log("Client Transition ->", href);
}

navigateLink("/sign-in");
navigateLink("/dashboard");
console.log("History:", historyStack);
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Client Transition -> /sign-in
Client Transition -> /dashboard
History: ["/","/sign-in","/dashboard"]
```

### មេរៀនទី ៧ — Dynamic Routes [id] & ការប្រើ await params (Next.js 15/16)

សំខាន់ក្នុង Next.js 15 & 16៖ `params` គឺជា **Promise** ដូច្នេះក្នុង Server Component អ្នកត្រូវតែសរសេរ `const { id } = await params;`!

```typescript
async function JobDetailPage(paramsPromise: Promise<{ id: string }>) {
  const { id } = await paramsPromise;
  const job = nextDb.jobs.find((j) => j._id === id);
  if (!job) return notFound();
  console.log("Loaded Job:", job.company, "-", job.position);
  return job;
}

await JobDetailPage(Promise.resolve({ id: "job_1" }));
await JobDetailPage(Promise.resolve({ id: "job_999" }));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Loaded Job: ABA Bank - Full-Stack Developer
[Next404] -> 404 Not Found
```

### មេរៀនទី ៨ — loading.tsx, Suspense & error.tsx

Next.js បង្កើតផ្ទាំងរង់ចាំ និងការពារ Crash ដោយឯកសារពិសេស៖
- `loading.tsx` ៖ បង្ហាញ Spinner/Skeleton ដោយស្វ័យប្រវត្តិពេល Server កំពុងទាញ MongoDB។
- `error.tsx` (`'use client'`) ៖ ចាប់ Error ហើយផ្តល់ប៊ូតុង `reset()` សាកល្បងម្តងទៀត។

```typescript
async function renderWithLoading(isLoading: boolean, hasError: boolean) {
  if (hasError) return "error.tsx -> Something went wrong! [Retry]";
  if (isLoading) return "loading.tsx -> Loading Kanban Board Skeleton...";
  return "page.tsx -> Loaded " + nextDb.jobs.length + " job applications!";
}

console.log(await renderWithLoading(true, false));
console.log(await renderWithLoading(false, false));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
loading.tsx -> Loading Kanban Board Skeleton...
page.tsx -> Loaded 2 job applications!
```

### មេរៀនទី ៩ — បង្កើត REST API Routes (GET / POST route.ts)

ក្រៅពី Server Actions អ្នកអាចបង្កើត REST API Endpoint នៅ `app/api/jobs/route.ts` ដោយ Export Function ឈ្មោះ `GET`, `POST`, `PATCH`, `DELETE`។

```typescript
async function GET() {
  return NextResponse.json({ success: true, total: nextDb.jobs.length, data: nextDb.jobs });
}

async function POST(body: { company: string; position: string }) {
  if (!body.company) return NextResponse.json({ error: "Company required" }, { status: 400 });
  const created = { _id: "job_3", company: body.company, position: body.position, status: "applied", columnId: "col_2", userId: "usr_101", order: 1, salary: "$1,600" };
  nextDb.jobs.push(created);
  return NextResponse.json(created, { status: 201 });
}

console.log("POST:", await POST({ company: "Grab Cambodia", position: "Next.js Dev" }));
console.log("GET:", await GET());
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
POST: {"status":201,"json":{"_id":"job_3","company":"Grab Cambodia","position":"Next.js Dev","status":"applied","columnId":"col_2","userId":"usr_101","order":1,"salary":"$1,600"}}
GET: {"status":200,"json":{"success":true,"total":3,"data":[{"_id":"job_1","company":"ABA Bank","position":"Full-Stack Developer","status":"wishlist","columnId":"col_1","userId":"usr_101","order":0,"salary":"$1,500"},{"_id":"job_2","company":"Wing Bank","position":"Next.js Engineer","status":"applied","columnId":"col_2","userId":"usr_101","order":0,"salary":"$1,800"},{"_id":"job_3","company":"Grab Cambodia","position":"Next.js Dev","status":"applied","columnId":"col_2","userId":"usr_101","order":1,"salary":"$1,600"}]}}
```

### មេរៀនទី ១០ — សមាសធាតុ Navbar ស្វាគមន៍ User & next/image

`<Image src="..." width={...} height={...} />` ជួយបង្ហាប់រូបភាពជា WebP ស្វ័យប្រវត្តិ និងការពារកុំឱ្យលោតអេក្រង់ (CLS)។ ចំណែក Navbar ឆែក `session` ដើម្បីបង្ហាញប៊ូតុង **Sign In** ឬ **Dashboard + Logout**។

```typescript
async function NavbarComponent() {
  const session = await getSession(true);
  if (session) {
    return `Navbar: [Dashboard] [Avatar: ${session.user.name}] [Sign Out]`;
  }
  return "Navbar: [Log In] [Start for Free]";
}

console.log(await NavbarComponent());
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Navbar: [Dashboard] [Avatar: Sopheaktra] [Sign Out]
```

---

## ផ្នែកទី ២៖ MongoDB, Models & Authentication

### មេរៀនទី ១១ — ភ្ជាប់ MongoDB & Cache Connection (lib/db.ts)

ក្នុង Next.js Serverless / Development Hot-Reload កុំហៅ `mongoose.connect()` រាល់ Request! ត្រូវរក្សា Connection ទុកក្នុង `global.mongoose` ជា Singleton ដើម្បីកុំឱ្យពេញ Connection Limit របស់ MongoDB Atlas។

```mermaid
flowchart LR
  A["global.mongoose មាន Conn ស្រាប់?"] -- "មាន" --> B["ប្រើ Connection ចាស់ភ្លាម (0ms)"]
  A -- "អត់" --> C["mongoose.connect(MONGODB_URI) រួច Cache"]
```

```typescript
let cachedConn: { uri: string; readyState: number } | null = null;

async function connectDB(uri: string) {
  if (cachedConn) {
    console.log("Reusing cached MongoDB connection!");
    return cachedConn;
  }
  await nextDb.connect(uri);
  cachedConn = { uri, readyState: 1 };
  return cachedConn;
}

await connectDB("mongodb+srv://user:secret@cluster0.mongodb.net/jobtracker");
await connectDB("mongodb+srv://user:secret@cluster0.mongodb.net/jobtracker");
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
[MongoDB] Connected pool -> mongodb+srv://***@cluster0.mongodb.net/jobtracker
Reusing cached MongoDB connection!
```

### មេរៀនទី ១២ — គ្រប់គ្រងអថេរសម្ងាត់ (.env.local & NEXT_PUBLIC_)

- អថេរធម្មតា (`MONGODB_URI`, `BETTER_AUTH_SECRET`) អានបានតែលើ **Server** (សុវត្ថិភាព 100%)។
- អថេរផ្តើមដោយ `NEXT_PUBLIC_` ប៉ុណ្ណោះដែលអាចបញ្ជូនទៅ Browser បាន (កុំដាក់ Password Database ក្នុង `NEXT_PUBLIC_` ដាច់ខាត!)។

```typescript
const env = {
  MONGODB_URI: "mongodb+srv://admin:pass@cluster.mongodb.net/db",
  BETTER_AUTH_SECRET: "super_secret_key_2026",
  NEXT_PUBLIC_APP_URL: "http://localhost:3000",
};

function getPublicEnv(): Record<string, string> {
  const pub: Record<string, string> = {};
  Object.entries(env).forEach(([k, v]) => {
    if (k.startsWith("NEXT_PUBLIC_")) pub[k] = v;
  });
  return pub;
}

console.log("Safe Browser Env:", getPublicEnv());
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Safe Browser Env: {"NEXT_PUBLIC_APP_URL":"http://localhost:3000"}
```

### មេរៀនទី ១៣ — រៀបចំប្រព័ន្ធ Auth (Better Auth + MongoDB Adapter)

នៅនាទី `01:10:00` វគ្គសិក្សាប្រើ **Better Auth** ភ្ជាប់ជាមួយ `mongodbAdapter(db)` ដើម្បីគ្រប់គ្រង Sign Up, Sign In, Password Hashing និង Session Cookie ដោយស្វ័យប្រវត្តិ (ថែមទាំងអាច Hook បង្កើត Board ឱ្យ User ថ្មីពេលចុះឈ្មោះ!)។

```typescript
const authConfig = {
  database: "mongodbAdapter(client.db())",
  emailAndPassword: { enabled: true },
  sessionExpiresInDays: 7,
  onUserCreatedHook: async (user: { id: string; email: string }) => {
    console.log("Hook -> Creating default Kanban board for", user.email);
    return { boardName: "Job Hunt", owner: user.id };
  },
};

const hookRes = await authConfig.onUserCreatedHook({ id: "usr_101", email: "pheaktra@khmerdev.com" });
console.log("Auth Result:", hookRes);
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Hook -> Creating default Kanban board for pheaktra@khmerdev.com
Auth Result: {"boardName":"Job Hunt","owner":"usr_101"}
```

### មេរៀនទី ១៤ — ទំព័រចុះឈ្មោះ Sign Up & ត្រួតពិនិត្យទិន្នន័យ

បង្កើត Sign Up Client Component ដែលទទួល `name`, `email`, `password` ពិនិត្យប្រវែង Password (យ៉ាងតិច 8 តួ) មុនពេលផ្ញើទៅ `authClient.signUp.email(...)`។

```typescript
function validateSignUp(name: string, email: string, password: string): { ok: boolean; error?: string } {
  if (!name.trim()) return { ok: false, error: "សូមបញ្ចូលឈ្មោះ!" };
  if (!email.includes("@")) return { ok: false, error: "Email មិនត្រឹមត្រូវ!" };
  if (password.length < 8) return { ok: false, error: "Password ត្រូវមានយ៉ាងតិច 8 តួអក្សរ!" };
  return { ok: true };
}

console.log("Test 1:", validateSignUp("Pheaktra", "bad-email", "123"));
console.log("Test 2:", validateSignUp("Pheaktra", "pheaktra@khmerdev.com", "StrongPass99"));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Test 1: {"ok":false,"error":"Email មិនត្រឹមត្រូវ!"}
Test 2: {"ok":true}
```

### មេរៀនទី ១៥ — Sign In & ទាញ Session លើ Server (getSession)

បង្កើត Helper Function `getSession()` នៅក្នុង `lib/auth/auth.ts` ដោយបញ្ជូន `await headers()` ដើម្បីឱ្យ Server Component និង Server Actions គ្រប់កន្លែងដឹងថា User ណាកំពុងប្រើប្រាស់!

```typescript
async function verifyLogin(email: string, password: string) {
  if (email === "pheaktra@khmerdev.com" && password === "StrongPass99") {
    const session = await getSession(true);
    console.log("Login OK! Welcome:", session?.user.name);
    return redirect("/dashboard");
  }
  return { error: "Invalid email or password" };
}

await verifyLogin("pheaktra@khmerdev.com", "StrongPass99");
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Login OK! Welcome: Sopheaktra
[NextRedirect] -> "/dashboard"
```

### មេរៀនទី ១៦ — ការពារ Route ឯកជនដោយ proxy.ts (Next.js 16 Proxy)

នៅក្នុង **Next.js 16** ឯកសារ `middleware.ts` ត្រូវបានជំនួសដោយ `proxy.ts` (Export `function proxy(request: NextRequest)`):
- បើអ្នកមិនទាន់ Login ចូល `/dashboard` ➔ បញ្ជូនទៅ `/sign-in` ភ្លាម!
- បើអ្នក Login រួចហើយចូល `/sign-in` ➔ បញ្ជូនទៅ `/dashboard` វិញ!

```typescript
function proxy(pathname: string, hasSession: boolean) {
  if (pathname.startsWith("/dashboard") && !hasSession) {
    return NextResponse.redirect("https://app.local/sign-in");
  }
  if ((pathname === "/sign-in" || pathname === "/sign-up") && hasSession) {
    return NextResponse.redirect("https://app.local/dashboard");
  }
  return NextResponse.next();
}

console.log("Guest -> /dashboard:", proxy("/dashboard", false));
console.log("LoggedIn -> /sign-in:", proxy("/sign-in", true));
console.log("LoggedIn -> /dashboard:", proxy("/dashboard", true));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Guest -> /dashboard: {"status":307,"location":"https://app.local/sign-in"}
LoggedIn -> /sign-in: {"status":307,"location":"https://app.local/dashboard"}
LoggedIn -> /dashboard: {"status":200,"next":true}
```

### មេរៀនទី ១៧ — រចនា Mongoose Models (Board, Column, JobApplication)

នៅនាទី `01:56:00` យើងរៀបចំទំនាក់ទំនង Database ៣ ជាន់ (3-Level Relational Schema) នៅក្នុង MongoDB៖
- **Board** (`name`, `userId`, `columns: ObjectId[]`)
- **Column** (`name`, `boardId`, `order`, `jobApplications: ObjectId[]`)
- **JobApplication** (`company`, `position`, `status`, `salary`, `columnId`, `boardId`, `userId`, `order`)

```mermaid
flowchart LR
  A["Board (Job Hunt)"] --> B["Column (Applied / Interviewing)"] --> C["JobApplication (ABA Bank, Wing...)"]
```

```typescript
interface IJobApp {
  company: string;
  position: string;
  columnId: string;
  order: number;
  salary?: string;
}

const sampleBoard = {
  boardName: nextDb.boards[0].name,
  columnsCount: nextDb.columns.length,
  firstJob: nextDb.jobs[0],
};

console.log("MongoDB Relational Board:", sampleBoard);
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
MongoDB Relational Board: {"boardName":"Job Hunt","columnsCount":3,"firstJob":{"_id":"job_1","company":"ABA Bank","position":"Full-Stack Developer","status":"wishlist","columnId":"col_1","userId":"usr_101","order":0,"salary":"$1,500"}}
```

### លំហាត់ទី ១៨ — បង្កើត Board និង 5 Columns លំនាំដើមពេលចុះឈ្មោះ

នៅពេល User ថ្មីចុះឈ្មោះលើកដំបូង Function `initializeUserBoard(userId)` បង្កើត Board ឈ្មោះ `"Job Hunt"` រួចបង្កើតជួរឈរ ៥ ដោយស្វ័យប្រវត្តិ៖ `Wish List`, `Applied`, `Interviewing`, `Offer`, `Rejected`។

```typescript
const DEFAULT_COLUMNS = ["Wish List", "Applied", "Interviewing", "Offer", "Rejected"];

function initializeUserBoard(userId: string) {
  const boardId = "brd_" + userId;
  const cols = DEFAULT_COLUMNS.map((name, idx) => ({
    _id: "col_" + (idx + 1),
    name,
    boardId,
    order: idx,
    jobApplications: [] as string[],
  }));
  return { _id: boardId, name: "Job Hunt", userId, columns: cols };
}

const newBoard = initializeUserBoard("usr_202");
console.log("Created Board:", newBoard.name, "| Columns:", newBoard.columns.map((c) => c.name));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Created Board: Job Hunt | Columns: ["Wish List","Applied","Interviewing","Offer","Rejected"]
```

---

## ផ្នែកទី ៣៖ Dashboard, Server Actions & Drag-Drop

### មេរៀនទី ១៩ — បង្កើត Dashboard Page ទាញទិន្នន័យ Board + Populate

នៅនាទី `02:30:00` ទំព័រ `app/dashboard/page.tsx` ជា **Async Server Component** ដែលហៅ `getSession()`, Query MongoDB Board របស់ User នោះ និង `.populate()` យក Columns + Jobs រួចបម្លែងជា Plain JSON (`JSON.parse(JSON.stringify(board))`) មុនបញ្ជូនទៅ Client Component!

```typescript
async function getBoardForDashboard() {
  const session = await getSession(true);
  if (!session) return redirect("/sign-in");
  const board = nextDb.boards.find((b) => b.userId === session.user.id);
  const hydratedCols = nextDb.columns.map((col) => ({
    name: col.name,
    jobs: nextDb.jobs.filter((j) => j.columnId === col._id),
  }));
  return { boardName: board?.name, columns: hydratedCols };
}

console.log("Dashboard Data:", await getBoardForDashboard());
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Dashboard Data: {"boardName":"Job Hunt","columns":[{"name":"Wish List","jobs":[{"_id":"job_1","company":"ABA Bank","position":"Full-Stack Developer","status":"wishlist","columnId":"col_1","userId":"usr_101","order":0,"salary":"$1,500"}]},{"name":"Applied","jobs":[{"_id":"job_2","company":"Wing Bank","position":"Next.js Engineer","status":"applied","columnId":"col_2","userId":"usr_101","order":0,"salary":"$1,800"}]},{"name":"Interviewing","jobs":[]}]}
```

### មេរៀនទី ២០ — បង្ហាញជួរឈរ Kanban Columns & JobCard Component

បែងចែក UI ជា `<KanbanBoard>` ➔ `<DroppableColumn>` ➔ `<JobApplicationCard>` ដោយតម្រៀប Cards តាមលេខរៀង `order` ពីតូចទៅធំ។

```typescript
function renderKanbanSummary() {
  return nextDb.columns.map((col) => {
    const cards = nextDb.jobs
      .filter((j) => j.columnId === col._id)
      .sort((a, b) => a.order - b.order)
      .map((j) => `${j.company} (${j.position})`);
    return `[${col.name}]: ${cards.length ? cards.join(" | ") : "(ទទេ)"}`;
  });
}

renderKanbanSummary().forEach((line) => console.log(line));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
[Wish List]: ABA Bank (Full-Stack Developer)
[Applied]: Wing Bank (Next.js Engineer)
[Interviewing]: (ទទេ)
```

### មេរៀនទី ២១ — បង្កើត Server Action បន្ថែម Job Application ('use server')

នៅនាទី `03:10:00` ជំនួសឱ្យ `fetch('/api/jobs')` PedroTech ប្រើ **Server Action** (`'use server'`) `createJobApplication(data)`:
1. ផ្ទៀងផ្ទាត់ `session`
2. រក `maxOrder + 1` ក្នុង Column គោលដៅ
3. Insert ចូល MongoDB និង Push `_id` ចូល `Column.jobApplications`
4. ហៅ `revalidatePath("/dashboard")` ដើម្បីឱ្យ UI Update ភ្លាមៗ!

```typescript
async function createJobApplication(input: { company: string; position: string; salary: string; columnId: string }) {
  const session = await getSession(true);
  if (!session) return { error: "Unauthorized" };
  const col = nextDb.columns.find((c) => c._id === input.columnId);
  if (!col) return { error: "Column not found" };

  const newJob = {
    _id: "job_" + (nextDb.jobs.length + 1),
    company: input.company,
    position: input.position,
    salary: input.salary,
    status: "applied",
    columnId: input.columnId,
    userId: session.user.id,
    order: col.jobApplications.length,
  };
  nextDb.jobs.push(newJob);
  col.jobApplications.push(newJob._id);
  revalidatePath("/dashboard");
  return { data: newJob };
}

console.log(await createJobApplication({ company: "Smart Axiata", position: "Backend Dev", salary: "$1,700", columnId: "col_2" }));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
[NextCache] revalidatePath("/dashboard")
{"data":{"_id":"job_3","company":"Smart Axiata","position":"Backend Dev","salary":"$1,700","status":"applied","columnId":"col_2","userId":"usr_101","order":1}}
```

### មេរៀនទី ២២ — គ្រប់គ្រង Loading State ពេល Submit Form (isPending)

ពេល User ចុចប៊ូតុង Submit Server Action ត្រូវបង្ហាញ `Saving...` និង Disable ប៊ូតុងការពារកុំឱ្យចុចបង្កើត Record ស្ទួនគ្នា!

```typescript
async function handleDialogSubmit(company: string) {
  let isSubmitting = true;
  console.log("UI State -> isSubmitting:", isSubmitting, "(Button Disabled)");
  const saved = { ok: true, company };
  isSubmitting = false;
  console.log("UI State -> isSubmitting:", isSubmitting, "| Saved:", saved);
}

await handleDialogSubmit("ACLEDA Bank");
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
UI State -> isSubmitting: true (Button Disabled)
UI State -> isSubmitting: false | Saved: {"ok":true,"company":"ACLEDA Bank"}
```

### មេរៀនទី ២៣ — កែប្រែព័ត៌មាន Job Application (updateJobApplication)

នៅនាទី `04:00:00` Function `updateJobApplication(id, updates)` ឆែកសិទ្ធិម្ចាស់ (`job.userId === session.user.id`) រួចកែ `company`, `position`, `salary` ឬប្តូរ Column ហើយហៅ `revalidatePath("/dashboard")`។

```typescript
async function updateJobApplication(jobId: string, updates: { position?: string; salary?: string }) {
  const session = await getSession(true);
  const job = nextDb.jobs.find((j) => j._id === jobId);
  if (!job || job.userId !== session?.user.id) return { error: "Forbidden" };

  if (updates.position) job.position = updates.position;
  if (updates.salary) job.salary = updates.salary;
  revalidatePath("/dashboard");
  return { updated: job };
}

console.log(await updateJobApplication("job_1", { position: "Senior Full-Stack", salary: "$2,400" }));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
[NextCache] revalidatePath("/dashboard")
{"updated":{"_id":"job_1","company":"ABA Bank","position":"Senior Full-Stack","status":"wishlist","columnId":"col_1","userId":"usr_101","order":0,"salary":"$2,400"}}
```

### មេរៀនទី ២៤ — លុប Job & ស្វែងរក (deleteJobApplication)

ពេលលុប Job មួយចេញ ត្រូវធ្វើ ២ ជំហាន៖ ដក `jobId` ចេញពី `Column.jobApplications` (ដោយ `$pull` ក្នុង MongoDB) រួចលុប Document ក្នុង `JobApplication.deleteOne()` និង `revalidatePath`!

```typescript
async function deleteJobApplication(jobId: string) {
  const idx = nextDb.jobs.findIndex((j) => j._id === jobId);
  if (idx === -1) return { error: "Not found" };
  const [removed] = nextDb.jobs.splice(idx, 1);
  nextDb.columns.forEach((c) => {
    c.jobApplications = c.jobApplications.filter((id) => id !== jobId);
  });
  revalidatePath("/dashboard");
  return { deletedCompany: removed.company, remaining: nextDb.jobs.length };
}

console.log(await deleteJobApplication("job_2"));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
[NextCache] revalidatePath("/dashboard")
{"deletedCompany":"Wing Bank","remaining":1}
```

### លំហាត់ទី ២៥ — បច្ចេកទេស Drag & Drop ប្តូរ Column + Sync MongoDB

នៅនាទី `04:30:00` ពេល User អូសកាតការងារពី Column **Wish List** ទៅ **Interviewing**：
1. Frontend ប្រើ Optimistic UI Update ឱ្យរលូនភ្លាម (0ms)
2. Server Action `moveJobToColumn(jobId, newColumnId, newOrder)` លុប ID ពី Column ចាស់ ហើយបញ្ចូលក្នុង Column ថ្មីរួច Sync MongoDB!

```typescript
async function moveJobToColumn(jobId: string, targetColId: string, newOrder: number) {
  const job = nextDb.jobs.find((j) => j._id === jobId);
  if (!job) return { error: "Job not found" };

  const oldCol = nextDb.columns.find((c) => c._id === job.columnId);
  const newCol = nextDb.columns.find((c) => c._id === targetColId);
  if (!newCol) return { error: "Target column not found" };

  if (oldCol) oldCol.jobApplications = oldCol.jobApplications.filter((id) => id !== jobId);
  job.columnId = targetColId;
  job.order = newOrder;
  newCol.jobApplications.splice(newOrder, 0, jobId);

  revalidatePath("/dashboard");
  return { moved: job.company, toColumn: newCol.name, order: job.order };
}

console.log(await moveJobToColumn("job_1", "col_3", 0));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
[NextCache] revalidatePath("/dashboard")
{"moved":"ABA Bank","toColumn":"Interviewing","order":0}
```

### មេរៀនទី ២៦ — គណនា Order Index ពេលតម្រៀប Cards ឡើងវិញ

ដើម្បីឱ្យលំដាប់ Card នៅដដែលពេល Refresh Page ត្រូវគណនា `order` ជាលេខបន្ទាប់ (`0, 100, 200...` ឬ re-index `0, 1, 2`) រាល់ពេល Drop!

```typescript
function reorderIds(list: string[], fromIndex: number, toIndex: number): string[] {
  const copy = [...list];
  const [moved] = copy.splice(fromIndex, 1);
  copy.splice(toIndex, 0, moved);
  return copy;
}

const cols = ["ABA Bank", "Wing Bank", "Smart Axiata"];
console.log("Before:", cols);
console.log("After drag index 2 -> 0:", reorderIds(cols, 2, 0));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Before: ["ABA Bank","Wing Bank","Smart Axiata"]
After drag index 2 -> 0: ["Smart Axiata","ABA Bank","Wing Bank"]
```

---

## ផ្នែកទី ៤៖ Next.js 16 Caching, Security & Vercel Deploy

### មេរៀនទី ២៧ — ប្រព័ន្ធ Cache ថ្មីរបស់ Next.js 16 ('use cache' & Tags)

**Next.js 16** ណែនាំ Directive `'use cache'` រួមជាមួយ `cacheTag("jobs")` និង `revalidateTag("jobs")` ដើម្បី Cache លទ្ធផល Database Query ឱ្យលឿនដូចរន្ទះ ហើយលុប Cache ចាស់ភ្លាមពេលមានការកែប្រែទិន្នន័យ!

```typescript
const cacheMap: Record<string, string> = {};

function cachedFetch(tag: string, freshVal: string): string {
  if (cacheMap[tag]) return "[CACHE HIT] " + cacheMap[tag];
  cacheMap[tag] = freshVal;
  return "[DB QUERY -> CACHED] " + freshVal;
}

console.log(cachedFetch("board_usr101", "2 Applications"));
console.log(cachedFetch("board_usr101", "2 Applications"));
revalidateTag("board_usr101");
delete cacheMap["board_usr101"];
console.log(cachedFetch("board_usr101", "3 Applications"));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
[DB QUERY -> CACHED] 2 Applications
[CACHE HIT] 2 Applications
[NextCache] revalidateTag("board_usr101")
[DB QUERY -> CACHED] 3 Applications
```

### មេរៀនទី ២៨ — ដាក់វេបសាយឡើង Production លើ Vercel (Deploy Checklist)

នៅនាទី `05:27:00` ជំហានចុងក្រោយដើម្បី Deploy ឡើង **Vercel** ដោយជោគជ័យ៖
1. Push កូដឡើង GitHub (`git push origin main`)
2. ដាក់ Environment Variables លើ Vercel Dashboard (`MONGODB_URI`, `BETTER_AUTH_SECRET`, `NEXT_PUBLIC_APP_URL`)
3. បើក Network Access (`0.0.0.0/0` ឬ Vercel Integration) ក្នុង MongoDB Atlas
4. Run `npm run build` ត្រួតពិនិត្យ TypeScript Errors មុន Deploy!

```typescript
const deployChecklist = [
  { step: "1. TypeScript & Build Check", ok: true },
  { step: "2. MONGODB_URI configured on Vercel", ok: true },
  { step: "3. BETTER_AUTH_SECRET set (32+ chars)", ok: true },
  { step: "4. MongoDB Atlas Network Access ready", ok: true },
];

const ready = deployChecklist.every((s) => s.ok);
console.log("Production Deploy Ready:", ready);
deployChecklist.forEach((s) => console.log("-", s.step, "=>", s.ok ? "PASS" : "FAIL"));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Production Deploy Ready: true
- 1. TypeScript & Build Check => PASS
- 2. MONGODB_URI configured on Vercel => PASS
- 3. BETTER_AUTH_SECRET set (32+ chars) => PASS
- 4. MongoDB Atlas Network Access ready => PASS
```

### មេរៀនទី ២៩ — សុវត្ថិភាព Server Actions (Ownership & Input Validation)

**ច្បាប់មាស Server Actions:** Server Actions គឺជា Public HTTP Endpoint! ដូច្នេះ **កុំជឿ ID ពី Client ដោយមិនឆែក `userId`** — ត្រូវតែផ្ទៀងផ្ទាត់ `session.user.id === record.userId` រាល់ពេល Update ឬ Delete ជានិច្ច!

```typescript
async function secureDeleteJob(jobId: string, requesterUserId: string) {
  const job = nextDb.jobs.find((j) => j._id === jobId);
  if (!job) return { status: 404, error: "Job not found" };
  if (job.userId !== requesterUserId) {
    return { status: 403, error: "Forbidden: អ្នកគ្មានសិទ្ធិលុបទិន្នន័យអ្នកដទៃទេ!" };
  }
  return { status: 200, message: "Authorized delete for " + job.company };
}

console.log("Hacker attempt:", await secureDeleteJob("job_1", "usr_hacker_999"));
console.log("Owner attempt:", await secureDeleteJob("job_1", "usr_101"));
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
Hacker attempt: {"status":403,"error":"Forbidden: អ្នកគ្មានសិទ្ធិលុបទិន្នន័យអ្នកដទៃទេ!"}
Owner attempt: {"status":200,"message":"Authorized delete for ABA Bank"}
```

### Capstone #30 — លំហូរពេញលេញ Job Application Tracker (Auth → MongoDB → Kanban)

គម្រោងសង្ខេបបញ្ចប់វគ្គ **Next.js 16 + MongoDB**：
1. ភ្ជាប់ MongoDB Singleton
2. ពិនិត្យ Session User
3. បន្ថែម Job Application ថ្មីចូល Board
4. អូសប្តូរ Column ទៅ **Interviewing** ហើយ `revalidatePath('/dashboard')`!

```typescript
async function runFullJobTrackerDemo() {
  await nextDb.connect("mongodb+srv://demo:pass@cluster.mongodb.net/jobtracker");
  const session = await getSession(true);
  if (!session) return redirect("/sign-in");

  const appJob = {
    _id: "job_99",
    company: "Chip Mong Group",
    position: "Next.js 16 Developer",
    status: "interviewing",
    columnId: "col_3",
    userId: session.user.id,
    order: 0,
    salary: "$2,200",
  };
  nextDb.jobs.push(appJob);
  nextDb.columns[2].jobApplications.push(appJob._id);
  revalidatePath("/dashboard");

  console.log("User:", session.user.name, "| Total Tracked Jobs:", nextDb.jobs.length);
  console.log("Interviewing Column Jobs:", nextDb.columns[2].jobApplications);
}

await runFullJobTrackerDemo();
```

**លទ្ធផល Output (Next.js 16 TS):**
```text
[MongoDB] Connected pool -> mongodb+srv://***@cluster.mongodb.net/jobtracker
[NextCache] revalidatePath("/dashboard")
User: Sopheaktra | Total Tracked Jobs: 3
Interviewing Column Jobs: ["job_99"]
```
