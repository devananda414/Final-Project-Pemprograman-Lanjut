using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace FinalProject
{
    internal class FormMain : Form
    {
        private readonly Label[] angka = new Label[4];
        private readonly Label lblKeteranganDb;

        public FormMain()
        {
            UI.AturForm(this, "ParkirPro Desktop - Menu Utama", 900, 560, false);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 92;
            header.BackColor = Color.FromArgb(44, 62, 80);

            Label lblJudul = new Label();
            lblJudul.Text = "ParkirPro Desktop";
            lblJudul.Font = UI.Huruf(19f, true);
            lblJudul.ForeColor = Color.White;
            lblJudul.AutoSize = true;
            lblJudul.Location = new Point(24, 20);

            Label lblSub = new Label();
            lblSub.Text = "Sistem Informasi Manajemen Parkir Terpadu - C# Windows Forms + SQLite";
            lblSub.Font = UI.Huruf(9.5f, false);
            lblSub.ForeColor = Color.FromArgb(200, 210, 220);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(26, 56);

            header.Controls.Add(lblJudul);
            header.Controls.Add(lblSub);

            Panel nav = new Panel();
            nav.Location = new Point(0, 92);
            nav.Size = new Size(288, 468);
            nav.BackColor = Color.White;

            Label lblNav = UI.Sub("MENU DATA", 24, 20);

            Button btnPetugas = UI.Tombol("1. Data Petugas", Color.FromArgb(44, 62, 80), 24, 52, 240);
            btnPetugas.Height = 44;
            Button btnJenis = UI.Tombol("2. Data Jenis & Tarif", Color.FromArgb(44, 62, 80), 24, 108, 240);
            btnJenis.Height = 44;
            Button btnKendaraan = UI.Tombol("3. Data Kendaraan", Color.FromArgb(44, 62, 80), 24, 164, 240);
            btnKendaraan.Height = 44;
            Button btnTransaksi = UI.Tombol("4. Transaksi Parkir", Color.FromArgb(44, 62, 80), 24, 220, 240);
            btnTransaksi.Height = 44;
            Button btnKeluar = UI.Tombol("Keluar Aplikasi", UI.Merah, 24, 400, 240);
            btnKeluar.Height = 44;

            nav.Controls.Add(lblNav);
            nav.Controls.Add(btnPetugas);
            nav.Controls.Add(btnJenis);
            nav.Controls.Add(btnKendaraan);
            nav.Controls.Add(btnTransaksi);
            nav.Controls.Add(btnKeluar);

            Panel isi = new Panel();
            isi.Location = new Point(288, 92);
            isi.Size = new Size(612, 468);
            isi.BackColor = UI.Latar;

            Label lblStat = UI.Judul("Statistik Data", 32, 24);
            Label lblStatSub = UI.Sub("Jumlah record tersimpan di database parkir.db", 32, 56);

            isi.Controls.Add(lblStat);
            isi.Controls.Add(lblStatSub);

            string[] judulKartu = { "Petugas", "Jenis & Tarif", "Kendaraan", "Transaksi" };
            int[] posX = { 32, 322 };
            int[] posY = { 98, 218 };

            for (int i = 0; i < 4; i++)
            {
                Panel kartu = new Panel();
                kartu.Size = new Size(258, 100);
                kartu.Location = new Point(posX[i % 2], posY[i / 2]);
                kartu.BackColor = Color.White;
                kartu.BorderStyle = BorderStyle.FixedSingle;

                Label lblAngka = new Label();
                lblAngka.Text = "0";
                lblAngka.Font = UI.Huruf(26f, true);
                lblAngka.ForeColor = Color.FromArgb(44, 62, 80);
                lblAngka.AutoSize = true;
                lblAngka.Location = new Point(20, 14);

                Label lblNama = new Label();
                lblNama.Text = judulKartu[i];
                lblNama.Font = UI.Huruf(9.5f, false);
                lblNama.ForeColor = UI.TeksRedup;
                lblNama.AutoSize = true;
                lblNama.Location = new Point(22, 66);

                kartu.Controls.Add(lblAngka);
                kartu.Controls.Add(lblNama);
                isi.Controls.Add(kartu);
                angka[i] = lblAngka;
            }

            lblKeteranganDb = UI.Sub("Database: " + Path.Combine(Application.StartupPath, "parkir.db"), 32, 340);
            isi.Controls.Add(lblKeteranganDb);

            Button btnRefresh = UI.Tombol("Muat Ulang Statistik", UI.BiruCerah, 32, 378, 180);
            btnRefresh.Click += delegate { MuatStatistik(); };
            isi.Controls.Add(btnRefresh);

            this.Controls.Add(nav);
            this.Controls.Add(isi);
            this.Controls.Add(header);

            btnPetugas.Click += delegate
            {
                using (FormListPetugas f = new FormListPetugas()) f.ShowDialog(this);
                MuatStatistik();
            };
            btnJenis.Click += delegate
            {
                using (FormListJenis f = new FormListJenis()) f.ShowDialog(this);
                MuatStatistik();
            };
            btnKendaraan.Click += delegate
            {
                using (FormListKendaraan f = new FormListKendaraan()) f.ShowDialog(this);
                MuatStatistik();
            };
            btnTransaksi.Click += delegate
            {
                using (FormListTransaksi f = new FormListTransaksi()) f.ShowDialog(this);
                MuatStatistik();
            };
            btnKeluar.Click += delegate
            {
                if (UI.Konfirmasi("Yakin ingin keluar dari aplikasi?")) Application.Exit();
            };

            this.Shown += delegate { MuatStatistik(); };
        }

        private void MuatStatistik()
        {
            try
            {
                int[] s = ParkirDb.Statistik();
                for (int i = 0; i < 4; i++) angka[i].Text = s[i].ToString("N0");
                lblKeteranganDb.Text = "Database: " + Path.Combine(Application.StartupPath, "parkir.db");
            }
            catch (Exception ex)
            {
                UI.Galat("Gagal membaca statistik: " + ex.Message);
            }
        }
    }
}
