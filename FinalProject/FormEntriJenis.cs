using System;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProject
{
    internal class FormEntriJenis : EntriFormBase
    {
        private readonly TextBox txtKode;
        private readonly TextBox txtNama;
        private readonly NumericUpDown numTarif;
        private readonly NumericUpDown numKapasitas;
        private readonly TextBox txtKeterangan;
        private readonly JenisController ctrl = new JenisController();

        public FormEntriJenis(JenisKendaraan data)
            : base(data == null ? "Tambah Jenis Kendaraan" : "Ubah Jenis Kendaraan", 400, data != null)
        {
            Label lblJudul = UI.Judul(ModeUbah ? "Ubah Jenis Kendaraan" : "Tambah Jenis Kendaraan", 24, 14);
            Label lblInfo = UI.Sub(ModeUbah ? "Kode jenis tidak dapat diubah" : "Tarif dan kapasitas dalam satuan per jam / slot", 24, 44);

            txtKode = UI.Kotak(0, 0, 254);
            txtNama = UI.Kotak(0, 0, 254);
            numTarif = UI.Angka(0, 0, 254, 1000000);
            numTarif.Increment = 500;
            numKapasitas = UI.Angka(0, 0, 254, 1000);
            txtKeterangan = UI.Kotak(0, 0, 254);

            Baris("Kode Jenis", txtKode, 80);
            Baris("Nama Jenis", txtNama, 118);
            Baris("Tarif / Jam (Rp)", numTarif, 156);
            Baris("Kapasitas Slot", numKapasitas, 194);
            Baris("Keterangan", txtKeterangan, 232);

            this.Controls.Add(lblJudul);
            this.Controls.Add(lblInfo);

            if (ModeUbah)
            {
                txtKode.Text = data.Kode;
                txtKode.ReadOnly = true;
                txtKode.BackColor = UI.Latar;
                txtNama.Text = data.Nama;
                numTarif.Value = data.TarifPerJam;
                numKapasitas.Value = data.KapasitasSlot;
                txtKeterangan.Text = data.Keterangan;
            }
            else
            {
                numTarif.Value = 2000;
                numKapasitas.Value = 10;
            }
        }

        protected override void SimpanData()
        {
            string kode = txtKode.Text.Trim().ToUpper();
            string nama = txtNama.Text.Trim();

            if (kode.Length == 0) { UI.Peringatan("Kode jenis wajib diisi."); txtKode.Focus(); return; }
            if (nama.Length == 0) { UI.Peringatan("Nama jenis kendaraan wajib diisi."); txtNama.Focus(); return; }
            if (numTarif.Value <= 0) { UI.Peringatan("Tarif per jam harus lebih dari 0."); numTarif.Focus(); return; }
            if (numKapasitas.Value <= 0) { UI.Peringatan("Kapasitas slot harus lebih dari 0."); numKapasitas.Focus(); return; }

            JenisKendaraan j = new JenisKendaraan();
            j.Kode = kode;
            j.Nama = nama;
            j.TarifPerJam = Convert.ToInt32(numTarif.Value);
            j.KapasitasSlot = Convert.ToInt32(numKapasitas.Value);
            j.Keterangan = txtKeterangan.Text.Trim();

            try
            {
                ctrl.Simpan(j, ModeUbah);
                Selesai();
            }
            catch (Exception ex)
            {
                if (ex.Message.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0)
                    UI.Galat("Kode jenis " + kode + " sudah dipakai.");
                else
                    UI.Galat("Gagal menyimpan jenis kendaraan: " + ex.Message);
            }
        }
    }
}
