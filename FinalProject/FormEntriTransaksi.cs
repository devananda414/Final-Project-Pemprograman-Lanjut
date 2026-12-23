using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace FinalProject
{
    internal class FormEntriTransaksi : EntriFormBase
    {
        private readonly TextBox txtNoTiket;
        private readonly ComboBox cbPlat;
        private readonly ComboBox cbPetugas;
        private readonly DateTimePicker dtpTanggal;
        private readonly TextBox txtCheckIn;
        private readonly TextBox txtCheckOut;
        private readonly TextBox txtTotal;
        private readonly Label lblStatus;
        private readonly TransaksiParkir lama;
        private readonly TransaksiController ctrl = new TransaksiController();
        private readonly KendaraanController kendaraanCtrl = new KendaraanController();
        private readonly PetugasController petugasCtrl = new PetugasController();

        public FormEntriTransaksi(TransaksiParkir data)
            : base(data == null ? "Tambah Transaksi (Check-In)" : "Ubah Transaksi (Check-Out)", 500, data != null)
        {
            lama = data;

            Label lblJudul = UI.Judul(ModeUbah ? "Ubah Transaksi (Check-Out)" : "Tambah Transaksi (Check-In)", 24, 14);
            Label lblInfo = UI.Sub(ModeUbah
                ? "Isi jam check-out, total biaya dihitung otomatis"
                : "Nomor tiket dan jam check-in terisi otomatis", 24, 44);

            txtNoTiket = UI.Kotak(0, 0, 254);
            cbPlat = UI.Pilihan(0, 0, 254, false);
            cbPetugas = UI.Pilihan(0, 0, 254, false);

            dtpTanggal = new DateTimePicker();
            dtpTanggal.Format = DateTimePickerFormat.Custom;
            dtpTanggal.CustomFormat = "dd/MM/yyyy";
            dtpTanggal.Font = UI.Huruf(9.5f, false);

            txtCheckIn = UI.Kotak(0, 0, 254);
            txtCheckOut = UI.Kotak(0, 0, 254);
            txtTotal = UI.Kotak(0, 0, 254);
            txtTotal.ReadOnly = true;
            txtTotal.BackColor = UI.Latar;
            txtTotal.TextAlign = HorizontalAlignment.Right;

            lblStatus = UI.Teks("Status: Parkir", 170, 348);

            DataTable kendaraan = kendaraanCtrl.Daftar("");
            cbPlat.DisplayMember = "Plat Nomor";
            cbPlat.ValueMember = "Plat Nomor";
            cbPlat.DataSource = kendaraan;

            DataTable petugas = petugasCtrl.Daftar("");
            cbPetugas.DisplayMember = "Nama Petugas";
            cbPetugas.ValueMember = "Kode Petugas";
            cbPetugas.DataSource = petugas;

            Baris("No Tiket", txtNoTiket, 76);
            Baris("Plat Nomor", cbPlat, 114);
            Baris("Petugas", cbPetugas, 152);
            Baris("Tanggal", dtpTanggal, 190);
            Baris("Check In", txtCheckIn, 228);
            Baris("Check Out", txtCheckOut, 266);
            Baris("Total Biaya", txtTotal, 304);

            this.Controls.Add(lblJudul);
            this.Controls.Add(lblInfo);
            this.Controls.Add(lblStatus);

            if (ModeUbah)
            {
                txtNoTiket.Text = data.NoTiket;
                txtNoTiket.ReadOnly = true;
                txtNoTiket.BackColor = UI.Latar;
                cbPlat.Enabled = false;
                cbPetugas.Enabled = false;
                DateTime tgl;
                if (DateTime.TryParseExact(data.Tanggal, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tgl))
                    dtpTanggal.Value = tgl;
                dtpTanggal.Enabled = false;
                txtCheckIn.Text = data.CheckIn;
                txtCheckIn.ReadOnly = true;
                txtCheckIn.BackColor = UI.Latar;
                txtCheckOut.Text = string.IsNullOrEmpty(data.CheckOut) ? DateTime.Now.ToString("HH:mm") : data.CheckOut;
                lblStatus.Text = "Status: " + data.Status;
            }
            else
            {
                txtNoTiket.Text = ctrl.BuatNoTiket();
                txtNoTiket.ReadOnly = true;
                txtNoTiket.BackColor = UI.Latar;
                txtCheckIn.Text = DateTime.Now.ToString("HH:mm");
                dtpTanggal.Value = DateTime.Now;
                txtTotal.Text = "0";
            }

            // Fitur merge (1A): tambah kendaraan langsung dari form transaksi,
            // lalu kendaraan baru otomatis terpilih di dropdown plat.
            if (!ModeUbah)
            {
                Button btnKendaraan = UI.Tombol("Kendaraan Baru", GayaTombol.Garis, 24, 448, 180);
                btnKendaraan.Click += delegate
                {
                    using (FormEntriKendaraan f = new FormEntriKendaraan(null))
                    {
                        if (f.ShowDialog(this) == DialogResult.OK)
                        {
                            MuatKendaraan();
                            if (!string.IsNullOrEmpty(f.PlatTersimpan)) cbPlat.SelectedValue = f.PlatTersimpan;
                            HitungTotal();
                        }
                    }
                };
                this.Controls.Add(btnKendaraan);
            }

            txtCheckOut.TextChanged += delegate { HitungTotal(); };
            cbPlat.SelectedIndexChanged += delegate { HitungTotal(); };
            HitungTotal();
        }

        // ComboBox terikat DataSource baru punya nilai setelah handle dibuat
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (ModeUbah)
            {
                cbPlat.SelectedValue = lama.Plat;
                cbPetugas.SelectedValue = lama.KodePetugas;
            }
            else
            {
                if (cbPlat.SelectedIndex < 0) cbPlat.SelectedIndex = 0;
                if (cbPetugas.SelectedIndex < 0) cbPetugas.SelectedIndex = 0;
            }
            HitungTotal();
        }

        private void MuatKendaraan()
        {
            cbPlat.DataSource = kendaraanCtrl.Daftar("");
        }

        private void HitungTotal()
        {
            if (cbPlat.SelectedValue == null) { txtTotal.Text = "0"; return; }

            string keluarTeks = txtCheckOut.Text.Trim();
            if (keluarTeks.Length == 0) { txtTotal.Text = "0"; return; }

            int total = ctrl.HitungBiaya(Convert.ToString(cbPlat.SelectedValue), txtCheckIn.Text.Trim(), keluarTeks);
            txtTotal.Text = total < 0 ? "" : total.ToString("N0");
        }

        protected override void SimpanData()
        {
            if (cbPlat.SelectedValue == null) { UI.Peringatan("Plat nomor wajib dipilih."); cbPlat.Focus(); return; }
            if (cbPetugas.SelectedValue == null) { UI.Peringatan("Petugas wajib dipilih."); cbPetugas.Focus(); return; }

            DateTime jamCek;
            if (!DateTime.TryParseExact(txtCheckIn.Text.Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out jamCek))
            {
                UI.Peringatan("Format jam check-in harus HH:mm (contoh 08:00).");
                txtCheckIn.Focus();
                return;
            }

            TransaksiParkir t = new TransaksiParkir();
            t.NoTiket = txtNoTiket.Text.Trim();
            t.Plat = Convert.ToString(cbPlat.SelectedValue);
            t.KodePetugas = Convert.ToString(cbPetugas.SelectedValue);
            t.Tanggal = dtpTanggal.Value.ToString("dd/MM/yyyy");
            t.CheckIn = txtCheckIn.Text.Trim();

            // Mode ubah selalu check-out. Mode tambah: bila jam check-out turut diisi,
            // simpan langsung sebagai transaksi selesai (bukan dibuang jadi Parkir).
            if (ModeUbah || txtCheckOut.Text.Trim().Length > 0)
            {
                if (txtCheckOut.Text.Trim().Length == 0)
                {
                    UI.Peringatan("Jam check-out wajib diisi untuk menyelesaikan transaksi.");
                    txtCheckOut.Focus();
                    return;
                }
                DateTime cek;
                if (!DateTime.TryParseExact(txtCheckOut.Text.Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out cek))
                {
                    UI.Peringatan("Format jam check-out harus HH:mm (contoh 17:30).");
                    txtCheckOut.Focus();
                    return;
                }
                if (txtTotal.Text.Trim().Length == 0)
                {
                    UI.Peringatan("Total biaya belum dapat dihitung. Periksa jam check-in dan check-out.");
                    return;
                }
                t.CheckOut = txtCheckOut.Text.Trim();
                t.Total = int.Parse(txtTotal.Text.Replace(".", "").Replace(",", ""));
                t.Status = "Selesai";
            }
            else
            {
                t.CheckOut = null;
                t.Total = 0;
                t.Status = "Parkir";
            }

            try
            {
                ctrl.Simpan(t, ModeUbah);
                Selesai();
            }
            catch (Exception ex)
            {
                if (ex.Message.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0)
                    UI.Galat("Nomor tiket " + t.NoTiket + " sudah dipakai, ulangi beberapa detik lagi.");
                else
                    UI.Galat("Gagal menyimpan transaksi: " + ex.Message);
            }
        }
    }
}
