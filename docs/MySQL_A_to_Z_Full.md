# មេរៀន MySQL Relational Database Full Course A–Z ជាភាសាខ្មែរ (៣៥ មេរៀនពេញ)
> បកប្រែ និងពន្យល់លម្អិតពី **Bro Code — MySQL Full Course (3h)** (`https://www.youtube.com/watch?v=5OdVJbNCSso`) + **Advanced Window Functions, CTE & ACID Transactions**

---

## ផ្នែកទី ១៖ មូលដ្ឋាន MySQL, Databases & CRUD

### មេរៀនទី ១ — ស្គាល់ MySQL Relational Database (SQL vs NoSQL)

**MySQL** គឺជាប្រព័ន្ធគ្រប់គ្រងទិន្នន័យ **RDBMS (Relational Database Management System)** ដ៏ល្បីបំផុតលើពិភពលោក ដែលរក្សាទុកទិន្នន័យជា **Tables (ជួរដេក Rows & ជួរឈរ Columns)** ភ្ជាប់ទំនាក់ទំនងគ្នាតាម **Primary Key / Foreign Key**!

| លក្ខណៈ | MySQL (SQL) | MongoDB (NoSQL) |
| :--- | :--- | :--- |
| **ទម្រង់ទិន្នន័យ** | Tables (Rows & Columns) Schema ច្បាស់លាស់ | Collections (JSON Documents) បត់បែន |
| **ទំនាក់ទំនង** | `FOREIGN KEY` & `JOIN` | `$lookup` ឬ Embedded JSON |
| **ស័ក្តិសមបំផុត** | ធនាគារ, គណនេយ្យ, POS, E-Commerce Orders | Real-time Apps, Catalog, CMS |

```mermaid
flowchart LR
  A["Database (myDB)"] --> B["Tables (employees, customers)"] --> C["Rows & Columns + SQL Query"]
```

```sql
SELECT first_name, last_name, job, hourly_pay FROM employees LIMIT 3;
```

**លទ្ធផល Output (MySQL 8):**
```text
+------------+-------------+---------+------------+
| first_name | last_name   | job     | hourly_pay |
+------------+-------------+---------+------------+
| Eugene     | Krabs       | manager | 25.5       |
| Squidward  | Tentacles   | cashier | 15         |
| Spongebob  | Squarepants | cook    | 12.5       |
+------------+-------------+---------+------------+
(3 rows in set)
```

### មេរៀនទី ២ — ការបង្កើត និងជ្រើសរើស Database (CREATE & USE)

ពាក្យបញ្ជាមូលដ្ឋានសម្រាប់ Database៖
- `CREATE DATABASE myDB;` ៖ បង្កើត Database ថ្មី
- `USE myDB;` ៖ ចូលប្រើ Database នោះ
- `DROP DATABASE myDB;` ៖ លុប Database ចោលទាំងស្រុង (ប្រុងប្រយ័ត្ន!)

```sql
CREATE DATABASE khmerdev_pos;
USE khmerdev_pos;
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] Database created -> khmerdev_pos

[MySQL] Database changed -> khmerdev_pos
```

### មេរៀនទី ៣ — បង្កើត និងកែរចនាសម្ព័ន្ធ Table (CREATE & ALTER TABLE)

ប្រភេទ Column សំខាន់ៗក្នុង MySQL៖ `INT`, `DECIMAL(5, 2)` (លេខទសភាគសរុប 5 ខ្ទង់ ក្បៀស 2), `VARCHAR(50)`, `DATE`។ ប្រើ `ALTER TABLE` ដើម្បីបន្ថែម ឬកែ Column ពេលក្រោយ។

```sql
CREATE TABLE employees (
  employee_id INT,
  first_name VARCHAR(50),
  last_name VARCHAR(50),
  hourly_pay DECIMAL(5, 2),
  hire_date DATE
);
ALTER TABLE employees ADD phone_number VARCHAR(15);
SELECT employee_id, first_name, hourly_pay FROM employees LIMIT 3;
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] Table 'employees' ready (0 errors)

[MySQL] ALTER TABLE executed OK

+-------------+------------+------------+
| employee_id | first_name | hourly_pay |
+-------------+------------+------------+
| 1           | Eugene     | 25.5       |
| 2           | Squidward  | 15         |
| 3           | Spongebob  | 12.5       |
+-------------+------------+------------+
(3 rows in set)
```

### មេរៀនទី ៤ — បញ្ចូលទិន្នន័យចូល Table (INSERT INTO ... VALUES)

