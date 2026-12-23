# Draft Laporan Final Project — Aplikasi Parkir "ParkirPro"

> Bagian 1 dan 2 untuk laporan. Bagian 3 catatan pribadi untuk presentasi (tidak masuk laporan).

---

## 1. Halaman Rancangan Database

Aplikasi menggunakan SQLite satu file (`parkir.db`) dengan 4 tabel utama. Semua kunci primer bertipe `TEXT` (kode/nomor), relasi dijaga oleh foreign key dengan aturan `ON UPDATE CASCADE` dan `ON DELETE RESTRICT`, dan `PRAGMA foreign_keys = ON` dijalankan di setiap koneksi.

### 1.1 Struktur Tabel

#### tb_petugas
Menyimpan data petugas parkir.

| Kolom | Tipe | Constraint | Keterangan |
|---|---|---|---|
| kode_petugas | TEXT | PRIMARY KEY | Kode unik petugas, contoh `P001` |
| nama_petugas | TEXT | NOT NULL | Nama lengkap |
| shift | TEXT | NOT NULL | Jam kerja, contoh `Pagi (07:00-15:00)` |
| status | TEXT | NOT NULL | `Aktif` / `Non-Aktif` |

```sql
CREATE TABLE tb_petugas (
  kode_petugas TEXT PRIMARY KEY,
  nama_petugas TEXT NOT NULL,
  shift TEXT NOT NULL,
  status TEXT NOT NULL
);
```

#### tb_jenis_kendaraan
Menyimpan jenis kendaraan beserta tarif dan kapasitas slot.

| Kolom | Tipe | Constraint | Keterangan |
|---|---|---|---|
| kode_jenis | TEXT | PRIMARY KEY | Contoh `MTR`, `MBL` |
| nama_jenis | TEXT | NOT NULL | Contoh `Motor`, `Mobil` |
| tarif_per_jam | INTEGER | NOT NULL | Rupiah per jam |
| kapasitas_slot | INTEGER | NOT NULL | Jumlah slot parkir |
| keterangan | TEXT | nullable | Catatan tambahan |

```sql
CREATE TABLE tb_jenis_kendaraan (
  kode_jenis TEXT PRIMARY KEY,
  nama_jenis TEXT NOT NULL,
  tarif_per_jam INTEGER NOT NULL,
  kapasitas_slot INTEGER NOT NULL,
  keterangan TEXT
);
```

#### tb_kendaraan
Menyimpan data kendaraan. Setiap kendaraan wajib punya satu jenis.

| Kolom | Tipe | Constraint | Keterangan |
|---|---|---|---|
| plat_nomor | TEXT | PRIMARY KEY | Contoh `B 1234 B` |
| kode_jenis | TEXT | NOT NULL, FK → tb_jenis_kendaraan | Jenis kendaraan |
| merk_tipe | TEXT | NOT NULL | Contoh `Honda Brio` |
| warna | TEXT | NOT NULL | Contoh `Merah` |
| status_member | TEXT | NOT NULL | `Reguler` / `Member` |

```sql
CREATE TABLE tb_kendaraan (
  plat_nomor TEXT PRIMARY KEY,
  kode_jenis TEXT NOT NULL,
  merk_tipe TEXT NOT NULL,
  warna TEXT NOT NULL,
  status_member TEXT NOT NULL,
  FOREIGN KEY (kode_jenis) REFERENCES tb_jenis_kendaraan(kode_jenis)
    ON UPDATE CASCADE ON DELETE RESTRICT
);
```

#### tb_transaksi_parkir
Menyimpan transaksi parkir (check-in dan check-out).

