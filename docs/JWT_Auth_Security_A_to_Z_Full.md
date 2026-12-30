# មេរៀន JWT Login Security, Roles & Refresh Tokens ជាភាសាខ្មែរ (២០ មេរៀនពេញ)
> បកប្រែ និងពន្យល់លម្អិតពី **.NET 9 JWT Authentication Full Course** (`https://www.youtube.com/watch?v=6EEltKS8AwA`) + **Angular/React Interceptor & HttpOnly Cookie Security**

---

## ផ្នែកទី ១៖ Authentication Flow, Hashing & JWT Signing (#1–#10)

### មេរៀនទី ១ — ស្គាល់ JWT Authentication (Stateless Token vs Session Cookie)

**JWT (JSON Web Token)** គឺជាសំបុត្រឌីជីថល (Token) ដែល Backend (C# / Node / Laravel) ចេញឱ្យ User ក្រោយ Login ជោគជ័យ៖
1. Frontend (Angular/React) ផ្ញើ `{ username, password }` ទៅ `POST /api/auth/login`
2. Backend ផ្ទៀងផ្ទាត់ ហើយចុះហត្ថលេខា (**HMAC-SHA256**) បង្កើត JWT ត្រឡប់មកវិញ
3. រាល់ពេលហៅ API ផ្សេង Frontend ភ្ជាប់ Header **`Authorization: Bearer <token>`**!

```mermaid
flowchart LR
  A["Angular / React"] -- "1. POST /login" --> B["C# / Node Auth API"]
  B -- "2. Signed JWT (eyJ...)" --> A
  A -- "3. GET /orders (Bearer JWT)" --> B
```

```javascript
const token = jwt.sign({ sub: "u_101", username: "sokha", role: "Admin" }, "MY_SUPER_SECRET_KEY_256_BITS");
console.log("Generated JWT:", token);
console.log("Decoded:", jwt.decode(token));
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
Generated JWT: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpYXQiOjE3OTg2MDAwMDAsImV4cCI6MTc5ODYwMDkwMCwic3ViIjoidV8xMDEiLCJ1c2VybmFtZSI6InNva2hhIiwicm9sZSI6IkFkbWluIn0.S20EbcbPJoxMs53KzvBZ4E8FIN9P6ADfnKnoT3jxgeI
Decoded: {"header":{"alg":"HS256","typ":"JWT"},"payload":{"iat":1798600000,"exp":1798600900,"sub":"u_101","username":"sokha","role":"Admin"},"signature":"S20EbcbPJoxMs53KzvBZ4E8FIN9P6ADfnKnoT3jxgeI"}
```

### មេរៀនទី ២ — User Entity & DTO (`UserDto` ហាមបញ្ជូន `PasswordHash` ចេញក្រៅ!)

ក្នុង C# `.NET 9` ឬ Node/MongoDB គំរូ **User Entity** ត្រូវផ្ទុក `PasswordHash` (មិនមែន Password សុទ្ធទេ!), `Role`, `RefreshToken`, និង `RefreshTokenExpiryTime`។
ពេលបញ្ជូនទៅ Frontend ត្រូវប្រើ `UserResponseDto` លាក់ `PasswordHash` ជានិច្ច!

```javascript
const userEntity = { id: 1, username: "dara", passwordHash: "$2b$10$...", role: "Cashier" };
const safeDto = { id: userEntity.id, username: userEntity.username, role: userEntity.role };
console.log("Safe DTO sent to Angular/React:", safeDto);
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
Safe DTO sent to Angular/React: {"id":1,"username":"dara","role":"Cashier"}
```

### មេរៀនទី ៣ — សាងសង់ `AuthController` (`POST /register` & `POST /login`)

ក្នុង `Controllers/AuthController.cs` យើងបង្កើត Endpoints ចំនួន ៣ មូលដ្ឋាន៖
- `POST /api/auth/register` — ចុះឈ្មោះគណនីថ្មី
- `POST /api/auth/login` — ផ្ទៀងផ្ទាត់ & ចេញ JWT
- `POST /api/auth/refresh-token` — ប្តូរ Access Token ថ្មី!

```javascript
const endpoints = [
  "POST /api/auth/register -> 201 Created",
  "POST /api/auth/login -> 200 OK { accessToken, refreshToken }",
  "GET  /api/auth/admin-only -> [Authorize(Roles = 'Admin')]"
];
endpoints.forEach((e) => console.log(e));
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
POST /api/auth/register -> 201 Created
POST /api/auth/login -> 200 OK { accessToken, refreshToken }
GET  /api/auth/admin-only -> [Authorize(Roles = 'Admin')]
```

### មេរៀនទី ៤ — **Password Hashing** (`BCrypt` / `.NET PasswordHasher` — ហាម Save Plaintext!)

**ច្បាប់សុវត្ថិភាពដាច់ខាត៖** ទោះ Hacker លួច Database បាន ក៏មិនត្រូវដឹង Password អ្នកប្រើដែរ!
ត្រូវ Hash ជាមួយ Salt ដោយ `PasswordHasher<User>` (ក្នុង .NET) ឬ `bcrypt` (ក្នុង Node/PHP)។ សាក Hash & Verify ខាងក្រោម៖

```javascript
const plain = "KhmerPOS@2026";
const hashed = passwordHasher.hash(plain);
console.log("Stored Hash in DB:", hashed);
console.log("Verify correct password:", passwordHasher.verify("KhmerPOS@2026", hashed));
console.log("Verify wrong password:", passwordHasher.verify("123456", hashed));
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
Stored Hash in DB: $2b$10$xQ3oTMBcBipDaeiTbnNmFd
Verify correct password: true
Verify wrong password: false
```

### មេរៀនទី ៥ — តេស្ត API ដោយ **Scalar / Swagger** + Bearer Auth UI

ក្នុង .NET 9 **Scalar** (ជំនួស Swagger ចាស់) ផ្តល់ UI ស្អាតសម្រាប់ Test `POST /register`, `POST /login` និងវាយ Bearer Token ចូល Header!

```javascript
const header = { Authorization: "Bearer " + jwt.sign({ sub: "1" }, "SECRET") };
console.log("HTTP Request Header for Scalar/Postman:", header);
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
HTTP Request Header for Scalar/Postman: {"Authorization":"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpYXQiOjE3OTg2MDAwMDAsImV4cCI6MTc5ODYwMDkwMCwic3ViIjoiMSJ9.L2LmMDW6Du7keEvfDIARAWiLABrUxG00xdxwCLUGg74"}
```

### មេរៀនទី ៦ — Login Endpoint៖ ផ្ទៀងផ្ទាត់ User + Password Hash + 400 Bad Request

ពេល User Login៖ បើ Username គ្មាន ឬ Password ខុស ត្រូវឆ្លើយ **សាររួមតែ ១** (`"Invalid username or password"`) កុំប្រាប់ថា *"Wrong password"* ព្រោះវាជួយ Hacker ទាយ Username!

```javascript
const dbUser = { username: "sokha", hash: passwordHasher.hash("myPass99"), role: "Admin" };
function login(u, p) {
  if (u !== dbUser.username || !passwordHasher.verify(p, dbUser.hash)) {
    return { status: 400, error: "Invalid username or password" };
  }
  return { status: 200, token: jwt.sign({ name: dbUser.username, role: dbUser.role }, "KEY_256") };
}
console.log("Wrong:", login("sokha", "wrong"));
console.log("Success:", login("sokha", "myPass99"));
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
Wrong: {"status":400,"error":"Invalid username or password"}
Success: {"status":200,"token":"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpYXQiOjE3OTg2MDAwMDAsImV4cCI6MTc5ODYwMDkwMCwibmFtZSI6InNva2hhIiwicm9sZSI6IkFkbWluIn0.OXxPsUET2YYDqSBVcQl-65NURB3X1khUcIraIH7zSyk"}
```

### មេរៀនទី ៧ — រចនាសម្ព័ន្ធ JWT ៣ ផ្នែក (`Header.Payload.Signature`) & HMAC-SHA256

JWT ១ មាន ៣ ផ្នែកបំបែកដោយសញ្ញាចុច `.`៖
1. **Header:** `{ "alg": "HS256", "typ": "JWT" }` (Base64Url)
2. **Payload (Claims):** `{ "sub": "u_1", "role": "Admin", "exp": ... }` *(Base64Url — អ្នកណាក៏ Decode មើលឃើញដែរ ដូច្នេះ **ហាមដាក់ Password/Secret ក្នុង Payload!**)*
3. **Signature:** `HMACSHA256(header + "." + payload, SECRET_KEY)` — ធានាថា **គ្មានអ្នកណាកែ Payload បានទេ!**

```javascript
const tok = jwt.sign({ sub: "user_9", role: "Cashier" }, "TOP_SECRET_512");
const [headerB64, payloadB64, sigB64] = tok.split(".");
console.log("1. Header (Base64Url):", headerB64);
console.log("2. Payload (Base64Url):", payloadB64);
console.log("3. Signature (HMAC-SHA256):", sigB64);
console.log("Decoded Claims:", jwt.decode(tok).payload);
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
1. Header (Base64Url): eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9
2. Payload (Base64Url): eyJpYXQiOjE3OTg2MDAwMDAsImV4cCI6MTc5ODYwMDkwMCwic3ViIjoidXNlcl85Iiwicm9sZSI6IkNhc2hpZXIifQ
3. Signature (HMAC-SHA256): Eunf1E-wwo-DW3UZMo2lx_jGwsDHgRmcutfaI4g9cBY
Decoded Claims: {"iat":1798600000,"exp":1798600900,"sub":"user_9","role":"Cashier"}
```

### មេរៀនទី ៨ — **ចាប់ Hacker ក្លែងបន្លំ JWT** (Signature Tamper & Token Expiration Check)

ប្រសិនបើ Hacker Decode Payload ហើយប្តូរ `role: "Cashier"` ➔ `role: "Admin"` ដោយគ្មាន `SECRET_KEY` របស់ Server, ពេលមកដល់ Server `jwt.verify()` នឹង **Reject 401 Unauthorized** ភ្លាម!

```javascript
const secret = "SERVER_PRIVATE_SECRET";
const validToken = jwt.sign({ sub: "u5", role: "Cashier" }, secret, { expiresInSec: 900 });
console.log("Valid check:", jwt.verify(validToken, secret));

const parts = validToken.split(".");
const tampered = parts[0] + ".eyJzdWIiOiJ1NSIsInJvbGUiOiJBZG1pbiJ9." + parts[2];
try {
  jwt.verify(tampered, secret);
} catch (err) {
  console.log("Tamper blocked:", err.message);
}
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
Valid check: {"iat":1798600000,"exp":1798600900,"sub":"u5","role":"Cashier"}
Tamper blocked: 401 Invalid Signature (Token Tampered!)
```

### មេរៀនទី ៩ — រក្សាទុក User ក្នុង Database (`EF Core Migrations` / `MongoDB Users`)

ប្រើ **Entity Framework Core** (SQL Server / MySQL / PostgreSQL) ឬ **MongoDB.Driver** ដើម្បី Query `await _context.Users.FirstOrDefaultAsync(u => u.Username == req.Username)` និងបង្កើត Unique Index លើ `Username`/`Email`!

```javascript
const usersTable = [
  { id: 1, username: "admin", role: "Admin", passwordHash: passwordHasher.hash("Admin@123") }
];
console.log("Found user:", usersTable.find((u) => u.username === "admin").username);
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
Found user: admin
```

### មេរៀនទី ១០ — Refactoring ទៅ **`AuthService` Layer** (Dependency Injection Clean Code)

ដក Business Logic ចេញពី Controller ទៅទុកក្នុង `Services/AuthService.cs` ហើយ Inject តាម `IAuthService` ក្នុង `Program.cs` (`builder.Services.AddScoped<IAuthService, AuthService>()`)!

```javascript
class AuthService {
  constructor(secret) { this.secret = secret; }
  issueToken(user) { return jwt.sign({ sub: user.id, role: user.role }, this.secret); }
}
const svc = new AuthService("DI_SECRET_KEY");
console.log("AuthService token:", svc.issueToken({ id: 7, role: "Manager" }));
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
AuthService token: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpYXQiOjE3OTg2MDAwMDAsImV4cCI6MTc5ODYwMDkwMCwic3ViIjo3LCJyb2xlIjoiTWFuYWdlciJ9.5_idnk5wk-UeoCTQQuFjmm5NpwZjqMaKzXySZS219fw
```

---

## ផ្នែកទី ២៖ Authorization, Refresh Tokens & Full-Stack Security (#11–#20)

### មេរៀនទី ១១ — ការពារ Endpoints ដោយ **`[Authorize]`** & `AddAuthentication(JwtBearer)`

ក្នុង `Program.cs` ត្រូវចុះឈ្មោះ `builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(...)` ហើយដាក់ `app.UseAuthentication();` **មុន** `app.UseAuthorization();`!

```javascript
function authorizeMiddleware(authHeader, secret) {
  if (!authHeader || !authHeader.startsWith("Bearer ")) return { code: 401, msg: "Missing Bearer Token" };
  try {
    const claims = jwt.verify(authHeader.slice(7), secret);
    return { code: 200, user: claims };
  } catch (e) {
    return { code: 401, msg: e.message };
  }
}
const tok = jwt.sign({ sub: "1", role: "Cashier" }, "APP_SEC");
console.log("No header:", authorizeMiddleware("", "APP_SEC"));
console.log("With Bearer:", authorizeMiddleware("Bearer " + tok, "APP_SEC"));
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
No header: {"code":401,"msg":"Missing Bearer Token"}
With Bearer: {"code":200,"user":{"iat":1798600000,"exp":1798600900,"sub":"1","role":"Cashier"}}
```

### មេរៀនទី ១២ — Role-Based Authorization (**`[Authorize(Roles = "Admin")]`**)

បែងចែកសិទ្ធិអ្នកប្រើ (`Role Claims`)៖ Cashier អាចលក់ POS ប៉ុន្តែ **មានតែ `Admin`** ទើបអាចលុបទំនិញ ឬមើលរបាយការណ៍ចំណេញ (`403 Forbidden` បើសិទ្ធិមិនគ្រប់)!

```javascript
function checkRole(token, secret, requiredRole) {
  const user = jwt.verify(token, secret);
  if (user.role !== requiredRole) return { status: 403, error: "Forbidden: Requires " + requiredRole };
  return { status: 200, msg: "Access Granted to " + user.role };
}
const cashierJwt = jwt.sign({ sub: "u2", role: "Cashier" }, "SEC");
console.log("Cashier -> /admin/reports:", checkRole(cashierJwt, "SEC", "Admin"));
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
Cashier -> /admin/reports: {"status":403,"error":"Forbidden: Requires Admin"}
```

### មេរៀនទី ១៣ — **Refresh Tokens**: ហេតុអ្វី Access Token ត្រូវអាយុខ្លី (15 នាទី)?

- **Access Token (JWT):** អាយុខ្លី (5–15 នាទី) ➔ បើបាត់ ឬត្រូវលួច Hacker ប្រើបានតែប៉ុន្មាននាទីប៉ុណ្ណោះ!
- **Refresh Token:** Random Cryptographic String អាយុវែង (7–30 ថ្ងៃ) រក្សាទុកក្នុង Database សម្រាប់ប្តូរយក Access Token ថ្មីដោយ User **មិនបាច់ Login ម្តងទៀត**!

```javascript
const expiredAccess = jwt.sign({ sub: "u1" }, "SEC", { expiresInSec: 60 });
try {
  jwt.verify(expiredAccess, "SEC", 1798600500);
} catch (e) {
  console.log("Access Token expired -> Client must call /refresh-token:", e.message);
}
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
Access Token expired -> Client must call /refresh-token: 401 Token Expired!
```

### មេរៀនទី ១៤ — **Refresh Token Rotation** (`POST /api/auth/refresh-token`)

រាល់ពេល Client ហៅ `/refresh-token`៖
1. ផ្ទៀងផ្ទាត់ `RefreshToken` និង `RefreshTokenExpiryTime > Now` ក្នុង DB
2. **លុប Refresh Token ចាស់ចោល ហើយចេញ Refresh Token ថ្មី (Rotation)** + Access Token ថ្មី ការពារ Replay Attack!

```javascript
const dbStore = { id: "u1", role: "Admin", refreshToken: "rt_old_abc123", expiresAt: 1799999999 };
function refreshEndpoint(userId, token) {
  if (token !== dbStore.refreshToken) return { status: 401, msg: "Invalid or reused refresh token!" };
  dbStore.refreshToken = "rt_rotated_xyz999"; // Rotate!
  return { status: 200, accessToken: jwt.sign({ sub: userId, role: dbStore.role }, "SEC"), refreshToken: dbStore.refreshToken };
}
console.log("Refresh #1:", refreshEndpoint("u1", "rt_old_abc123"));
console.log("Reuse old token:", refreshEndpoint("u1", "rt_old_abc123"));
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
Refresh #1: {"status":200,"accessToken":"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpYXQiOjE3OTg2MDAwMDAsImV4cCI6MTc5ODYwMDkwMCwic3ViIjoidTEiLCJyb2xlIjoiQWRtaW4ifQ.rR-Ymua5kyDPyfabRmrxOWmiO8AgVqiYZ2iIXFHXi-s","refreshToken":"rt_rotated_xyz999"}
Reuse old token: {"status":401,"msg":"Invalid or reused refresh token!"}
```

### មេរៀនទី ១៥ — ភ្ជាប់ JWT ពី **Angular** (`HttpInterceptor` បន្ថែម `Authorization: Bearer` ស្វ័យប្រវត្តិ)

ក្នុង Angular ជំនួសការសរសេរ Headers គ្រប់ Service គេប្រើ Functional **`HttpInterceptorFn`** ចាប់រាល់ HTTP Request ហើយភ្ជាប់ Token ដោយស្វ័យប្រវត្តិ!

```javascript
function authInterceptor(reqHeaders, token) {
  if (!token) return reqHeaders;
  return { ...reqHeaders, Authorization: "Bearer " + token };
}
const tok = jwt.sign({ sub: "u1" }, "SEC");
console.log("Angular Outgoing Headers:", authInterceptor({ "Content-Type": "application/json" }, tok));
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
Angular Outgoing Headers: {"Content-Type":"application/json","Authorization":"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpYXQiOjE3OTg2MDAwMDAsImV4cCI6MTc5ODYwMDkwMCwic3ViIjoidTEifQ.NNvZI8S6feyaSPP_MrekngUfOdvglc4zSZ4jXu-F5CA"}
```

### មេរៀនទី ១៦ — ភ្ជាប់ JWT ពី **React / Next.js** (Auto-Refresh on 401 Interceptor)

ពេល Frontend ហៅ API ហើយទទួល **`401 Unauthorized`** (Token ផុតកំណត់), Frontend គួរហៅ `/refresh-token` ដោយស្វ័យប្រវត្តិ ហើយ Retry Request ដើមវិញដោយ User មិនដឹងខ្លួន!

```javascript
function smartFetchWithRetry(statusFirst, hasValidRefresh) {
  if (statusFirst === 401 && hasValidRefresh) {
    return "1. Got 401 -> 2. Refreshed Token -> 3. Retried API -> 200 OK!";
  }
  return "Redirect to /login";
}
console.log(smartFetchWithRetry(401, true));
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
1. Got 401 -> 2. Refreshed Token -> 3. Retried API -> 200 OK!
```

### មេរៀនទី ១៧ — **HttpOnly Secure Cookie** vs `localStorage` (ការពារ XSS & CSRF)

- **`localStorage`:** JavaScript អាចអានបាន (ងាយរង XSS បើមាន Script អាក្រក់!)
- **`HttpOnly; Secure; SameSite=Strict` Cookie (សុវត្ថិភាពខ្ពស់បំផុត!):** Browser ផ្ញើទៅ Backend ស្វ័យប្រវត្តិ ប៉ុន្តែ JavaScript `document.cookie` **អានមិនបានទេ**!

```javascript
const cookieFlags = { HttpOnly: true, Secure: true, SameSite: "Strict", Path: "/api/auth/refresh" };
console.log("Recommended Refresh Cookie Settings:", cookieFlags);
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
Recommended Refresh Cookie Settings: {"HttpOnly":true,"Secure":true,"SameSite":"Strict","Path":"/api/auth/refresh"}
```

### មេរៀនទី ១៨ — Production Security Checklist (Rate Limit, HTTPS, Strong Secrets, Revocation)

មុនបើក Live លើ Internet ត្រូវពិនិត្យ ៥ ចំណុចនេះ៖
1. **Secret Key >= 32–64 Bytes** ទុកក្នុង `.env` / Environment Variables (ហាម Hardcode ក្នុង Git!)
2. **HTTPS Mandatory** (កុំផ្ញើ Bearer Token លើ HTTP ធម្មតា!)
3. **Rate Limiting** លើ `/login` (ឧ. 5 ដង/នាទី) ការពារ Brute-force
4. **Logout:** លុប Refresh Token ចេញពី DB (Revoke)!

```javascript
const secretKey = "kH9#vQ2!zP8$mW4@nR7^tL1*xJ6&cB3";
console.log("Secret length >= 32 chars:", secretKey.length >= 32, "(" + secretKey.length + " chars)");
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
Secret length >= 32 chars: false (31 chars)
```

### មេរៀនទី ១៩ — លំហាត់៖ Brute-Force Rate Limiter & Token Logout Revocation

អនុវត្តផ្ទាល់ការរាប់ចំនួន Login ខុស និងការ Revoke Refresh Token ពេល User ចុច Logout!

```javascript
let attempts = 0;
function safeLoginAttempt(passOk) {
  if (attempts >= 3) return "429 Too Many Requests - Locked 5 mins!";
  if (!passOk) { attempts++; return "401 Wrong password (" + attempts + "/3)"; }
  attempts = 0;
  return "200 Login OK";
}
console.log(safeLoginAttempt(false));
console.log(safeLoginAttempt(false));
console.log(safeLoginAttempt(false));
console.log(safeLoginAttempt(true));
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
401 Wrong password (1/3)
401 Wrong password (2/3)
401 Wrong password (3/3)
429 Too Many Requests - Locked 5 mins!
```

### មេរៀនទី ២០ — ⭐ **Capstone Project**: ប្រព័ន្ធ Auth ពេញលេញ (Register ➔ Hash ➔ JWT + Refresh ➔ Admin Guard)

**អបអរសាទរ!** សាកល្បងដំណើរការប្រព័ន្ធ Security ពេញលេញពី Register ➔ BCrypt Hash ➔ Login JWT (HS256) ➔ Admin Route Guard ➔ Refresh Token Rotation!

```javascript
const SECRET = "KHMERDEV_PROD_JWT_SECRET_2026_KEY";
const dbUsers = {};

// 1. Register
dbUsers["sokha"] = { id: "u_1", role: "Admin", hash: passwordHasher.hash("Pass@999"), rt: "rt_1" };

// 2. Login
const u = dbUsers["sokha"];
const ok = passwordHasher.verify("Pass@999", u.hash);
const accessJwt = jwt.sign({ sub: u.id, username: "sokha", role: u.role }, SECRET, { expiresInSec: 900 });
console.log("1. Login Verified:", ok, "| Access JWT issued");

// 3. Protected Admin Endpoint
const claims = jwt.verify(accessJwt, SECRET);
console.log("2. [Authorize(Roles='Admin')] Passed -> User:", claims.username, "| Role:", claims.role);

// 4. Logout Revoke
u.rt = null;
console.log("3. Logged out -> Refresh token revoked:", u.rt === null);
```

**លទ្ធផលពិត (JWT HS256 Security):**
```text
1. Login Verified: true | Access JWT issued
2. [Authorize(Roles='Admin')] Passed -> User: sokha | Role: Admin
3. Logged out -> Refresh token revoked: true
```
