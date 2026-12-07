# PC Store – Teammate Setup Guide

This guide explains what the project is, how it is organized, and how to run the backend APIs and both user interfaces (Blazor web app and .NET MAUI app) on your own machine.

---

## 1. What the project is

**Online Computer and PC Store** is a small e-commerce system built as microservices:

```
                    ┌──────────────────────┐
                    │  PCStoreBlazor (web) │  http://localhost:5010
                    │  PCStoreMaui (app)   │
                    └─────────┬────────────┘
                              │ HTTP + JWT
       ┌──────────────────────┼──────────────────────┐
       ▼                      ▼                      ▼
┌──────────────┐      ┌──────────────┐      ┌──────────────┐
│ UsersService │      │ ItemsService │◄─────│OrdersService │
│   :5001      │      │   :5002      │      │   :5003      │
└──────┬───────┘      └──────┬───────┘      └──────┬───────┘
       ▼                     ▼                     ▼
 PCStoreUsersDB        PCStoreItemsDB        PCStoreOrdersDB
                 (SQL Server – one DB per service)
```

| Project | Type | What it does | URL |
|---|---|---|---|
| `UsersService` | .NET 8 Web API | Users CRUD, register, login (returns a JWT) | http://localhost:5001/swagger |
| `ItemsService` | .NET 8 Web API | Products CRUD, image upload, serves images at `/images/{file}` | http://localhost:5002/swagger |
| `OrdersService` | .NET 8 Web API | Orders CRUD, `POST api/Orders/buy` (checks stock by calling ItemsService) | http://localhost:5003/swagger |
| `PCStoreBlazor` | Blazor WebAssembly (.NET 8) | Main web UI | http://localhost:5010 |
| `PCStoreMaui` | .NET MAUI (.NET 9) | Mobile/desktop UI (bonus) | Android emulator / Windows |

Tech used: ASP.NET Core Web API, Entity Framework Core (SQL Server), JWT Bearer authentication, Swagger, Blazor WebAssembly + Bootstrap, .NET MAUI, Docker Compose, Postman.

Each API **creates its own database automatically on first start** (`EnsureCreated`) and seeds sample data — no migrations to run.

---

## 2. Prerequisites

Install these before you start:

