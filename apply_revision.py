import docx
from docx.shared import Inches, Pt
import os

doc_path = r'C:\Users\RAZZ\Documents\FP PROGLAN\Proposal_Sistem_Informasi_Parkir_FINALANJING.docx'
doc = docx.Document(doc_path)
asset_dir = r'C:\Users\RAZZ\Documents\FP PROGLAN\doc_assets'

# 1. Update Ringkasan fungsi (p31)
p31_text = (
    "ParkirPro Desktop mengelola pencatatan keluar-masuk kendaraan, penetapan tarif per kategori, "
    "dan pencetakan struk bukti transaksi pembayaran parkir. Aplikasi menerbitkan nomor tiket parkir unik "
    "secara otomatis saat kendaraan memasuki gerbang masuk. Sistem secara otomatis menghitung durasi waktu dan total "
    "biaya retribusi parkir berdasarkan selisih jam check-in dan check-out saat gerbang keluar. Petugas dapat mencetak "
    "tiket fisik dan struk bukti pembayaran menggunakan dialog cetak (PrintPreviewDialog / thermal receipt printer). "
    "Seluruh data transaksi dan log pencetakan tersimpan aman pada basis data SQLite lokal untuk rekapitulasi operasional."
)
doc.paragraphs[31].text = p31_text

# 2. Update Pengguna utama (Tabel 1)
# Table 1 row 2 is Supervisor, row 3 is Administrator
# row 2: Supervisor
doc.tables[1].rows[2].cells[2].text = (
    "Memantau log transaksi harian, memverifikasi pembatalan transaksi atau cetak ulang struk, "
    "dan mengawasi pergantian shift petugas gerbang."
)
# row 3: Admin
doc.tables[1].rows[3].cells[2].text = (
    "Mengelola akun petugas, mengatur tarif per jam dan denda kehilangan tiket, "
    "memeriksa riwayat pencetakan struk, serta mengekspor rekap pendapatan operasional."
)

# 3. Update Poin 1.3: Tabel 2 (Kebutuhan utama sistem baris 3)
doc.tables[2].rows[3].cells[1].text = "Layanan Cetak Struk & Bukti Pembayaran"
doc.tables[2].rows[3].cells[2].text = (
    "Pencatatan riwayat pencetakan tiket dan struk bukti pembayaran parkir, verifikasi status cetak, "
    "serta pratinjau cetak (print preview) untuk pengguna jasa parkir."
)

# 4. Update Alasan pemilihan tema (p38)
p38_text = (
    "Pengelolaan parkir konvensional sering mengalami kendala selisih perhitungan jam parkir manual, "
    "kebocoran retribusi, dan ketiadaan bukti struk transaksi fisik yang tercatat rapi. "
    "Aplikasi desktop Windows Forms dengan SQLite dipilih karena pos gerbang parkir membutuhkan respon sistem yang cepat "
    "tanpa ketergantungan koneksi internet. Platform Windows Forms terhubung langsung dengan perangkat keras lokal seperti "
    "thermal receipt printer (via PrintDocument/RAW command) dan barcode scanner secara stabil. "
    "Penyimpanan database SQLite lokal memastikan sistem tetap beroperasi mandiri dan andal di gardu parkir."
)
doc.paragraphs[38].text = p38_text

# 5. Update Tabel 3 Desain Database
doc.paragraphs[48].text = "Tabel 3: Cetak Struk (cetak_struk)"
doc.paragraphs[48].runs[0].bold = True
doc.paragraphs[49].text = "Nama tabel: cetak_struk (Menyimpan riwayat dan log pencetakan tiket/struk)"

# Table 5 in docx is Tabel 3
t_cetak = doc.tables[5]
cetak_data = [
    ('1', 'id_cetak', 'INTEGER', 'Primary Key', 'Identifikator unik log cetak struk (Auto Increment)'),
    ('2', 'id_transaksi', 'INTEGER', 'Foreign Key', 'Referensi transaksi ke tabel transaksi_parkir(id_transaksi)'),
    ('3', 'nomor_struk', 'TEXT', '-', 'Nomor seri struk fisik yang dicetak (misal: STR-00101)'),
    ('4', 'waktu_cetak', 'TEXT', '-', 'Waktu pencetakan struk (YYYY-MM-DD HH:MM:SS)'),
    ('5', 'status_cetak', 'TEXT', '-', 'Status cetak (Sukses / Cetak Ulang / Gagal)'),
    ('6', 'nama_printer', 'TEXT', '-', 'Nama perangkat printer pencetak struk (misal: POS-58 / Thermal)')
]
for r_idx, data in enumerate(cetak_data):
    row = t_cetak.rows[r_idx + 1]
    for c_idx, val in enumerate(data):
        row.cells[c_idx].text = val

# 6. Update Tabel 4 Desain Database (Table 6 in docx)
# Replace id_area with clean reference, ensure 4 tables relation holds
t_transaksi = doc.tables[6]
# Let's inspect rows: row 5 was id_area
t_transaksi.rows[5].cells[1].text = "id_petugas_masuk"
t_transaksi.rows[5].cells[2].text = "INTEGER"
t_transaksi.rows[5].cells[3].text = "Foreign Key"
t_transaksi.rows[5].cells[4].text = "Referensi petugas check-in ke tabel petugas(id_petugas)"