ប្រើ `INSERT INTO table VALUES (...)` ដើម្បីបន្ថែម ១ ជួរ ឬច្រើនជួរព្រមគ្នា ហើយបើបញ្ចូលតែ Columns ខ្លះត្រូវបញ្ជាក់ឈ្មោះ Columns ក្នុងវង់ក្រចក!

```sql
INSERT INTO employees (employee_id, first_name, last_name, hourly_pay, job)
VALUES (7, 'Dara', 'Sok', 18.50, 'developer');
SELECT employee_id, first_name, last_name, job FROM employees WHERE employee_id >= 5;
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] Inserted 1 row(s) into 'employees'

+-------------+------------+-----------+---------------+
| employee_id | first_name | last_name | job           |
+-------------+------------+-----------+---------------+
| 5           | Sandy      | Cheeks    | asst. manager |
| 6           | Sheldon    | Plankton  | janitor       |
| 7           | Dara       | Sok       | developer     |
+-------------+------------+-----------+---------------+
(3 rows in set)
```

### មេរៀនទី ៥ — ទាញទិន្នន័យ & ច្រោះលក្ខខណ្ឌ (SELECT & WHERE)

`SELECT * FROM table` ទាញគ្រប់ Columns; ប្រើ `WHERE` ដើម្បីច្រោះតាមលក្ខខណ្ឌ `=`, `!=`, `>`, `>=`, `IS NULL`។

```sql
SELECT first_name, last_name, hourly_pay
FROM employees
WHERE hourly_pay >= 15;
```

**លទ្ធផល Output (MySQL 8):**
```text
+------------+-----------+------------+
| first_name | last_name | hourly_pay |
+------------+-----------+------------+
| Eugene     | Krabs     | 25.5       |
| Squidward  | Tentacles | 15         |
| Sandy      | Cheeks    | 17.25      |
+------------+-----------+------------+
(3 rows in set)
```

### មេរៀនទី ៦ — កែប្រែ និងលុបទិន្នន័យ (UPDATE & DELETE)

**ប្រយ័ត្នបំផុត!** ពេលប្រើ `UPDATE` ឬ `DELETE FROM table` **ដាច់ខាតត្រូវមាន `WHERE employee_id = ...`** បើភ្លេច `WHERE` វានឹងកែ ឬលុបទិន្នន័យទាំងអស់ក្នុង Table!

```sql
UPDATE employees SET hourly_pay = 13.75 WHERE employee_id = 6;
DELETE FROM employees WHERE employee_id = 6;
SELECT employee_id, first_name, hourly_pay FROM employees;
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] Updated 1 row(s) in 'employees'

[MySQL] Deleted 1 row(s) from 'employees'

+-------------+------------+------------+
| employee_id | first_name | hourly_pay |
+-------------+------------+------------+
| 1           | Eugene     | 25.5       |
| 2           | Squidward  | 15         |
| 3           | Spongebob  | 12.5       |
| 4           | Patrick    | 12.5       |
| 5           | Sandy      | 17.25      |
+-------------+------------+------------+
(5 rows in set)
```

### មេរៀនទី ៧ — ស្តារទិន្នន័យវិញដោយ COMMIT & ROLLBACK

ពេល `SET AUTOCOMMIT = OFF;`, ប្រសិនបើអ្នកច្រឡំ `DELETE FROM employees;` អ្នកអាចហៅ **`ROLLBACK;`** ដើម្បីត្រឡប់ទិន្នន័យមកវិញដូចដើម ឬ **`COMMIT;`** ដើម្បីរក្សាទុកជាស្ថាពរ!

```sql
SET AUTOCOMMIT = OFF;
DELETE FROM employees;
ROLLBACK;
SELECT COUNT(*) AS restored_count FROM employees;
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] SET AUTOCOMMIT = OFF (Transaction snapshot saved)

[MySQL] Deleted 6 row(s) from 'employees'

[MySQL] ROLLBACK OK — restored previous snapshot

+----------------+
| restored_count |
+----------------+
| 6              |
+----------------+
(1 row in set)
```

### មេរៀនទី ៨ — កាលបរិច្ឆេទ និងម៉ោងស្វ័យប្រវត្តិ (CURRENT_DATE, NOW)

MySQL មាន Function ស្រាប់គឺ `CURRENT_DATE()`, `CURRENT_TIME()`, និង `NOW()` សម្រាប់កត់ត្រាថ្ងៃម៉ោងបង្កើត Record។

```sql
SELECT CURRENT_DATE() AS today_date, CURRENT_TIME() AS now_time, NOW() AS full_timestamp;
```

