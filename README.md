# SeduhPos API

Backend REST API sistem Point of Sale (POS) kedai kopi berbasis ASP.NET Core 8 & EF Core untuk autentikasi kasir, katalog produk, dan transaksi.

## Fitur Utama
- **Autentikasi Kasir JWT:** Login kasir dengan hashing password SHA256 dan token JWT.
- **Katalog Kategori & Produk:** Manajemen menu minuman dan kategori produk.
- **Transaksi Kasir:** Pencatatan header transaksi beserta detail item penjualan.

## Tech Stack
- **Bahasa & Framework:** C#, ASP.NET Core 8 Web API
- **Database / Backend:** SQL Server, Entity Framework Core (CashierDbContext)
- **Autentikasi & Tools:** JWT Bearer Authentication, Swashbuckle Swagger UI

## Struktur Projek
```text
SeduhPos/
├── Controllers/                # AuthController, productController, Transaction
├── Models/                     # Category, Product, Transaction, TransactionDetail, User, CashierDbContext
├── appsettings.json            # Konfigurasi aplikasi
└── Program.cs                  # Konfigurasi JWT & Swagger
```

## Cara Menjalankan / Build
1. Pastikan **.NET SDK** dan **SQL Server** sudah terpasang di sistem Anda.
2. Sesuaikan konfigurasi connection string dan JWT secret key (ganti placeholder `YOUR_CONNECTION_STRING` / `YOUR_JWT_SECRET_KEY` di `appsettings.json`, `Program.cs`, atau `DbContext`).
3. Jalankan perintah berikut di direktori projek:
   ```bash
   dotnet restore
   dotnet run
   ```
4. Buka Swagger UI melalui browser pada alamat `https://localhost:<port>/swagger` untuk menguji endpoint API.
