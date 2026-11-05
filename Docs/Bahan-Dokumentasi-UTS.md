# Bahan Dokumentasi & Presentasi UTS — Menu Balance

Bahan ini disusun mengikuti urutan ketentuan UTS. Pindahkan isinya ke template dokumentasi dari dosen.

## Ringkasan pengembangan

| No | Ketentuan | File | Konsep |
|---|---|---|---|
| 1 | Model `Balance` | `Models/Balance.cs` | Object, Encapsulation |
| 2 | Model `BalanceHistory` turunan `BaseEntity` | `Models/BalanceHistory.cs`, `Models/BaseEntity.cs` | Inheritance |
| 3 | `GetLastBalance()` & `GetLastBalance(string)` | `Services/BalanceServices.cs` | Polymorphism (overloading) |
| 4 | Panel content Menu Balance | `Views/SideMenuContents/ContentBalance.cs` (+ `.Designer.cs`) | UI Interactive |
| 5 | Saldo & history dari seed | `Data/AppDbContext.cs`, `Migrations/*_UTS_Balance.cs` | Integrasi Database |

Teknologi: C# WinForms (.NET 10), PostgreSQL, Entity Framework Core 10 (Npgsql).

---

## 1. Model Balance — Object & Encapsulation

Atribut: `Id` (Guid), `User` (User) beserta FK `UserId`, dan `Amount` (double).

- **Object**: `Balance` adalah class yang menjadi cetak biru objek saldo. EF Core memetakannya ke tabel `Balances`.
- **Encapsulation**: nilai saldo disimpan di field `private double amount`. Properti `Amount` hanya punya `get` publik, sedangkan `set`-nya `private` dan memvalidasi agar saldo tidak negatif. Saldo hanya bisa diubah lewat method `Credit()` dan `Debit()`, yang juga memeriksa nominal dan kecukupan saldo.

```csharp
private double amount;
public double Amount
{
    get => amount;
    private set
    {
        if (value < 0)
            throw new ArgumentException("Saldo tidak boleh negatif");
        amount = value;
    }
}
public void Credit(double value) { ... Amount += value; }
public void Debit(double value)  { ... Amount -= value; }
```

## 2. Model BalanceHistory — Inheritance

`BalanceHistory : BaseEntity`. Atribut milik `BalanceHistory` sendiri: `Balance` (FK `BalanceId`), `LastAmount`, `AmountDiff`, `CurrentAmount`, `TransactionName`.
Atribut yang **diwarisi** dari `BaseEntity`: `Id`, `CreateAt`, `CreateBy`, `UpdateAt`, `UpdateBy` (ditambah `IsDeleted`, `DeleteAt`, `DeleteBy` untuk soft delete).

```csharp
public abstract class BaseEntity { public Guid Id ...; public DateTime CreateAt ...; public Guid? CreateBy ...; ... }
public class BalanceHistory : BaseEntity { public Guid BalanceId; public Balance Balance; public double LastAmount; ... }
```

**Catatan perbedaan dengan soal:** soal menulis `CreatedBy`/`UpdatedBy` bertipe `Int`. Di project ini `BaseEntity` sudah dipakai oleh User, Role, SideMenu, Account, dan FinanceSetting, dengan `CreateBy`/`UpdateBy` bertipe `Guid?`. Alasannya, primary key `User` bertipe `Guid`, jadi kolom "dibuat oleh" harus `Guid` agar bisa menyimpan id user. Nama kolomnya juga mengikuti `BaseEntity` yang sudah ada (`CreateAt`, `CreateBy`, ...).

`BaseEntity` dibuat `abstract` sehingga tidak bisa di-instansiasi sendiri dan hanya berfungsi sebagai superclass.

## 3. BalanceService — Polymorphism (Method Overloading)

Dua method dengan **nama sama, parameter berbeda**. Compiler memilih versi yang tepat berdasarkan argumen yang dikirim (*compile-time polymorphism*).

```csharp
Task<BalanceHistory?> GetLastBalance();                        // transaksi terakhir dari semua jenis
Task<BalanceHistory?> GetLastBalance(string transactionName);  // transaksi terakhir dengan nama tertentu
```

Hasil uji terhadap data seed:

| Pemanggilan | Hasil |
|---|---|
| `GetLastBalance()` | Transfer, -400.000, saldo akhir 1.500.000 |
| `GetLastBalance("Tarik Tunai")` | Tarik Tunai, -500.000, saldo akhir 1.500.000 |
| `GetLastBalance("Tidak Ada")` | `null` |

