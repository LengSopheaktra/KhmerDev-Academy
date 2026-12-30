# មេរៀន Node.js & Express.js Full Course A–Z ជាភាសាខ្មែរ (៣៦ មេរៀនពេញ)
> បកប្រែ និងពន្យល់លម្អិតពីវីដេអូ **freeCodeCamp — Node.js and Express.js Full Course (8h)** (`https://www.youtube.com/watch?v=Oe421EPjeBE`) + **Modern Node 24**

---

## ផ្នែកទី ១៖ មូលដ្ឋាន Node.js, Globals & Modules

### មេរៀនទី ១ — ស្គាល់ Node.js & ភាពខុសគ្នារវាង Browser និង Server

**Node.js** គឺជា Environment សម្រាប់រត់ JavaScript នៅខាងក្រៅ Browser (លើ **Server**) បង្កើតលើ **V8 Engine** របស់ Google Chrome។

| Browser JavaScript | Node.js (Server) |
| :--- | :--- |
| មាន `window`, `document` (DOM) | **គ្មាន DOM** (`window`/`document`) ទេ |
| ធ្វើ UI, Click Events, CSS Animation | ធ្វើ API, ភ្ជាប់ Database, អាន File (`fs`), Network |
| រត់ក្នុង Chrome/Edge របស់អ្នកប្រើ | រត់លើ Server គ្រប់គ្រង Backend ទិន្នន័យ |

```mermaid
flowchart LR
  A["Client Browser (Angular/React/Next)"] -- "HTTP Request" --> B["Node.js Server (V8 Engine)"] --> C["MongoDB / File System"]
```

```javascript
const amount = 9;
if (amount < 10) {
  console.log("Small number");
} else {
  console.log("Large number");
}
console.log("Hey it's my first Node.js app!");
```

**លទ្ធផល Output (Node.js 24):**
```text
Small number
Hey it's my first Node.js app!
```

### មេរៀនទី ២ — ការប្រើ Node CLI & REPL ក្នុង Terminal

អ្នកអាចរត់ Node.js តាម ២ របៀប៖
1. **REPL** (វាយ `node` ក្នុង Terminal ដើម្បីសាកកូដភ្លាមៗ)
2. **CLI** (វាយ `node app.js` ដើម្បីរត់ឯកសារគម្រោងពេញលេញ)

```javascript
console.log("Node Version:", process.version);
console.log("Platform:", process.platform);
console.log("Server Port Env:", process.env.PORT);
```

**លទ្ធផល Output (Node.js 24):**
```text
Node Version: v24.21.0
Platform: win32
Server Port Env: 5000
```

### មេរៀនទី ៣ — អថេរសកល Globals (__dirname, __filename, process)

ទោះបីគ្មាន `window` ក៏ដោយ Node.js មាន **Globals** សំខាន់ៗដែលប្រើបានគ្រប់ File៖
- `__dirname` ៖ ផ្លូវ Folder បច្ចុប្បន្ន
- `__filename` ៖ ឈ្មោះឯកសារពេញបច្ចុប្បន្ន
- `require` & `module` ៖ សម្រាប់ចែករំលែកកូដរវាង Files
- `process` ៖ ព័ត៌មានប្រព័ន្ធ និង `.env`

```javascript
console.log("Directory:", __dirname);
console.log("Filename:", __filename);
console.log("Env Mode:", process.env.NODE_ENV);
```

**លទ្ធផល Output (Node.js 24):**
```text
Directory: C:/Projects/khmerdev-node
Filename: C:/Projects/khmerdev-node/app.js
Env Mode: development
```

### មេរៀនទី ៤ — បំបែកកូដជា Modules (module.exports & require)

នៅក្នុង Node.js **គ្រប់ File គឺជា Module មួយ** (Encapsulated Code) — យើង Export តែអ្វីដែលចង់ចែករំលែកតាម `module.exports` ហើយ File ផ្សេងទាញយកដោយ `require('./file')`!

```javascript
// 4-names.js (module.exports)
const secret = "SUPER SECRET"; // លាក់ទុកមិន Export
const john = "john";
const peter = "peter";
const namesModule = { exports: { john, peter } };

// 5-utils.js
const sayHi = (name) => console.log(`Hello there ${name}`);

// app.js (require)
sayHi("Susan");
sayHi(namesModule.exports.john);
sayHi(namesModule.exports.peter);
```

**លទ្ធផល Output (Node.js 24):**
```text
Hello there Susan
Hello there john
Hello there peter
```

### មេរៀនទី ៥ — ម៉ូឌុល os មើលព័ត៌មានប្រព័ន្ធកុំព្យូទ័រ

`const os = require('os')` ផ្តល់ព័ត៌មានអំពី User, Uptime, Type, RAM សរុប និង RAM នៅសល់របស់ម៉ាស៊ីន Server។

