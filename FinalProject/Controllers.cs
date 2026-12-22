using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace FinalProject
{
    // Controller = perantara View (form) dan Model/akses data (ParkirDb).
    // Form tidak lagi memanggil ParkirDb langsung.

    internal class PetugasController
    {
        public DataTable Daftar(string kataKunci) { return ParkirDb.PetugasTable(kataKunci); }
        public Petugas Ambil(string kode) { return ParkirDb.GetPetugas(kode); }
        public void Simpan(Petugas p, bool ubah) { ParkirDb.SimpanPetugas(p, ubah); }
        public void Hapus(string kode) { ParkirDb.HapusPetugas(kode); }
    }

    internal class JenisController
    {
        public DataTable Daftar(string kataKunci) { return ParkirDb.JenisTable(kataKunci); }
        public JenisKendaraan Ambil(string kode) { return ParkirDb.GetJenis(kode); }
        public void Simpan(JenisKendaraan j, bool ubah) { ParkirDb.SimpanJenis(j, ubah); }
        public void Hapus(string kode) { ParkirDb.HapusJenis(kode); }
    }

    internal class KendaraanController
    {
        public DataTable Daftar(string kataKunci) { return ParkirDb.KendaraanTable(kataKunci); }
        public Kendaraan Ambil(string plat) { return ParkirDb.GetKendaraan(plat); }
        public void Simpan(Kendaraan k, bool ubah) { ParkirDb.SimpanKendaraan(k, ubah); }
        public void Hapus(string plat) { ParkirDb.HapusKendaraan(plat); }
    }

    internal class TransaksiController
    {
        public DataTable Daftar(string kataKunci) { return ParkirDb.TransaksiTable(kataKunci); }
        public TransaksiParkir Ambil(string noTiket) { return ParkirDb.GetTransaksi(noTiket); }
        public void Simpan(TransaksiParkir t, bool ubah) { ParkirDb.SimpanTransaksi(t, ubah); }
        public void Hapus(string noTiket) { ParkirDb.HapusTransaksi(noTiket); }
        public List<TransaksiParkir> DaftarCetak() { return ParkirDb.DaftarTransaksi(); }

        // Nomor tiket otomatis: TKT + timestamp yyMMddHHmmss
        public string BuatNoTiket()
        {
            return "TKT" + DateTime.Now.ToString("yyMMddHHmmss");
        }

        // Aturan tarif: ceil durasi (minimal 1 jam), lintas tengah malam ditangani.
        // Hasil -1 = jam tidak valid; 0 = belum check-out / tarif tidak ditemukan.
        public int HitungBiaya(string plat, string checkIn, string checkOut)
        {
            if (string.IsNullOrEmpty(checkOut)) return 0;

            DateTime masuk, keluar;
            CultureInfo ci = CultureInfo.InvariantCulture;
            if (!DateTime.TryParseExact(checkIn, "HH:mm", ci, DateTimeStyles.None, out masuk)) return -1;
            if (!DateTime.TryParseExact(checkOut, "HH:mm", ci, DateTimeStyles.None, out keluar)) return -1;

            TimeSpan durasi = keluar - masuk;
            if (durasi.TotalMinutes < 0) durasi = durasi.Add(TimeSpan.FromHours(24));

            int jam = (int)Math.Ceiling(durasi.TotalHours);
            if (jam < 1) jam = 1;

            int tarif = 0;
            Kendaraan k = ParkirDb.GetKendaraan(plat);
            if (k != null)
            {
                JenisKendaraan j = ParkirDb.GetJenis(k.KodeJenis);
                if (j != null) tarif = j.TarifPerJam;
            }
            return jam * tarif;
        }
    }

    internal class DashboardController
    {
        public int[] Statistik() { return ParkirDb.Statistik(); }
    }
}
