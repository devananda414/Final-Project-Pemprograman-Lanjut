using System;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProject
{
    internal abstract class EntriFormBase : Form
    {
        protected Button btnSimpan, btnBatal;
        protected readonly bool ModeUbah;

        protected EntriFormBase(string judul, int tinggi, bool modeUbah)
        {
            ModeUbah = modeUbah;
            UI.AturForm(this, judul, 460, tinggi, true);

            btnBatal = UI.Tombol("Batal", GayaTombol.Garis, 224, tinggi - 52, 100);
            btnSimpan = UI.Tombol("Simpan", GayaTombol.Utama, 336, tinggi - 52, 100);
            btnBatal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSimpan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            btnBatal.Click += delegate { this.DialogResult = DialogResult.Cancel; Close(); };
            btnSimpan.Click += delegate { SimpanData(); };

            this.Controls.Add(btnBatal);
            this.Controls.Add(btnSimpan);
            this.AcceptButton = btnSimpan;
            this.CancelButton = btnBatal;
        }

        protected abstract void SimpanData();

        protected void Baris(string teks, Control kontrol, int y)
        {
            Label l = UI.Teks(teks, 24, y + 4);
            kontrol.Location = new Point(170, y);
            kontrol.Size = new Size(254, kontrol.Height);
            this.Controls.Add(l);
            this.Controls.Add(kontrol);
        }

        protected void Selesai()
        {
            this.DialogResult = DialogResult.OK;
            Close();
        }
    }
}
