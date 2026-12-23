using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProject
{
    internal class FormEntriKendaraan : EntriFormBase
    {
        private readonly TextBox txtPlat;
        private readonly ComboBox cbJenis;
        private readonly TextBox txtMerk;
        private readonly TextBox txtWarna;
        private readonly ComboBox cbMember;
        private readonly string lamaKodeJenis;
        private readonly KendaraanController ctrl = new KendaraanController();
        private readonly JenisController jenisCtrl = new JenisController();
        internal string PlatTersimpan;

        public FormEntriKendaraan(Kendaraan data)
            : base(data == null ? "Tambah Data Kendaraan" : "Ubah Data Kendaraan", 380, data != null)
        {
            lamaKodeJenis = data == null ? null : data.KodeJenis;
            Label lblJudul = UI.Judul(ModeUbah ? "Ubah Data Kendaraan" : "Tambah Data Kendaraan", 24, 14);
            Label lblInfo = UI.Sub(ModeUbah ? "Plat nomor tidak dapat diubah" : "Plat nomor otomatis disimpan dalam huruf kapital", 24, 44);

            txtPlat = UI.Kotak(0, 0, 254);
            cbJenis = UI.Pilihan(0, 0, 254, false);
            txtMerk = UI.Kotak(0, 0, 254);
            txtWarna = UI.Kotak(0, 0, 254);
            cbMember = UI.Pilihan(0, 0, 254, false);
            cbMember.Items.AddRange(new object[] { "Reguler", "Member" });
            cbMember.SelectedIndex = 0;

            DataTable jenis = jenisCtrl.Daftar("");
            cbJenis.DisplayMember = "Jenis Kendaraan";
            cbJenis.ValueMember = "Kode Jenis";
            cbJenis.DataSource = jenis;

            Baris("Plat Nomor", txtPlat, 80);
            Baris("Jenis Kendaraan", cbJenis, 118);
            Baris("Merk / Tipe", txtMerk, 156);
            Baris("Warna", txtWarna, 194);
            Baris("Status Member", cbMember, 232);

            this.Controls.Add(lblJudul);
            this.Controls.Add(lblInfo);

            if (ModeUbah)
            {
                txtPlat.Text = data.Plat;
                txtPlat.ReadOnly = true;
                txtPlat.BackColor = UI.Latar;
                txtMerk.Text = data.Merk;
                txtWarna.Text = data.Warna;
                cbMember.Text = data.StatusMember;
            }
        }

        // ComboBox terikat DataSource baru punya nilai setelah handle dibuat
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (ModeUbah) cbJenis.SelectedValue = lamaKodeJenis;
            else if (cbJenis.SelectedIndex < 0) cbJenis.SelectedIndex = 0;
        }

        protected override void SimpanData()
        {
            string plat = txtPlat.Text.Trim().ToUpper();
            if (plat.Length == 0) { UI.Peringatan("Plat nomor wajib diisi."); txtPlat.Focus(); return; }
            if (cbJenis.SelectedValue == null) { UI.Peringatan("Jenis kendaraan wajib dipilih."); cbJenis.Focus(); return; }
            if (txtMerk.Text.Trim().Length == 0) { UI.Peringatan("Merk / tipe wajib diisi."); txtMerk.Focus(); return; }
            if (txtWarna.Text.Trim().Length == 0) { UI.Peringatan("Warna wajib diisi."); txtWarna.Focus(); return; }

            Kendaraan k = new Kendaraan();
            k.Plat = plat;
            k.KodeJenis = Convert.ToString(cbJenis.SelectedValue);
            k.Merk = txtMerk.Text.Trim();
            k.Warna = txtWarna.Text.Trim();
            k.StatusMember = cbMember.Text.Trim();

            try
            {
                ctrl.Simpan(k, ModeUbah);
                PlatTersimpan = k.Plat;
                Selesai();
            }
            catch (Exception ex)
            {
                if (ex.Message.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0)
                    UI.Galat("Plat nomor " + plat + " sudah terdaftar.");
                else
                    UI.Galat("Gagal menyimpan kendaraan: " + ex.Message);
            }
        }
    }
}
