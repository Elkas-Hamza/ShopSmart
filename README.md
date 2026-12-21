# ShopSmart Morocco

ShopSmart is an ASP.NET Core MVC marketplace prototype styled from the supplied Google Stitch screens and design system. It has basic accounts, role-based portals and MySQL persistence using **EF Core** and simple cookie authentication.

## Stack

- ASP.NET Core MVC on `net9.0` (SDK 9 pinned in `global.json`)
- Basic cookie authentication with a single role per account (no ASP.NET Core Identity managers or Identity tables)
- `PasswordHasher<AppUser>` for password hashing only
- EF Core 9 + Pomelo `Pomelo.EntityFrameworkCore.MySql` 9.0.0 against the XAMPP MariaDB/MySQL server
- Tailwind CDN and Google Fonts in the Razor layout

## Database setup (XAMPP)

MySQL must be running (it is started automatically by the `xampp.service` systemd unit on this machine).

1. Create the database once:

   ```bash
   /opt/lampp/bin/mysql -u root -e "CREATE DATABASE IF NOT EXISTS shopsmart CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;"
   ```

2. The connection string lives in `appsettings.json`:

   ```json
   "DefaultConnection": "Server=localhost;Port=3306;Database=shopsmart;User=root;Password=;"
   ```

   Adjust `User`/`Password` if your XAMPP MySQL root account uses a password.

3. Restore packages and apply migrations (the app also applies pending migrations automatically at startup):

   ```bash
   dotnet restore
   dotnet tool restore
   dotnet ef database update
   ```

   The local `.config/dotnet-tools.json` pins `dotnet-ef` to 9.0.23 so the tool matches the EF Core 9 runtime.

> **Runtime note:** .NET 9 is out of support and the `aspnet-runtime-9.0` package has been removed from the CachyOS/Arch repositories (only ASP.NET Core 8, 10 and 11 are available). `ShopSmart.csproj` therefore sets `<RollForward>Major</RollForward>`: the app targets `net9.0` and runs on ASP.NET Core 9 wherever that runtime is installed, and rolls forward to the installed ASP.NET Core 11 runtime on this machine.

4. Run the app:

   ```bash
   dotnet run
   ```

On first startup the app runs the `SimpleSchema` migration and seeds roles, demo accounts, vendors, the 120-product catalogue and sample orders. Seeding is idempotent and does nothing on later runs.

## Database schema

The `Data/Migrations/*_SimpleSchema.cs` migration creates six simple tables. Every primary key is an auto-increment integer starting at 1, with one fixed exception: the three roles have fixed IDs.

- `Roles` — exactly three rows: `1` Admin, `2` Vendor, `3` Customer
- `Users` — `Id`, `DisplayName`, `Email` (unique), `City`, `PasswordHash`, `RoleId` (nullable foreign key to `Roles`)
- `Sellers` — vendor stores and seller applications (`Id`, store details, `Status`: `Pending`, `Approved`, `Rejected`; nullable `OwnerId` links to `Users`)
- `Products` — catalogue (`Id`, product details, `Seller` store name, price, stock, etc.)
- `Orders` — customer orders (`Id`, date, nullable `CustomerId` linking to `Users`, customer name, city, seller, status, payment method, total)
- `OrderLines` — one row per product in an order (`Id`, `OrderId`, `ProductId`, product title, seller, unit price, quantity, line total; used to scope orders/revenue per vendor)

There are no normalized username/email columns, no security stamps, no 2FA, no phone/email confirmation and no external-login tables. A user has at most one role through `Users.RoleId`; a pending vendor applicant has `RoleId = NULL` until an administrator approves their store.

Passwords are hashed with ASP.NET Core's `PasswordHasher`, but only a hash is stored in `Users.PasswordHash`. Any non-empty password up to 100 characters is accepted (no complexity or minimum-length rules — test app). Antiforgery tokens are validated on every POST form.

## Demo accounts