| Kolom | Tipe | Constraint | Keterangan |
|---|---|---|---|
| no_tiket | TEXT | PRIMARY KEY | `TKT` + 12 digit, contoh `TKT261125080000` |
| plat_nomor | TEXT | NOT NULL, FK → tb_kendaraan | Kendaraan yang parkir |
| kode_petugas | TEXT | NOT NULL, FK → tb_petugas | Petugas yang melayani |
| tanggal | TEXT | NOT NULL | Tanggal check-in `dd/MM/yyyy` |
| check_in | TEXT | NOT NULL | Jam masuk `HH:mm` |
| check_out | TEXT | nullable | Jam keluar `HH:mm`, kosong selama parkir |
| total_biaya | INTEGER | NOT NULL DEFAULT 0 | Rupiah |
| status_parkir | TEXT | NOT NULL | `Parkir` / `Selesai` |

```sql
CREATE TABLE tb_transaksi_parkir (
  no_tiket TEXT PRIMARY KEY,
  plat_nomor TEXT NOT NULL,
  kode_petugas TEXT NOT NULL,
  tanggal TEXT NOT NULL,
  check_in TEXT NOT NULL,
  check_out TEXT,
  total_biaya INTEGER NOT NULL DEFAULT 0,
  status_parkir TEXT NOT NULL,
  FOREIGN KEY (plat_nomor) REFERENCES tb_kendaraan(plat_nomor)
    ON UPDATE CASCADE ON DELETE RESTRICT,
  FOREIGN KEY (kode_petugas) REFERENCES tb_petugas(kode_petugas)
    ON UPDATE CASCADE ON DELETE RESTRICT
);
```

**Arti aturan referensi:**
- `ON UPDATE CASCADE`: jika kunci primer induk diubah (misal plat nomor kendaraan diganti), nilai FK di tabel anak ikut berubah otomatis.
- `ON DELETE RESTRICT`: data induk tidak boleh dihapus selama masih dipakai anak (jenis tidak bisa dihapus jika masih ada kendaraan; kendaraan tidak bisa dihapus jika masih ada transaksi).

### 1.2 Entity Relationship Diagram (ERD)

```mermaid
erDiagram
    tb_jenis_kendaraan ||--o{ tb_kendaraan : "dimiliki oleh"
    tb_kendaraan ||--o{ tb_transaksi_parkir : "parkir dalam"
    tb_petugas ||--o{ tb_transaksi_parkir : "melayani"

    tb_jenis_kendaraan {
        TEXT kode_jenis PK
        TEXT nama_jenis
        INTEGER tarif_per_jam
        INTEGER kapasitas_slot
        TEXT keterangan
    }
    tb_kendaraan {
        TEXT plat_nomor PK
        TEXT kode_jenis FK
        TEXT merk_tipe
        TEXT warna
        TEXT status_member
    }
    tb_petugas {
        TEXT kode_petugas PK
        TEXT nama_petugas
        TEXT shift
        TEXT status
    }
    tb_transaksi_parkir {
        TEXT no_tiket PK
        TEXT plat_nomor FK
        TEXT kode_petugas FK
        TEXT tanggal
        TEXT check_in
        TEXT check_out
        INTEGER total_biaya
        TEXT status_parkir
    }
```

Simbol Mermaid: `||--o{` berarti sisi kiri tepat satu, sisi kanan nol atau banyak (one-to-many).

### 1.3 Jenis Relasi pada ERD

**a. One-to-Many (1:M) — relasi utama aplikasi ini**

| Relasi | Penjelasan |
|---|---|
| tb_jenis_kendaraan → tb_kendaraan | Satu jenis (Mobil) bisa punya banyak kendaraan; satu kendaraan hanya punya satu jenis. |
| tb_kendaraan → tb_transaksi_parkir | Satu kendaraan bisa parkir berkali-kali; satu transaksi hanya untuk satu kendaraan. |
| tb_petugas → tb_transaksi_parkir | Satu petugas bisa melayani banyak transaksi; satu transaksi dilayani satu petugas. |

Implementasi: FK diletakkan di sisi "many" (tb_kendaraan.kode_jenis, tb_transaksi_parkir.plat_nomor, tb_transaksi_parkir.kode_petugas).

