ParkirPro - Aplikasi Parkir Kendaraan (WinForms .NET 4.7.2)

CARA INSTAL:
1. Jalankan Install.bat (double klik atau dari CMD)
   - Aplikasi akan dipindahkan ke %LOCALAPPDATA%\Programs\ParkirPro
   - Shortcut dibuat di Desktop dan Start Menu > ParkirPro
   - Aplikasi langsung dibuka setelah instal

CARA UNINSTAL:
1. Jalankan Uninstall.bat
   - Aplikasi akan dihapus dari %LOCALAPPDATA%\Programs\ParkirPro
   - Shortcut dihapus dari Desktop dan Start Menu

CARA JALANKAN TANPA INSTAL:
1. Salin folder ini ke PC presentasi
2. Jalankan FinalProject.exe (memerlukan .NET Framework 4.7.2)
3. DB parkir.db akan dibuat otomatis di folder aplikasi saat pertama kali dijalankan
   - Termasuk data contoh: 3 petugas, 2 jenis kendaraan, 3 kendaraan, 2 transaksi

CATATAN TEKNIS:
- Menggunakan SQLite (System.Data.SQLite.dll) dengan native interop (x64/x86).
- Jika menjalankan dari folder ini tanpa install, pastikan file interop dll berada di folder yang sama dengan exe.
- Terdapat 4 tabel relasi: tb_petugas, tb_jenis_kendaraan, tb_kendaraan, tb_transaksi_parkir.
- FK constraints: ON UPDATE CASCADE ON DELETE RESTRICT.
- UI monokrom grayscale (token Latar, Putih, Tinta, TeksRedup, Garis, HeaderGrid, Seleksi).
