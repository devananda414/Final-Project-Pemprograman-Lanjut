using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProject
{
    internal abstract class ListFormBase : Form
    {
        protected TextBox txtCari;
        protected DataGridView grid;
        private Button btnTambah, btnUbah, btnHapus, btnKeluar;
        private Label lblJumlah;
        private readonly string contohCari;

        protected ListFormBase(string judul, string subJudul, string contohCari, bool adaCetak)
        {
            this.contohCari = contohCari;
            UI.AturForm(this, judul, 840, 540, false);

            Label lblJudul = UI.Judul(judul, 24, 16);
            Label lblSub = UI.Sub(subJudul, 24, 48);
            Label lblCari = UI.Teks("Cari:", 24, 84);
            txtCari = UI.Kotak(68, 80, 280);
            txtCari.ForeColor = UI.TeksRedup;
            txtCari.Text = contohCari;

            Label lblPetunjuk = UI.Sub("Tekan Enter untuk mencari", 360, 84);
            lblJumlah = UI.Sub("", 24, 116);

            grid = new DataGridView();
            grid.Location = new Point(24, 140);
            grid.Size = new Size(792, 300);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            UI.AturGrid(grid);

            btnTambah = UI.Tombol("Tambah", GayaTombol.Utama, 24, 456, 100);
            btnUbah = UI.Tombol("Ubah", GayaTombol.Garis, 136, 456, 100);
            btnHapus = UI.Tombol("Hapus", GayaTombol.Garis, 248, 456, 100);
            btnKeluar = UI.Tombol("Keluar", GayaTombol.Garis, 716, 456, 100);
            btnKeluar.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            this.Controls.AddRange(new Control[] { lblJudul, lblSub, lblCari, txtCari, lblPetunjuk, lblJumlah, grid, btnTambah, btnUbah, btnHapus, btnKeluar });

            if (adaCetak)
            {
                Button btnCetak = UI.Tombol("Cetak", GayaTombol.Garis, 360, 456, 100);
                btnCetak.Click += delegate { try { Cetak(); } catch (Exception ex) { UI.Galat(ex.Message); } };
                this.Controls.Add(btnCetak);
            }

            btnTambah.Click += delegate { BukaEntri(null); };
            btnUbah.Click += delegate
            {
                string kunci = KunciTerpilih();
                if (kunci == null) { UI.Peringatan("Pilih baris data yang akan diubah."); return; }
                BukaEntri(kunci);
            };
            btnHapus.Click += delegate
            {
                string kunci = KunciTerpilih();
                if (kunci == null) { UI.Peringatan("Pilih baris data yang akan dihapus."); return; }
                if (!UI.Konfirmasi("Hapus data terpilih?")) return;
                try { HapusData(kunci); MuatData(); }
                catch (Exception ex) { UI.Galat(UI.PesanFk(ex)); }
            };
            btnKeluar.Click += delegate { Close(); };

            txtCari.TextChanged += delegate
            {
                if (txtCari.Text == contohCari) return;
                MuatData();
            };
            // Placeholder dibersihkan saat user mengetik, bukan saat fokus: form
            // membuka dengan txtCari sudah fokus sehingga placeholder langsung hilang.
            txtCari.KeyPress += delegate
            {
                if (txtCari.Text == contohCari)
                {
                    txtCari.Text = "";
                    txtCari.ForeColor = UI.Tinta;
                }
            };
            txtCari.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { MuatData(); e.SuppressKeyPress = true; }
            };
            grid.CellDoubleClick += delegate
            {
                string kunci = KunciTerpilih();
                if (kunci != null) BukaEntri(kunci);
            };

            this.Shown += delegate { MuatData(); FokusKeGrid(); };
            this.Activated += delegate { if (Visible) MuatData(); };
        }

        protected abstract DataTable AmbilData(string kataKunci);
        protected abstract void BukaEntri(string kunci);
        protected abstract void HapusData(string kunci);
        protected virtual void Cetak() { }

        // Deselect placeholder text after form loads so grid gets visual focus,
        // and search box shows no blue highlight on startup.
        private void FokusKeGrid()
        {
            this.ActiveControl = grid;
        }

        protected string KataKunci()
        {
            string k = txtCari.Text.Trim();
            return k == contohCari ? "" : k;
        }

        protected void MuatData()
        {
            try
            {
                DataTable dt = AmbilData(KataKunci());
                grid.DataSource = dt;
                if (grid.Columns.Contains("kunci")) grid.Columns["kunci"].Visible = false;
                if (grid.Columns.Contains("No")) grid.Columns["No"].FillWeight = 30;
                if (grid.Columns.Contains("No Tiket")) grid.Columns["No Tiket"].FillWeight = 130;
                if (grid.Columns.Contains("Plat Nomor")) grid.Columns["Plat Nomor"].FillWeight = 105;
                if (grid.Columns.Contains("Tarif/Jam")) grid.Columns["Tarif/Jam"].DefaultCellStyle.Format = "#,##0";
                if (grid.Columns.Contains("Total")) grid.Columns["Total"].DefaultCellStyle.Format = "Rp #,##0";
                grid.ClearSelection();
                lblJumlah.Text = dt.Rows.Count + " data ditampilkan";
            }
            catch (Exception ex)
            {
                UI.Galat("Gagal memuat data: " + ex.Message);
            }
        }

        protected string KunciTerpilih()
        {
            if (grid.CurrentRow == null) return null;
            if (!grid.Columns.Contains("kunci")) return null;
            object v = grid.CurrentRow.Cells["kunci"].Value;
            return v == null || v == DBNull.Value ? null : Convert.ToString(v);
        }
    }
}
