using System;
using System.Collections.Generic;
using System.Data;

namespace FinalProject
{
    // Test konsol: CRUD smoke, FK restrict, HitungBiaya, urutan tanggal,
    // dan seed tidak bangkit lagi setelah data dihapus (fix audit 1-4, 8).
    // Jalankan lewat tests\run_test.py. Memakai salinan DB kosong di folder Temp,
    // jadi database aplikasi asli tidak tersentuh.
    internal class TestParkir
    {
        static int ok = 0, fail = 0;

        static void Check(string nama, bool kondisi)
        {
            if (kondisi) { ok++; Console.WriteLine("PASS " + nama); }
            else { fail++; Console.WriteLine("FAIL " + nama); Environment.ExitCode = 1; }
        }

        static void Main()
        {
            ParkirDb.Init();
            PetugasController pCtrl = new PetugasController();
            JenisController jCtrl = new JenisController();
            KendaraanController kCtrl = new KendaraanController();
            TransaksiController tCtrl = new TransaksiController();

            // Seed muncul hanya pada DB baru
            Check("seed petugas > 0", pCtrl.Daftar("").Rows.Count > 0);
            Check("seed transaksi > 0", tCtrl.DaftarCetak().Count > 0);

            // Data uji sendiri
            pCtrl.Simpan(new Petugas { Kode = "PTG99", Nama = "Tester", Shift = "Pagi (07:00-15:00)", Status = "Aktif" }, false);
            jCtrl.Simpan(new JenisKendaraan { Kode = "JN99", Nama = "Mobil Uji", TarifPerJam = 6000, KapasitasSlot = 5, Keterangan = "Test" }, false);
            kCtrl.Simpan(new Kendaraan { Plat = "B 9999 ZZ", KodeJenis = "JN99", Merk = "Toyota", Warna = "Hitam", StatusMember = "Non Member" }, false);

            // FK restrict: jenis yang masih dipakai kendaraan tidak bisa dihapus
            bool gagalFK = false;
            try { jCtrl.Hapus("JN99"); } catch { gagalFK = true; }
            Check("FK restrict jenis terpakai", gagalFK);

            // HitungBiaya (logika uang)
            Check("biaya 2,5 jam = 3 jam x 6000", tCtrl.HitungBiaya("B 9999 ZZ", "08:00", "10:30") == 18000);
            Check("biaya lintas tengah malam", tCtrl.HitungBiaya("B 9999 ZZ", "23:00", "02:00") == 18000);
            Check("biaya jam invalid -> -1", tCtrl.HitungBiaya("B 9999 ZZ", "08:00", "pagi") == -1);
            Check("belum check-out -> 0", tCtrl.HitungBiaya("B 9999 ZZ", "08:00", "") == 0);

            // Format nomor tiket
            string tiket = tCtrl.BuatNoTiket();
            Check("format tiket TKT + 12 digit", tiket.StartsWith("TKT") && tiket.Length == 15);

            // Urutan tanggal kronologis lintas tahun (fix 2)
            TransaksiParkir a = new TransaksiParkir
            {
                NoTiket = "TKT999999999901", Plat = "B 9999 ZZ", KodePetugas = "PTG99",
                Tanggal = "31/12/2026", CheckIn = "08:00", CheckOut = "09:00", Total = 6000, Status = "Selesai"
            };
            TransaksiParkir b = new TransaksiParkir
            {
                NoTiket = "TKT999999999902", Plat = "B 9999 ZZ", KodePetugas = "PTG99",
                Tanggal = "01/01/2027", CheckIn = "08:00", CheckOut = "09:00", Total = 6000, Status = "Selesai"
            };
            tCtrl.Simpan(a, false);
            tCtrl.Simpan(b, false);

            List<TransaksiParkir> cetak = tCtrl.DaftarCetak();
            int ia = -1, ib = -1;
            for (int i = 0; i < cetak.Count; i++)
            {
                if (cetak[i].NoTiket == a.NoTiket) ia = i;
                if (cetak[i].NoTiket == b.NoTiket) ib = i;
            }
            Check("daftar cetak urut kronologis (31/12/2026 sebelum 01/01/2027)", ia >= 0 && ib > ia);

            DataTable grid = tCtrl.Daftar("");
            int ga = -1, gb = -1;
            for (int i = 0; i < grid.Rows.Count; i++)
            {
                string t = Convert.ToString(grid.Rows[i]["No Tiket"]);
                if (t == a.NoTiket) ga = i;
                if (t == b.NoTiket) gb = i;
            }
            Check("grid urut tanggal terbaru dulu (01/01/2027 sebelum 31/12/2026)", gb >= 0 && ga > gb);

            tCtrl.Hapus(a.NoTiket);
            tCtrl.Hapus(b.NoTiket);
            kCtrl.Hapus("B 9999 ZZ");
            jCtrl.Hapus("JN99");
            pCtrl.Hapus("PTG99");

            // Seed tidak bangkit lagi setelah semua data dihapus (fix 1)
            List<string> semuaTiket = new List<string>();
            foreach (TransaksiParkir t in tCtrl.DaftarCetak()) semuaTiket.Add(t.NoTiket);
            foreach (string t in semuaTiket) tCtrl.Hapus(t);

            DataTable petugas = pCtrl.Daftar("");
            List<string> semuaKode = new List<string>();
            foreach (DataRow r in petugas.Rows) semuaKode.Add(Convert.ToString(r["kunci"]));
            foreach (string kode in semuaKode) pCtrl.Hapus(kode);

            ParkirDb.Init();
            Check("transaksi tidak di-seed ulang setelah dikosongkan", tCtrl.DaftarCetak().Count == 0);
            Check("petugas tidak di-seed ulang setelah dikosongkan", pCtrl.Daftar("").Rows.Count == 0);

            Console.WriteLine("OK=" + ok + " FAIL=" + fail);
        }
    }
}
