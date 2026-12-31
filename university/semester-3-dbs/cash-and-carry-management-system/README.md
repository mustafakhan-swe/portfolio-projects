# Cash and Carry Management System

A desktop app for running a cash and carry grocery store: products, stock, suppliers, customers, purchases, sales and reports, all stored in an Oracle database.

Built as the **Database Systems** project in **Semester 3 (BSCS)** at FUUAST Islamabad, December 2026.

![Dashboard](screenshots/02-dashboard.png)

## Features

- **Sign in and sign up:** username and password login. New sign-ups get the Cashier role.
- **Two roles:** an Admin sees every screen. A Cashier sees Dashboard, Products, Customers, Sales and Reports.
- **Dashboard:** sales revenue, purchase amount, gross profit and number of sales for a chosen period (today, yesterday, last 3, 7 or 15 days, this month, last month, a custom range or all time), plus totals for products, customers, sales, purchases, suppliers and users.
- **Products and categories:** add, update, delete and search. Each product has a purchase price, selling price, stock quantity and category.
- **Suppliers and customers:** add, update, delete and search, with more than one contact number each.
- **Purchases:** record stock bought from a supplier. Stock goes up automatically.
- **Sales:** create a sale for a customer or a walk-in customer. Stock goes down automatically, and the app stops a sale if there isn't enough stock.
- **User accounts:** the Admin adds, edits and removes users and sets their role.
- **Reports:** sales, purchase, profit, stock and low-stock (10 or fewer left) reports, filtered by date.
- **Safe saving:** a sale or purchase with many items is saved in one database transaction, so it never half-saves. All queries are parameterized against SQL injection.

## Tech

| Part | Used |
| --- | --- |
| Language | C# |
| App type | Windows Forms desktop app on .NET 10 (`net10.0-windows`) |
| IDE | Visual Studio |
| Database | Oracle Database XE 11g |
| Database access | `Oracle.ManagedDataAccess.Core` (ODP.NET) NuGet package |
| SQL tool | Oracle SQL Command Line |

## Screenshots

| Login | Dashboard |
| --- | --- |
| ![Login](screenshots/01-login.png) | ![Dashboard](screenshots/02-dashboard.png) |
| **Products** | **Customers** |
| ![Products](screenshots/03-products.png) | ![Customers](screenshots/04-customers.png) |
| **Purchases** | **New sale** |
| ![Purchases](screenshots/05-purchases.png) | ![New sale](screenshots/06-new-sale.png) |
| **Reports** | |
| ![Reports](screenshots/07-reports.png) | |

## Run it on your own computer

### What you need

- Windows
- [Visual Studio 2022 or newer](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload, and the .NET 10 SDK
- Oracle Database XE 11g (or a newer XE) running on your computer

### 1. Create the database user

Open **Oracle SQL Command Line** (Run SQL Command Line) and sign in as SYSTEM:

```sql
CONNECT SYSTEM
CREATE USER CASHCARRY IDENTIFIED BY YOUR_PASSWORD;
GRANT CONNECT, RESOURCE TO CASHCARRY;
```

Pick your own password in place of `YOUR_PASSWORD`.

### 2. Create the tables

Still in SQL Command Line, connect as the new user and run the script from this folder:

```sql
CONNECT CASHCARRY/YOUR_PASSWORD
@C:\path\to\cash-and-carry-management-system\database\schema.sql
```

This creates all 11 tables and one first admin account (username `admin`, password `admin123`).

### 3. Set the connection in the code

Open `CashAndCarry/Database.cs` and put your password in the connection string:

```csharp
"User Id=CASHCARRY;" +
"Password=YOUR_PASSWORD;" +
"Data Source=127.0.0.1:1521/XE;"
```

If your database isn't on this computer or uses another service name, change `Data Source` too.

### 4. Build and run

1. Open `CashAndCarry.slnx` in Visual Studio.
2. Visual Studio restores the Oracle NuGet package by itself. If it doesn't, right-click the solution and choose **Restore NuGet Packages**.
3. Press **F5** to build and run.

### 5. Sign in

Sign in with `admin` / `admin123`, then change that password in **User Accounts**.

## How to use it

1. **Categories:** add categories first, for example Dairy or Beverages.
2. **Products:** add products with an ID, name, prices, starting stock and category.
3. **Suppliers** and **Customers:** add them with their address and contact numbers.
4. **Purchases:** pick a supplier, add products with quantity and price, then save. Stock goes up.
5. **Sales:** pick a customer (or leave it as walk-in), add products and quantities, then save. Stock goes down.
6. **Dashboard:** choose a period to see revenue, purchases and profit.
7. **Reports:** choose a report type and dates, then press **Show**.
8. **User Accounts** (Admin only): add cashiers and other admins.

## Project structure

```
cash-and-carry-management-system/
├── CashAndCarry.slnx            Visual Studio solution
├── CashAndCarry/                C# source: one file per screen
│   ├── Form1.cs                 Login
│   ├── SignupForm.cs            Sign up
│   ├── DashboardForm.cs         Dashboard and side menu
│   ├── ProductsForm.cs, CategoriesForm.cs, SuppliersForm.cs, CustomersForm.cs
│   ├── PurchasesForm.cs, SalesForm.cs, ReportsForm.cs, UserAccountsForm.cs
│   ├── Database.cs              Oracle connection string
│   └── AppTheme.cs              Colors and fonts
├── database/schema.sql          Creates the tables
├── docs/                        Project report and conceptual model
└── screenshots/
```

## Database design

11 tables in third normal form: `CATEGORY`, `PRODUCT`, `SUPPLIER`, `SUPPLIER_CONTACT`, `CUSTOMER`, `CUSTOMER_CONTACT`, `USER_ACCOUNT`, `PURCHASE`, `PURCHASE_DETAILS`, `SALE`, `SALE_DETAILS`. Totals are worked out in queries, not stored. The full design (requirements, ER model, normalization from UNF to 3NF) is in the [project report](docs/Documentation%20-%20Cash%20and%20Carry%20Management%20System.pdf).

`database/schema.sql` was rebuilt from the table and column names in the code and the report, because the tables were first created by hand in SQL Command Line.

## What I'd improve next

- Store passwords as real hashes instead of plain text.
- Read the connection string from a settings file instead of the code.

## Team

Group project. Team in the report: 
1. Muhammad Mustafa Khan (Group Leader)
2. Zahra Bibi
3. Ahmed Shams
4. Mavia Nasseem
5. Malik Mesam Ali 

Instructor: Sir Kashif Rizwan.
