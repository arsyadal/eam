# EAM Lite — Enterprise Asset Management

**Versi:** 1.0  
**Status:** Draft  
**Owner:** Muhammad Arsyad Alghital  
**Stack:** .NET 9, Blazor Server, Dapper, PostgreSQL

---

## 1. Executive Summary

### 1.1 Purpose
Sistem manajemen aset internal untuk melacak siklus hidup aset perusahaan (pengadaan hingga penghapusan), mengotomatisasi jadwal pemeliharaan, dan menghitung penyusutan nilai aset secara otomatis.

### 1.2 Objectives
- Single source of truth untuk seluruh aset fisik
- Mengurangi risiko kerusakan via preventive maintenance
- Laporan nilai buku aset akurat untuk keperluan finansial

---

## 2. User Personas

| Persona | Role | Goal |
|---------|------|------|
| Admin Gudang/IT | Pengelola Aset | Input aset baru, cetak QR Code, update lokasi |
| Teknisi | Lapangan | Scan QR lihat riwayat servis, input hasil maintenance |
| Manager / Finance | Monitoring | Laporan penyusutan aset & total nilai aset |

---

## 3. Arsitektur

### 3.1 Clean Architecture Lite
```
EAM.sln
├── EAM.Web               # Blazor Server (UI + Controllers)
├── EAM.Core              # Entities, Interfaces, Business Logic
└── EAM.Infrastructure    # Dapper, Repository, SQL Queries
```

### 3.2 Tech Stack
| Layer | Teknologi |
|-------|-----------|
| UI | Blazor Server, Chart.js, Tailwind CSS (monochrome) |
| ORM | Dapper |
| Scheduler | Quartz.NET |
| QR | QRCoder |
| DB | PostgreSQL |
| Auth | ASP.NET Core Identity |
| Notifikasi | Email SMTP / Telegram Bot |

---

## 4. Database Schema

### 4.1 M_Categories
| Column | Type | Notes |
|--------|------|-------|
| Id | SERIAL | PK |
| CategoryName | VARCHAR(100) | IT, Elektronik, Mesin Pabrik |
| UsefulLifeYears | INT | Umur ekonomis |
| ResidualValuePercent | DECIMAL(5,2) | % nilai sisa |

### 4.2 T_Assets
| Column | Type | Notes |
|--------|------|-------|
| Id | SERIAL | PK |
| CategoryId | INT | FK -> M_Categories |
| AssetCode | VARCHAR(50) | Kode unik aset |
| Name | VARCHAR(200) | Nama barang |
| SerialNumber | VARCHAR(100) | |
| PurchaseDate | DATE | Tanggal beli |
| PurchasePrice | DECIMAL(18,2) | Harga perolehan |
| Location | VARCHAR(200) | Lokasi fisik |
| Status | VARCHAR(20) | Active / InRepair / Disposed |
| QRCodeUrl | VARCHAR(500) | URL unik aset |
| NextMaintenance | DATE | |
| CreatedAt | TIMESTAMP | |
| UpdatedAt | TIMESTAMP | |

### 4.3 T_Maintenance
| Column | Type | Notes |
|--------|------|-------|
| Id | SERIAL | PK |
| AssetId | INT | FK -> T_Assets |
| ServiceDate | DATE | |
| Description | TEXT | |
| Cost | DECIMAL(18,2) | |
| PerformedBy | VARCHAR(100) | Teknisi |
| NextServiceDate | DATE | |

---

## 5. Functional Requirements

### 5.1 Asset Management (Core)
| Code | Requirement |
|------|-------------|
| FR-1 | Asset Registry: CRUD aset (Nama, Kategori, Serial Number, Tanggal Perolehan, Harga Beli, Lokasi) |
| FR-2 | Category Config: Pengaturan umur ekonomis per kategori (Laptop 4 thn, Mesin 10 thn) |
| FR-3 | QR Generation: QR unik tiap aset -> URL detail aset |

