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
        private readonly DashboardController ctrl = new DashboardController();

        public FormMain()
        {
            UI.AturForm(this, "ParkirPro Desktop - Menu Utama", 900, 560, false);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 92;
            header.BackColor = Color.White;

            Panel garisHeader = new Panel();
            garisHeader.Dock = DockStyle.Bottom;
            garisHeader.Height = 1;
            garisHeader.BackColor = UI.Garis;

            Label lblJudul = new Label();
            lblJudul.Text = "ParkirPro Desktop";
            lblJudul.Font = UI.Huruf(19f, true);
            lblJudul.ForeColor = UI.Tinta;
            lblJudul.AutoSize = true;
            lblJudul.Location = new Point(24, 20);

            Label lblSub = new Label();
            lblSub.Text = "Sistem Informasi Manajemen Parkir Terpadu - C# Windows Forms + SQLite";
            lblSub.Font = UI.Huruf(9.5f, false);
            lblSub.ForeColor = UI.TeksRedup;
            lblSub.AutoSize = true;
            lblSub.Location = new Point(26, 56);

            header.Controls.Add(lblJudul);
            header.Controls.Add(lblSub);
            header.Controls.Add(garisHeader);

            Panel nav = new Panel();
            nav.Location = new Point(0, 92);
            nav.Size = new Size(288, 468);
            nav.BackColor = Color.White;

            Panel garisNav = new Panel();
            garisNav.Location = new Point(287, 0);
            garisNav.Size = new Size(1, 468);
            garisNav.BackColor = UI.Garis;

            Label lblNav = UI.Sub("MENU DATA", 24, 20);

            Button btnPetugas = UI.Tombol("Data Petugas", GayaTombol.Garis, 24, 52, 240);
            btnPetugas.Height = 44;
            btnPetugas.TextAlign = ContentAlignment.MiddleLeft;
            btnPetugas.Padding = new Padding(12, 0, 0, 0);
            Button btnJenis = UI.Tombol("Data Jenis & Tarif", GayaTombol.Garis, 24, 108, 240);
            btnJenis.Height = 44;
            btnJenis.TextAlign = ContentAlignment.MiddleLeft;
            btnJenis.Padding = new Padding(12, 0, 0, 0);
            Button btnKendaraan = UI.Tombol("Data Kendaraan", GayaTombol.Garis, 24, 164, 240);
            btnKendaraan.Height = 44;
            btnKendaraan.TextAlign = ContentAlignment.MiddleLeft;
            btnKendaraan.Padding = new Padding(12, 0, 0, 0);
            Button btnTransaksi = UI.Tombol("Transaksi Parkir", GayaTombol.Garis, 24, 220, 240);
            btnTransaksi.Height = 44;
            btnTransaksi.TextAlign = ContentAlignment.MiddleLeft;
            btnTransaksi.Padding = new Padding(12, 0, 0, 0);
            Button btnKeluar = UI.Tombol("Keluar Aplikasi", GayaTombol.Polos, 24, 400, 240);
            btnKeluar.Height = 44;
            btnKeluar.BackColor = Color.White;
            btnKeluar.TextAlign = ContentAlignment.MiddleLeft;
            btnKeluar.Padding = new Padding(12, 0, 0, 0);

            nav.Controls.Add(lblNav);
            nav.Controls.Add(btnPetugas);
            nav.Controls.Add(btnJenis);
            nav.Controls.Add(btnKendaraan);
            nav.Controls.Add(btnTransaksi);
            nav.Controls.Add(btnKeluar);
            nav.Controls.Add(garisNav);

            Panel isi = new Panel();
            isi.Location = new Point(288, 92);
            isi.Size = new Size(612, 468);
            isi.BackColor = UI.Latar;

            Label lblStat = UI.Judul("Statistik Data", 32, 24);
            Label lblStatSub = UI.Sub("Jumlah record per tabel pada parkir.db", 32, 56);

            isi.Controls.Add(lblStat);
            isi.Controls.Add(lblStatSub);

            Panel strip = new Panel();
            strip.Location = new Point(32, 98);
            strip.Size = new Size(548, 112);
            strip.BackColor = Color.White;

            string[] judulKartu = { "Petugas", "Jenis & Tarif", "Kendaraan", "Transaksi" };

            for (int i = 0; i < 4; i++)
            {
                int kolomX = i * 137;

                Label lblAngka = new Label();
                lblAngka.Text = "0";
                lblAngka.Font = UI.Huruf(24f, true);
                lblAngka.ForeColor = UI.Tinta;
                lblAngka.AutoSize = true;
                lblAngka.Location = new Point(kolomX + 16, 22);

                Label lblNama = new Label();
                lblNama.Text = judulKartu[i];
                lblNama.Font = UI.Huruf(9.5f, false);
                lblNama.ForeColor = UI.TeksRedup;
                lblNama.AutoSize = true;
                lblNama.Location = new Point(kolomX + 17, 68);

                strip.Controls.Add(lblAngka);
                strip.Controls.Add(lblNama);
                angka[i] = lblAngka;

                if (i > 0)
                {
                    Panel pemisah = new Panel();
                    pemisah.Location = new Point(kolomX, 18);
                    pemisah.Size = new Size(1, 76);
                    pemisah.BackColor = UI.Garis;
                    strip.Controls.Add(pemisah);
                }
            }

            isi.Controls.Add(strip);

            lblKeteranganDb = UI.Sub("Database: " + Path.Combine(Application.StartupPath, "parkir.db"), 32, 240);
            isi.Controls.Add(lblKeteranganDb);

            Button btnRefresh = UI.Tombol("Muat Ulang Statistik", GayaTombol.Garis, 32, 272, 180);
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
                int[] s = ctrl.Statistik();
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