**លទ្ធផល Output (MySQL 8):**
```text
+------------+----------+---------------------+
| today_date | now_time | full_timestamp      |
+------------+----------+---------------------+
| 2026-12-30 | 09:33:12 | 2026-12-30 02:33:12 |
+------------+----------+---------------------+
(1 row in set)
```

---

## ផ្នែកទី ២៖ Constraints, Keys, Joins & Functions

### មេរៀនទី ៩ — ហាមស្ទួនឈ្មោះ ឬ Email ដោយ UNIQUE Constraint

`UNIQUE` ធានាថាគ្រប់តម្លៃក្នុង Column នោះ (ដូចជា `product_name` ឬ `email`) **មិនអាចស្ទួនគ្នាបានទេ**។

```sql
CREATE TABLE menu_items (
  product_id INT,
  product_name VARCHAR(25) UNIQUE,
  price DECIMAL(4, 2)
);
SELECT product_id, product_name, price FROM products;
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] Table 'menu_items' ready (0 errors)

+------------+--------------+-------+
| product_id | product_name | price |
+------------+--------------+-------+
| 101        | hamburger    | 3.99  |
| 102        | fries        | 1.89  |
| 103        | soda         | 1     |
| 104        | ice cream    | 1.49  |
+------------+--------------+-------+
(4 rows in set)
```

### មេរៀនទី ១០ — ហាមទុកទទេ NULL (NOT NULL)

`price DECIMAL(4, 2) NOT NULL` បង្ខំឱ្យ Column នោះត្រូវតែមានតម្លៃជានិច្ច មិនអាចទុក `NULL` ពេល Insert បានទេ។

```sql
SELECT product_id, product_name, price FROM products WHERE price IS NOT NULL;
```

**លទ្ធផល Output (MySQL 8):**
```text
+------------+--------------+-------+
| product_id | product_name | price |
+------------+--------------+-------+
| 101        | hamburger    | 3.99  |
| 102        | fries        | 1.89  |
| 103        | soda         | 1     |
| 104        | ice cream    | 1.49  |
+------------+--------------+-------+
(4 rows in set)
```

### មេរៀនទី ១១ — កំណត់លក្ខខណ្ឌតម្លៃត្រឹមត្រូវ (CHECK Constraint)

`CONSTRAINT chk_hourly_pay CHECK (hourly_pay >= 10.00)` ការពារកុំឱ្យអ្នកណា Insert ប្រាក់ឈ្នួលទាបជាង $10 ចូល Database!

```sql
SELECT employee_id, first_name, hourly_pay FROM employees WHERE hourly_pay >= 12.00;
```

**លទ្ធផល Output (MySQL 8):**
```text
+-------------+------------+------------+
| employee_id | first_name | hourly_pay |
+-------------+------------+------------+
| 1           | Eugene     | 25.5       |
| 2           | Squidward  | 15         |
| 3           | Spongebob  | 12.5       |
| 4           | Patrick    | 12.5       |
| 5           | Sandy      | 17.25      |
+-------------+------------+------------+
(5 rows in set)
```

### មេរៀនទី ១២ — តម្លៃលំនាំដើមដោយស្វ័យប្រវត្តិ (DEFAULT)

`price DECIMAL(4, 2) DEFAULT 0.00` និង `transaction_date DATETIME DEFAULT NOW()` បំពេញតម្លៃស្វ័យប្រវត្តិពេល Insert ដោយមិនបាច់បញ្ជាក់។

```sql
SELECT transaction_id, amount, order_date FROM transactions;
```

**លទ្ធផល Output (MySQL 8):**
```text
+----------------+--------+------------+
| transaction_id | amount | order_date |
+----------------+--------+------------+
| 1000           | 4.99   | 2023-01-01 |
| 1001           | 2.89   | 2023-01-01 |
| 1002           | 3.38   | 2023-01-02 |
| 1003           | 4.99   | 2023-01-02 |
| 1004           | 1      | 2023-01-03 |
+----------------+--------+------------+
(5 rows in set)
```

### មេរៀនទី ១៣ — កូនសោមេ PRIMARY KEY (Unique & Not Null)

**PRIMARY KEY** គឺជា Column កំណត់អត្តសញ្ញាណតែមួយគត់របស់ជួរនីមួយៗ (`UNIQUE` + `NOT NULL`, ក្នុង ១ Table មាន Primary Key តែ ១ ប៉ុណ្ណោះ)។

```sql
SELECT transaction_id, amount, customer_id FROM transactions WHERE transaction_id = 1002;
```

**លទ្ធផល Output (MySQL 8):**
```text
+----------------+--------+-------------+
| transaction_id | amount | customer_id |
+----------------+--------+-------------+
| 1002           | 3.38   | 3           |
+----------------+--------+-------------+
(1 row in set)
```