| Role | Email | Password | Store |
|---|---|---|---|
| Admin | `admin@shopsmart.ma` | `Admin#2026` | — |
| Vendor | `atlas@shopsmart.ma` | `Vendor#2026` | Atlas Tech Store |
| Vendor | `casa@shopsmart.ma` | `Vendor#2026` | Casa Home Appliances |
| Vendor | `rabat@shopsmart.ma` | `Vendor#2026` | Rabat Digital Hub |
| Customer | `youssef@example.com` | `Customer#2026` | — |

Change these credentials before exposing the app outside your machine.

## Access rules and vendor flow

- `/Account/Register` creates a **Customer** account only and signs the user in.
- `/Account/RegisterVendor` is the separate **vendor sign-up**: it creates the account and a `Pending` store application in `Sellers` in one step (linked through `OwnerId`) and signs the user in. The account has no role yet (`RoleId = NULL`); it lands on `/Account/Apply` showing its pending application and cannot open the seller portal until approved. On each request the cookie checks the user's current role in the database, so when an administrator approves the store the existing session gets the **Vendor** role immediately without signing in again.
- `/Account/Apply` is for existing signed-in customers (or pending/rejected applicants) to submit a store application: store name, city and specialty. It is stored in `Sellers` with status `Pending`. Signed-in admins/vendors are redirected to their portal instead of the vendor sign-up page.
- `/Portals/Admin` and the approve/reject action require the **Admin** role. Approving an application sets it to `Approved` and changes the applicant's `RoleId` to Vendor (`2`).
- `/Portals/Seller`, `AddProduct` and `DeleteProduct` require the **Vendor** role. The dashboard is resolved from the signed-in user's own approved store: it shows only that store's products, orders and revenue, and a vendor can only add products to their own store or delete their own products.
- `/Shop/Account`, `/Shop/Checkout` and `/Shop/PlaceOrder` require sign-in; customers only see their own orders.
- Anonymous visitors or wrong roles are redirected to `/Account/Login` or `/Account/AccessDenied`.
- The shopping cart is kept per browser session (product ids and quantities only; prices always come from the database).

## Demo catalogue

The catalogue starts with a curated sample of 120 products: 40 each for Atlas Tech Store, Casa Home Appliances and Rabat Digital Hub (with a hard cap of 300). The catalogue excludes unrelated general merchandise and is stored in MySQL on first run from the bundled `Data/catalog.json`. Product photos are links to Amazon's image CDN, so an internet connection is needed to display them. A local placeholder is shown if an image link is unavailable.

The imported sample comes from electronics, appliance, office-electronics and mobile-accessory product metadata in the UCSD/McAuley Lab **Amazon Reviews 2023** dataset. It is organized into audio/headphones, cables/connectivity, cameras/security, computers, home appliances, mobile accessories and office electronics. Prices originally recorded in USD are converted using a fixed demo estimate of 10 MAD per USD; they are illustrative, not current prices or a live exchange rate. Promotional prices are also illustrative. Imported records are demo catalogue entries, not verified Moroccan inventory or seller accounts. Review-user IDs and customer accounts are not imported.

Dataset source: <https://cseweb.ucsd.edu/~jmcauley/datasets.html#amazon_reviews>  
Dataset documentation: <https://amazon-reviews-2023.github.io/>  
Citation: Hou et al., “Bridging Language and Items for Retrieval and Recommendation,” 2024.

## Prototype limitations

- Orders are stored in MySQL, but there is no real payment processing; checkout is a demo only.
- The cart uses in-memory distributed cache sessions, so it is per browser and is cleared when the app restarts.
- The three seeded pending seller applications have no owner account; applications submitted through `/Account/RegisterVendor` or `/Account/Apply` do.
- Password recovery, 2FA, phone/email confirmation, external login providers and sign-in lockout are not implemented.
- Google Fonts, Tailwind CDN and the product image URLs require internet access.