### 5.2 Maintenance System
| Code | Requirement |
|------|-------------|
| FR-4 | Scheduler: Interval servis (tiap 6 bulan) via Quartz.NET |
| FR-5 | Service Logs: Riwayat perbaikan, biaya, teknisi |
| FR-6 | Reminder: Dashboard tampilkan aset "Due Maintenance" |

### 5.3 Financial Logic (Depreciation)
| Code | Requirement |
|------|-------------|
| FR-7 | Auto-Calculator: Straight-Line Depreciation `(Harga Beli - Nilai Sisa) / Umur Ekonomis` |
| FR-8 | Real-time Book Value: Nilai aset saat ini berdasarkan tanggal hari ini |

### 5.4 Reporting & Dashboard
| Code | Requirement |
|------|-------------|
| FR-9 | Analytics: Grafik distribusi per lokasi & status (Active, InRepair, Disposed) |
| FR-10 | Export: Ekspor ke Excel/CSV |

---

## 6. UI/UX

- **Tema:** Minimalist Monochrome (hitam, putih, abu-abu) — dark mode default
- **Framework:** Tailwind CSS utility-first
- **Responsive:** Nyaman dibuka via browser HP untuk scanning QR
- **Dashboard:** Chart.js — Healthy vs Need Repair, Total nilai aset, Maintenance coming soon

### 6.1 Halaman
| Route | Halaman |
|-------|---------|
| `/` | Dashboard |
| `/assets` | Daftar aset |
| `/asset/detail/{id}` | Detail aset + QR |
| `/asset/create` | Tambah aset |
| `/asset/edit/{id}` | Edit aset |
| `/maintenance` | Jadwal maintenance |
| `/categories` | Kelola kategori |
| `/reports` | Laporan penyusutan |

---

## 7. Non-Functional Requirements

| Kategori | Requirement |
|----------|-------------|
| Security | ASP.NET Core Identity untuk autentikasi |
| Performance | Dashboard < 2 detik meskipun data ribuan (optimasi Dapper) |
| Reliability | Kalkulasi penyusutan konsisten, tipe data DECIMAL |
| Depreciation | **Real-time** saat dashboard dibuka (via SQL), bukan job bulanan |

---

## 8. Roadmap

| Phase | Fitur | Durasi |
|-------|-------|--------|
| **1 — MVP** | Project setup, DB schema, CRUD aset & kategori, QR Code | 4 hari |
| **2 — Maintenance** | Log maintenance, Quartz scheduler, reminder dashboard | 3 hari |
| **3 — Finance** | Depreciation calculator, laporan, export Excel | 3 hari |
| **4 — Polish** | Dark mode, Tailwind UI, testing, deploy | 2 hari |

**Total: ±12 hari kerja**

---

## 9. Struktur Folder Detail

```
EAM.sln
├── EAM.Web/
│   ├── Components/
│   │   ├── Layout/
│   │   └── Shared/
│   ├── Pages/
│   │   ├── Assets/
│   │   ├── Categories/
│   │   ├── Maintenance/
│   │   └── Reports/
│   ├── Services/
│   ├── wwwroot/
│   │   ├── css/
│   │   ├── js/
│   │   └── qrcodes/
│   └── Program.cs
│
├── EAM.Core/
│   ├── Entities/
│   │   ├── Asset.cs
│   │   ├── Category.cs
│   │   └── MaintenanceLog.cs
│   ├── Interfaces/
│   │   ├── IAssetRepository.cs
│   │   ├── ICategoryRepository.cs
│   │   ├── IMaintenanceRepository.cs
│   │   └── IDepreciationService.cs
│   └── Services/
│       └── DepreciationService.cs
│
└── EAM.Infrastructure/
    ├── Data/
    │   ├── DapperContext.cs
    │   └── SqlQueries.cs
    └── Repositories/
        ├── AssetRepository.cs
        ├── CategoryRepository.cs
        └── MaintenanceRepository.cs
```