Method pendukung: `GetBalanceAsync()` mengambil saldo user yang login (kalau user belum punya saldo, dipakai saldo seed), `GetHistoriesAsync()`, dan `GetTransactionNamesAsync()`.

## 4. Desain Panel Content Menu Balance — UI Interactive

UserControl `ContentBalance` ditampilkan di `panelContent` IndexForm saat menu **Balance** di sidebar diklik (didaftarkan di `Views/Components/AccessMenu.cs`).

Komponen:
- **Kartu saldo** (panel navy): saldo saat ini dalam format Rupiah dan nama pemilik.
- **Kartu transaksi terakhir**: ComboBox filter jenis transaksi. Memilih "Semua Transaksi" memanggil `GetLastBalance()`, sedangkan memilih jenis tertentu memanggil `GetLastBalance(nama)`.
- **Tabel riwayat transaksi** (DataGridView): tanggal, transaksi, saldo awal, perubahan (hijau untuk masuk, merah untuk keluar), dan saldo akhir. Tabel ikut terfilter sesuai pilihan ComboBox.
- **Tombol Refresh** untuk memuat ulang data dari database.

Screenshot:
- `screenshots/balance_all.png`: semua transaksi
- `screenshots/balance_setor_tunai.png`: filter "Setor Tunai"

## 5. Integrasi Database — Seed BalanceHistory

Data awal dimasukkan lewat EF Core `HasData` di `AppDbContext.OnModelCreating` (method `SeedBalance`). Seed ikut tercatat di migrasi `UTS_Balance` dan diterapkan otomatis oleh `db.Database.Migrate()` saat aplikasi start.

Relasi (Fluent API):
- `Balance.UserId` → `Users.Id` (many-to-one, cascade)
- `BalanceHistory.BalanceId` → `Balances.Id` (one-to-many lewat `Balance.Histories`, cascade)

```mermaid
erDiagram
    Roles ||--o{ Users : "RoleId"
    Users ||--o{ Balances : "UserId"
    Balances ||--o{ BalanceHistories : "BalanceId"
```

Data seed (saldo akhir = `Balance.Amount` = Rp1.500.000):

| Tanggal | Transaksi | Saldo Awal | Perubahan | Saldo Akhir |
|---|---|---|---|---|
| 01 Okt 2026 | Setor Tunai | 0 | +2.000.000 | 2.000.000 |
| 03 Okt 2026 | Tarik Tunai | 2.000.000 | -500.000 | 1.500.000 |
| 05 Okt 2026 | Transfer | 1.500.000 | -250.000 | 1.250.000 |
| 10 Okt 2026 | Setor Tunai | 1.250.000 | +1.000.000 | 2.250.000 |
| 15 Okt 2026 | Pembayaran Listrik | 2.250.000 | -350.000 | 1.900.000 |
| 20 Okt 2026 | Transfer | 1.900.000 | -400.000 | 1.500.000 |

Hal teknis yang perlu dijelaskan:
- Guid dan tanggal seed ditulis tetap (bukan `Guid.NewGuid()`/`DateTime.UtcNow`), karena kalau berubah-ubah, setiap migrasi baru akan menganggap data seed berubah.
- Tanggal memakai `DateTimeKind.Utc` karena kolom PostgreSQL bertipe `timestamptz`.
- Seed `Balance` memakai objek anonim karena setter `Amount` bersifat private (encapsulation tetap terjaga).

Query bukti di pgAdmin:
```sql
SELECT "TransactionName","LastAmount","AmountDiff","CurrentAmount","CreateAt"
FROM "BalanceHistories" ORDER BY "CreateAt";
```

---

## Kerangka presentasi (± 10 slide)

1. Judul, nama anggota tim, NIM
2. Latar belakang aplikasi & teknologi (C#, PostgreSQL, EF Core)
3. ERD: Users → Balances → BalanceHistories
4. Model Balance: Object & Encapsulation (field private, setter private, Credit/Debit)
5. Model BalanceHistory: Inheritance dari BaseEntity (+ alasan `CreateBy` bertipe Guid)
6. BalanceService: Polymorphism / overloading `GetLastBalance`
7. Seed & migrasi: `HasData`, migrasi `UTS_Balance`, screenshot pgAdmin
8. Demo langsung Menu Balance (ganti filter "Semua" → "Setor Tunai" untuk menunjukkan overloading)
9. Pembagian tugas tim
10. Kendala & pembelajaran

**Persiapan demo:** menu Balance muncul untuk user `IsSystemMaster`, yaitu saat login Google dengan email `1125170080@global.ac.id`. Siapkan screenshot di folder `screenshots/` sebagai cadangan kalau login atau database bermasalah saat presentasi.