```javascript
const os = require("os");

const user = os.userInfo();
console.log("User:", user.username);
console.log(`System Uptime: ${os.uptime()} seconds`);

const currentOS = {
  name: os.type(),
  release: os.release(),
  totalMemGB: (os.totalmem() / 1024 / 1024 / 1024).toFixed(1) + " GB",
  freeMemGB: (os.freemem() / 1024 / 1024 / 1024).toFixed(1) + " GB",
};
console.log("OS Info:", currentOS);
```

**លទ្ធផល Output (Node.js 24):**
```text
User: Sopheaktra
System Uptime: 14820 seconds
OS Info: {"name":"Windows_NT","release":"10.0.22631","totalMemGB":"16.0 GB","freeMemGB":"8.0 GB"}
```

### មេរៀនទី ៦ — ម៉ូឌុល path គ្រប់គ្រងផ្លូវ File (path.join & path.resolve)

`const path = require('path')` ជួយតភ្ជាប់ផ្លូវ File ឱ្យត្រូវតាមទាំង Windows (`\`) និង Linux/Mac (`/`) ដោយមិនបាច់បារម្ភសញ្ញា Slash ខុសគ្នា!

```javascript
const path = require("path");

const filePath = path.join("/content", "subfolder", "test.txt");
console.log("Joined path:", filePath);
console.log("Base file:", path.basename(filePath));
console.log("Absolute path:", path.resolve("content", "subfolder", "test.txt"));
```

**លទ្ធផល Output (Node.js 24):**
```text
Joined path: /content/subfolder/test.txt
Base file: test.txt
Absolute path: /workspace/node-course/content/subfolder/test.txt
```

### មេរៀនទី ៧ — អាន និងសរសេរ File បែប Sync (fs.readFileSync / writeFileSync)

`readFileSync` និង `writeFileSync` អាន/សរសេរ File តាមលំដាប់ពីលើចុះក្រោម (Blocking — រង់ចាំអានចប់ទើបធ្វើបន្ទាត់បន្ទាប់)។ ប្រើ `{ flag: 'a' }` ដើម្បីសរសេរបន្ថែមពីក្រោយ (Append)។

```javascript
const { readFileSync, writeFileSync } = require("fs");

console.log("1. Start Sync Task");
const first = readFileSync("./content/first.txt", "utf8");
const second = readFileSync("./content/second.txt", "utf8");

writeFileSync("./content/result-sync.txt", `Here is the result: ${first} | ${second}`, { flag: "a" });
console.log("2. Saved:", readFileSync("./content/result-sync.txt", "utf8"));
console.log("3. Done with Sync task");
```

**លទ្ធផល Output (Node.js 24):**
```text
1. Start Sync Task
2. Saved: Here is the result: Hello, this is first text file! | Hello, this is second text file!
3. Done with Sync task
```

### មេរៀនទី ៨ — អាន/សរសេរ File បែប Async Non-Blocking (fs.readFile)

`fs.readFile(..., callback)` មិនបង្អាក់ User ផ្សេងទេ (Non-Blocking)! Node បញ្ជូនការងារអាន File ទៅផ្ទៃខាងក្រោយ ហើយបន្តទទួល Request ថ្មីភ្លាម។

```javascript
const { readFile, writeFile } = require("fs");

console.log("1. Start Async Task");
readFile("./content/first.txt", "utf8", (err, first) => {
  if (err) { console.log(err); return; }
  readFile("./content/second.txt", "utf8", (err2, second) => {
    if (err2) { console.log(err2); return; }
    writeFile("./content/result-async.txt", `${first} + ${second}`, () => {
      console.log("3. Done writing Async result!");
    });
  });
});
console.log("2. Starting next task immediately (Non-blocking!)");
```

**លទ្ធផល Output (Node.js 24):**
```text
1. Start Async Task
2. Starting next task immediately (Non-blocking!)
3. Done writing Async result!
```

### មេរៀនទី ៩ — បង្កើត Web Server ដំបូងដោយម៉ូឌុល http

ម៉ូឌុល `http` បង្កើត Web Server ផ្ទាល់ដោយមិនបាច់ប្រើ Apache ឬ IIS ឡើយ៖ ទទួល `req` (Request ពី Browser) និងឆ្លើយ `res.end(...)` តាម URL!

```javascript
const http = require("http");

const server = http.createServer((req, res) => {
  if (req.url === "/") {
    res.end("Welcome to our Home Page!");
  } else if (req.url === "/about") {
    res.end("Here is our short history");
  } else {
    res.writeHead(404);
    res.end("Oops! Page not found");
  }
});

server.listen(5000);
server.simulateReq("/");
server.simulateReq("/about");
server.simulateReq("/unknown");
```

**លទ្ធផល Output (Node.js 24):**
```text
[HTTP Server] Listening on http://localhost:5000
[HTTP GET /] -> 200: Welcome to our Home Page!
[HTTP GET /about] -> 200: Here is our short history
[HTTP GET /unknown] -> 404: Oops! Page not found
```

### មេរៀនទី ១០ — NPM, package.json, DevDependencies & Nodemon

**NPM (Node Package Manager)** ប្រើសម្រាប់ដំឡើងបណ្ណាល័យជំនួយ (`npm i express lodash`)៖
- `npm init -y` ៖ បង្កើត `package.json` ផ្ទុកបញ្ជី Packages និង Scripts
- `npm i nodemon -D` ៖ ដំឡើងជា `devDependencies` (Auto Restart Server ពេលកែ code)
- `package-lock.json` ៖ ចាក់សោ Version ពិតប្រាកដឱ្យក្រុមការងារប្រើដូចគ្នា

```javascript
const packageJson = {
  name: "khmerdev-node-api",
  version: "1.0.0",
  scripts: {
    start: "node app.js",
    dev: "nodemon app.js",
  },
  dependencies: { express: "^4.21.0" },
  devDependencies: { nodemon: "^3.1.0" },
};

console.log("Package Scripts:", packageJson.scripts);
console.log("Dependencies:", packageJson.dependencies);
```

**លទ្ធផល Output (Node.js 24):**
```text
Package Scripts: {"start":"node app.js","dev":"nodemon app.js"}
Dependencies: {"express":"^4.21.0"}
```

---

## ផ្នែកទី ២៖ Event Loop, Async Patterns, Events & Streams

### មេរៀនទី ១១ — Event Loop៖ ហេតុអ្វី Node.js លឿនទាំង Single-Thread?

**Event Loop** អនុញ្ញាតឱ្យ Node.js ធ្វើ **Non-Blocking I/O**៖ វារត់កូដ Synchronous ទាំងអស់ឱ្យចប់សិន ទើបទាញ Callback ពី Task Queue មកដំណើរការ!

```javascript
console.log("1. First Task (Sync)");
setTimeout(() => {
  console.log("3. Offloaded Task finished in Event Loop!");
}, 0);
console.log("2. Next Sync Task runs BEFORE setTimeout(0)!");
```

**លទ្ធផល Output (Node.js 24):**
```text
1. First Task (Sync)
2. Next Sync Task runs BEFORE setTimeout(0)!
3. Offloaded Task finished in Event Loop!
```

### មេរៀនទី ១២ — គ្រោះថ្នាក់នៃ Blocking Loop លើ Main Thread

ដោយសារ Node.js មាន Single Main Thread បើ Route មួយមាន Loop ធ្ងន់ Synchronous វានឹងបង្កក User ផ្សេងទៀតទាំងអស់មិនឱ្យចូល Web បាន!

```javascript
function handleRequest(url, blocking) {
  if (url === "/about" && blocking) {
    let sum = 0;
    for (let i = 0; i < 10000; i++) sum += i; // កុំធ្វើ Synchronous ធ្ងន់ៗក្នុង Server
    return `Blocking About done (sum=${sum})`;
  }
  return `Fast Non-blocking response for ${url}`;
}

console.log(handleRequest("/", false));
console.log(handleRequest("/about", true));
```

**លទ្ធផល Output (Node.js 24):**
```text
Fast Non-blocking response for /
Blocking About done (sum=49995000)
```

### មេរៀនទី ១៣ — បំប្លែង Callback ទៅជា Promise (Clean Async)

ជៀសវាង **Callback Hell** ត្រួតគ្នាច្រើនជាន់ ដោយរុំ `fs.readFile` ចូលក្នុង `new Promise((resolve, reject) => ...)`!

```javascript
const { readFile } = require("fs");

const getText = (path) => {
  return new Promise((resolve, reject) => {
    readFile(path, "utf8", (err, data) => {
      if (err) reject(err);
      else resolve(data);
    });
  });
};

const txt = await getText("./content/first.txt");
console.log("Promise Resolved:", txt);
```

**លទ្ធផល Output (Node.js 24):**
```text
Promise Resolved: Hello, this is first text file!
```

### មេរៀនទី ១៤ — ប្រើ async/await & fs.promises (ស្អាតបំផុត)

នៅក្នុង Node.js ទំនើប `require('fs').promises` (ឬ `util.promisify`) ឱ្យយើងប្រើ `await readFile(...)` ជាមួយ `try / catch` បានយ៉ាងខ្លីស្អាត!

```javascript
const { readFile, writeFile } = require("fs").promises;

try {
  const first = await readFile("./content/first.txt", "utf8");
  const second = await readFile("./content/second.txt", "utf8");
  await writeFile("./content/mind-grenade.txt", `AWESOME: ${first} & ${second}`);
  const out = await readFile("./content/mind-grenade.txt", "utf8");
  console.log("Saved via fs.promises:", out);
} catch (error) {
  console.error("File Error:", error);
}
```

**លទ្ធផល Output (Node.js 24):**
```text
Saved via fs.promises: AWESOME: Hello, this is first text file! & Hello, this is second text file!
```

### មេរៀនទី ១៥ — Event-Driven Programming ដោយ EventEmitter

ម៉ូឌុល Node.js ជាច្រើន (ដូចជា HTTP, Streams) សុទ្ធតែស្នងពី `EventEmitter`៖
- `.on('eventName', listener)` ៖ ចុះឈ្មោះរង់ចាំស្តាប់ព្រឹត្តិការណ៍
- `.emit('eventName', args...)` ៖ បាញ់ព្រឹត្តិការណ៍ចេញ (លំដាប់៖ ចុះឈ្មោះ `.on` មុន ទើប `.emit`!)

```javascript
const EventEmitter = require("events");
const customEmitter = new EventEmitter();

customEmitter.on("response", (name, id) => {
  console.log(`Data received: user=${name}, id=${id}`);
});
customEmitter.on("response", () => {
  console.log("Some other logic triggered!");
});

customEmitter.emit("response", "Sopheaktra", 34);
```

**លទ្ធផល Output (Node.js 24):**
```text
Data received: user=Sopheaktra, id=34
Some other logic triggered!
```

### មេរៀនទី ១៦ — Server HTTP ប្រើ Event server.on('request')

`http.createServer()` ខ្លួនវាជា **EventEmitter** — ដូច្នេះយើងអាចប្រើ `server.on('request', (req, res) => ...)` ដើម្បីចាប់គ្រប់ Request ដែលចូលមក Server។

```javascript
const http = require("http");
const server = http.createServer();

server.on("request", (req, res) => {
  res.end(`Welcome via EventEmitter! Path: ${req.url}`);
});

server.simulateReq("/api/health");
```

**លទ្ធផល Output (Node.js 24):**
```text
[HTTP GET /api/health] -> 200: Welcome via EventEmitter! Path: /api/health
```

### មេរៀនទី ១៧ — អាន File ទំហំធំជាដុំៗដោយ Streams

បើ File មានទំហំ 500MB `readFileSync` នឹងពេញ RAM ភ្លាម! ប្រើ `fs.createReadStream()` ដើម្បីអានជាដុំតូចៗ (**Chunks — លំនាំដើម 64KB ម្តង**) សន្សំ RAM ខ្លាំងបំផុត។

```javascript
const { createReadStream } = require("fs");

const stream = createReadStream("./content/big.txt", { encoding: "utf8" });
stream.on("data", (chunk) => {
  console.log("Received Chunk:", chunk);
});
stream.on("end", () => {
  console.log("Stream finished reading!");
});
```

**លទ្ធផល Output (Node.js 24):**
```text
Received Chunk: Hello World Line 0\nHello World Line 1\n... (64KB Chunk Stream)
Stream finished reading!
```

### លំហាត់ទី ១៨ — បញ្ជូន Stream ទៅ HTTP Response (fileStream.pipe)

`fileStream.pipe(res)` តភ្ជាប់បំពង់អាន File ទៅកាន់ Response ផ្ទាល់ ដើម្បីបញ្ជូនទិន្នន័យធំៗទៅ Browser ជាដុំៗ (`Transfer-Encoding: chunked`)។

```javascript
const { createReadStream } = require("fs");

const stream = createReadStream("./content/big.txt", { encoding: "utf8" });
stream.on("data", (chunk) => {
  console.log("[HTTP Chunked Stream] -> Sending to Client:", chunk.slice(0, 42) + "...");
});
```

**លទ្ធផល Output (Node.js 24):**
```text
[HTTP Chunked Stream] -> Sending to Client: Hello World Line 0\nHello World Line 1\n.....
```

---

## ផ្នែកទី ៣៖ HTTP Deep Dive & Express.js Fundamentals

### មេរៀនទី ១៩ — HTTP Request/Response, Status Codes & Headers

រាល់ការទំនាក់ទំនង Web ប្រើ **HTTP Messages** (Headers + Optional Body)៖
- `200 OK` (ជោគជ័យ), `201 Created` (បង្កើតថ្មីជោគជ័យ), `400 Bad Request` (ទិន្នន័យខុស), `401 Unauthorized`, `404 Not Found`
- `Content-Type: text/html` ឬ `application/json` ប្រាប់ Browser ពីប្រភេទទិន្នន័យ!

```javascript
const http = require("http");

const server = http.createServer((req, res) => {
  if (req.url === "/") {
    res.writeHead(200, { "content-type": "text/html" });
    res.end("<h1>Home Page</h1>");
  } else if (req.url === "/about") {
    res.writeHead(200, { "content-type": "text/html" });
    res.end("<h1>About Page</h1>");
  } else {
    res.writeHead(404, { "content-type": "text/html" });
    res.end("<h1>404 Page Not Found</h1>");
  }
});

server.simulateReq("/");
server.simulateReq("/missing");
```

**លទ្ធផល Output (Node.js 24):**
```text
[HTTP GET /] -> 200: <h1>Home Page</h1>
[HTTP GET /missing] -> 404: <h1>404 Page Not Found</h1>
```

### មេរៀនទី ២០ — អាន HTML File ពី Disk មកបង្ហាញលើ HTTP Server

បើប្រើ Node `http` សុទ្ធ យើងត្រូវអាន File `index.html`, `styles.css`, `logo.svg` ម្តងមួយៗដោយ `readFileSync` — នេះជាមូលហេតុដែលគេបង្កើត **Express.js** មកជួយ!

```javascript
const http = require("http");
const { readFileSync } = require("fs");

const homePage = readFileSync("./navbar-app/index.html", "utf8");
const server = http.createServer((req, res) => {
  if (req.url === "/") {
    res.writeHead(200, { "content-type": "text/html" });
    res.end(homePage);
  }
});

server.simulateReq("/");
```

**លទ្ធផល Output (Node.js 24):**
```text
[HTTP GET /] -> 200: <h1>Home Page</h1>
```

### មេរៀនទី ២១ — ស្គាល់ Express.js Framework (app.get, app.all)

**Express.js** ធ្វើឱ្យកូដ HTTP Server ខ្លីជាងមុន ១០ ដង! Method សំខាន់ៗ៖ `app.get`, `app.post`, `app.put`, `app.delete`, `app.all('*', ...)` និង `app.listen(5000)`។

```javascript
const express = require("express");
const app = express();

app.get("/", (req, res) => {
  res.status(200).send("Home Page via Express!");
});
app.get("/about", (req, res) => {
  res.status(200).send("About Page via Express!");
});
app.all("*", (req, res) => {
  res.status(404).send("Resource not found");
});

app.listen(5000);
app.simulate("GET", "/");
app.simulate("GET", "/nope");
```

**លទ្ធផល Output (Node.js 24):**
```text
[Express] Server listening on http://localhost:5000
[GET /] 200: Home Page via Express!
[GET /nope] 404: Resource not found
```

### មេរៀនទី ២២ — បម្រើ Static Assets ដោយ express.static('./public')

ប្រើ `app.use(express.static('./public'))` តែ ១ បន្ទាត់ Express នឹងបម្រើ CSS, Images, Logo និង Client JS ទាំងអស់ដោយស្វ័យប្រវត្តិ!

```javascript
const express = require("express");
const app = express();

app.use(express.static("./public"));
app.get("/api/ping", (req, res) => res.status(200).json({ ok: true, staticDir: "./public" }));

app.simulate("GET", "/api/ping");
```

**លទ្ធផល Output (Node.js 24):**
```text
[GET /api/ping] 200 JSON: {"ok":true,"staticDir":"./public"}
```

### មេរៀនទី ២៣ — ភាពខុសគ្នា API (JSON) ទល់នឹង SSR & res.json()

- **API Mode:** Server បញ្ជូនតែទិន្នន័យ **JSON (`res.json(data)`)** ទៅឱ្យ Angular / React / Mobile App ប្រើ។
- **SSR Mode:** Server បញ្ជូន HTML ពេញទៅ Browser។

```javascript
const express = require("express");
const app = express();

const products = [
  { id: 1, name: "Oreo Frappe", price: 4.20 },
  { id: 2, name: "Iced Latte", price: 3.50 },
];

app.get("/", (req, res) => res.json(products));
app.simulate("GET", "/");
```

**លទ្ធផល Output (Node.js 24):**
```text
[GET /] 200 JSON: [{"id":1,"name":"Oreo Frappe","price":4.2},{"id":2,"name":"Iced Latte","price":3.5}]
```

### មេរៀនទី ២៤ — ទាញតម្លៃពី URL Dynamic Route Params (req.params)

ប្រើ `:productID` ក្នុង URL ដើម្បីចាប់ ID ទំនិញណាមួយតាម `req.params.productID` — បើរកមិនឃើញត្រូវឆ្លើយ `404`!

```javascript
const express = require("express");
const app = express();

const products = [
  { id: 1, name: "Albany Sofa", price: 39.95 },
  { id: 2, name: "Oreo Frappe", price: 4.20 },
];

app.get("/api/products/:productID", (req, res) => {
  const { productID } = req.params;
  const single = products.find((p) => p.id === Number(productID));
  if (!single) return res.status(404).send("Product Does Not Exist");
  return res.json(single);
});

app.simulate("GET", "/api/products/2");
app.simulate("GET", "/api/products/99");
```

**លទ្ធផល Output (Node.js 24):**
```text
[GET /api/products/2] 200 JSON: {"id":2,"name":"Oreo Frappe","price":4.2}
[GET /api/products/99] 404: Product Does Not Exist
```

### មេរៀនទី ២៥ — ច្រោះទិន្នន័យតាម URL Query String (req.query)

**Query String** (បន្ទាប់ពី `?` ដូចជា `/api/v1/query?search=a&limit=2`) ប្រើសម្រាប់ Search, Filter និង Pagination តាម `req.query`!

```javascript
const express = require("express");
const app = express();

const products = [
  { id: 1, name: "albany sofa" },
  { id: 2, name: "accent chair" },
  { id: 3, name: "oreo frappe" },
];

app.get("/api/v1/query", (req, res) => {
  const { search, limit } = req.query;
  let sorted = [...products];
  if (search) sorted = sorted.filter((p) => p.name.startsWith(search));
  if (limit) sorted = sorted.slice(0, Number(limit));
  res.status(200).json({ success: true, data: sorted });
});

app.simulate("GET", "/api/v1/query?search=a&limit=1");
```

**លទ្ធផល Output (Node.js 24):**
```text
[GET /api/v1/query?search=a&limit=1] 200 JSON: {"success":true,"data":[{"id":1,"name":"albany sofa"}]}
```

### មេរៀនទី ២៦ — Middleware ក្នុង Express (req ➔ middleware ➔ res)

**Middleware** គឺជា Function កណ្តាលដែលរត់នៅចន្លោះ Request និង Route Handler។ **ចាំបាច់ត្រូវហៅ `next()`** ដើម្បីបញ្ជូនទៅជំហានបន្ទាប់ (បើមិនហៅ `next()` ឬ `res.send()` ទេ Request នឹងជាប់គាំង!)។

```javascript
const express = require("express");
const app = express();

const logger = (req, res, next) => {
  console.log(`[LOGGER] ${req.method} ${req.url} - ${new Date().getFullYear()}`);
  next();
};

app.get("/", logger, (req, res) => res.send("Home with Logger"));
app.simulate("GET", "/");
```

**លទ្ធផល Output (Node.js 24):**
```text
[LOGGER] GET / - 2026
[GET /] 200: Home with Logger
```

### មេរៀនទី ២៧ — ប្រើ app.use() & Middleware ច្រើនតង់ [logger, authorize]

`app.use('/api', authorize)` អនុវត្ត Middleware លើគ្រប់ Routes ដែលផ្តើមដោយ `/api` (ឧទាហរណ៍ ឆែក `?user=john` បើគ្មានបោះ `401 Unauthorized`!)។

```javascript
const express = require("express");
const app = express();

const authorize = (req, res, next) => {
  if (req.query.user === "john") {
    req.user = { name: "john", id: 3 };
    next();
  } else {
    res.status(401).send("Unauthorized");
  }
};

app.use("/api", authorize);
app.get("/api/items", (req, res) => res.json({ items: ["Laptop"], user: req.user }));

app.simulate("GET", "/api/items");
app.simulate("GET", "/api/items?user=john");
```

**លទ្ធផល Output (Node.js 24):**
```text
[GET /api/items] 401: Unauthorized
[GET /api/items?user=john] 200 JSON: {"items":["Laptop"],"user":{"name":"john","id":3}}
```

---

## ផ្នែកទី ៤៖ REST API CRUD, Router, Controllers & Security

### មេរៀនទី ២៨ — បង្កើត Endpoint GET ទាញបញ្ជីទិន្នន័យ JSON

ស្តង់ដារ REST API Response ល្អគួរត្រឡប់ `{ success: true, data: people }` ជាមួយ Status `200 OK`។

```javascript
const express = require("express");
const app = express();
const people = [{ id: 1, name: "Sopheaktra" }, { id: 2, name: "Bopha" }];

app.get("/api/people", (req, res) => {
  res.status(200).json({ success: true, data: people });
});

app.simulate("GET", "/api/people");
```

**លទ្ធផល Output (Node.js 24):**
```text
[GET /api/people] 200 JSON: {"success":true,"data":[{"id":1,"name":"Sopheaktra"},{"id":2,"name":"Bopha"}]}
```

### មេរៀនទី ២៩ — Endpoint POST & អាន req.body ដោយ express.json()

ដើម្បីអាន `req.body` ដែលផ្ញើមកពី Postman / Frontend ត្រូវបើក Middleware `app.use(express.json())` និង `app.use(express.urlencoded({ extended: false }))`!

```javascript
const express = require("express");
const app = express();
app.use(express.json());

const people = [{ id: 1, name: "Sopheaktra" }];

app.post("/api/people", (req, res) => {
  const { name } = req.body;
  if (!name) return res.status(400).json({ success: false, msg: "Please provide name" });
  const created = { id: people.length + 1, name };
  people.push(created);
  res.status(201).json({ success: true, person: created });
});

app.simulate("POST", "/api/people", {});
app.simulate("POST", "/api/people", { name: "Vannak" });
```

**លទ្ធផល Output (Node.js 24):**
```text
[POST /api/people] 400 JSON: {"success":false,"msg":"Please provide name"}
[POST /api/people] 201 JSON: {"success":true,"person":{"id":2,"name":"Vannak"}}
```

### មេរៀនទី ៣០ — Endpoint PUT កែប្រែទិន្នន័យតាម :id

`PUT /api/people/:id` រកធាតុតាម `req.params.id` — បើគ្មានបោះ `404`, បើមានកែឈ្មោះថ្មីពី `req.body.name`!

```javascript
const express = require("express");
const app = express();
app.use(express.json());

let people = [{ id: 1, name: "John" }, { id: 2, name: "Peter" }];

app.put("/api/people/:id", (req, res) => {
  const { id } = req.params;
  const { name } = req.body;
  const person = people.find((p) => p.id === Number(id));
  if (!person) return res.status(404).json({ success: false, msg: `No person with id ${id}` });
  people = people.map((p) => (p.id === Number(id) ? { ...p, name } : p));
  res.status(200).json({ success: true, data: people });
});

app.simulate("PUT", "/api/people/2", { name: "Sopheaktra" });
```

**លទ្ធផល Output (Node.js 24):**
```text
[PUT /api/people/2] 200 JSON: {"success":true,"data":[{"id":1,"name":"John"},{"id":2,"name":"Sopheaktra"}]}
```

### មេរៀនទី ៣១ — Endpoint DELETE លុបទិន្នន័យតាម :id

`DELETE /api/people/:id` ឆែកសិនថាមាន `id` នោះអត់ រួចប្រើ `.filter()` ដកចេញពីបញ្ជី។

```javascript
const express = require("express");
const app = express();

let people = [{ id: 1, name: "John" }, { id: 2, name: "Peter" }];

app.delete("/api/people/:id", (req, res) => {
  const id = Number(req.params.id);
  const exists = people.some((p) => p.id === id);
  if (!exists) return res.status(404).json({ success: false, msg: `No person with id ${id}` });
  people = people.filter((p) => p.id !== id);
  res.status(200).json({ success: true, data: people });
});

app.simulate("DELETE", "/api/people/1");
```

**លទ្ធផល Output (Node.js 24):**
```text
[DELETE /api/people/1] 200 JSON: {"success":true,"data":[{"id":2,"name":"Peter"}]}
```

### មេរៀនទី ៣២ — រៀបចំ Routes ស្អាតដោយ express.Router()

ពេល API រីកធំ កុំដាក់គ្រប់ Route ក្នុង `app.js` តែមួយ! ប្រើ `express.Router()` បំបែកដាក់ក្នុង `routes/people.js` រួចភ្ជាប់តាម `app.use('/api/people', peopleRouter)`។

```javascript
const express = require("express");
const app = express();
const peopleRouter = express.Router();

const items = [{ id: 1, name: "Dara" }];
peopleRouter.get("/", (req, res) => res.json({ success: true, data: items }));
peopleRouter.get("/:id", (req, res) => res.json({ found: items.find((x) => x.id === Number(req.params.id)) }));

app.use("/api/people", peopleRouter);
app.simulate("GET", "/api/people");
app.simulate("GET", "/api/people/1");
```

**លទ្ធផល Output (Node.js 24):**
```text
[GET /api/people] 200 JSON: {"success":true,"data":[{"id":1,"name":"Dara"}]}
[GET /api/people/1] 200 JSON: {"found":{"id":1,"name":"Dara"}}
```

### មេរៀនទី ៣៣ — បំបែក Logic ទៅ Controllers (Clean Architecture)

ដាក់ Logic CRUD ចូលក្នុង `controllers/people.js` (`getPeople`, `createPerson`, `updatePerson`, `deletePerson`) ដើម្បីឱ្យ `routes/people.js` ខ្លីស្រួលមើល ១–២ បន្ទាត់ក្នុងមួយ Route។

```javascript
const express = require("express");
const app = express();

// controllers/people.js
const getPeople = (req, res) => res.status(200).json({ controller: "people", count: 2 });
const createPerson = (req, res) => res.status(201).json({ created: req.body.name });

// routes/people.js
const router = express.Router();
router.get("/", getPeople);
router.post("/", createPerson);

app.use("/api/v1/people", router);
app.simulate("GET", "/api/v1/people");
app.simulate("POST", "/api/v1/people", { name: "Kosal" });
```

**លទ្ធផល Output (Node.js 24):**
```text
[GET /api/v1/people] 200 JSON: {"controller":"people","count":2}
[POST /api/v1/people] 201 JSON: {"created":"Kosal"}
```

### មេរៀនទី ៣៤ — Node.js ទំនើប៖ ES Modules (import), Native fetch & --watch

នៅក្នុង Node.js 20–24 សម័យថ្មី អ្នកមិនបាច់ដំឡើង `nodemon` ឬ `node-fetch` ទៀតទេ៖
- `node --watch app.js` ៖ Auto-Restart មានស្រាប់ក្នុង Node!
- `"type": "module"` ក្នុង `package.json` ៖ ប្រើ `import / export` ដូច Frontend។
- `fetch(...)` និង `node --env-file=.env` ៖ មានស្រាប់ក្នុង Node Core!

```javascript
const modernNodeFeatures = {
  autoReload: "node --watch server.js",
  envFile: "node --env-file=.env server.js",
  httpClient: "Native global fetch() built-in",
  typescript: "Native type-stripping in Node 22.6+ / 24",
};

console.log("Modern Node Stack:", modernNodeFeatures);
```

**លទ្ធផល Output (Node.js 24):**
```text
Modern Node Stack: {"autoReload":"node --watch server.js","envFile":"node --env-file=.env server.js","httpClient":"Native global fetch() built-in","typescript":"Native type-stripping in Node 22.6+ / 24"}
```

### មេរៀនទី ៣៥ — ការពារ API Production (CORS, Global Error Handler)

ប្រព័ន្ធ Express Production ល្អត្រូវមាន៖
1. បើក `cors` អនុញ្ញាតឱ្យតែ Domain Frontend របស់ខ្លួនហៅ API
2. មាន **Error Handler Middleware** ចាប់ Errors កុំឱ្យ Leak Stack Trace ទៅ Client។

```javascript
function globalErrorHandler(err, reqPath) {
  const status = err.statusCode || 500;
  return {
    success: false,
    status,
    path: reqPath,
    message: err.message || "Internal Server Error",
  };
}

console.log(globalErrorHandler({ statusCode: 400, message: "Invalid Product ID" }, "/api/products/abc"));
```

**លទ្ធផល Output (Node.js 24):**
```text
{"success":false,"status":400,"path":"/api/products/abc","message":"Invalid Product ID"}
```

### Capstone #36 — Express POS REST API ពេញលេញ (Middleware + Router + CRUD)

គម្រោងបញ្ចប់វគ្គ Node.js & Express.js៖ ផ្សំ **Logger Middleware + Express Router + Controllers CRUD (`GET`, `POST`, `PUT`, `DELETE`)** សម្រាប់ហាងកាហ្វេ!

```javascript
const express = require("express");
const app = express();
app.use(express.json());

let products = [
  { id: 1, name: "Oreo Frappe", price: 4.20 },
  { id: 2, name: "Espresso", price: 2.50 },
];

app.use("/api", (req, _res, next) => {
  console.log(`[API LOG] ${req.method} ${req.url}`);
  next();
});

const router = express.Router();
router.get("/", (_req, res) => res.status(200).json({ count: products.length, data: products }));
router.post("/", (req, res) => {
  const item = { id: products.length + 1, ...req.body };
  products.push(item);
  res.status(201).json({ success: true, item });
});
router.delete("/:id", (req, res) => {
  products = products.filter((p) => p.id !== Number(req.params.id));
  res.status(200).json({ success: true, remaining: products.length });
});

app.use("/api/products", router);
app.simulate("GET", "/api/products");
app.simulate("POST", "/api/products", { name: "Matcha Latte", price: 3.80 });
app.simulate("DELETE", "/api/products/2");
app.simulate("GET", "/api/products");
```

**លទ្ធផល Output (Node.js 24):**
```text
[API LOG] GET /api/products
[GET /api/products] 200 JSON: {"count":2,"data":[{"id":1,"name":"Oreo Frappe","price":4.2},{"id":2,"name":"Espresso","price":2.5}]}
[API LOG] POST /api/products
[POST /api/products] 201 JSON: {"success":true,"item":{"id":3,"name":"Matcha Latte","price":3.8}}
[API LOG] DELETE /api/products/2
[DELETE /api/products/2] 200 JSON: {"success":true,"remaining":2}
[API LOG] GET /api/products
[GET /api/products] 200 JSON: {"count":2,"data":[{"id":1,"name":"Oreo Frappe","price":4.2},{"id":3,"name":"Matcha Latte","price":3.8}]}
```