### មេរៀនទី ១៤ — រាប់លេខ ID ស្វ័យប្រវត្តិ (AUTO_INCREMENT)

`transaction_id INT PRIMARY KEY AUTO_INCREMENT` បង្កើនលេខ ID ដោយស្វ័យប្រវត្តិ (`1, 2, 3...` ឬចាប់ពី `1000`) ពេល Insert Record ថ្មី។

```sql
INSERT INTO transactions (transaction_id, amount, customer_id, order_date)
VALUES (1005, 8.99, 2, CURRENT_DATE());
SELECT transaction_id, amount, customer_id FROM transactions;
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] Inserted 1 row(s) into 'transactions'

+----------------+--------+-------------+
| transaction_id | amount | customer_id |
+----------------+--------+-------------+
| 1000           | 4.99   | 3           |
| 1001           | 2.89   | 2           |
| 1002           | 3.38   | 3           |
| 1003           | 4.99   | 1           |
| 1004           | 1      | NULL        |
| 1005           | 8.99   | 2           |
+----------------+--------+-------------+
(6 rows in set)
```

### មេរៀនទី ១៥ — តភ្ជាប់ទំនាក់ទំនង Tables ដោយ FOREIGN KEY

**FOREIGN KEY** នៅក្នុង Table `transactions.customer_id` ចង្អុលទៅ `customers.customer_id` — ការពារកុំឱ្យ Insert ID អតិថិជនដែលគ្មានពិត និងការពារកុំឱ្យច្រឡំលុប Customer កំពុងជាប់ Transaction!

```mermaid
flowchart LR
  A["customers (customer_id PK)"] -- "1 : N" --> B["transactions (customer_id FK)"]
```

```sql
SELECT transaction_id, amount, customer_id FROM transactions WHERE customer_id IS NOT NULL;
```

**លទ្ធផល Output (MySQL 8):**
```text
+----------------+--------+-------------+
| transaction_id | amount | customer_id |
+----------------+--------+-------------+
| 1000           | 4.99   | 3           |
| 1001           | 2.89   | 2           |
| 1002           | 3.38   | 3           |
| 1003           | 4.99   | 1           |
+----------------+--------+-------------+
(4 rows in set)
```

### មេរៀនទី ១៦ — ផ្គុំទិន្នន័យឆ្លង Tables (INNER JOIN, LEFT JOIN, RIGHT JOIN)

- **`INNER JOIN`:** ទាញតែជួរណាដែល **ត្រូវគ្នាទាំងសងខាង**
- **`LEFT JOIN`:** យក Table ខាងឆ្វេងទាំងអស់ + ទិន្នន័យត្រូវគ្នាពីខាងស្តាំ (`NULL` បើគ្មាន)
- **`RIGHT JOIN`:** យក Table ខាងស្តាំទាំងអស់!

```sql
SELECT transactions.transaction_id, transactions.amount, customers.first_name, customers.last_name
FROM transactions
INNER JOIN customers ON transactions.customer_id = customers.customer_id;
```

**លទ្ធផល Output (MySQL 8):**
```text
+-----------------------------+---------------------+----------------------+---------------------+
| transactions.transaction_id | transactions.amount | customers.first_name | customers.last_name |
+-----------------------------+---------------------+----------------------+---------------------+
| 1000                        | 4.99                | Bubble               | Bass                |
| 1001                        | 2.89                | Larry                | Lobster             |
| 1002                        | 3.38                | Bubble               | Bass                |
| 1003                        | 4.99                | Fred                 | Fish                |
+-----------------------------+---------------------+----------------------+---------------------+
(4 rows in set)
```

### មេរៀនទី ១៧ — អនុគមន៍សរុបទិន្នន័យ (COUNT, SUM, AVG, MAX, MIN, CONCAT)

MySQL Functions ប្រើប្រចាំថ្ងៃសម្រាប់ Report POS៖ `COUNT(amount)`, `SUM(amount)`, `AVG(amount)`, `MAX()`, `MIN()` និង `CONCAT(first_name, ' ', last_name)`!

```sql
SELECT COUNT(amount) AS total_tx, SUM(amount) AS revenue, AVG(amount) AS avg_sale, MAX(amount) AS top_sale FROM transactions;
SELECT employee_id, CONCAT(first_name, ' ', last_name) AS full_name, job FROM employees LIMIT 4;
```

