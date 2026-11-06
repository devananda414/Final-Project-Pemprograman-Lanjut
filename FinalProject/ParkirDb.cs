using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace FinalProject
{
    internal class DataParkir
    {
        public string Petugas, NoTiket, Plat, Tanggal, CheckIn, CheckOut, Jenis;
        public int Total;
    }

    internal static class ParkirDb
    {
        private static string DbPath
        {
            get { return Path.Combine(Application.StartupPath, "parkir.db"); }
        }

        private static string ConnStr
        {
            get { return "Data Source=" + DbPath + ";Version=3;"; }
        }

        public static void Init()
        {
            using (SQLiteConnection conn = new SQLiteConnection(ConnStr))
            {
                conn.Open();
                using (SQLiteCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText =
                        "CREATE TABLE IF NOT EXISTS Transaksi (" +
                        "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                        "Petugas TEXT NOT NULL, " +
                        "NoTiket TEXT NOT NULL, " +
                        "Plat TEXT NOT NULL, " +
                        "Tanggal TEXT NOT NULL, " +
                        "CheckIn TEXT NOT NULL, " +
                        "CheckOut TEXT NOT NULL, " +
                        "Jenis TEXT NOT NULL, " +
                        "Total INTEGER NOT NULL)";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<DataParkir> Muat()
        {
            List<DataParkir> hasil = new List<DataParkir>();
            using (SQLiteConnection conn = new SQLiteConnection(ConnStr))
            {
                conn.Open();
                using (SQLiteCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText =
                        "SELECT Petugas, NoTiket, Plat, Tanggal, CheckIn, CheckOut, Jenis, Total " +
                        "FROM Transaksi ORDER BY Id";
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            hasil.Add(new DataParkir
                            {
                                Petugas = r.GetString(0),
                                NoTiket = r.GetString(1),
                                Plat = r.GetString(2),
                                Tanggal = r.GetString(3),
                                CheckIn = r.GetString(4),
                                CheckOut = r.GetString(5),
                                Jenis = r.GetString(6),
                                Total = r.GetInt32(7)
                            });
                        }
                    }
                }
            }
            return hasil;
        }

        public static void Simpan(DataParkir d)
        {
            using (SQLiteConnection conn = new SQLiteConnection(ConnStr))
            {
                conn.Open();
                using (SQLiteCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText =
                        "INSERT INTO Transaksi (Petugas, NoTiket, Plat, Tanggal, CheckIn, CheckOut, Jenis, Total) " +
                        "VALUES (@petugas, @tiket, @plat, @tanggal, @checkin, @checkout, @jenis, @total)";
                    cmd.Parameters.AddWithValue("@petugas", d.Petugas);
                    cmd.Parameters.AddWithValue("@tiket", d.NoTiket);
                    cmd.Parameters.AddWithValue("@plat", d.Plat);
                    cmd.Parameters.AddWithValue("@tanggal", d.Tanggal);
                    cmd.Parameters.AddWithValue("@checkin", d.CheckIn);
                    cmd.Parameters.AddWithValue("@checkout", d.CheckOut);
                    cmd.Parameters.AddWithValue("@jenis", d.Jenis);
                    cmd.Parameters.AddWithValue("@total", d.Total);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