**b. One-to-One (1:1)**
Tidak ada relasi 1:1 murni di skema ini. 1:1 akan tepat bila ada tabel yang memperluas satu baris induk secara opsional, misalnya `tb_detail_member` (satu kendaraan punya paling banyak satu kartu member). Saat ini status member cukup disimpan sebagai kolom `status_member`, jadi tabel terpisah belum perlu.

**c. Many-to-Many (M:M)**
Tidak ada M:M langsung. Bila dilihat "kendaraan ↔ petugas" lewat transaksi, sebenarnya konsepnya M:M (satu petugas melayani banyak kendaraan, satu kendaraan pernah dilayani banyak petugas). M:M dipecah menjadi dua relasi 1:M melalui tabel perantara `tb_transaksi_parkir` (disebut juga junction/associative table), dan tabel itu sekaligus membawa atribut transaksi (tanggal, jam, biaya, status). Contoh M:M lain yang butuh tabel perantara: kalau nanti kendaraan bisa punya banyak "paket langganan" dan satu paket dipakai banyak kendaraan, perlu `tb_kendaraan_paket (plat_nomor, kode_paket)`.

Kesimpulan rancangan: 3 relasi 1:M, 0 relasi 1:1, 0 relasi M:M langsung (1 pola M:M dipecah lewat tabel transaksi).

---

## 2. Pemenuhan Kriteria MVC Pattern

### 2.1 Jawaban singkat

**Ya, aplikasi ini memenuhi pola MVC**, meskipun dijalankan sebagai aplikasi desktop WinForms (variasi yang umum disebut *MVC dengan passive view*). Buktinya ada pemisahan tiga peran yang jelas dan tidak boleh saling melompati: form (View) tidak pernah memanggil akses database langsung, semuanya lewat controller.

### 2.2 Bukti per komponen

**Model** = data + aturan akses data.
- `Models.cs` — entitas data: `Petugas`, `JenisKendaraan`, `Kendaraan`, `TransaksiParkir`.
- `ParkirDb.cs` — lapisan akses data SQLite (query, CRUD, seeding, statistik). Ini praktis bagian "model data" dari MVC; sebagian orang menyebutnya *repository* atau *data access layer*.

**View** = tampilan + input pengguna.
- `FormMain.cs` (menu utama + statistik), `FormListPetugas.cs`, `FormListJenis.cs`, `FormListKendaraan.cs`, `FormListTransaksi.cs` (daftar + cari + cetak PDF).
- `FormEntriPetugas.cs`, `FormEntriJenis.cs`, `FormEntriKendaraan.cs`, `FormEntriTransaksi.cs` (form tambah/ubah).
- `EntriFormBase.cs` dan `ListFormBase.cs` (kerangka tampilan bersama), `UI.cs` (tema dan komponen tampilan), `FormListTransaksi.cs` juga berisi pembuat PDF.

**Controller** = penghubung View ↔ Model.
- `Controllers.cs`: `PetugasController`, `JenisController`, `KendaraanController`, `TransaksiController`, `DashboardController`.
- Aturan bisnis juga tinggal di controller, bukan di form: `TransaksiController.BuatNoTiket()` (format nomor tiket) dan `TransaksiController.HitungBiaya()` (ceil durasi, minimal 1 jam, lintas tengah malam, tarif per jam).

**Entry point:** `Program.cs` menyiapkan database lalu membuka `FormMain`.

### 2.3 Alur bukti (contoh rantai pemanggilan)

```
User klik "Simpan" di FormEntriPetugas (View)
        ↓  SimpanData()
PetugasController.Simpan(p, false)   (Controller)
        ↓
ParkirDb.SimpanPetugas(p, false)     (Model / data access)
        ↓
SQL INSERT INTO tb_petugas ...      (SQLite)
```