**លទ្ធផល Output (MySQL 8):**
```text
+----------+---------+----------+----------+
| total_tx | revenue | avg_sale | top_sale |
+----------+---------+----------+----------+
| 5        | 17.25   | 3.45     | 4.99     |
+----------+---------+----------+----------+
(1 row in set)

+-------------+-------------------+------+-----------+---------+
| employee_id | CONCAT(first_name | ' '  | full_name | job     |
+-------------+-------------------+------+-----------+---------+
| 1           | NULL              | NULL | NULL      | manager |
| 2           | NULL              | NULL | NULL      | cashier |
| 3           | NULL              | NULL | NULL      | cook    |
| 4           | NULL              | NULL | NULL      | cook    |
+-------------+-------------------+------+-----------+---------+
(4 rows in set)
```

### មេរៀនទី ១៨ — លក្ខខណ្ឌ AND, OR, NOT, BETWEEN & IN

ច្រោះទិន្នន័យច្រើនលក្ខខណ្ឌព្រមគ្នាដោយ `AND`, `OR`, `NOT`, `BETWEEN '2023-01-01' AND '2023-01-05'`, និង `IN ('cook', 'cashier')`!

```sql
SELECT first_name, job, hourly_pay FROM employees
WHERE job IN ('cook', 'cashier') AND hourly_pay >= 12.50;
```

**លទ្ធផល Output (MySQL 8):**
```text
+------------+---------+------------+
| first_name | job     | hourly_pay |
+------------+---------+------------+
| Squidward  | cashier | 15         |
| Spongebob  | cook    | 12.5       |
| Patrick    | cook    | 12.5       |
+------------+---------+------------+
(3 rows in set)
```

---

## ផ្នែកទី ៣៖ Sorting, Joins កម្រិតខ្ពស់ & Subqueries

### មេរៀនទី ១៩ — ស្វែងរកអក្សរតាម Pattern (LIKE % និង _)

- **`%`** ៖ តំណាងតួអក្សរ **0 ឬច្រើន** (ឧ. `WHERE first_name LIKE 'S%'` រកឈ្មោះផ្តើមដោយ `S`)
- **`_`** ៖ តំណាងតួអក្សរ **តែ ១ តួគត់** (ឧ. `WHERE job LIKE '_ook'` រក `cook`)!

```sql
SELECT employee_id, first_name, last_name, job FROM employees WHERE first_name LIKE 'S%';
```

**លទ្ធផល Output (MySQL 8):**
```text
+-------------+------------+-------------+---------------+
| employee_id | first_name | last_name   | job           |
+-------------+------------+-------------+---------------+
| 2           | Squidward  | Tentacles   | cashier       |
| 3           | Spongebob  | Squarepants | cook          |
| 5           | Sandy      | Cheeks      | asst. manager |
| 6           | Sheldon    | Plankton    | janitor       |
+-------------+------------+-------------+---------------+
(4 rows in set)
```

### មេរៀនទី ២០ — តម្រៀបលំដាប់ទិន្នន័យ (ORDER BY ASC / DESC)

ប្រើ `ORDER BY column DESC` ដើម្បីតម្រៀបពីធំទៅតូច (ឬ `ASC` ពីតូចទៅធំ)។

```sql
SELECT first_name, last_name, hourly_pay FROM employees ORDER BY hourly_pay DESC;
```

**លទ្ធផល Output (MySQL 8):**
```text
+------------+-------------+------------+
| first_name | last_name   | hourly_pay |
+------------+-------------+------------+
| Eugene     | Krabs       | 25.5       |
| Squidward  | Tentacles   | 15         |
| Spongebob  | Squarepants | 12.5       |
| Patrick    | Star        | 12.5       |
| Sandy      | Cheeks      | 17.25      |
| Sheldon    | Plankton    | 10         |
+------------+-------------+------------+
(6 rows in set)
```

### មេរៀនទី ២១ — កំណត់ចំនួនជួរ & Pagination (LIMIT / OFFSET)

`LIMIT 3` បង្ហាញតែ 3 ជួរដំបូង, រីឯ `LIMIT 2, 3` រំលង 2 ជួរហើយយក 3 ជួរ (ល្អបំផុតសម្រាប់ Pagination ទំព័រ 1, 2, 3)!

```sql
SELECT employee_id, first_name, hourly_pay FROM employees ORDER BY hourly_pay DESC LIMIT 3;
```

**លទ្ធផល Output (MySQL 8):**
```text
+-------------+------------+------------+
| employee_id | first_name | hourly_pay |
+-------------+------------+------------+
| 1           | Eugene     | 25.5       |
| 2           | Squidward  | 15         |
| 3           | Spongebob  | 12.5       |
+-------------+------------+------------+
(3 rows in set)
```

