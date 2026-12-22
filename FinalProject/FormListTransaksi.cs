using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FinalProject
{
    internal class FormListTransaksi : ListFormBase
    {
        private int barisCetak;
        private List<TransaksiParkir> dataCetak;
        private readonly TransaksiController ctrl = new TransaksiController();

        public FormListTransaksi()
            : base("Transaksi Parkir", "Riwayat transaksi parkir - tambah check-in, ubah check-out, cetak laporan", "Cari tiket, plat, atau petugas", true)
        {
        }

        protected override DataTable AmbilData(string kataKunci)
        {
            return ctrl.Daftar(kataKunci);
        }

        protected override void BukaEntri(string kunci)
        {
            TransaksiParkir data = kunci == null ? null : ctrl.Ambil(kunci);
            using (FormEntriTransaksi f = new FormEntriTransaksi(data))
            {
                if (f.ShowDialog(this) == DialogResult.OK) MuatData();
            }
        }

        protected override void HapusData(string kunci)
        {
            ctrl.Hapus(kunci);
        }

        protected override void Cetak()
        {
            dataCetak = ctrl.DaftarCetak();
            if (dataCetak.Count == 0)
            {
                UI.Info("Belum ada data transaksi untuk dicetak.");
                return;
            }

            try
            {
                string filePath = Path.Combine(
                    Path.GetTempPath(),
                    "Laporan_Transaksi_Parkir_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf"
                );

                // Ukuran logis A4 (100 DPI) dirender ke 200 DPI agar teks tajam
                const int logicalWidth = 827;
                const int logicalHeight = 1169;
                const int scale = 2;
                int imgWidth = logicalWidth * scale;
                int imgHeight = logicalHeight * scale;

                List<byte[]> halamanJpeg = new List<byte[]>();
                barisCetak = 0;
                bool adaHalamanBerikutnya = true;

                while (adaHalamanBerikutnya)
                {
                    using (Bitmap bmp = new Bitmap(imgWidth, imgHeight))
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.White);
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                        g.ScaleTransform(scale, scale);

                        adaHalamanBerikutnya = GambarHalaman(g, logicalWidth, logicalHeight);

                        using (MemoryStream ms = new MemoryStream())
                        {
                            bmp.Save(ms, ImageFormat.Jpeg);
                            halamanJpeg.Add(ms.ToArray());
                        }
                    }
                }

                SimpanSebagaiPdf(filePath, halamanJpeg, imgWidth, imgHeight);

                if (File.Exists(filePath))
                {
                    Process.Start(new ProcessStartInfo(filePath)
                    {
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal membuat PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool GambarHalaman(Graphics g, float pageWidth, float pageHeight)
        {
            using (Font fJudul = new Font("Segoe UI", 16, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 10, FontStyle.Regular))
            using (Font fHead = new Font("Segoe UI", 9, FontStyle.Bold))
            using (Font fIsi = new Font("Segoe UI", 9, FontStyle.Regular))
            using (Pen pen = new Pen(Color.Black, 1))
            using (Brush bHead = new SolidBrush(UI.HeaderGrid))
            using (StringFormat sfC = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                string[] headers = { "No", "Petugas", "No Tiket", "Plat Nomor", "Tanggal", "In", "Out", "Jenis", "Total Biaya" };
                int[] widths = { 35, 85, 125, 95, 80, 50, 50, 65, 110 };
                int h = 26;

                int totalTableWidth = 0;
                for (int i = 0; i < widths.Length; i++) totalTableWidth += widths[i];

                float startX = (pageWidth - totalTableWidth) / 2f;
                float y = 50;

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
                float batasBawah = pageHeight - 60;

                while (barisCetak < dataCetak.Count && y + h <= batasBawah)
                {
                    TransaksiParkir item = dataCetak[barisCetak];
                    curX = startX;
                    string[] row = {
                        no.ToString(), item.NamaPetugas, item.NoTiket, item.Plat, item.Tanggal, item.CheckIn,
                        string.IsNullOrEmpty(item.CheckOut) ? "-" : item.CheckOut, item.NamaJenis, "Rp " + item.Total.ToString("N0")
                    };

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

                bool hasMorePages = barisCetak < dataCetak.Count;

                if (!hasMorePages)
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

                return hasMorePages;
            }
        }

        private void SimpanSebagaiPdf(string filePath, List<byte[]> halamanJpeg, int imgWidth, int imgHeight)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                List<long> offsets = new List<long>();
                Action<string> writeStr = s =>
                {
                    byte[] b = Encoding.ASCII.GetBytes(s);
                    fs.Write(b, 0, b.Length);
                };

                writeStr("%PDF-1.4\n");

                int pageCount = halamanJpeg.Count;
                List<int> pageObjIds = new List<int>();
                for (int i = 0; i < pageCount; i++) pageObjIds.Add(3 + i * 3);

                // Object 1: Catalog
                offsets.Add(fs.Position);
                writeStr("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

                // Object 2: Pages
                offsets.Add(fs.Position);
                StringBuilder kids = new StringBuilder();
                foreach (int id in pageObjIds) kids.Append(id + " 0 R ");
                writeStr($"2 0 obj\n<< /Type /Pages /Kids [ {kids}] /Count {pageCount} >>\nendobj\n");

                // Halaman + Content + Image
                for (int i = 0; i < pageCount; i++)
                {
                    int pageId = 3 + i * 3;
                    int contentId = pageId + 1;
                    int imgId = pageId + 2;
                    byte[] imgBytes = halamanJpeg[i];

                    // Page object (A4 = 595 x 842 pt)
                    offsets.Add(fs.Position);
                    writeStr($"{pageId} 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /XObject << /Im0 {imgId} 0 R >> >> /Contents {contentId} 0 R >>\nendobj\n");

                    // Content stream
                    string content = "q 595 0 0 842 0 0 cm /Im0 Do Q";
                    offsets.Add(fs.Position);
                    writeStr($"{contentId} 0 obj\n<< /Length {content.Length} >>\nstream\n{content}\nendstream\nendobj\n");

                    // Image XObject
                    offsets.Add(fs.Position);
                    writeStr($"{imgId} 0 obj\n<< /Type /XObject /Subtype /Image /Width {imgWidth} /Height {imgHeight} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {imgBytes.Length} >>\nstream\n");
                    fs.Write(imgBytes, 0, imgBytes.Length);
                    writeStr("\nendstream\nendobj\n");
                }

                long xrefPos = fs.Position;
                writeStr($"xref\n0 {offsets.Count + 1}\n");
                writeStr("0000000000 65535 f \n");
                foreach (long off in offsets)
                {
                    writeStr(off.ToString("D10") + " 00000 n \n");
                }

                writeStr($"trailer\n<< /Size {offsets.Count + 1} /Root 1 0 R >>\nstartxref\n{xrefPos}\n%%EOF");
            }
        }
    }
}