# មេរៀន ABA PayWay & KHQR Integration Full Course A–Z ជាភាសាខ្មែរ (២០ មេរៀនពេញ)
> សិក្សាមួយជំហានម្តងៗពី **HMAC-SHA512 Hash**, **generate-qr API**, **Popup Modal + My ABA QR**, **Backend (Node.js / C#)**, **Webhook** និង **check-transaction-2**

---

## ផ្នែកទី ១៖ មូលដ្ឋាន ABA PayWay, KHQR & ដំណើរការ A–Z

### មេរៀនទី ១ — ដំណើរការ ABA PayWay & KHQR ពី A ដល់ Z (របៀបដំណើរការពិត)

តើពេលភ្ញៀវចុច **"Pay with ABA KHQR"** លើវេបសាយ តើវាដើរយ៉ាងដូចម្តេចខ្លះ? មាន **៦ ជំហាន** តាមលំដាប់៖

1. **Frontend (Angular / React / HTML):** ភ្ញៀវចុច Checkout ➔ ផ្ញើតែ `productIds` និង `qty` ទៅ **Backend** របស់អ្នក។
2. **Your Backend (Node.js / C# / Next.js):** គណនាលុយសរុប (`amount`) ពី Database, បង្កើត `tran_id` តែមួយគត់ រួចប្រើ **`API_KEY`** ចុះហត្ថលេខា **`HMAC-SHA512`** (`hash`)។
3. **Call ABA PayWay API:** Backend ផ្ញើ Payload + `hash` ទៅ `generate-qr` ឬ `purchase` របស់ ABA PayWay។
4. **Popup QR លើ Browser:** PayWay ផ្ញើ `qrString` / `qrImage` ត្រឡប់មក ➔ Frontend បើក **Popup Modal បង្ហាញ ABA KHQR** ឱ្យភ្ញៀវស្កេន។
5. **Customer Scans QR:** ភ្ញៀវស្កេនដោយ ABA Mobile ឬ Bakong App ណាមួយក៏បាន (KHQR) ហើយចុច Pay។
6. **Confirm & Update Order:** ABA Ping មក **Webhook (`return_url`)** របស់អ្នក ឬ Frontend ឆែក **`check-transaction-2`** ➔ លទ្ធផល `status = 0 (APPROVED)` ➔ បង្ហាញ "បង់ប្រាក់ជោគជ័យ"!

```mermaid
flowchart LR
  A["1. ចុច Checkout"] --> B["2. Backend គណនា Hash"] --> C["3. ហៅ PayWay generate-qr"] --> D["4. Pop up KHQR Modal"] --> E["5. ភ្ញៀវស្កេនបង់"] --> F["6. Webhook / Check Tx Paid"]
```

```javascript
const flowSteps = [
  "1. Customer clicks Checkout (sends cart items to Backend)",
  "2. Backend reads real prices from MongoDB & creates tran_id",
  "3. Backend signs request with HMAC-SHA512 using ABA API_KEY",
  "4. ABA PayWay returns qrString + qrImage + abapay_deeplink",
  "5. Frontend pops up KHQR Modal -> User scans with ABA / Bakong",
  "6. Webhook (return_url) or check-transaction-2 confirms status = 0 (PAID)"
];

flowSteps.forEach((s) => console.log(s));
```

**លទ្ធផល Output (PayWay Engine):**
```text
1. Customer clicks Checkout (sends cart items to Backend)
2. Backend reads real prices from MongoDB & creates tran_id
3. Backend signs request with HMAC-SHA512 using ABA API_KEY
4. ABA PayWay returns qrString + qrImage + abapay_deeplink
5. Frontend pops up KHQR Modal -> User scans with ABA / Bakong
6. Webhook (return_url) or check-transaction-2 confirms status = 0 (PAID)
```

### មេរៀនទី ២ — ស្គាល់ Sandbox vs Production & លិខិតសម្គាល់ Merchant

មុននឹងទទួលលុយពិតពីភ្ញៀវ អ្នកត្រូវស្នើសុំ Merchant Account ពីធនាគារ **ABA Bank** ដើម្បីទទួលបានទិន្នន័យ ៣ សំខាន់៖
- **`merchant_id`:** លេខកូដហាងរបស់អ្នក (ឧ. `ec000002` សម្រាប់ Sandbox)
- **`api_key` (Public/Secret Key):** កូនសោសម្ងាត់សម្រាប់បង្កើត **`HMAC-SHA512`** Hash (**ហាមបញ្ចេញលើ Frontend!**)
- **URL Base:**
  - **Sandbox (តេស្ត):** `https://checkout-sandbox.payway.com.kh`
  - **Production (លុយពិត):** `https://checkout.payway.com.kh`

```javascript
const paywayEnv = {
  sandbox: {
    purchaseUrl: paywayApi.SANDBOX_PURCHASE,
    generateQrUrl: paywayApi.SANDBOX_GENERATE_QR,
    checkTxUrl: paywayApi.SANDBOX_CHECK_TX,
  },
  production: {
    purchaseUrl: "https://checkout.payway.com.kh/api/payment-gateway/v1/payments/purchase",
    generateQrUrl: "https://checkout.payway.com.kh/api/payment-gateway/v1/payments/generate-qr",
  },
};

console.log("Sandbox QR Endpoint:", paywayEnv.sandbox.generateQrUrl);
console.log("Production Purchase Endpoint:", paywayEnv.production.purchaseUrl);
```

**លទ្ធផល Output (PayWay Engine):**
```text
Sandbox QR Endpoint: https://checkout-sandbox.payway.com.kh/api/payment-gateway/v1/payments/generate-qr
Production Purchase Endpoint: https://checkout.payway.com.kh/api/payment-gateway/v1/payments/purchase
```

### មេរៀនទី ៣ — វិធី ៣ យ៉ាងដើម្បី Pop Up QR ABA (ជ្រើសឱ្យត្រូវគម្រោង)

| វិធីសាស្ត្រ | របៀបដំណើរការ | ស័ក្តិសមសម្រាប់ |
| :--- | :--- | :--- |
| **1. `AbaPayway.checkout()`** | Submit Form ទៅ `purchase` API រួច JS SDK របស់ ABA បើក Modal ផ្លូវការឱ្យស្រេច | វេបសាយទូទៅ ចង់ទទួលទាំង KHQR + Visa/Mastercard |
| **2. `generate-qr` API** | Backend ហៅ API ទទួល `qrString`/`qrImage` មកបើក **Popup Modal ខ្លួនឯង** | ប្រព័ន្ធ POS, Next.js/Angular App ដែលចង់ Design Modal ស្អាតផ្ទាល់ខ្លួន |
| **3. Personal Static ABA QR** | បង្ហាញរូបភាព ABA QR ផ្ទាល់ខ្លួនរបស់អ្នកក្នុង Popup (ត្រូវឱ្យភ្ញៀវផ្ញើវិក្កយបត្រ) | ហាងតូចៗមិនទាន់មាន Business Merchant License (0% API fee) |

> [!TIP] ចំណុចសំខាន់
> ក្នុងវគ្គនេះអ្នកនឹងរៀន **ទាំង ៣ វិធី** រួមទាំងរបៀបភ្ជាប់ **My QR ABA ផ្ទាល់ខ្លួន** ក្នុង Popup សម្រាប់តេស្តផងដែរ!

```javascript
const methods = [
  { mode: "AbaPayway.checkout()", autoVerify: true, cardsSupport: true },
  { mode: "generate-qr API Custom Popup", autoVerify: true, cardsSupport: false },
  { mode: "Personal Static ABA QR Popup", autoVerify: false, cardsSupport: false },
];

methods.forEach((m) => console.log(m.mode, "-> Auto-Confirm:", m.autoVerify));
```

**លទ្ធផល Output (PayWay Engine):**
```text
AbaPayway.checkout() -> Auto-Confirm: true
generate-qr API Custom Popup -> Auto-Confirm: true
Personal Static ABA QR Popup -> Auto-Confirm: false
```

### មេរៀនទី ៤ — ក្បួន Format ទិន្នន័យ (UTC Time, Amount & Base64 Items)

កំហុសញឹកញាប់ ៨០% ពេលតេស្ត ABA PayWay កើតចេញពី Format ទិន្នន័យខុស៖
- **`req_time`:** ត្រូវប្រើម៉ោង **UTC** ទម្រង់ `YYYYMMDDHHmmss` (ប្រយ័ត្ន! ម៉ោងកម្ពុជា UTC+7 ខុសពី UTC)។
- **`amount`:** ផ្ញើជា **String**! សម្រាប់ `USD` ដាក់ 2 ខ្ទង់ក្រោយក្បៀស (`"4.20"`) ហើយសម្រាប់ `KHR` គ្មានក្បៀសទេ (`"16800"`)។
- **`items` & `return_url`:** ត្រូវបម្លែង JSON ទៅជា **Base64** (`btoa(JSON.stringify(items))`)!

```javascript
const req_time = paywayApi.getUtcTime();
const usdAmount = (4.2).toFixed(2); // "4.20"
const khrAmount = String(Math.round(4.2 * 4000)); // "16800"

const itemsList = [{ name: "Oreo Frappe", quantity: 1, price: 4.20 }];
const itemsBase64 = paywayApi.b64(JSON.stringify(itemsList));
const returnUrlBase64 = paywayApi.b64("https://mydomain.com/api/payway/webhook");

console.log("req_time (UTC):", req_time);
console.log("USD:", usdAmount, "| KHR:", khrAmount);
console.log("items (Base64):", itemsBase64);
console.log("return_url (Base64):", returnUrlBase64);
```

**លទ្ធផល Output (PayWay Engine):**
```text
req_time (UTC): 20261230022126
USD: 4.20 | KHR: 16800
items (Base64): W3sibmFtZSI6Ik9yZW8gRnJhcHBlIiwicXVhbnRpdHkiOjEsInByaWNlIjo0LjJ9XQ==
return_url (Base64): aHR0cHM6Ly9teWRvbWFpbi5jb20vYXBpL3BheXdheS93ZWJob29r
```

### មេរៀនទី ៥ — គណនា HMAC-SHA512 Hash (ចំណុចស្លាប់រស់របស់ PayWay)

**ABA PayWay** ការពារកុំឱ្យ Hacker កែតម្លៃលុយតាមរយៈ **`hash` = `Base64(HMAC-SHA512(b4hash, api_key))`**៖
- យកតម្លៃ Fields ទាំងអស់មកតភ្ជាប់គ្នាជា String តែមួយ (`b4hash`) **តាមលំដាប់ត្រឹមត្រូវ ១០០% (ហាមបាត់សូម្បី Field ទទេ `""`)**
- ចុះហត្ថលេខាដោយ Algorithm `HMAC-SHA512` ប្រើ `api_key` ជា Secret
- បម្លែង Binary Digest ទៅជា **Base64** (មិនមែន Hex ទេ!)។

```javascript
const apiKey = "DEMO_ABA_SECRET_KEY_123";
const b4hash = "20261230023000" + "ec000002" + "INV-2026-001" + "4.20";

// គណនា HMAC-SHA512 ពិតប្រាកដដោយ WebCrypto
const hash = await paywayApi.hmacSha512Base64(b4hash, apiKey);
console.log("Raw b4hash:", b4hash);
console.log("PayWay Base64 Hash:", hash);
console.log("Hash length:", hash.length, "chars");
```

**លទ្ធផល Output (PayWay Engine):**
```text
Raw b4hash: 20261230023000ec000002INV-2026-0014.20
PayWay Base64 Hash: UymIF81ZrNaEy1oRIpMysonwt7J32G+NaNJYQzvoYdBNw/NyC9LJvAXt/Hu0PKqo5s18jAiTO+6TJYoR55d7ow==
Hash length: 88 chars
```

---

## ផ្នែកទី ២៖ Checkout Popup & Generate-QR API

### មេរៀនទី ៦ — វិធីទី ១៖ បើក Popup ផ្លូវការដោយ AbaPayway.checkout()

វិធីងាយស្រួលបំផុត៖
1. ដាក់ Script `<script src="https://checkout.payway.com.kh/plugins/checkout2-0.js"></script>` ក្នុង HTML
2. បង្កើត Hidden `<form id="aba_merchant_request" method="POST" action=".../purchase">` ផ្ទុក Inputs ពី Backend (រួមទាំង `hash`)
3. ហៅ **`AbaPayway.checkout()`** ➔ ផ្ទាំង Popup ផ្លូវការរបស់ ABA នឹងលោតឡើងភ្លាម!

```javascript
const purchasePayload = {
  req_time: paywayApi.getUtcTime(),
  merchant_id: "ec000002",
  tran_id: "ORD-8801",
  amount: "4.20",
  items: paywayApi.b64(JSON.stringify([{ name: "Oreo Frappe", quantity: 1, price: 4.20 }])),
  shipping: "",
  firstname: "Leng",
  lastname: "Sopheaktra",
  email: "pheaktra@khmerdev.com",
  phone: "012345678",
  type: "purchase",
  payment_option: "abapay_khqr",
  return_url: paywayApi.b64("https://mydomain.com/api/payway/callback"),
  cancel_url: "",
  continue_success_url: "https://mydomain.com/thank-you",
  return_deeplink: "",
  currency: "USD",
  custom_fields: "",
  return_params: "",
  payout: "",
  lifetime: "15"
};

const b4hash = paywayApi.buildPurchaseB4Hash(purchasePayload);
const hash = await paywayApi.hmacSha512Base64(b4hash, "DEMO_SECRET_KEY");
console.log("21-Field Purchase Hash:", hash.slice(0, 32) + "...");
console.log("Ready for AbaPayway.checkout() form submit!");
```

**លទ្ធផល Output (PayWay Engine):**
```text
21-Field Purchase Hash: IRtt3m85+gBwlKFUFcR8lzMiOXhTnKS4...
Ready for AbaPayway.checkout() form submit!
```

### មេរៀនទី ៧ — វិធីទី ២៖ ហៅ generate-qr API (លំដាប់ 19 Fields ត្រឹមត្រូវ)

សម្រាប់ **`/api/payment-gateway/v1/payments/generate-qr`** លំដាប់ 19 Fields មានភាពខុសគ្នាបន្តិចពី `purchase` (`first_name`, `last_name`, `purchase_type`, `callback_url`, និងចុងក្រោយមាន **`qr_image_template`**)៖
`req_time + merchant_id + tran_id + amount + items + first_name + last_name + email + phone + purchase_type + payment_option + callback_url + return_deeplink + currency + custom_fields + return_params + payout + lifetime + qr_image_template`

```javascript
const qrRequest = {
  req_time: paywayApi.getUtcTime(),
  merchant_id: "ec000002",
  tran_id: "QR-2026-009",
  amount: "4.20",
  items: paywayApi.b64(JSON.stringify([{ name: "Oreo Frappe", quantity: 1, price: 4.20 }])),
  first_name: "Leng",
  last_name: "Sopheaktra",
  email: "pheaktra@khmerdev.com",
  phone: "012888999",
  purchase_type: "purchase",
  payment_option: "abapay_khqr",
  callback_url: paywayApi.b64("https://mydomain.com/api/payway/webhook"),
  return_deeplink: "",
  currency: "USD",
  custom_fields: "",
  return_params: "",
  payout: "",
  lifetime: "15",
  qr_image_template: "template3_color"
};

const res = await paywayApi.generateQr(qrRequest, "DEMO_SECRET_KEY");
console.log("API Response:", res);
```

**លទ្ធផល Output (PayWay Engine):**
```text
API Response: {"status":{"code":"00","message":"Success!","tran_id":"QR-2026-009"},"qrString":"00020101021229320013abaakhpp@abaa0111QR-2026-00952045999530384054044.205802KH5908ec0000026010PHNOM PENH630435E2","abapay_deeplink":"abamobilebank://ababank.com?type=payway&tran_id=QR-2026-009","computed_hash_preview":"05Q1xagF8gPOxMdBC2BEs6IqGzt0...","full_hash":"05Q1xagF8gPOxMdBC2BEs6IqGzt0d4ZwOY0e1BaXtV3DQ72XK85gGtiuUnkeb8Ln8Piyxziy0I3ayZzeXGnmqQ=="}
```

### មេរៀនទី ៨ — អានលទ្ធផល JSON ពី generate-qr (qrString, qrImage & Deep Link)

ពេល `generate-qr` ជោគជ័យ (`status.code === "00"`), ABA PayWay ផ្ញើមក៖
- **`qrString`:** កូដ EMVCo KHQR អាចយកទៅគូរជា QR Code ក្នុង Modal ផ្ទាល់ខ្លួន
- **`qrImage`:** រូបភាព Base64 (`data:image/png;base64,...`) ដាក់ក្នុង `<img src={qrImage}>` ភ្លាម!
- **`abapay_deeplink`:** Link សម្រាប់ទូរស័ព្ទចុចបើក App **ABA Mobile** ផ្ទាល់មិនបាច់ស្កេន។

```javascript
const res = await paywayApi.generateQr({
  req_time: paywayApi.getUtcTime(),
  merchant_id: "ec000002",
  tran_id: "POS-56",
  amount: "4.20",
  payment_option: "abapay_khqr",
  currency: "USD",
  purchase_type: "purchase"
}, "DEMO_SECRET_KEY");

console.log("Status Code:", res.status.code, res.status.message);
console.log("KHQR String:", res.qrString);
console.log("Mobile Deep Link:", res.abapay_deeplink);
```

**លទ្ធផល Output (PayWay Engine):**
```text
Status Code: 00 Success!
KHQR String: 00020101021229270013abaakhpp@abaa0106POS-5652045999530384054044.205802KH5908ec0000026010PHNOM PENH6304A053
Mobile Deep Link: abamobilebank://ababank.com?type=payway&tran_id=POS-56
```

### លំហាត់ទី ៩ — បើកផ្ទាំង Popup QR Modal ABA PayWay ផ្ទាល់លើអេក្រង់!

ចុចប៊ូតុង **"▶ Run PayWay QR"** ខាងក្រោមនេះ ដើម្បីឃើញកូដហៅ `showPayWayQrPopup(...)` ហើយ **លោតផ្ទាំង Popup QR Modal ពិតប្រាកដ** លើអេក្រង់ភ្លាម (មាន QR Code Scannable + Timer + Simulate Scan)!

```javascript
const tranId = "ABA-" + Date.now().toString().slice(-6);
const payload = {
  req_time: paywayApi.getUtcTime(),
  merchant_id: "ec000002",
  tran_id: tranId,
  amount: "4.20",
  currency: "USD",
  payment_option: "abapay_khqr",
  purchase_type: "purchase"
};

const qrRes = await paywayApi.generateQr(payload, "DEMO_SECRET_KEY");

showPayWayQrPopup({
  storeName: "KhmerDev Coffee POS",
  merchantId: payload.merchant_id,
  tranId: payload.tran_id,
  amount: payload.amount,
  currency: payload.currency,
  qrString: qrRes.qrString,
  deeplink: qrRes.abapay_deeplink,
  hash: qrRes.computed_hash_preview
});
```

**លទ្ធផល Output (PayWay Engine):**
```text
[UI POPUP TRIGGERED] ABA PayWay QR Modal -> Store: "KhmerDev Coffee POS", Amount: 4.20 USD, TranID: ABA-286989
```

### មេរៀនទី ១០ — របៀបភ្ជាប់ជាមួយ My ABA QR ផ្ទាល់ខ្លួនរបស់អ្នក!

អ្នកមាន **២ ជម្រើស** ដើម្បីភ្ជាប់ **My QR ABA PayWay** ផ្ទាល់ខ្លួនទៅក្នុង Popup៖
1. **ប្រើ Merchant ID & API Key (Business Account):** ប្តូរ `"ec000002"` ទៅជា `merchant_id` របស់អ្នក នោះ ABA នឹងចេញ Dynamic QR ដាក់តម្លៃស្វ័យប្រវត្តិ និង Confirm លុយចូលភ្លាមៗ។
2. **ប្រើ Personal ABA QR Image / Account (គណនីធម្មតា):** Upload រូបភាព QR ពី App ABA របស់អ្នក ឬដាក់ KHQR Payload ផ្ទាល់ខ្លួន — Popup Modal នៅខាងក្រោមមានប៊ូតុង **"Upload My ABA QR Image"** ឱ្យអ្នកសាកល្បងភ្ជាប់រូប QR ពិតរបស់អ្នកផ្ទាល់ភ្លាម!

```javascript
const myPersonalAbaConfig = {
  storeName: "Leng Sopheaktra Shop",
  merchantId: "MY_ABA_MERCHANT_OR_PERSONAL",
  tranId: "MYQR-001",
  amount: "4.20",
  currency: "USD",
  note: "Open Popup below and upload your own ABA QR image to save in browser!"
};

const khqr = paywayApi.buildDemoKhqrString({
  merchantName: myPersonalAbaConfig.storeName,
  amount: myPersonalAbaConfig.amount,
  currency: myPersonalAbaConfig.currency,
  tranId: myPersonalAbaConfig.tranId
});

showPayWayQrPopup({
  ...myPersonalAbaConfig,
  qrString: khqr,
  deeplink: "abamobilebank://ababank.com?type=payway&tran_id=MYQR-001",
  hash: "PERSONAL_ABA_MODE"
});
```

**លទ្ធផល Output (PayWay Engine):**
```text
[UI POPUP TRIGGERED] ABA PayWay QR Modal -> Store: "Leng Sopheaktra Shop", Amount: 4.20 USD, TranID: MYQR-001
```

### មេរៀនទី ១១ — ស្គាល់រចនាសម្ព័ន្ធ KHQR String (EMVCo TLV & CRC16)

**KHQR** អាចស្កេនឆ្លងធនាគារបាន (ABA, ACLEDA, Wing, Bakong...) ព្រោះប្រើស្តង់ដារ **EMVCo TLV (Tag-Length-Value)**:
- `00`: Payload Format (`01`) | `01`: `11` (Static) ឬ `12` (Dynamic មានចំនួនលុយស្រាប់)
- `53`: Currency Code (`840` = USD, `116` = KHR) | `54`: Amount (`4.20`)
- `58`: Country (`KH`) | `59`: Merchant Name | `63`: 4-char **CRC16-CCITT Checksum**!

```javascript
const khqrUsd = paywayApi.buildDemoKhqrString({
  merchantName: "PHEAKTRA CAFE",
  amount: "4.20",
  currency: "USD",
  tranId: "INV-56"
});

const khqrKhr = paywayApi.buildDemoKhqrString({
  merchantName: "PHEAKTRA CAFE",
  amount: "16800",
  currency: "KHR",
  tranId: "INV-57"
});

console.log("Dynamic USD KHQR:", khqrUsd);
console.log("Dynamic KHR KHQR:", khqrKhr);
```

**លទ្ធផល Output (PayWay Engine):**
```text
Dynamic USD KHQR: 00020101021229270013abaakhpp@abaa0106INV-5652045999530384054044.205802KH5913PHEAKTRA CAFE6010PHNOM PENH6304859D
Dynamic KHR KHQR: 00020101021229270013abaakhpp@abaa0106INV-575204599953031165405168005802KH5913PHEAKTRA CAFE6010PHNOM PENH63042F20
```

---

## ផ្នែកទី ៣៖ Backend (Node / C#) & Frontend Popup Integration

### មេរៀនទី ១២ — សរសេរ Backend Node.js Express បង្កើត ABA PayWay QR

នៅក្នុង **Node.js Express** យើងបង្កើត Route `POST /api/payway/create-qr` ដើម្បីគណនា `HMAC-SHA512` ដោយប្រើ `process.env.ABA_API_KEY` រួចផ្ញើទៅ ABA PayWay API ហើយបញ្ជូន `qrString` / `qrImage` ទៅ Frontend។

```javascript
// ដំណើរការ Backend Node.js: គណនាលុយពិត -> ចុះហត្ថលេខា -> ហៅ ABA generate-qr
async function expressCreatePayWayQr(reqBody) {
  const realCatalogPrice = 4.20;
  const discount = 0.10;
  const netTotal = (realCatalogPrice * (1 - discount) * (reqBody.qty || 1)).toFixed(2);

  const payload = {
    req_time: paywayApi.getUtcTime(),
    merchant_id: "ec000002",
    tran_id: "POS-" + Date.now().toString().slice(-5),
    amount: netTotal,
    currency: "USD",
    purchase_type: "purchase",
    payment_option: "abapay_khqr"
  };

  const paywayRes = await paywayApi.generateQr(payload, "SERVER_ENV_ABA_API_KEY");
  return { tran_id: payload.tran_id, amount: netTotal, qrString: paywayRes.qrString, hash: paywayRes.computed_hash_preview };
}

console.log(await expressCreatePayWayQr({ qty: 2 }));
```

**លទ្ធផល Output (PayWay Engine):**
```text
{"tran_id":"POS-87171","amount":"7.56","qrString":"00020101021229300013abaakhpp@abaa0109POS-8717152045999530384054047.565802KH5908ec0000026010PHNOM PENH6304465B","hash":"qI7/WpngdAIxX0R9BZD8GVjyevkA..."}
```

### មេរៀនទី ១៣ — សរសេរ Backend C# .NET 9 Web API (`PayWayController.cs`)

សម្រាប់គម្រោង **FullStack_POS_Local (C# .NET 9)** របស់អ្នក អ្នកអាចប្រើ `System.Security.Cryptography.HMACSHA512` ដើម្បីគណនា `hash` និង `HttpClient.PostAsJsonAsync` ផ្ញើទៅ PayWay៖
```csharp
using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(apiKey));
string hash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(b4hash)));
```

```javascript
// ផ្ទៀងផ្ទាត់ទម្រង់ C# HMACSHA512 + Base64 ត្រូវគ្នានឹង PayWay Specification
const csharpLikePayload = {
  req_time: paywayApi.getUtcTime(),
  merchant_id: "ec000002",
  tran_id: "CS-POS-101",
  amount: "8.40",
  currency: "USD",
  purchase_type: "purchase",
  payment_option: "abapay_khqr"
};
const b4 = paywayApi.buildGenerateQrB4Hash(csharpLikePayload);
const csharpHash = await paywayApi.hmacSha512Base64(b4, "CSHARP_APPSETTINGS_ABA_KEY");
console.log("C# Compatible Hash:", csharpHash.slice(0, 32) + "...");
console.log("Send POST to:", paywayApi.SANDBOX_GENERATE_QR);
```

**លទ្ធផល Output (PayWay Engine):**
```text
C# Compatible Hash: 2Vm4QqVr+A7ITc4G4/vehQRz38Dj7LoX...
Send POST to: https://checkout-sandbox.payway.com.kh/api/payment-gateway/v1/payments/generate-qr
```

### មេរៀនទី ១៤ — Frontend (Angular / Next.js) ចុច Checkout ➔ Pop Up QR Modal

នៅពេល Frontend ទទួល JSON `{ tran_id, amount, qrString, abapay_deeplink }` ពី Backend៖
1. បើក State `showQrModal = true`
2. បង្ហាញ QR Code + ចំនួនលុយជា **USD** និង **KHR** (`amount * 4000`)
3. ចាប់ផ្តើម `setInterval()` រៀងរាល់ 3 វិនាទី ឆែកស្ថានភាពបង់ប្រាក់!

```javascript
const backendResponse = await paywayApi.generateQr({
  req_time: paywayApi.getUtcTime(),
  merchant_id: "ec000002",
  tran_id: "NG-POS-56",
  amount: "3.78",
  currency: "USD",
  purchase_type: "purchase",
  payment_option: "abapay_khqr"
}, "SECRET");

showPayWayQrPopup({
  storeName: "Angular POS Store",
  merchantId: "ec000002",
  tranId: backendResponse.status.tran_id,
  amount: "3.78",
  currency: "USD",
  qrString: backendResponse.qrString,
  deeplink: backendResponse.abapay_deeplink,
  hash: backendResponse.computed_hash_preview
});
```

**លទ្ធផល Output (PayWay Engine):**
```text
[UI POPUP TRIGGERED] ABA PayWay QR Modal -> Store: "Angular POS Store", Amount: 3.78 USD, TranID: NG-POS-56
```

### មេរៀនទី ១៥ — ឆែកស្ថានភាពបង់ប្រាក់ដោយ check-transaction-2 API

API **`/api/payment-gateway/v1/payments/check-transaction-2`** ប្រើសម្រាប់សួរ ABA ថា `tran_id` នេះភ្ញៀវបានបង់លុយហើយឬនៅ! Hash របស់វាមានតែ **3 Fields** ប៉ុណ្ណោះ៖
`b4hash = req_time + merchant_id + tran_id`

```javascript
const checkParams = {
  req_time: paywayApi.getUtcTime(),
  merchant_id: "ec000002",
  tran_id: "POS-56"
};

const statusRes = await paywayApi.checkTransaction(checkParams, "DEMO_SECRET_KEY");
console.log("Check Transaction Result:", statusRes);
if (statusRes.status === 0) {
  console.log("PAID CONFIRMED -> Mark Order as Paid in MongoDB!");
}
```

**លទ្ធផល Output (PayWay Engine):**
```text
Check Transaction Result: {"status":0,"description":"APPROVED","tran_id":"POS-56","merchant_id":"ec000002","payment_status":"APPROVED","hash_verified":"RaP7s3xE1GXpm38YqtUc..."}
PAID CONFIRMED -> Mark Order as Paid in MongoDB!
```

### មេរៀនទី ១៦ — ទទួលដំណឹង Webhook Callback (return_url) ពេលស្កេនរួច

នៅពេលភ្ញៀវស្កេនបង់ជោគជ័យ Server របស់ ABA PayWay នឹងផ្ញើ HTTP `POST` មកកាន់ **`return_url`** (ត្រូវ Decode ពី Base64) ដោយផ្ទាល់ ដើម្បីឱ្យ Backend របស់អ្នក Update Order Status ទោះបីភ្ញៀវបិទ Browser លឿនពេកក៏ដោយ!

```javascript
function handlePayWayWebhook(body) {
  if (body.status === 0 || body.status === "0") {
    console.log(`[Webhook] Order ${body.tran_id} APPROVED ($${body.amount} ${body.currency})`);
    return { ok: true, newOrderStatus: "PAID" };
  }
  return { ok: false, newOrderStatus: "PENDING" };
}

console.log(handlePayWayWebhook({ tran_id: "POS-56", status: 0, amount: "4.20", currency: "USD" }));
```

**លទ្ធផល Output (PayWay Engine):**
```text
[Webhook] Order POS-56 APPROVED ($4.20 USD)
{"ok":true,"newOrderStatus":"PAID"}
```

---

## ផ្នែកទី ៤៖ សុវត្ថិភាព Production, Error Codes & Capstone

### មេរៀនទី ១៧ — ផ្ទៀងផ្ទាត់ Webhook Signature & Idempotency

កុំជឿ JSON ដែលផ្ញើចូល Webhook ទទេៗ!
1. ផ្ទៀងផ្ទាត់ Header **`X-PayWay-Hmac-SHA512`** ឬហៅ `check-transaction-2` បញ្ជាក់ផ្ទាល់ពី ABA Server
2. ពិនិត្យ **Idempotency**: បើ `order.status === "PAID"` រួចហើយ កុំកាត់ស្តុក ឬបូកលុយម្តងទៀត!

```javascript
const orderDb = { "POS-56": { status: "PENDING", stockDeducted: false } };

async function processWebhookSafely(tranId) {
  const order = orderDb[tranId];
  if (!order) return "Order not found";
  if (order.status === "PAID") return "Already processed (Idempotent skip!)";

  const check = await paywayApi.checkTransaction({ req_time: paywayApi.getUtcTime(), merchant_id: "ec000002", tran_id: tranId }, "KEY");
  if (check.status === 0) {
    order.status = "PAID";
    order.stockDeducted = true;
    return "Order marked PAID & Stock deducted ONCE!";
  }
  return "Not paid yet";
}

console.log("1st ping:", await processWebhookSafely("POS-56"));
console.log("2nd duplicate ping:", await processWebhookSafely("POS-56"));
```

**លទ្ធផល Output (PayWay Engine):**
```text
1st ping: Order marked PAID & Stock deducted ONCE!
2nd duplicate ping: Already processed (Idempotent skip!)
```

### មេរៀនទី ១៨ — ច្បាប់សុវត្ថិភាព៖ ការពារ API_KEY & កុំជឿតម្លៃពី Frontend

**ច្បាប់មាស ២ ត្រូវគោរព ១០០%៖**
- ❌ **ហាមដាក់ `API_KEY` ក្នុង Angular / React / Browser JS** (អ្នកប្រើអាចចុច F12 Inspect មើលឃើញភ្លាម)។
- ❌ **ហាមជឿ `amount` ដែលផ្ញើពី Frontend** — Server ត្រូវទាញតម្លៃពី MongoDB/SQL មកគណនាដោយខ្លួនឯងមុនបង្កើត `hash`!

```javascript
const mongoProducts = [{ id: 56, name: "Oreo Frappe", price: 4.20 }];

function computeServerSideAmount(cartItemId, qty, clientClaimedAmount) {
  const prod = mongoProducts.find((p) => p.id === cartItemId);
  const realTotal = (prod.price * qty).toFixed(2);
  const tampered = String(clientClaimedAmount) !== realTotal;
  return { realTotal, clientClaimedAmount, tampered };
}

console.log(computeServerSideAmount(56, 2, "0.01"));
```

**លទ្ធផល Output (PayWay Engine):**
```text
{"realTotal":"8.40","clientClaimedAmount":"0.01","tampered":true}
```

### មេរៀនទី ១៩ — ដោះស្រាយ Error Codes សំខាន់ៗរបស់ ABA PayWay

| Code / បញ្ហា | មូលហេតុពិតប្រាកដ | វិធីដោះស្រាយ |
| :--- | :--- | :--- |
| **`1` / Invalid Hash** | លំដាប់ Fields ក្នុង `b4hash` ខុស ឬ `amount` format មិនត្រូវគ្នា | ផ្ទៀងផ្ទាត់ 19 fields (`generate-qr`) ឬ 21 fields (`purchase`) និងកុំប្តូរ Format `amount` |
| **`5` / Invalid merchant_id** | `merchant_id` ខុស Environment (យក Production ទៅតេស្ត Sandbox) | ប្រើ Sandbox Key ជាមួយ Sandbox URL |
| **Time Drift / Expired** | `req_time` មិនមែន UTC ឬលើសម៉ោង Server យូរពេក | ប្រើ `Date.UTC` (`YYYYMMDDHHmmss`) |
| **Webhook មិនចូល** | `localhost` មិនអាចទទួល Callback ពី Internet បាន | ប្រើ **ngrok** / **Cloudflare Tunnel** ពេលតេស្តលើម៉ាស៊ីន Local! |

```javascript
const errorHelp = {
  "1": "Invalid Hash -> Check concatenation order & Base64 HMAC-SHA512",
  "4": "Duplicate tran_id -> Always generate a fresh unique tran_id per attempt",
  "5": "Invalid Merchant ID -> Verify Sandbox vs Production credentials",
  "localhost": "Use ngrok / Cloudflared tunnel so ABA PayWay can reach return_url"
};

console.log("PayWay Troubleshooting:", errorHelp);
```

**លទ្ធផល Output (PayWay Engine):**
```text
PayWay Troubleshooting: {"1":"Invalid Hash -> Check concatenation order & Base64 HMAC-SHA512","4":"Duplicate tran_id -> Always generate a fresh unique tran_id per attempt","5":"Invalid Merchant ID -> Verify Sandbox vs Production credentials","localhost":"Use ngrok / Cloudflared tunnel so ABA PayWay can reach return_url"}
```

### Capstone #20 — សាកល្បងលោត Popup QR ABA PayWay & ភ្ជាប់ My QR ពេញលេញ!

គម្រោងបញ្ចប់វគ្គ៖ ចុច **"▶ Run PayWay QR"** ដើម្បីដំណើរការលំហូរពេញលេញ៖
1. បង្កើត `tran_id` + ម៉ោង UTC
2. គណនា **`HMAC-SHA512 Base64`**
3. ហៅ **`generate-qr`** បង្កើត Dynamic KHQR
4. **លោតផ្ទាំង Popup QR ABA PayWay** ពិតប្រាកដ (អ្នកអាច Upload **My ABA QR Image** ផ្ទាល់ខ្លួន និងចុច **Simulate Scan & Pay** ដើម្បីមើល Webhook + `check-transaction-2` ឆ្លើយ `APPROVED`!)

```javascript
const order = {
  storeName: "Sopheaktra POS & Cafe",
  merchantId: "ec000002",
  tranId: "CAP-" + paywayApi.getUtcTime().slice(-6),
  amount: "4.20",
  currency: "USD",
  purchase_type: "purchase",
  payment_option: "abapay_khqr"
};

const reqPayload = {
  req_time: paywayApi.getUtcTime(),
  merchant_id: order.merchantId,
  tran_id: order.tranId,
  amount: order.amount,
  currency: order.currency,
  purchase_type: order.purchase_type,
  payment_option: order.payment_option,
  qr_image_template: "template3_color"
};

const qrRes = await paywayApi.generateQr(reqPayload, "ABA_SANDBOX_SECRET_KEY");
console.log("Generated PayWay Hash:", qrRes.computed_hash_preview);
console.log("KHQR Payload:", qrRes.qrString);

showPayWayQrPopup({
  storeName: order.storeName,
  merchantId: order.merchantId,
  tranId: order.tranId,
  amount: order.amount,
  currency: order.currency,
  qrString: qrRes.qrString,
  deeplink: qrRes.abapay_deeplink,
  hash: qrRes.computed_hash_preview
});
```

**លទ្ធផល Output (PayWay Engine):**
```text
Generated PayWay Hash: FQnTdUaQ2BIzcpWFNA6+7Thcc5yV...
KHQR Payload: 00020101021229310013abaakhpp@abaa0110CAP-02212752045999530384054044.205802KH5908ec0000026010PHNOM PENH6304FFF2
[UI POPUP TRIGGERED] ABA PayWay QR Modal -> Store: "Sopheaktra POS & Cafe", Amount: 4.20 USD, TranID: CAP-022127
```