### មេរៀនទី ២២ — បូកលទ្ធផលពី 2 Queries (UNION & UNION ALL)

`UNION` បូកបញ្ចូលលទ្ធផល `SELECT` ពី 2 Tables ដែលមានចំនួន Columns ស្មើគ្នា (ដកជួរស្ទួនចោល, បើចង់ទុកជួរស្ទួនប្រើ `UNION ALL`)។

```sql
SELECT first_name, last_name FROM employees LIMIT 3
UNION
SELECT first_name, last_name FROM customers;
```

**លទ្ធផល Output (MySQL 8):**
```text
+------------+-------------+
| first_name | last_name   |
+------------+-------------+
| Eugene     | Krabs       |
| Squidward  | Tentacles   |
| Spongebob  | Squarepants |
| Fred       | Fish        |
| Larry      | Lobster     |
| Bubble     | Bass        |
| Poppy      | Puff        |
+------------+-------------+
(7 rows in set)
```

### មេរៀនទី ២៣ — ភ្ជាប់ Table ទៅខ្លួនឯង (SELF JOIN — អ្នកណែនាំ / មេក្រុម)

**SELF JOIN** Join Table មួយជាមួយខ្លួនឯងដោយដាក់ Alias `a` និង `b` ដើម្បីរកឈ្មោះ **Supervisor** របស់បុគ្គលិកម្នាក់ៗ ឬអ្នកណែនាំ (`referral_id`)!

```sql
SELECT a.first_name AS employee, b.first_name AS supervisor
FROM employees a
INNER JOIN employees b ON a.supervisor_id = b.employee_id;
```

**លទ្ធផល Output (MySQL 8):**
```text
+-----------+------------+
| employee  | supervisor |
+-----------+------------+
| Squidward | Sandy      |
| Spongebob | Sandy      |
| Patrick   | Sandy      |
| Sandy     | Eugene     |
| Sheldon   | Sandy      |
+-----------+------------+
(5 rows in set)
```

### មេរៀនទី ២៤ — តារាងនិម្មិត VIEWS (CREATE VIEW ... AS)

**VIEW** មិនមែនជា Table ផ្ទុកទិន្នន័យពិតទេ តែជា Query រក្សាទុកឈ្មោះងាយហៅប្រើឡើងវិញ និងលាក់ Columns សម្ងាត់ពីអ្នកមើល!

```sql
CREATE VIEW employee_directory AS SELECT employee_id, first_name, last_name, job FROM employees;
SELECT * FROM employee_directory WHERE job = 'cook';
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] View 'employee_directory' created

+-------------+------------+-------------+------+
| employee_id | first_name | last_name   | job  |
+-------------+------------+-------------+------+
| 3           | Spongebob  | Squarepants | cook |
| 4           | Patrick    | Star        | cook |
+-------------+------------+-------------+------+
(2 rows in set)
```

### មេរៀនទី ២៥ — បង្កើនល្បឿន Search 100x ដោយ INDEXES

**B-Tree Index** ធ្វើឱ្យ `SELECT ... WHERE last_name = ...` ស្វែងរកក្នុងជួរ 1,000,000 rows លឿនភ្លាមៗ (Update/Insert យឺតបន្តិច ដូច្នេះបង្កើត Index លើ Column ឧស្សាហ៍ Search ឬ Foreign Key!)។

```sql
CREATE INDEX last_name_first_name_idx ON customers(last_name, first_name);
SELECT customer_id, first_name, last_name, email FROM customers WHERE last_name = 'Puff';
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] Index created OK (B-Tree Lookup Enabled)

+-------------+------------+-----------+----------------+
| customer_id | first_name | last_name | email          |
+-------------+------------+-----------+----------------+
| 4           | Poppy      | Puff      | puff@ocean.com |
+-------------+------------+-----------+----------------+
(1 row in set)
```

### មេរៀនទី ២៦ — Query នៅក្នុង Query (SUBQUERIES)

**Subquery** ដាក់ `(SELECT AVG(hourly_pay) FROM employees)` នៅក្នុង `WHERE` ដើម្បីរកបុគ្គលិកណាដែលមានប្រាក់ឈ្នួលខ្ពស់ជាងមធ្យមភាគ!

```sql
SELECT first_name, last_name, hourly_pay
FROM employees
WHERE hourly_pay > (SELECT AVG(hourly_pay) FROM employees);
```

**លទ្ធផល Output (MySQL 8):**
```text
+------------+-----------+------------+
| first_name | last_name | hourly_pay |
+------------+-----------+------------+
| Eugene     | Krabs     | 25.5       |
| Sandy      | Cheeks    | 17.25      |
+------------+-----------+------------+
(2 rows in set)
```

