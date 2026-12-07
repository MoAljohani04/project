# Online Computer and PC Store

A small e-commerce app built from three .NET 8 Web API microservices, a Blazor WebAssembly client and a .NET MAUI client (the bonus).

| Project | Description | URL |
|---|---|---|
| UsersService | Users CRUD, register, and login (returns a JWT) | http://localhost:5001/swagger |
| ItemsService | Products CRUD, image upload, images at `/images/{file}` | http://localhost:5002/swagger |
| OrdersService | Orders CRUD and `POST api/Orders/buy` (needs a JWT) | http://localhost:5003/swagger |
| PCStoreBlazor | Blazor WebAssembly client | http://localhost:5010 |
| PCStoreMaui | .NET MAUI client (Android emulator / Windows) | - |

## Test accounts (seeded)

| Role | Email | Password |
|---|---|---|
| Admin | admin@pcstore.com | Admin@123 |
| Customer | mohammed@pcstore.com | Customer@123 |

## Run with Docker Desktop

```bash
docker compose up --build -d
```

This starts SQL Server and the three services on ports 5001, 5002 and 5003. Each service creates its own database on startup.

Stop everything:

```bash
docker compose down
```

## Run from Visual Studio 2022

1. Open `PCStore.sln`.
2. Choose the **APIs + Blazor** startup profile (from `PCStore.slnLaunch`). The APIs use SQL Server LocalDB.
3. If the APIs are already running in Docker, choose **Blazor only** instead.

## Run the MAUI app

The MAUI app has its own solution so it is separate from the APIs and Blazor.

1. Start the APIs (Docker or `PCStore.sln`).
2. Open `PCStoreMaui/PCStoreMaui.sln` in Visual Studio 2022.
3. Choose **Windows Machine** or an **Android Emulator** and press F5.

## Postman

1. Import `PCStore.postman_collection.json`.
2. In Postman Settings > General > Working directory, choose this `Project` folder (the image upload request uses `ItemsService/wwwroot/images/laptop.png`).
3. Run the collection with the Collection Runner. It runs 40 requests in order: register, login, users CRUD, items CRUD, image upload and display, the buy flow (success, no token, not enough stock, item not found, zero quantity), orders CRUD, and cleanup.

## Security (JWT)

- `POST api/Users/login` returns a token signed with the key in `appsettings.json` (`Jwt` section). All three services share the same key.
- Buying and every Orders endpoint require a token.
- Adding, updating, deleting products and uploading images require the Admin role.
- Listing and deleting users require the Admin role. A customer can only view or update their own account.
