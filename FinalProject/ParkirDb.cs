using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace FinalProject
{
    internal static class ParkirDb
    {
        private static string DbPath
        {
            get { return Path.Combine(Application.StartupPath, "parkir.db"); }
        }

        private static string ConnStr
        {
            get { return "Data Source=" + DbPath + ";Version=3;Foreign Keys=True;"; }
        }

        internal static SQLiteConnection Buka()
        {
            SQLiteConnection conn = new SQLiteConnection(ConnStr);
            conn.Open();
            using (SQLiteCommand pragma = conn.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }
            return conn;
        }

        private static SQLiteCommand Cmd(SQLiteConnection conn, string sql)
        {
            SQLiteCommand c = conn.CreateCommand();
            c.CommandText = sql;
            return c;
        }

        private static void Param(SQLiteCommand c, string nama, object nilai)
        {
            c.Parameters.AddWithValue(nama, nilai == null ? (object)DBNull.Value : nilai);
        }

        private static int SkalarInt(SQLiteConnection conn, string sql)
        {
            using (SQLiteCommand c = Cmd(conn, sql))
            {
                object v = c.ExecuteScalar();
                return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
            }
        }

        // ============================================================
        // INISIALISASI
        // ============================================================
        public static void Init()
        {
            using (SQLiteConnection conn = Buka())
            {
                using (SQLiteCommand c = conn.CreateCommand())
                {
                    c.CommandText =
                        "CREATE TABLE IF NOT EXISTS tb_petugas (" +
                        "  kode_petugas TEXT PRIMARY KEY," +
                        "  nama_petugas TEXT NOT NULL," +
                        "  shift TEXT NOT NULL," +
                        "  status TEXT NOT NULL" +
                        ");" +
                        "CREATE TABLE IF NOT EXISTS tb_jenis_kendaraan (" +
                        "  kode_jenis TEXT PRIMARY KEY," +
                        "  nama_jenis TEXT NOT NULL," +
                        "  tarif_per_jam INTEGER NOT NULL," +
                        "  kapasitas_slot INTEGER NOT NULL," +
                        "  keterangan TEXT" +
                        ");" +
                        "CREATE TABLE IF NOT EXISTS tb_kendaraan (" +
                        "  plat_nomor TEXT PRIMARY KEY," +
                        "  kode_jenis TEXT NOT NULL," +
                        "  merk_tipe TEXT NOT NULL," +
                        "  warna TEXT NOT NULL," +
                        "  status_member TEXT NOT NULL," +
                        "  FOREIGN KEY (kode_jenis) REFERENCES tb_jenis_kendaraan(kode_jenis)" +
                        "    ON UPDATE CASCADE ON DELETE RESTRICT" +
                        ");" +
                        "CREATE TABLE IF NOT EXISTS tb_transaksi_parkir (" +
                        "  no_tiket TEXT PRIMARY KEY," +
                        "  plat_nomor TEXT NOT NULL," +
                        "  kode_petugas TEXT NOT NULL," +
                        "  tanggal TEXT NOT NULL," +
                        "  check_in TEXT NOT NULL," +
                        "  check_out TEXT," +
                        "  total_biaya INTEGER NOT NULL DEFAULT 0," +
                        "  status_parkir TEXT NOT NULL," +
                        "  FOREIGN KEY (plat_nomor) REFERENCES tb_kendaraan(plat_nomor)" +
                        "    ON UPDATE CASCADE ON DELETE RESTRICT," +
                        "  FOREIGN KEY (kode_petugas) REFERENCES tb_petugas(kode_petugas)" +
                        "    ON UPDATE CASCADE ON DELETE RESTRICT" +
                        ");";
                    c.ExecuteNonQuery();
                }

                MigrasiDataLama(conn);
                SeedMaster(conn);
                SeedTransaksi(conn);
            }
        }

        // Data lama dari versi sebelumnya (tabel Transaksi) disalin, tabel asli diganti nama
        private static void MigrasiDataLama(SQLiteConnection conn)
        {
            int adaTabel = SkalarInt(conn, "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Transaksi'");
            if (adaTabel == 0 || SkalarInt(conn, "SELECT COUNT(*) FROM tb_transaksi_parkir") > 0) return;

            DataTable lama = new DataTable();
            using (SQLiteCommand c = Cmd(conn, "SELECT Petugas, NoTiket, Plat, Tanggal, CheckIn, CheckOut, Jenis, Total FROM Transaksi ORDER BY Id"))
            using (SQLiteDataAdapter da = new SQLiteDataAdapter(c))
            {
                da.Fill(lama);
            }

            foreach (DataRow r in lama.Rows)
            {
                string namaPetugas = Convert.ToString(r["Petugas"]).Trim();
                string tiket = Convert.ToString(r["NoTiket"]).Trim();
                string plat = Convert.ToString(r["Plat"]).Trim().ToUpper();
                string jenis = Convert.ToString(r["Jenis"]).Trim();
                if (plat.Length == 0 || tiket.Length == 0) continue;

                string kodePetugas = null;
                using (SQLiteCommand cek = Cmd(conn, "SELECT kode_petugas FROM tb_petugas WHERE nama_petugas=@n LIMIT 1"))
                {
                    Param(cek, "@n", namaPetugas);
                    object hasil = cek.ExecuteScalar();
                    if (hasil != null && hasil != DBNull.Value) kodePetugas = Convert.ToString(hasil);
                }
                if (kodePetugas == null)
                {
                    kodePetugas = "P" + (101 + lama.Rows.IndexOf(r)).ToString();
                    using (SQLiteCommand c = Cmd(conn, "INSERT INTO tb_petugas (kode_petugas,nama_petugas,shift,status) VALUES (@k,@n,'Pagi (07:00-15:00)','Aktif')"))
                    {
                        Param(c, "@k", kodePetugas);
                        Param(c, "@n", namaPetugas);
                        c.ExecuteNonQuery();
                    }
                }

                string kodeJenis = jenis.Equals("Motor", StringComparison.OrdinalIgnoreCase) ? "MTR" : "MBL";
                if (SkalarInt(conn, "SELECT COUNT(*) FROM tb_jenis_kendaraan WHERE kode_jenis='" + kodeJenis + "'") == 0)
                {
                    using (SQLiteCommand c = Cmd(conn, "INSERT INTO tb_jenis_kendaraan (kode_jenis,nama_jenis,tarif_per_jam,kapasitas_slot,keterangan) VALUES (@k,@n,@t,@kap,'Migrasi data lama')"))
                    {
                        Param(c, "@k", kodeJenis);
                        Param(c, "@n", jenis.Length > 0 ? jenis : "Mobil");
                        Param(c, "@t", jenis.Equals("Motor", StringComparison.OrdinalIgnoreCase) ? 2000 : 5000);
                        Param(c, "@kap", jenis.Equals("Motor", StringComparison.OrdinalIgnoreCase) ? 50 : 30);
                        c.ExecuteNonQuery();
                    }
                }

                using (SQLiteCommand c = Cmd(conn, "INSERT OR IGNORE INTO tb_kendaraan (plat_nomor,kode_jenis,merk_tipe,warna,status_member) VALUES (@p,@j,'-','-','Reguler')"))
                {
                    Param(c, "@p", plat);
                    Param(c, "@j", kodeJenis);
                    c.ExecuteNonQuery();
                }

                using (SQLiteCommand c = Cmd(conn,
                    "INSERT OR IGNORE INTO tb_transaksi_parkir (no_tiket,plat_nomor,kode_petugas,tanggal,check_in,check_out,total_biaya,status_parkir) " +
                    "VALUES (@t,@p,@k,@tg,@ci,@co,@tot,'Selesai')"))
                {
                    Param(c, "@t", tiket);
                    Param(c, "@p", plat);
                    Param(c, "@k", kodePetugas);
                    Param(c, "@tg", Convert.ToString(r["Tanggal"]));
                    Param(c, "@ci", Convert.ToString(r["CheckIn"]));
                    Param(c, "@co", Convert.ToString(r["CheckOut"]));
                    Param(c, "@tot", Convert.ToInt32(r["Total"]));
                    c.ExecuteNonQuery();
                }
            }

            using (SQLiteCommand c = Cmd(conn, "ALTER TABLE Transaksi RENAME TO Transaksi_lama"))
            {
                c.ExecuteNonQuery();
            }
        }

        private static void SeedMaster(SQLiteConnection conn)
        {
            if (SkalarInt(conn, "SELECT COUNT(*) FROM tb_petugas") == 0)
            {
                using (SQLiteCommand c = Cmd(conn, "INSERT INTO tb_petugas (kode_petugas,nama_petugas,shift,status) VALUES " +
                    "('P001','Budi Santoso','Pagi (07:00-15:00)','Aktif')," +
                    "('P002','Siti Aminah','Siang (15:00-23:00)','Aktif')," +
                    "('P003','Agus Setiawan','Malam (23:00-07:00)','Non-Aktif')"))
                {
                    c.ExecuteNonQuery();
                }
            }

            if (SkalarInt(conn, "SELECT COUNT(*) FROM tb_jenis_kendaraan") == 0)
            {
                using (SQLiteCommand c = Cmd(conn, "INSERT INTO tb_jenis_kendaraan (kode_jenis,nama_jenis,tarif_per_jam,kapasitas_slot,keterangan) VALUES " +
                    "('MTR','Motor',2000,50,'Sepeda motor roda dua')," +
                    "('MBL','Mobil',5000,30,'Mobil penumpang')"))
                {
                    c.ExecuteNonQuery();
                }
            }

            if (SkalarInt(conn, "SELECT COUNT(*) FROM tb_kendaraan") == 0)
            {
                using (SQLiteCommand c = Cmd(conn, "INSERT INTO tb_kendaraan (plat_nomor,kode_jenis,merk_tipe,warna,status_member) VALUES " +
                    "('B 1234 B','MBL','Honda Brio','Merah','Reguler')," +
                    "('AB 5678 CD','MBL','Toyota Avanza','Silver','Member')," +
                    "('B 9876 XYZ','MTR','Honda Vario','Hitam','Reguler')"))
                {
                    c.ExecuteNonQuery();
                }
            }
        }

        private static void SeedTransaksi(SQLiteConnection conn)
        {
            if (SkalarInt(conn, "SELECT COUNT(*) FROM tb_transaksi_parkir") > 0) return;
            using (SQLiteCommand c = Cmd(conn, "INSERT INTO tb_transaksi_parkir (no_tiket,plat_nomor,kode_petugas,tanggal,check_in,check_out,total_biaya,status_parkir) VALUES " +
                "('TKT261125080000','B 1234 B','P001','25/11/2026','08:00','12:30',25000,'Selesai')," +
                "('TKT261126071500','B 9876 XYZ','P002','26/11/2026','07:15',NULL,0,'Parkir')"))
            {
                c.ExecuteNonQuery();
            }
        }

        // ============================================================
        // MASTER PETUGAS
        // ============================================================
        public static DataTable PetugasTable(string kataKunci)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn,
                "SELECT kode_petugas AS 'Kode Petugas', nama_petugas AS 'Nama Petugas', shift AS 'Shift Kerja', status AS 'Status', kode_petugas AS kunci " +
                "FROM tb_petugas WHERE kode_petugas LIKE @kw OR nama_petugas LIKE @kw ORDER BY kode_petugas"))
            using (SQLiteDataAdapter da = new SQLiteDataAdapter(c))
            {
                Param(c, "@kw", "%" + (kataKunci == null ? "" : kataKunci) + "%");
                da.Fill(dt);
            }
            return Nomori(dt);
        }

        public static Petugas GetPetugas(string kode)
        {
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, "SELECT kode_petugas,nama_petugas,shift,status FROM tb_petugas WHERE kode_petugas=@k"))
            {
                Param(c, "@k", kode);
                using (SQLiteDataReader r = c.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    Petugas p = new Petugas();
                    p.Kode = Convert.ToString(r["kode_petugas"]);
                    p.Nama = Convert.ToString(r["nama_petugas"]);
                    p.Shift = Convert.ToString(r["shift"]);
                    p.Status = Convert.ToString(r["status"]);
                    return p;
                }
            }
        }

        public static void SimpanPetugas(Petugas p, bool ubah)
        {
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, ubah
                ? "UPDATE tb_petugas SET nama_petugas=@n, shift=@s, status=@st WHERE kode_petugas=@k"
                : "INSERT INTO tb_petugas (kode_petugas,nama_petugas,shift,status) VALUES (@k,@n,@s,@st)"))
            {
                Param(c, "@k", p.Kode);
                Param(c, "@n", p.Nama);
                Param(c, "@s", p.Shift);
                Param(c, "@st", p.Status);
                c.ExecuteNonQuery();
            }
        }

        public static void HapusPetugas(string kode)
        {
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, "DELETE FROM tb_petugas WHERE kode_petugas=@k"))
            {
                Param(c, "@k", kode);
                c.ExecuteNonQuery();
            }
        }

        public static List<Petugas> DaftarPetugas()
        {
            List<Petugas> list = new List<Petugas>();
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, "SELECT kode_petugas,nama_petugas,shift,status FROM tb_petugas ORDER BY nama_petugas"))
            using (SQLiteDataReader r = c.ExecuteReader())
            {
                while (r.Read())
                {
                    Petugas p = new Petugas();
                    p.Kode = Convert.ToString(r["kode_petugas"]);
                    p.Nama = Convert.ToString(r["nama_petugas"]);
                    p.Shift = Convert.ToString(r["shift"]);
                    p.Status = Convert.ToString(r["status"]);
                    list.Add(p);
                }
            }
            return list;
        }

        // ============================================================
        // MASTER JENIS KENDARAAN
        // ============================================================
        public static DataTable JenisTable(string kataKunci)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn,
                "SELECT kode_jenis AS 'Kode Jenis', nama_jenis AS 'Jenis Kendaraan', tarif_per_jam AS 'Tarif/Jam', " +
                "kapasitas_slot AS 'Kapasitas Slot', IFNULL(keterangan,'') AS 'Keterangan', kode_jenis AS kunci " +
                "FROM tb_jenis_kendaraan WHERE kode_jenis LIKE @kw OR nama_jenis LIKE @kw ORDER BY kode_jenis"))
            using (SQLiteDataAdapter da = new SQLiteDataAdapter(c))
            {
                Param(c, "@kw", "%" + (kataKunci == null ? "" : kataKunci) + "%");
                da.Fill(dt);
            }
            return Nomori(dt);
        }

        public static JenisKendaraan GetJenis(string kode)
        {
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, "SELECT kode_jenis,nama_jenis,tarif_per_jam,kapasitas_slot,IFNULL(keterangan,'') AS keterangan FROM tb_jenis_kendaraan WHERE kode_jenis=@k"))
            {
                Param(c, "@k", kode);
                using (SQLiteDataReader r = c.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    JenisKendaraan j = new JenisKendaraan();
                    j.Kode = Convert.ToString(r["kode_jenis"]);
                    j.Nama = Convert.ToString(r["nama_jenis"]);
                    j.TarifPerJam = Convert.ToInt32(r["tarif_per_jam"]);
                    j.KapasitasSlot = Convert.ToInt32(r["kapasitas_slot"]);
                    j.Keterangan = Convert.ToString(r["keterangan"]);
                    return j;
                }
            }
        }

        public static void SimpanJenis(JenisKendaraan j, bool ubah)
        {
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, ubah
                ? "UPDATE tb_jenis_kendaraan SET nama_jenis=@n, tarif_per_jam=@t, kapasitas_slot=@k, keterangan=@ket WHERE kode_jenis=@kd"
                : "INSERT INTO tb_jenis_kendaraan (kode_jenis,nama_jenis,tarif_per_jam,kapasitas_slot,keterangan) VALUES (@kd,@n,@t,@k,@ket)"))
            {
                Param(c, "@kd", j.Kode);
                Param(c, "@n", j.Nama);
                Param(c, "@t", j.TarifPerJam);
                Param(c, "@k", j.KapasitasSlot);
                Param(c, "@ket", j.Keterangan);
                c.ExecuteNonQuery();
            }
        }

        public static void HapusJenis(string kode)
        {
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, "DELETE FROM tb_jenis_kendaraan WHERE kode_jenis=@k"))
            {
                Param(c, "@k", kode);
                c.ExecuteNonQuery();
            }
        }

        public static List<JenisKendaraan> DaftarJenis()
        {
            List<JenisKendaraan> list = new List<JenisKendaraan>();
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, "SELECT kode_jenis,nama_jenis,tarif_per_jam,kapasitas_slot,IFNULL(keterangan,'') AS keterangan FROM tb_jenis_kendaraan ORDER BY kode_jenis"))
            using (SQLiteDataReader r = c.ExecuteReader())
            {
                while (r.Read())
                {
                    JenisKendaraan j = new JenisKendaraan();
                    j.Kode = Convert.ToString(r["kode_jenis"]);
                    j.Nama = Convert.ToString(r["nama_jenis"]);
                    j.TarifPerJam = Convert.ToInt32(r["tarif_per_jam"]);
                    j.KapasitasSlot = Convert.ToInt32(r["kapasitas_slot"]);
                    j.Keterangan = Convert.ToString(r["keterangan"]);
                    list.Add(j);
                }
            }
            return list;
        }

        // ============================================================
        // MASTER KENDARAAN
        // ============================================================
        public static DataTable KendaraanTable(string kataKunci)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn,
                "SELECT k.plat_nomor AS kunci, k.plat_nomor AS 'Plat Nomor', k.kode_jenis AS 'Kode Jenis', " +
                "j.nama_jenis AS 'Jenis', k.merk_tipe AS 'Merk/Tipe', k.warna AS 'Warna', k.status_member AS 'Status Member' " +
                "FROM tb_kendaraan k JOIN tb_jenis_kendaraan j ON j.kode_jenis = k.kode_jenis " +
                "WHERE k.plat_nomor LIKE @kw OR k.merk_tipe LIKE @kw ORDER BY k.plat_nomor"))
            using (SQLiteDataAdapter da = new SQLiteDataAdapter(c))
            {
                Param(c, "@kw", "%" + (kataKunci == null ? "" : kataKunci) + "%");
                da.Fill(dt);
            }
            return Nomori(dt);
        }

        public static Kendaraan GetKendaraan(string plat)
        {
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn,
                "SELECT k.plat_nomor,k.kode_jenis,j.nama_jenis,k.merk_tipe,k.warna,k.status_member " +
                "FROM tb_kendaraan k JOIN tb_jenis_kendaraan j ON j.kode_jenis=k.kode_jenis WHERE k.plat_nomor=@p"))
            {
                Param(c, "@p", plat);
                using (SQLiteDataReader r = c.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    Kendaraan k = new Kendaraan();
                    k.Plat = Convert.ToString(r["plat_nomor"]);
                    k.KodeJenis = Convert.ToString(r["kode_jenis"]);
                    k.NamaJenis = Convert.ToString(r["nama_jenis"]);
                    k.Merk = Convert.ToString(r["merk_tipe"]);
                    k.Warna = Convert.ToString(r["warna"]);
                    k.StatusMember = Convert.ToString(r["status_member"]);
                    return k;
                }
            }
        }

        public static void SimpanKendaraan(Kendaraan k, bool ubah)
        {
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, ubah
                ? "UPDATE tb_kendaraan SET kode_jenis=@j, merk_tipe=@m, warna=@w, status_member=@s WHERE plat_nomor=@p"
                : "INSERT INTO tb_kendaraan (plat_nomor,kode_jenis,merk_tipe,warna,status_member) VALUES (@p,@j,@m,@w,@s)"))
            {
                Param(c, "@p", k.Plat);
                Param(c, "@j", k.KodeJenis);
                Param(c, "@m", k.Merk);
                Param(c, "@w", k.Warna);
                Param(c, "@s", k.StatusMember);
                c.ExecuteNonQuery();
            }
        }

        public static void HapusKendaraan(string plat)
        {
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, "DELETE FROM tb_kendaraan WHERE plat_nomor=@p"))
            {
                Param(c, "@p", plat);
                c.ExecuteNonQuery();
            }
        }

        public static List<Kendaraan> DaftarKendaraan()
        {
            List<Kendaraan> list = new List<Kendaraan>();
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn,
                "SELECT k.plat_nomor,k.kode_jenis,j.nama_jenis,k.merk_tipe,k.warna,k.status_member " +
                "FROM tb_kendaraan k JOIN tb_jenis_kendaraan j ON j.kode_jenis=k.kode_jenis ORDER BY k.plat_nomor"))
            using (SQLiteDataReader r = c.ExecuteReader())
            {
                while (r.Read())
                {
                    Kendaraan k = new Kendaraan();
                    k.Plat = Convert.ToString(r["plat_nomor"]);
                    k.KodeJenis = Convert.ToString(r["kode_jenis"]);
                    k.NamaJenis = Convert.ToString(r["nama_jenis"]);
                    k.Merk = Convert.ToString(r["merk_tipe"]);
                    k.Warna = Convert.ToString(r["warna"]);
                    k.StatusMember = Convert.ToString(r["status_member"]);
                    list.Add(k);
                }
            }
            return list;
        }

        // ============================================================
        // TRANSAKSI PARKIR
        // ============================================================
        private const string SqlTransaksi =
            "SELECT t.no_tiket AS kunci, p.nama_petugas AS 'Petugas', t.no_tiket AS 'No Tiket', " +
            "t.plat_nomor AS 'Plat Nomor', t.tanggal AS 'Tanggal', t.check_in AS 'In', " +
            "IFNULL(t.check_out,'') AS 'Out', j.nama_jenis AS 'Jenis', t.total_biaya AS 'Total' " +
            "FROM tb_transaksi_parkir t " +
            "JOIN tb_petugas p ON p.kode_petugas = t.kode_petugas " +
            "JOIN tb_kendaraan k ON k.plat_nomor = t.plat_nomor " +
            "JOIN tb_jenis_kendaraan j ON j.kode_jenis = k.kode_jenis ";

        public static DataTable TransaksiTable(string kataKunci)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, SqlTransaksi +
                "WHERE t.no_tiket LIKE @kw OR t.plat_nomor LIKE @kw OR p.nama_petugas LIKE @kw " +
                "ORDER BY t.tanggal DESC, t.no_tiket DESC"))
            using (SQLiteDataAdapter da = new SQLiteDataAdapter(c))
            {
                Param(c, "@kw", "%" + (kataKunci == null ? "" : kataKunci) + "%");
                da.Fill(dt);
            }
            return Nomori(dt);
        }

        public static TransaksiParkir GetTransaksi(string noTiket)
        {
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn,
                "SELECT t.no_tiket,t.plat_nomor,p.nama_petugas,t.kode_petugas,j.nama_jenis,j.tarif_per_jam," +
                "t.tanggal,t.check_in,IFNULL(t.check_out,'') AS check_out,t.total_biaya,t.status_parkir " +
                "FROM tb_transaksi_parkir t " +
                "JOIN tb_petugas p ON p.kode_petugas=t.kode_petugas " +
                "JOIN tb_kendaraan k ON k.plat_nomor=t.plat_nomor " +
                "JOIN tb_jenis_kendaraan j ON j.kode_jenis=k.kode_jenis WHERE t.no_tiket=@t"))
            {
                Param(c, "@t", noTiket);
                using (SQLiteDataReader r = c.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    TransaksiParkir t = new TransaksiParkir();
                    t.NoTiket = Convert.ToString(r["no_tiket"]);
                    t.Plat = Convert.ToString(r["plat_nomor"]);
                    t.NamaPetugas = Convert.ToString(r["nama_petugas"]);
                    t.KodePetugas = Convert.ToString(r["kode_petugas"]);
                    t.NamaJenis = Convert.ToString(r["nama_jenis"]);
                    t.TarifPerJam = Convert.ToInt32(r["tarif_per_jam"]);
                    t.Tanggal = Convert.ToString(r["tanggal"]);
                    t.CheckIn = Convert.ToString(r["check_in"]);
                    t.CheckOut = Convert.ToString(r["check_out"]);
                    t.Total = Convert.ToInt32(r["total_biaya"]);
                    t.Status = Convert.ToString(r["status_parkir"]);
                    return t;
                }
            }
        }

        public static void SimpanTransaksi(TransaksiParkir t, bool ubah)
        {
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, ubah
                ? "UPDATE tb_transaksi_parkir SET plat_nomor=@p, kode_petugas=@k, tanggal=@tg, check_in=@ci, check_out=@co, total_biaya=@tot, status_parkir=@st WHERE no_tiket=@t"
                : "INSERT INTO tb_transaksi_parkir (no_tiket,plat_nomor,kode_petugas,tanggal,check_in,check_out,total_biaya,status_parkir) VALUES (@t,@p,@k,@tg,@ci,@co,@tot,@st)"))
            {
                Param(c, "@t", t.NoTiket);
                Param(c, "@p", t.Plat);
                Param(c, "@k", t.KodePetugas);
                Param(c, "@tg", t.Tanggal);
                Param(c, "@ci", t.CheckIn);
                Param(c, "@co", string.IsNullOrEmpty(t.CheckOut) ? null : t.CheckOut);
                Param(c, "@tot", t.Total);
                Param(c, "@st", t.Status);
                c.ExecuteNonQuery();
            }
        }

        public static void HapusTransaksi(string noTiket)
        {
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn, "DELETE FROM tb_transaksi_parkir WHERE no_tiket=@t"))
            {
                Param(c, "@t", noTiket);
                c.ExecuteNonQuery();
            }
        }

        public static List<TransaksiParkir> DaftarTransaksi()
        {
            List<TransaksiParkir> list = new List<TransaksiParkir>();
            using (SQLiteConnection conn = Buka())
            using (SQLiteCommand c = Cmd(conn,
                "SELECT t.no_tiket,t.plat_nomor,p.nama_petugas,j.nama_jenis,t.tanggal,t.check_in," +
                "IFNULL(t.check_out,'') AS check_out,t.total_biaya,t.status_parkir " +
                "FROM tb_transaksi_parkir t " +
                "JOIN tb_petugas p ON p.kode_petugas=t.kode_petugas " +
                "JOIN tb_kendaraan k ON k.plat_nomor=t.plat_nomor " +
                "JOIN tb_jenis_kendaraan j ON j.kode_jenis=k.kode_jenis " +
                "ORDER BY t.tanggal, t.no_tiket"))
            using (SQLiteDataReader r = c.ExecuteReader())
            {
                while (r.Read())
                {
                    TransaksiParkir t = new TransaksiParkir();
                    t.NoTiket = Convert.ToString(r["no_tiket"]);
                    t.Plat = Convert.ToString(r["plat_nomor"]);
                    t.NamaPetugas = Convert.ToString(r["nama_petugas"]);
                    t.NamaJenis = Convert.ToString(r["nama_jenis"]);
                    t.Tanggal = Convert.ToString(r["tanggal"]);
                    t.CheckIn = Convert.ToString(r["check_in"]);
                    t.CheckOut = Convert.ToString(r["check_out"]);
                    t.Total = Convert.ToInt32(r["total_biaya"]);
                    t.Status = Convert.ToString(r["status_parkir"]);
                    list.Add(t);
                }
            }
            return list;
        }

        public static int[] Statistik()
        {
            using (SQLiteConnection conn = Buka())
            {
                int[] s = new int[4];
                s[0] = SkalarInt(conn, "SELECT COUNT(*) FROM tb_petugas");
                s[1] = SkalarInt(conn, "SELECT COUNT(*) FROM tb_jenis_kendaraan");
                s[2] = SkalarInt(conn, "SELECT COUNT(*) FROM tb_kendaraan");
                s[3] = SkalarInt(conn, "SELECT COUNT(*) FROM tb_transaksi_parkir");
                return s;
            }
        }

        private static DataTable Nomori(DataTable dt)
        {
            DataColumn no = new DataColumn("No", typeof(int));
            dt.Columns.Add(no);
            no.SetOrdinal(0);
            for (int i = 0; i < dt.Rows.Count; i++) dt.Rows[i]["No"] = i + 1;
            return dt;
        }
    }
}