t_transaksi.rows[6].cells[1].text = "id_petugas_keluar"
t_transaksi.rows[6].cells[2].text = "INTEGER"
t_transaksi.rows[6].cells[3].text = "Foreign Key"
t_transaksi.rows[6].cells[4].text = "Referensi petugas check-out ke tabel petugas(id_petugas) (Boleh NULL saat masuk)"

# 7. Update ERD image (p60) and kardinalitas text
# Replace picture in p60
p60 = doc.paragraphs[60]
p60.text = ''
p60.add_run().add_picture(os.path.join(asset_dir, 'erd_v2.png'), width=Inches(6.2))

doc.paragraphs[61].text = "Gambar 2.1 Entity-Relationship Diagram (ERD) ParkirPro Desktop"
doc.paragraphs[61].runs[0].bold = True

doc.paragraphs[64].text = (
    "Relasi jenis_kendaraan ke transaksi_parkir (One-to-Many / 1:N):\n"
    "   Satu jenis kendaraan dapat tercatat pada banyak transaksi parkir. Setiap baris transaksi parkir tepat merujuk pada satu jenis kendaraan melalui foreign key id_jenis."
)
doc.paragraphs[65].text = (
    "Relasi transaksi_parkir ke cetak_struk (One-to-Many / 1:N):\n"
    "   Satu transaksi parkir dapat memiliki satu atau lebih riwayat cetak struk (cetak awal struk asli saat pembayaran maupun cetak ulang jika kertas macet/hilang) melalui foreign key id_transaksi."
)
doc.paragraphs[66].text = (
    "Relasi petugas ke transaksi_parkir (One-to-Many / 1:N):\n"
    "   Satu orang petugas dapat melayani banyak transaksi masuk maupun transaksi keluar. Tabel transaksi_parkir mencatat foreign key id_petugas_masuk saat check-in dan id_petugas_keluar saat check-out."
)

# 8. Update Wireframe Tabel 3 (Cetak Struk)
doc.paragraphs[97].text = "Tabel 3: Cetak Struk (cetak_struk)"
doc.paragraphs[97].runs[0].bold = True

doc.paragraphs[98].text = "Form list (tampil data)"
doc.paragraphs[98].runs[0].bold = True

# p99 is the image run for List
p99 = doc.paragraphs[99]
p99.text = ''
p99.add_run().add_picture(os.path.join(asset_dir, 'w_cetak_list.png'), width=Inches(5.6))

doc.paragraphs[100].text = "Gambar 2.6 Wireframe Form List Cetak Struk"
doc.paragraphs[100].runs[0].bold = True

# p101 had run 0 (image) and run 1 (text). Let's clean it up properly:
p101 = doc.paragraphs[101]
p101.text = "Form entri (tambah / ubah data)"
p101.runs[0].bold = True

# Create a clean picture paragraph before p102 if needed, or put image in preceding/clean paragraph
# Let's inspect p101 and p102:
# In docx: p101 is Form entri, p102 is Gambar 2.7. We can insert the picture run before p102 or in p101.
# Better: insert image into a newly created paragraph right before p102.
p102 = doc.paragraphs[102]
p_img_entry = p102.insert_paragraph_before('')
p_img_entry.add_run().add_picture(os.path.join(asset_dir, 'w_cetak_entry.png'), width=Inches(5.6))

p102.text = "Gambar 2.7 Wireframe Form Entri / Pratinjau Cetak Struk"
p102.runs[0].bold = True

doc.paragraphs[107].text = (
    "Form List: DataGridView (riwayat cetak tiket/struk), TextBox (pencarian struk/tiket), Button (Cetak Struk Baru, Preview Struk, Cetak Ulang, Refresh, Tutup).\n"
    "Form Entri: TextBox (Nomor Struk, Nomor Tiket, Waktu Cetak), ComboBox (Printer Target, Status Cetak, Salinan Cetak), Button (Cetak Sekarang, Preview, Batal)."
)

# 9. Update Wireframe Tabel 4 (Transaksi Parkir)
# Update images to w_transaksi_list_v2.png and w_transaksi_entry_v2.png
p111 = doc.paragraphs[111]
p111.text = ''
p111.add_run().add_picture(os.path.join(asset_dir, 'w_transaksi_list_v2.png'), width=Inches(5.6))

p114 = doc.paragraphs[114]
p114.text = ''
p114.add_run().add_picture(os.path.join(asset_dir, 'w_transaksi_entry_v2.png'), width=Inches(5.6))

doc.paragraphs[118].text = (
    "Form List: DataGridView (log transaksi parkir), TextBox (pencarian tiket/plat), ComboBox (filter jenis kendaraan), Button (Simpan Baru, Cetak Struk, Batal / Reset, Keluar).\n"
    "Form Entri: TextBox (Petugas, No Tiket, Plat Nomor, Tanggal, Jam Masuk, Jam Keluar, Total Biaya), CheckBox (Motor, Mobil), Button (Simpan Data, Cetak Struk, Batal)."
)

doc.save(doc_path)
print("Updated successfully:", doc_path)