| Tool | Needed for | Notes |
|---|---|---|
| [Git](https://git-scm.com/) | Cloning the repo | |
| [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | APIs + Blazor | Check with `dotnet --list-sdks` |
| [Docker Desktop](https://www.docker.com/products/docker-desktop/) | Running the APIs + SQL Server (Option A) | Must be running before `docker compose` |
| [Visual Studio 2022](https://visualstudio.microsoft.com/) | Option B and MAUI | Workloads: **ASP.NET and web development** (includes SQL Server LocalDB) and **.NET Multi-platform App UI development** (for MAUI) |
| .NET 9 SDK + MAUI workload | MAUI app only | Installed by the Visual Studio MAUI workload. `PCStoreMaui/global.json` makes this project build with the .NET 9 SDK |
| [Postman](https://www.postman.com/) | API testing (optional) | |

---

## 3. Get the code

```powershell
git clone https://github.com/MoAljohani04/project.git
```

```powershell
cd project
```

---

## 4. Run the backend (choose ONE option)

> Do not run Option A and Option B at the same time — both use ports 5001–5003.

### Option A – Docker (recommended, no SQL Server install needed)

1. Start **Docker Desktop** and wait until it says "Engine running".
2. From the project folder (where `docker-compose.yml` is):

```powershell
docker compose up --build -d
```

This starts 4 containers:

| Container | Port |
|---|---|
| `pcstore-sqlserver` (SQL Server 2022, user `sa`, password `PcStore@2026`) | 1433 |
| `pcstore-users` | 5001 |
| `pcstore-items` | 5002 |
| `pcstore-orders` | 5003 |

3. The first start takes 1–2 minutes (SQL Server must become healthy first). Check:

```powershell
docker compose ps
```

4. Open http://localhost:5002/swagger — if you see Swagger, the backend is ready.

Useful commands:

```powershell
docker compose logs -f ordersservice
```

```powershell
docker compose down
```

```powershell
docker compose down -v
```

(`down -v` also deletes the uploaded-images volume and starts fresh next time.)

### Option B – Visual Studio 2022 (uses SQL Server LocalDB)

1. Open `PCStore.sln`.
2. In the toolbar's startup dropdown, choose **APIs + Blazor** (defined in `PCStore.slnLaunch`).
3. Press **F5**. Three Swagger tabs open (5001, 5002, 5003) plus the Blazor app on 5010.

The connection strings in each `appsettings.json` point to `(localdb)\mssqllocaldb`, which Visual Studio installs with the web workload.

### Option C – Command line without Visual Studio (LocalDB)

Open four terminals in the project folder and run one command in each:

```powershell
dotnet run --project UsersService
```

```powershell
dotnet run --project ItemsService
```

```powershell
dotnet run --project OrdersService
```

```powershell
dotnet run --project PCStoreBlazor
```

---

## 5. Run the UI

### 5.1 Blazor web app (main UI)

The Blazor app is **not** in Docker — you run it from Visual Studio or the CLI.

- **If the APIs run in Docker (Option A):** in Visual Studio choose the **Blazor only (APIs in Docker)** profile and press F5, or run:

```powershell
dotnet run --project PCStoreBlazor
```

- **If you used Option B:** it is already running with the **APIs + Blazor** profile.

Then open **http://localhost:5010**.

The API addresses the UI calls are in `PCStoreBlazor/Api.cs`:

```csharp
Users  = "http://localhost:5001/"
Items  = "http://localhost:5002/"
Orders = "http://localhost:5003/"
```

#### Blazor pages

| Page | Route | Who can use it | What it does |
|---|---|---|---|
| Home | `/` | Everyone | Welcome page with "Shop Now" button |
| Products | `/products` | Everyone | List of all products with images and prices |
| Product Details | `/product/{id}` | Everyone (buying needs login) | Product info, quantity box, **Buy** button |
| Login | `/login` | Guests | Sign in, stores the JWT for later requests |
| Register | `/register` | Guests | Create a new customer account |
| Order Complete | `/ordercomplete/{id}` | Logged-in users | Confirmation after a purchase |
| My Orders | `/myorders` | Logged-in users | List and delete your orders |
| Manage Products | `/manageproducts` | **Admin only** | Product table with Edit / Delete |
| Create Product | `/createproduct` | **Admin only** | Add a product and upload its image |
| Edit Product | `/editproduct/{id}` | **Admin only** | Update a product / replace its image |
| Delete Product | `/deleteproduct/{id}` | **Admin only** | Confirm and delete a product |

The left menu changes with the user: **My Orders** appears after login, **Manage Products** appears only for the Admin, and **Login** disappears once you are signed in.

#### Quick UI walkthrough

1. Open http://localhost:5010 → **Shop Now** → you see 5 seeded products.
2. Click **Login** → sign in as the customer (see section 6).
3. Open a product → enter a quantity → **Buy** → you land on the order confirmation page and the stock goes down.
4. Open **My Orders** to see the order.
5. Log in as the admin → **Manage Products** → create, edit or delete a product (with image upload).

### 5.2 .NET MAUI app (bonus UI)

Requirements: Visual Studio 2022 with the MAUI workload and the .NET 9 SDK (the project targets .NET 9 so it works with Visual Studio 2022). For Android you also need an Android emulator (Tools → Android → Android Device Manager).

The MAUI app is in its **own solution**, separate from the APIs and Blazor.

1. Make sure the APIs are running (Option A, or Option B in another Visual Studio window).
2. Open `PCStoreMaui/PCStoreMaui.sln` in Visual Studio.
3. Pick the target next to the Run button: **Windows Machine** or an **Android Emulator**.
4. Press **F5**.

The app has two pages:

| Page | File | What it does |
|---|---|---|
| Login | `LoginPage.xaml` | Opens first. Enter email and password and press **Login**. Shows an error for a wrong login or when the APIs are not running. |
| Products | `MainPage.xaml` | Opens after login. Shows "Welcome &lt;name&gt;", a **Logout** button and the product list with image, name, price and stock. Tap a product to see a large image and its details, enter a quantity and press **Buy**. **My Orders** shows your orders in a pop-up. |

The app picks the API host automatically (`PCStoreMaui/Api.cs`): `10.0.2.2` on the Android emulator (the emulator's alias for your PC) and `localhost` on Windows. Plain HTTP is allowed on Android (`usesCleartextTraffic="true"`).

---

## 6. Test accounts (seeded automatically)

| Role | Email | Password |
|---|---|---|
| Admin | admin@pcstore.com | Admin@123 |
| Customer | mohammed@pcstore.com | Customer@123 |

Seeded products: Gaming PC RTX 4070, Dell XPS 15, Samsung 27" Monitor, Logitech Mechanical Keyboard, NVIDIA RTX 4080 GPU.

---

## 7. Security rules (JWT)

- `POST api/Users/login` returns a JWT. All three services validate it with the same `Jwt` key in their `appsettings.json`.
- Swagger has no Authorize button in this project, so test protected endpoints from the UI or Postman (the collection sends the token automatically).
- Buying and **every** Orders endpoint require a token.
- Add / update / delete products and image upload require the **Admin** role.
- Listing and deleting users require **Admin**; a customer can only view or update their own account.

---

## 8. Testing with Postman

1. Import `PCStore.postman_collection.json`.
2. Postman → Settings → General → **Working directory** → select the project folder (the image upload request uses `ItemsService/wwwroot/images/laptop.png`).
3. Run the collection with the **Collection Runner**: 40 requests in order — register, login, users CRUD, items CRUD, image upload/display, buy flow (success, no token, not enough stock, item not found, zero quantity), orders CRUD, and cleanup.

---

## 9. Project structure

```
Project/
├── docker-compose.yml            SQL Server + 3 APIs
├── PCStore.sln / PCStore.slnLaunch   APIs + Blazor solution and start profiles
├── PCStore.postman_collection.json
├── UsersService/                 Controllers, Data (DbContext), Models, Dockerfile
├── ItemsService/                 + wwwroot/images (product images)
├── OrdersService/                calls ItemsService to check/update stock
├── PCStoreBlazor/                Pages/, Layout/, Models/, Api.cs, UserSession.cs
└── PCStoreMaui/                  separate solution: PCStoreMaui.sln, global.json,
                                  LoginPage, MainPage (products), Api.cs, Models.cs, Platforms/
```

---

## 10. Troubleshooting

| Problem | Fix |
|---|---|
| `docker compose` fails / cannot connect | Start Docker Desktop first and wait for "Engine running". |
| APIs exit right after `docker compose up` | SQL Server was still starting. Wait a minute and run `docker compose up -d` again. |
| "Port already in use" (5001–5003, 5010, 1433) | Stop the other copy (Docker vs Visual Studio), or another local SQL Server using 1433. |
| Blazor shows no products / errors in browser console (F12) | The APIs are not running. Open http://localhost:5002/swagger to check. |
| Option B: "Cannot open database" / LocalDB error | Install the Visual Studio **ASP.NET and web development** workload (includes LocalDB), or use Option A. |
| Buy returns 401 | You are not logged in, or the token expired — log in again. |
| Manage Products menu missing | Only the Admin account sees it. |
| MAUI Android cannot reach the APIs | Use the emulator (not a physical phone) — it reaches your PC through `10.0.2.2`; make sure the APIs are running. |
| MAUI project will not build | Install the .NET 9 SDK and the Visual Studio **.NET Multi-platform App UI development** workload, close and reopen the solution, then Build → Clean Solution and build again. |