Contoh lain:
- Isi grid transaksi: `FormListTransaksi` → `TransaksiController.Daftar()` → `ParkirDb.TransaksiTable()` → SQL SELECT.
- Hitung biaya check-out: `FormEntriTransaksi.HitungTotal()` → `TransaksiController.HitungBiaya()` → `ParkirDb.GetKendaraan()` + `ParkirDb.GetJenis()`.
- Dashboard: `FormMain` → `DashboardController.Statistik()` → `ParkirDb.Statistik()`.

### 2.4 Bukti tidak ada pelanggaran lapisan

Pencarian di seluruh file form (`Form*.cs`) untuk pemanggilan `ParkirDb.` menghasilkan **nol kecocokan**. Artinya tidak ada View yang menembus Controller langsung ke database. Semua akses data lewat kelas controller.

### 2.5 Catatan jujur untuk penguji

- Ini MVC gaya desktop, bukan MVC web dengan routing. View adalah WinForms, Controller berupa kelas C# biasa, Model berupa entitas + akses SQLite.
- `ParkirDb` sering diperdebatkan: bisa dianggap bagian dari Model (data access) atau lapisan Repository terpisah. Untuk kriteria perkuliahan, penjelasan "Model = entitas + akses data, Controller = logika perantara, View = form" memenuhi definisi MVC.
- Kelebihan yang bisa ditunjukkan: ganti tampilan (misal console) tanpa mengubah controller/database; aturan biaya dan nomor tiket hanya ada di satu tempat.

---

## 3. Panduan Presentasi / Demo (di luar laporan)

### 3.1 Persiapan sebelum presentasi (5 menit)

1. Install paket: ekstrak `dist\ParkirPro_Setup.zip`, jalankan `Install.bat` (Windows + .NET Framework 4.7.2). Shortcut muncul di Desktop dan Start Menu.
2. Buka aplikasi sekali, pastikan dashboard menampilkan statistik (Petugas, Jenis, Kendaraan, Transaksi).
3. Siapkan data demo yang "bersih": pastikan ada minimal 2 petugas, 2 jenis, 3 kendaraan.
4. Siapkan file PDF contoh hasil cetak.
5. Siapkan slide berisi ERD dan diagram MVC (bisa pakai gambar dari dokumen ini).

### 3.2 Alur demo (15-20 menit)

**Menit 0-2: Pembukaan**
1. Buka aplikasi, tunjukkan window "ParkirPro Desktop - Menu Utama".
2. Jelaskan satu kalimat: "Aplikasi manajemen parkir desktop berbasis C# WinForms dan SQLite, dengan pola MVC dan 4 tabel relasional."
3. Tunjukkan statistik di dashboard dan path database.

**Menit 2-5: Data Petugas (CRUD + pencarian)**
1. Klik **Data Petugas** → tunjukkan tabel.
2. Klik **Tambah**, isi kode `P004`, nama, shift, status → **Simpan** → data muncul.
3. Ketik di kotak cari (`Cari: P004` atau nama) → tabel terfilter. Tekan Enter juga bisa.
4. Klik **Ubah**, ganti nama → Simpan.
5. Klik **Hapus** pada data uji → konfirmasi. (Jelaskan: hapus tetap dicegah jika data masih dipakai transaksi.)

**Menit 5-8: Jenis & Tarif + bukti FK**
1. **Data Jenis & Tarif** → tambah jenis baru.
2. Coba **Hapus** jenis yang masih dipakai kendaraan → muncul pesan kesalahan FK. Ini momen penting: jelaskan `ON DELETE RESTRICT`, dan tunjukkan kode `FOREIGN KEY ... ON DELETE RESTRICT` di slide/bagian kode.

**Menit 8-11: Kendaraan + fitur gabung ke transaksi**
1. **Data Kendaraan** → tambah kendaraan biasa (tunjukkan plat otomatis huruf kapital).
2. Coba tambah plat yang sudah ada → pesan "sudah terdaftar" (bukti PRIMARY KEY).
3. Buka **Transaksi Parkir → Tambah**, tunjukkan tombol **Kendaraan Baru** → isi kendaraan langsung dari sini → setelah Simpan, dropdown plat otomatis memilih kendaraan baru. Ini fitur efisiensi alur kerja.

