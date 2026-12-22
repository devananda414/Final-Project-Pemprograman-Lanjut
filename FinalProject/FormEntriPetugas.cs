using System;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProject
{
    internal class FormEntriPetugas : EntriFormBase
    {
        private readonly TextBox txtKode;
        private readonly TextBox txtNama;
        private readonly ComboBox cbShift;
        private readonly ComboBox cbStatus;
        private readonly PetugasController ctrl = new PetugasController();

        public FormEntriPetugas(Petugas data)
            : base(data == null ? "Tambah Data Petugas" : "Ubah Data Petugas", 320, data != null)
        {
            Label lblJudul = UI.Judul(ModeUbah ? "Ubah Data Petugas" : "Tambah Data Petugas", 24, 14);
            Label lblInfo = UI.Sub(ModeUbah ? "Kode petugas tidak dapat diubah" : "Semua kolom wajib diisi", 24, 44);

            txtKode = UI.Kotak(0, 0, 254);
            txtNama = UI.Kotak(0, 0, 254);
            cbShift = UI.Pilihan(0, 0, 254, false);
            cbShift.Items.AddRange(new object[] { "Pagi (07:00-15:00)", "Siang (15:00-23:00)", "Malam (23:00-07:00)" });
            cbStatus = UI.Pilihan(0, 0, 254, false);
            cbStatus.Items.AddRange(new object[] { "Aktif", "Non-Aktif" });
            cbStatus.SelectedIndex = 0;

            Baris("Kode Petugas", txtKode, 80);
            Baris("Nama Petugas", txtNama, 118);
            Baris("Shift Kerja", cbShift, 156);
            Baris("Status", cbStatus, 194);

            this.Controls.Add(lblJudul);
            this.Controls.Add(lblInfo);

            if (ModeUbah)
            {
                txtKode.Text = data.Kode;
                txtKode.ReadOnly = true;
                txtKode.BackColor = UI.Latar;
                txtNama.Text = data.Nama;
                cbShift.Text = data.Shift;
                cbStatus.Text = data.Status;
            }
            else
            {
                cbShift.SelectedIndex = 0;
            }
        }

        protected override void SimpanData()
        {
            string kode = txtKode.Text.Trim().ToUpper();
            string nama = txtNama.Text.Trim();

            if (kode.Length == 0) { UI.Peringatan("Kode petugas wajib diisi."); txtKode.Focus(); return; }
            if (nama.Length == 0) { UI.Peringatan("Nama petugas wajib diisi."); txtNama.Focus(); return; }
            if (cbShift.Text.Trim().Length == 0) { UI.Peringatan("Shift kerja wajib dipilih."); cbShift.Focus(); return; }
            if (cbStatus.Text.Trim().Length == 0) { UI.Peringatan("Status wajib dipilih."); cbStatus.Focus(); return; }

            Petugas p = new Petugas();
            p.Kode = kode;
            p.Nama = nama;
            p.Shift = cbShift.Text.Trim();
            p.Status = cbStatus.Text.Trim();

            try
            {
                ctrl.Simpan(p, ModeUbah);
                Selesai();
            }
            catch (Exception ex)
            {
                if (ex.Message.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0)
                    UI.Galat("Kode petugas " + kode + " sudah dipakai.");
                else
                    UI.Galat("Gagal menyimpan petugas: " + ex.Message);
            }
        }
    }
}
