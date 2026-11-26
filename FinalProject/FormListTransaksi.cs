using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace FinalProject
{
    internal class FormListTransaksi : ListFormBase
    {
        private int barisCetak;
        private List<TransaksiParkir> dataCetak;

        public FormListTransaksi()
            : base("Transaksi Parkir", "Riwayat transaksi parkir - tambah check-in, ubah check-out, cetak laporan", "Cari tiket, plat, atau petugas", true)
        {
        }

        protected override DataTable AmbilData(string kataKunci)
        {
            return ParkirDb.TransaksiTable(kataKunci);
        }

        protected override void BukaEntri(string kunci)
        {
            TransaksiParkir data = kunci == null ? null : ParkirDb.GetTransaksi(kunci);
            using (FormEntriTransaksi f = new FormEntriTransaksi(data))
            {
                if (f.ShowDialog(this) == DialogResult.OK) MuatData();
            }
        }

        protected override void HapusData(string kunci)
        {
            ParkirDb.HapusTransaksi(kunci);
        }

        protected override void Cetak()
        {
            dataCetak = ParkirDb.DaftarTransaksi();
            if (dataCetak.Count == 0)
            {
                UI.Info("Belum ada data transaksi untuk dicetak.");
                return;
            }

            barisCetak = 0;
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += Pd_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.Width = 900;
            preview.Height = 650;
            preview.ShowDialog(this);
        }

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fJudul = new Font("Segoe UI", 16, FontStyle.Bold);
            Font fSub = new Font("Segoe UI", 10, FontStyle.Regular);
            Font fHead = new Font("Segoe UI", 9, FontStyle.Bold);
            Font fIsi = new Font("Segoe UI", 9, FontStyle.Regular);

            Pen pen = new Pen(Color.Black, 1);
            Brush bHead = new SolidBrush(Color.FromArgb(225, 230, 235));

            string[] headers = { "No", "Petugas", "No Tiket", "Plat Nomor", "Tanggal", "In", "Out", "Jenis", "Total Biaya" };
            int[] widths = { 35, 85, 125, 95, 80, 50, 50, 65, 110 };
            int h = 26;

            int totalTableWidth = 0;
            for (int i = 0; i < widths.Length; i++) totalTableWidth += widths[i];

            float pageWidth = e.PageBounds.Width;
            float startX = (pageWidth - totalTableWidth) / 2f;
            float y = 50;

            StringFormat sfC = new StringFormat();
            sfC.Alignment = StringAlignment.Center;
            sfC.LineAlignment = StringAlignment.Center;

            RectangleF rJudul = new RectangleF(0, y, pageWidth, 28);
            g.DrawString("LAPORAN TRANSAKSI PARKIR", fJudul, Brushes.Black, rJudul, sfC);
            y += 26;

            RectangleF rSub = new RectangleF(0, y, pageWidth, 20);
            g.DrawString("Dicetak pada: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fSub, Brushes.DimGray, rSub, sfC);
            y += 32;

            float curX = startX;
            for (int i = 0; i < headers.Length; i++)
            {
                RectangleF r = new RectangleF(curX, y, widths[i], h);
                g.FillRectangle(bHead, r);
                g.DrawRectangle(pen, curX, y, widths[i], h);
                g.DrawString(headers[i], fHead, Brushes.Black, r, sfC);
                curX += widths[i];
            }
            y += h;

            int no = barisCetak + 1;
            float batasBawah = e.PageBounds.Height - 60;

            while (barisCetak < dataCetak.Count && y + h <= batasBawah)
            {
                TransaksiParkir item = dataCetak[barisCetak];
                curX = startX;
                string[] row = { 
                    no.ToString(), item.NamaPetugas, item.NoTiket, item.Plat, item.Tanggal, item.CheckIn, 
                    string.IsNullOrEmpty(item.CheckOut) ? "-" : item.CheckOut, item.NamaJenis, "Rp " + item.Total.ToString("N0") };

                for (int i = 0; i < row.Length; i++)
                {
                    g.DrawRectangle(pen, curX, y, widths[i], h);
                    RectangleF tr = new RectangleF(curX + 2, y, widths[i] - 4, h);
                    g.DrawString(row[i], fIsi, Brushes.Black, tr, sfC);
                    curX += widths[i];
                }

                barisCetak++;
                no++;
                y += h;
            }

            e.HasMorePages = barisCetak < dataCetak.Count;

            if (!e.HasMorePages)
            {
                int grandTotal = 0;
                foreach (TransaksiParkir item in dataCetak) grandTotal += item.Total;

                int wTotalLabel = totalTableWidth - widths[widths.Length - 1];

                RectangleF rLbl = new RectangleF(startX, y, wTotalLabel, h);
                g.FillRectangle(bHead, rLbl);
                g.DrawRectangle(pen, startX, y, wTotalLabel, h);
                g.DrawString("TOTAL PENDAPATAN", fHead, Brushes.Black, rLbl, sfC);

                float xNom = startX + wTotalLabel;
                int wNom = widths[widths.Length - 1];
                RectangleF rVal = new RectangleF(xNom, y, wNom, h);
                g.FillRectangle(bHead, rVal);
                g.DrawRectangle(pen, xNom, y, wNom, h);
                g.DrawString("Rp " + grandTotal.ToString("N0"), fHead, Brushes.Black, rVal, sfC);
            }
        }
    }
}