**Menit 11-15: Transaksi check-in dan check-out**
1. Di form Tambah Transaksi: no tiket terisi otomatis (`TKT`+timestamp), jam check-in otomatis, tanggal hari ini.
2. Pilih plat + petugas → **Simpan** → status `Parkir`.
3. Pilih transaksi tadi → **Ubah** → isi jam check-out → total biaya muncul otomatis. Jelaskan rumus: `ceil(durasi jam) × tarif/jam`, minimal 1 jam.
4. Demo lintas tengah malam: check-out lebih kecil dari check-in (misal in 23:00, out 02:00) → hasilnya 3 jam. (Bisa dilakukan pada transaksi baru lewat ubah jam check-in? Check-in terkunci saat Ubah, jadi siapkan satu transaksi contoh yang in-nya 23:00 sebelumnya, atau jelaskan lisan dari hasil test.)
5. Salah format jam (ketik `pagi`) → validasi muncul, transaksi tidak tersimpan setengah jadi.

**Menit 15-18: Cetak laporan**
1. Klik **Cetak** di daftar transaksi → simpan PDF → PDF terbuka otomatis di viewer.
2. Tunjukkan kolom tabel, dan baris **TOTAL PENDAPATAN** di halaman terakhir.
3. Jelaskan: data diambil dari `DaftarTransaksi()` dengan JOIN 3 tabel.

**Menit 18-20: Penutup teknis**
1. Tunjukkan struktur folder singkat: `Models.cs`, `Controllers.cs`, `ParkirDb.cs`, form-form.
2. Tunjukkan satu rantai MVC di kode (klik Simpan Petugas → `PetugasController.Simpan` → `ParkirDb.SimpanPetugas`).
3. Tunjukkan ERD dan sebut 3 relasi 1:M.
4. Tutup dengan: "Semua akses SQL memakai parameter (aman dari SQL injection), FK ditegakkan database, dan aturan biaya ada di satu tempat di controller."

### 3.3 Pertanyaan yang sering keluar + jawaban singkat

| Pertanyaan | Jawaban |
|---|---|
| Kenapa SQLite? | File tunggal, tanpa server, cocok untuk aplikasi desktop dan demo; didukung ADO.NET (System.Data.SQLite). |
| Kenapa MVC? | Pemisahan tanggung jawab: form hanya tampilan, controller logika, model akses data. Mudah diuji dan diubah. |
| Apa itu ON DELETE RESTRICT? | Database menolak penghapusan induk yang masih punya anak, menjaga integritas data. |
| Bagaimana mencegah SQL injection? | Semua query memakai parameter (`@p`, `@kw`), tidak menyambung input pengguna ke SQL. |
| Bagaimana nomor tiket dibuat? | `TKT` + timestamp `yyMMddHHmmss` di `TransaksiController.BuatNoTiket()`. |
| Bagaimana biaya dihitung? | `HitungBiaya()`: selisih jam masuk-keluar, dibulatkan ke atas, minimal 1 jam, dikali tarif per jam jenis kendaraan. |
| Di mana data disimpan? | `parkir.db` di folder aplikasi (`Application.StartupPath`). |

### 3.4 Kalau ada error saat demo
1. Jika gagal hapus data: itu justru bukti FK bekerja, jelaskan, lalu hapus anak dulu.
2. Jika nomor tiket bentrok ("sudah dipakai"): klik Simpan sekali lagi setelah beberapa detik.
3. Jika aplikasi tidak mau dibuka: pastikan tidak ada instance lain yang menahan `parkir.db`; tutup lewat Task Manager.
4. Jika database rusak saat demo: hapus `parkir.db` lalu buka aplikasi lagi (data contoh dibuat ulang otomatis hanya saat file database baru).
