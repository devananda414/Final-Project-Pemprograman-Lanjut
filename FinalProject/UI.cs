using System;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProject
{
    internal enum GayaTombol
    {
        Utama,  // isian hitam
        Garis,  // putih, garis pinggir
        Polos   // tanpa bingkai, teks redup
    }

    internal static class UI
    {
        public static readonly Color Latar = Color.FromArgb(245, 245, 245);
        public static readonly Color Putih = Color.White;
        public static readonly Color Tinta = Color.FromArgb(29, 29, 31);
        public static readonly Color TeksRedup = Color.FromArgb(107, 107, 107);
        public static readonly Color Garis = Color.FromArgb(217, 217, 217);
        public static readonly Color HeaderGrid = Color.FromArgb(239, 239, 239);
        public static readonly Color Seleksi = Color.FromArgb(230, 230, 230);

        public static Font Huruf(float ukuran, bool tebal)
        {
            return new Font("Segoe UI", ukuran, tebal ? FontStyle.Bold : FontStyle.Regular);
        }

        public static void AturForm(Form f, string judul, int lebar, int tinggi, bool dialog)
        {
            f.Text = judul;
            f.ClientSize = new Size(lebar, tinggi);
            f.BackColor = Latar;
            f.Font = Huruf(9f, false);
            f.StartPosition = FormStartPosition.CenterParent;
            f.FormBorderStyle = dialog ? FormBorderStyle.FixedDialog : FormBorderStyle.Sizable;
            f.MaximizeBox = !dialog;
            f.MinimizeBox = !dialog;
        }

        public static Label Judul(string teks, int x, int y)
        {
            Label l = new Label();
            l.Text = teks;
            l.Font = Huruf(15f, true);
            l.ForeColor = Tinta;
            l.AutoSize = true;
            l.UseMnemonic = false;
            l.Location = new Point(x, y);
            return l;
        }

        public static Label Sub(string teks, int x, int y)
        {
            Label l = new Label();
            l.Text = teks;
            l.Font = Huruf(9f, false);
            l.ForeColor = TeksRedup;
            l.AutoSize = true;
            l.UseMnemonic = false;
            l.Location = new Point(x, y);
            return l;
        }

        public static Label Teks(string teks, int x, int y)
        {
            Label l = new Label();
            l.Text = teks;
            l.Font = Huruf(9f, false);
            l.ForeColor = Tinta;
            l.AutoSize = true;
            l.UseMnemonic = false;
            l.Location = new Point(x, y);
            return l;
        }

        public static TextBox Kotak(int x, int y, int lebar)
        {
            TextBox t = new TextBox();
            t.Location = new Point(x, y);
            t.Size = new Size(lebar, 26);
            t.Font = Huruf(9.5f, false);
            t.BorderStyle = BorderStyle.FixedSingle;
            return t;
        }

        public static ComboBox Pilihan(int x, int y, int lebar, bool bisaKetik)
        {
            ComboBox c = new ComboBox();
            c.Location = new Point(x, y);
            c.Size = new Size(lebar, 26);
            c.Font = Huruf(9.5f, false);
            c.DropDownStyle = bisaKetik ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList;
            c.FlatStyle = FlatStyle.Flat;
            return c;
        }

        public static NumericUpDown Angka(int x, int y, int lebar, int maks)
        {
            NumericUpDown n = new NumericUpDown();
            n.Location = new Point(x, y);
            n.Size = new Size(lebar, 26);
            n.Font = Huruf(9.5f, false);
            n.BorderStyle = BorderStyle.FixedSingle;
            n.Maximum = maks;
            n.ThousandsSeparator = true;
            return n;
        }

        public static Button Tombol(string teks, GayaTombol gaya, int x, int y, int lebar)
        {
            Button b = new Button();
            b.Text = teks;
            b.Location = new Point(x, y);
            b.Size = new Size(lebar, 32);
            b.FlatStyle = FlatStyle.Flat;
            b.Font = Huruf(9f, gaya != GayaTombol.Polos);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
            b.UseMnemonic = false;
            switch (gaya)
            {
                case GayaTombol.Utama:
                    b.BackColor = Tinta;
                    b.ForeColor = Color.White;
                    b.FlatAppearance.BorderSize = 0;
                    break;
                case GayaTombol.Garis:
                    b.BackColor = Putih;
                    b.ForeColor = Tinta;
                    b.FlatAppearance.BorderSize = 1;
                    b.FlatAppearance.BorderColor = Tinta;
                    break;
                default:
                    b.BackColor = Latar;
                    b.ForeColor = TeksRedup;
                    b.FlatAppearance.BorderSize = 0;
                    break;
            }
            return b;
        }

        public static void AturGrid(DataGridView g)
        {
            g.BackgroundColor = Putih;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.GridColor = Garis;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.RowHeadersVisible = false;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = HeaderGrid;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            g.ColumnHeadersDefaultCellStyle.Font = Huruf(9f, true);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            g.ColumnHeadersHeight = 30;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.DefaultCellStyle.Font = Huruf(9f, false);
            g.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            g.DefaultCellStyle.SelectionBackColor = Seleksi;
            g.DefaultCellStyle.SelectionForeColor = Color.Black;
            g.RowTemplate.Height = 26;
        }

        public static void Pasang(Form f, params Control[] kontrol)
        {
            f.Controls.AddRange(kontrol);
        }

        public static void Info(string pesan)
        {
            MessageBox.Show(pesan, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Peringatan(string pesan)
        {
            MessageBox.Show(pesan, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Galat(string pesan)
        {
            MessageBox.Show(pesan, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Konfirmasi(string pesan)
        {
            return MessageBox.Show(pesan, "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static string PesanFk(Exception ex)
        {
            string pesan = ex.Message;
            if (pesan.IndexOf("FOREIGN KEY", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Data tidak bisa dihapus karena masih dipakai pada tabel transaksi.";
            return "Operasi database gagal: " + pesan;
        }
    }
}