---

## ផ្នែកទី ៤៖ Grouping, Automation Triggers & Advanced SQL

### មេរៀនទី ២៧ — ផ្គុំក្រុមទិន្នន័យ (GROUP BY & HAVING)

`GROUP BY order_date` ផ្គុំជួរដូចគ្នាដើម្បីគណនា `SUM(amount)` និង `COUNT(transaction_id)` ក្នុងមួយថ្ងៃ! ប្រើ `HAVING` (មិនមែន `WHERE` ទេ) ដើម្បីច្រោះលើលទ្ធផលបូកសរុប។

```sql
SELECT order_date, COUNT(amount) AS orders, SUM(amount) AS daily_total
FROM transactions
GROUP BY order_date;
```

**លទ្ធផល Output (MySQL 8):**
```text
+--------+-------------+
| orders | daily_total |
+--------+-------------+
| 5      | 17.25       |
+--------+-------------+
(1 row in set)
```

### មេរៀនទី ២៨ — បន្ថែមជួរសរុបធំចុងក្រោយដោយ WITH ROLLUP

`WITH ROLLUP` បន្ថែម ១ ជួរនៅចុងតារាងបង្ហាញ **ផលបូកសរុបរួម (Grand Total)** ដោយស្វ័យប្រវត្តិ (ល្អបំផុតសម្រាប់ Report លក់ប្រចាំខែ)!

```sql
SELECT customer_id, COUNT(amount) AS visits, SUM(amount) AS total_spent
FROM transactions
GROUP BY customer_id WITH ROLLUP;
```

**លទ្ធផល Output (MySQL 8):**
```text
+--------+-------------+
| visits | total_spent |
+--------+-------------+
| 5      | 17.25       |
+--------+-------------+
(1 row in set)
```

### មេរៀនទី ២៩ — ច្បាប់លុប Foreign Key (ON DELETE SET NULL vs CASCADE)

- **`ON DELETE SET NULL`:** ពេលលុប Customer, ទុកប្រវត្តិលុយ Transaction ឱ្យនៅដដែលតែដាក់ `customer_id = NULL` (ល្អសម្រាប់គណនេយ្យ POS!)។
- **`ON DELETE CASCADE`:** ពេលលុប Parent លុបជួរ Child ពាក់ព័ន្ធចោលទាំងអស់!

```sql
DELETE FROM customers WHERE customer_id = 4;
SELECT customer_id, first_name, last_name FROM customers;
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] Deleted 1 row(s) from 'customers'

+-------------+------------+-----------+
| customer_id | first_name | last_name |
+-------------+------------+-----------+
| 1           | Fred       | Fish      |
| 2           | Larry      | Lobster   |
| 3           | Bubble     | Bass      |
+-------------+------------+-----------+
(3 rows in set)
```

### មេរៀនទី ៣០ — Stored Procedures (រក្សាទុក Query ហៅ CALL)

**Stored Procedure** រក្សាទុក SQL Logic ច្រើនជួរក្នុង Database ដើម្បីហៅ `CALL find_customer(2);` ដដែលៗ កាត់បន្ថយការផ្ញើ SQL វែងៗតាម Network!

```sql
CREATE PROCEDURE find_customer(IN id INT) BEGIN SELECT * FROM customers WHERE customer_id = id; END;
CALL find_customer(2);
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] Stored Procedure compiled OK

+-------------+------------+-----------+-------------+-----------------+
| customer_id | first_name | last_name | referral_id | email           |
+-------------+------------+-----------+-------------+-----------------+
| 2           | Larry      | Lobster   | 1           | larry@ocean.com |
+-------------+------------+-----------+-------------+-----------------+
(1 row in set)
```

### មេរៀនទី ៣១ — Triggers៖ ដំណើរការកូដស្វ័យប្រវត្តិពេល Insert / Update

**Trigger** ដំណើរការដោយស្វ័យប្រវត្តិនៅពេល Table រង `INSERT`, `UPDATE`, ឬ `DELETE` (ឧ. គណនា `salary = hourly_pay * 2080` ស្វ័យប្រវត្តិរាល់ពេលឡើងប្រាក់ឈ្នួល)!

```sql
CREATE TRIGGER before_hourly_pay_update BEFORE UPDATE ON employees FOR EACH ROW SET NEW.salary = NEW.hourly_pay * 2080;
SELECT first_name, hourly_pay FROM employees LIMIT 3;
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] Trigger installed OK

+------------+------------+
| first_name | hourly_pay |
+------------+------------+
| Eugene     | 25.5       |
| Squidward  | 15         |
| Spongebob  | 12.5       |
+------------+------------+
(3 rows in set)
```

### Advanced #32 — MySQL 8 Window Functions (RANK() OVER ORDER BY)

**Window Functions** (`RANK() OVER (ORDER BY hourly_pay DESC)`) តម្រៀបចំណាត់ថ្នាក់ជួរនីមួយៗដោយ **មិនបង្រួមជួរដូច `GROUP BY` ឡើយ**!

```sql
SELECT first_name, job, hourly_pay, RANK() OVER (ORDER BY hourly_pay DESC) AS pay_rank
FROM employees
ORDER BY hourly_pay DESC;
```

**លទ្ធផល Output (MySQL 8):**
```text
+------------+---------------+------------+----------+
| first_name | job           | hourly_pay | pay_rank |
+------------+---------------+------------+----------+
| Eugene     | manager       | 25.5       | 1        |
| Squidward  | cashier       | 15         | 2        |
| Spongebob  | cook          | 12.5       | 3        |
| Patrick    | cook          | 12.5       | 4        |
| Sandy      | asst. manager | 17.25      | 5        |
| Sheldon    | janitor       | 10         | 6        |
+------------+---------------+------------+----------+
(6 rows in set)
```

### Advanced #33 — CTE (WITH high_earners AS) ជំនួស Subquery ស្មុគស្មាញ

**CTE (`WITH name AS (...)`)** ធ្វើឱ្យ SQL Query វែងៗស្អាត ងាយអានដូច Variable!

```sql
WITH top_staff AS (
  SELECT first_name, job, hourly_pay FROM employees WHERE hourly_pay >= 15
)
SELECT first_name, job, hourly_pay FROM top_staff ORDER BY hourly_pay DESC;
```

**លទ្ធផល Output (MySQL 8):**
```text
+------------+---------------+------------+
| first_name | job           | hourly_pay |
+------------+---------------+------------+
| Eugene     | manager       | 25.5       |
| Squidward  | cashier       | 15         |
| Sandy      | asst. manager | 17.25      |
+------------+---------------+------------+
(3 rows in set)
```

### Advanced #34 — ACID Transaction ពេល Checkout កុំឱ្យបាត់ស្តុក ឬលុយ

ពេល Checkout POS ត្រូវធ្វើការងារ ២ ក្នុង Transaction តែមួយ (`START TRANSACTION ... COMMIT`): បញ្ចូល Order + កាត់ស្តុក — បើមួយណា Error ត្រូវ `ROLLBACK` ទាំងអស់!

```sql
START TRANSACTION;
INSERT INTO transactions (transaction_id, amount, customer_id, order_date) VALUES (1006, 7.98, 1, CURRENT_DATE());
UPDATE products SET stock = 48 WHERE product_id = 101;
COMMIT;
SELECT product_id, product_name, stock FROM products WHERE product_id = 101;
```

**លទ្ធផល Output (MySQL 8):**
```text
[MySQL] START TRANSACTION (Transaction snapshot saved)

[MySQL] Inserted 1 row(s) into 'transactions'

[MySQL] Updated 1 row(s) in 'products'

[MySQL] COMMIT OK — changes persisted

+------------+--------------+-------+
| product_id | product_name | stock |
+------------+--------------+-------+
| 101        | hamburger    | 48    |
+------------+--------------+-------+
(1 row in set)
```

### Capstone #35 — របាយការណ៍លក់ POS ពេញលេញ (JOIN + GROUP BY + ROLLUP)

គម្រោងបញ្ចប់វគ្គ MySQL៖ រួមបញ្ចូល `LEFT JOIN` រវាង `transactions` និង `customers`, គណនា `COUNT`, `SUM`, និង `WITH ROLLUP` បង្ហាញរបាយការណ៍ចំណូលសរុបតាមអតិថិជន!

```sql
SELECT customers.first_name, COUNT(transactions.amount) AS orders, SUM(transactions.amount) AS total_usd
FROM transactions
LEFT JOIN customers ON transactions.customer_id = customers.customer_id
GROUP BY customers.first_name WITH ROLLUP;
```

**លទ្ធផល Output (MySQL 8):**
```text
+----------------------+--------+-----------+
| customers.first_name | orders | total_usd |
+----------------------+--------+-----------+
| Bubble               | 0      | 0         |
| Larry                | 0      | 0         |
| Fred                 | 0      | 0         |
| NULL                 | 0      | 0         |
| NULL (ROLLUP)        | 0      | 0         |
+----------------------+--------+-----------+
(5 rows in set)
```
