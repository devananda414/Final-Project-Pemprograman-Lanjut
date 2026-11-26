import docx
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml import OxmlElement, parse_xml
from docx.oxml.ns import nsdecls, qn
import os

doc = docx.Document()

# Margins
for section in doc.sections:
    section.top_margin = Inches(1.0)
    section.bottom_margin = Inches(1.0)
    section.left_margin = Inches(1.0)
    section.right_margin = Inches(1.0)

C_NAVY = RGBColor(44, 62, 80)
C_DARK = RGBColor(33, 33, 33)
C_GRAY = RGBColor(100, 100, 100)

def set_cell_shading(cell, color_hex):
    shd = parse_xml(f'<w:shd {nsdecls("w")} w:fill="{color_hex}"/>')
    cell._tc.get_or_add_tcPr().append(shd)

def set_cell_margins(cell, top=100, bottom=100, left=150, right=150):
    tcPr = cell._tc.get_or_add_tcPr()
    tcMar = OxmlElement('w:tcMar')
    for m, val in [('top', top), ('bottom', bottom), ('left', left), ('right', right)]:
        node = OxmlElement(f'w:{m}')
        node.set(qn('w:w'), str(val))
        node.set(qn('w:type'), 'dxa')
        tcMar.append(node)
    tcPr.append(tcMar)

def add_header(title, level=1):
    h = doc.add_paragraph()
    h.paragraph_format.space_before = Pt(14)
    h.paragraph_format.space_after = Pt(4)
    h.paragraph_format.keep_with_next = True
    run = h.add_run(title)
    run.bold = True
    run.font.name = 'Segoe UI'
    if level == 1:
        run.font.size = Pt(13)
        run.font.color.rgb = C_NAVY
    elif level == 2:
        run.font.size = Pt(11)
        run.font.color.rgb = C_NAVY
    else:
        run.font.size = Pt(10)
        run.font.color.rgb = C_DARK
    return h

def add_body(text, bold=False, italic=False):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(4)
    run = p.add_run(text)
    run.bold = bold
    run.italic = italic
    run.font.name = 'Segoe UI'
    run.font.size = Pt(9.5)
    run.font.color.rgb = C_DARK
    return p

def add_code_block(code_text):
    tbl = doc.add_table(rows=1, cols=1)
    tbl.alignment = WD_TABLE_ALIGNMENT.CENTER
    tbl.autofit = False
    tbl.columns[0].width = Inches(6.5)
    cell = tbl.rows[0].cells[0]
    set_cell_shading(cell, 'F4F6F7')
    set_cell_margins(cell, top=120, bottom=120, left=180, right=180)
    
    borders = parse_xml(f'<w:tcBorders {nsdecls("w")}><w:left w:val="single" w:sz="24" w:space="0" w:color="2C3E50"/><w:top w:val="none"/><w:right w:val="none"/><w:bottom w:val="none"/></w:tcBorders>')
    cell._tc.get_or_add_tcPr().append(borders)
    
    p = cell.paragraphs[0]
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(0)
    run = p.add_run(code_text)
    run.font.name = 'Consolas'
    run.font.size = Pt(8.5)
    run.font.color.rgb = RGBColor(30, 40, 50)
    
    spacer = doc.add_paragraph()
    spacer.paragraph_format.space_before = Pt(0)
    spacer.paragraph_format.space_after = Pt(4)

def add_data_table(headers, rows_data, col_widths=None):
    tbl = doc.add_table(rows=len(rows_data) + 1, cols=len(headers))
    tbl.alignment = WD_TABLE_ALIGNMENT.CENTER
    tbl.autofit = False
    
    hdr_cells = tbl.rows[0].cells
    for i, title in enumerate(headers):
        hdr_cells[i].text = title
        set_cell_shading(hdr_cells[i], '2C3E50')
        set_cell_margins(hdr_cells[i], top=100, bottom=100, left=120, right=120)
        p = hdr_cells[i].paragraphs[0]
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        for r in p.runs:
            r.bold = True
            r.font.name = 'Segoe UI'
            r.font.size = Pt(9)
            r.font.color.rgb = RGBColor(255, 255, 255)
            
    for r_idx, row in enumerate(rows_data):
        row_cells = tbl.rows[r_idx + 1].cells
        bg_col = 'FFFFFF' if r_idx % 2 == 0 else 'F8F9FA'
        for c_idx, val in enumerate(row):
            row_cells[c_idx].text = str(val)
            set_cell_shading(row_cells[c_idx], bg_col)
            set_cell_margins(row_cells[c_idx], top=80, bottom=80, left=120, right=120)
            p = row_cells[c_idx].paragraphs[0]
            if c_idx == 0 or 'PK' in str(val) or 'FK' in str(val):
                p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            for r in p.runs:
                r.font.name = 'Segoe UI'
                r.font.size = Pt(8.5)
                r.font.color.rgb = C_DARK
                if 'PK' in str(val):
                    r.bold = True
                    r.font.color.rgb = RGBColor(192, 57, 43)
                elif 'FK' in str(val):
                    r.bold = True
                    r.font.color.rgb = RGBColor(41, 128, 185)

    if col_widths:
        for r in tbl.rows:
            for idx, w in enumerate(col_widths):
                r.cells[idx].width = Inches(w)

    tblBorders = parse_xml(f'<w:tblBorders {nsdecls("w")}><w:top w:val="single" w:sz="4" w:space="0" w:color="BDC3C7"/><w:bottom w:val="single" w:sz="6" w:space="0" w:color="2C3E50"/><w:left w:val="none"/><w:right w:val="none"/><w:insideH w:val="single" w:sz="4" w:space="0" w:color="E0E0E0"/><w:insideV w:val="none"/></w:tblBorders>')
    tbl._tbl.tblPr.append(tblBorders)

    spacer = doc.add_paragraph()
    spacer.paragraph_format.space_before = Pt(0)
    spacer.paragraph_format.space_after = Pt(4)

# 1. Judul Dokumen
p_title = doc.add_paragraph()
p_title.alignment = WD_ALIGN_PARAGRAPH.CENTER
p_title.paragraph_format.space_before = Pt(8)
p_title.paragraph_format.space_after = Pt(2)
r_t1 = p_title.add_run('DOKUMENTASI STRUKTUR DATABASE & SKRIP SQL')
r_t1.bold = True
r_t1.font.name = 'Segoe UI'
r_t1.font.size = Pt(16)
r_t1.font.color.rgb = C_NAVY

p_sub = doc.add_paragraph()
p_sub.alignment = WD_ALIGN_PARAGRAPH.CENTER
p_sub.paragraph_format.space_before = Pt(0)
p_sub.paragraph_format.space_after = Pt(16)
r_sub = p_sub.add_run('Sistem Informasi Manajemen Parkir Terpadu (ParkirPro Desktop)\nDBMS: SQLite 3 | Target Platform: C# Windows Forms (.NET Framework)')
r_sub.font.name = 'Segoe UI'
r_sub.font.size = Pt(10)
r_sub.font.color.rgb = C_GRAY

# 2. Bab 1
add_header('1. Ikhtisar Arsitektur Database', level=1)
add_body('Sistem database ParkirPro Desktop menggunakan engine SQLite 3 yang disimpan dalam bentuk file basis data mandiri (parkir.db). Database dikelola melalui perantara pustaka ADO.NET System.Data.SQLite tanpa memerlukan service server eksternal.')

tech_headers = ['Parameter', 'Spesifikasi Teknis']
tech_data = [
    ['Engine DBMS', 'SQLite 3 (Serverless / File-based Database)'],
    ['Lokasi File', 'bin\\Debug\\parkir.db (Application.StartupPath)'],
    ['Konektor C#', 'System.Data.SQLite.dll + SQLite.Interop.dll'],
    ['Encoding Data', 'UTF-8'],
    ['Foreign Key Support', 'Aktif via perintah PRAGMA foreign_keys = ON;'],
    ['Model Relasional', '4 Tabel Terelasi (Normalisasi 3NF)']
]
add_data_table(tech_headers, tech_data, [2.2, 4.3])

# 3. Bab 2
add_header('2. Struktur File dan Organisasi Direktori Proyek', level=1)
add_body('Basis data terhubung langsung di dalam direktori kerja aplikasi C# Windows Forms:')

tree_code = (
    'FP PROGLAN/\n'
    '+-- FinalProject.slnx / FinalProject.sln\n'
    '+-- FinalProject/\n'
    '    +-- App.config\n'
    '    +-- FinalProject.csproj\n'
    '    +-- Program.cs\n'
    '    +-- Form1.cs & Form1.Designer.cs (Antarmuka Parkir)\n'
    '    +-- ParkirDb.cs (Inisialisasi SQLite & Query Handler)\n'
    '    +-- lib/\n'
    '    |   +-- System.Data.SQLite.dll\n'
    '    |   +-- x64/SQLite.Interop.dll\n'
    '    |   +-- x86/SQLite.Interop.dll\n'
    '    +-- bin/Debug/\n'
    '        +-- FinalProject.exe\n'
    '        +-- System.Data.SQLite.dll\n'
    '        +-- parkir.db  <-- [FILE FISIK DATABASE]'
)
add_code_block(tree_code)

# 4. Bab 3
add_header('3. Kamus Data & Struktur Tabel', level=1)

# Tabel 1
add_header('3.1 Tabel: petugas', level=2)
add_body('Menyimpan data identitas, kredensial autentikasi login, peran hak akses, dan status keaktifan petugas.')
t1_headers = ['No', 'Nama Kolom', 'Tipe Data', 'Atribut / Relasi', 'Keterangan']
t1_data = [
    ['1', 'id_petugas', 'INTEGER', 'PK, AUTOINCREMENT', 'Identifikator unik akun petugas'],
    ['2', 'nama_petugas', 'TEXT', 'NOT NULL', 'Nama lengkap petugas operasional'],
    ['3', 'username', 'TEXT', 'NOT NULL, UNIQUE', 'Username unik login sistem'],
    ['4', 'password', 'TEXT', 'NOT NULL', 'Hash password autentikasi'],
    ['5', 'role', 'TEXT', 'NOT NULL', 'Peran: Administrator / Petugas'],
    ['6', 'status_aktif', 'INTEGER', 'DEFAULT 1', '1 = Aktif, 0 = Nonaktif']
]
add_data_table(t1_headers, t1_data, [0.5, 1.4, 1.1, 1.6, 1.9])

# Tabel 2
add_header('3.2 Tabel: jenis_kendaraan', level=2)
add_body('Menyimpan konfigurasi kategori kendaraan, tarif retribusi parkir per jam, serta denda tiket hilang.')
t2_headers = ['No', 'Nama Kolom', 'Tipe Data', 'Atribut / Relasi', 'Keterangan']
t2_data = [
    ['1', 'id_jenis', 'INTEGER', 'PK, AUTOINCREMENT', 'Identifikator unik jenis kendaraan'],
    ['2', 'nama_jenis', 'TEXT', 'NOT NULL, UNIQUE', 'Kategori: Motor, Mobil, Truk/Bus'],
    ['3', 'tarif_per_jam', 'INTEGER', 'NOT NULL', 'Tarif parkir per satu jam (Rupiah)'],
    ['4', 'denda_tiket_hilang', 'INTEGER', 'NOT NULL', 'Denda bila tiket hilang (Rupiah)'],
    ['5', 'keterangan', 'TEXT', 'NULL', 'Deskripsi kategori kendaraan'],
    ['6', 'status_aktif', 'INTEGER', 'DEFAULT 1', '1 = Aktif, 0 = Nonaktif']
]
add_data_table(t2_headers, t2_data, [0.5, 1.4, 1.1, 1.6, 1.9])

# Tabel 3
add_header('3.3 Tabel: area_parkir', level=2)
add_body('Menyimpan master blok area parkir, kapasitas daya tampung maksimal, dan jumlah kendaraan parkir aktif.')
t3_headers = ['No', 'Nama Kolom', 'Tipe Data', 'Atribut / Relasi', 'Keterangan']
t3_data = [
    ['1', 'id_area', 'INTEGER', 'PK, AUTOINCREMENT', 'Identifikator unik blok area parkir'],
    ['2', 'kode_area', 'TEXT', 'NOT NULL, UNIQUE', 'Kode blok: A-01, B-01, C-01'],
    ['3', 'nama_area', 'TEXT', 'NOT NULL', 'Nama lokasi zona parkir'],
    ['4', 'kapasitas_total', 'INTEGER', 'NOT NULL', 'Kapasitas maksimal kendaraan'],
    ['5', 'kapasitas_terisi', 'INTEGER', 'DEFAULT 0', 'Jumlah kendaraan yang sedang parkir'],
    ['6', 'status_area', 'TEXT', 'DEFAULT \'Tersedia\'', 'Status: Tersedia / Penuh / Perbaikan']
]
add_data_table(t3_headers, t3_data, [0.5, 1.4, 1.1, 1.6, 1.9])

# Tabel 4
add_header('3.4 Tabel: transaksi_parkir', level=2)
add_body('Menyimpan aktivitas masuk dan keluar kendaraan, barcode tiket, petugas yang melayani, dan total biaya.')
t4_headers = ['No', 'Nama Kolom', 'Tipe Data', 'Atribut / Relasi', 'Keterangan']
t4_data = [
    ['1', 'id_transaksi', 'INTEGER', 'PK, AUTOINCREMENT', 'Identifikator transaksi parkir'],
    ['2', 'no_tiket', 'TEXT', 'NOT NULL, UNIQUE', 'Nomor barcode unik tiket parkir'],
    ['3', 'plat_nomor', 'TEXT', 'NOT NULL', 'Nomor polisi kendaraan (TNKB)'],
    ['4', 'id_jenis', 'INTEGER', 'FK -> jenis_kendaraan', 'Referensi kategori kendaraan'],
    ['5', 'id_area', 'INTEGER', 'FK -> area_parkir', 'Referensi zona penempatan parkir'],
    ['6', 'id_petugas_masuk', 'INTEGER', 'FK -> petugas', 'Petugas saat check-in'],
    ['7', 'id_petugas_keluar', 'INTEGER', 'FK -> petugas, NULL', 'Petugas saat check-out'],
    ['8', 'waktu_masuk', 'TEXT', 'NOT NULL', 'Waktu check-in (YYYY-MM-DD HH:MM:SS)'],
    ['9', 'waktu_keluar', 'TEXT', 'NULL', 'Waktu check-out kendaraan'],
    ['10', 'durasi_jam', 'INTEGER', 'DEFAULT 0', 'Durasi parkir (satuan jam)'],
    ['11', 'total_biaya', 'INTEGER', 'DEFAULT 0', 'Nominal tarif pembayaran (Rupiah)'],
    ['12', 'status_parkir', 'TEXT', 'NOT NULL', 'Status: Parkir / Selesai / Tiket Hilang']
]
add_data_table(t4_headers, t4_data, [0.5, 1.4, 1.1, 1.6, 1.9])

# 5. Bab 4
add_header('4. Skrip SQL Lengkap (DDL & DML Seeder)', level=1)
add_body('Skrip DDL dan DML di bawah dapat dieksekusi langsung pada SQLite untuk menginisialisasi skema dan data awal:')

sql_script = (
    '-- =====================================================================\n'
    '-- SKRIP DATABASE: PARKIRPRO DESKTOP (SQLITE 3)\n'
    '-- =====================================================================\n'
    'PRAGMA foreign_keys = ON;\n\n'
    '-- 1. TABEL PETUGAS\n'
    'CREATE TABLE IF NOT EXISTS petugas (\n'
    '    id_petugas INTEGER PRIMARY KEY AUTOINCREMENT,\n'
    '    nama_petugas TEXT NOT NULL,\n'
    '    username TEXT NOT NULL UNIQUE,\n'
    '    password TEXT NOT NULL,\n'
    '    role TEXT NOT NULL CHECK(role IN (\'Administrator\', \'Petugas\')),\n'
    '    status_aktif INTEGER NOT NULL DEFAULT 1\n'
    ');\n\n'
    '-- 2. TABEL JENIS KENDARAAN\n'
    'CREATE TABLE IF NOT EXISTS jenis_kendaraan (\n'
    '    id_jenis INTEGER PRIMARY KEY AUTOINCREMENT,\n'
    '    nama_jenis TEXT NOT NULL UNIQUE,\n'
    '    tarif_per_jam INTEGER NOT NULL CHECK(tarif_per_jam >= 0),\n'
    '    denda_tiket_hilang INTEGER NOT NULL DEFAULT 0 CHECK(denda_tiket_hilang >= 0),\n'
    '    keterangan TEXT,\n'
    '    status_aktif INTEGER NOT NULL DEFAULT 1\n'
    ');\n\n'
    '-- 3. TABEL AREA PARKIR\n'
    'CREATE TABLE IF NOT EXISTS area_parkir (\n'
    '    id_area INTEGER PRIMARY KEY AUTOINCREMENT,\n'
    '    kode_area TEXT NOT NULL UNIQUE,\n'
    '    nama_area TEXT NOT NULL,\n'
    '    kapasitas_total INTEGER NOT NULL CHECK(kapasitas_total > 0),\n'
    '    kapasitas_terisi INTEGER NOT NULL DEFAULT 0 CHECK(kapasitas_terisi >= 0),\n'
    '    status_area TEXT NOT NULL DEFAULT \'Tersedia\'\n'
    ');\n\n'
    '-- 4. TABEL TRANSAKSI PARKIR\n'
    'CREATE TABLE IF NOT EXISTS transaksi_parkir (\n'
    '    id_transaksi INTEGER PRIMARY KEY AUTOINCREMENT,\n'
    '    no_tiket TEXT NOT NULL UNIQUE,\n'
    '    plat_nomor TEXT NOT NULL,\n'
    '    id_jenis INTEGER NOT NULL,\n'
    '    id_area INTEGER NOT NULL,\n'
    '    id_petugas_masuk INTEGER NOT NULL,\n'
    '    id_petugas_keluar INTEGER,\n'
    '    waktu_masuk TEXT NOT NULL,\n'
    '    waktu_keluar TEXT,\n'
    '    durasi_jam INTEGER DEFAULT 0,\n'
    '    total_biaya INTEGER DEFAULT 0,\n'
    '    status_parkir TEXT NOT NULL DEFAULT \'Parkir\'\n'
    '        CHECK(status_parkir IN (\'Parkir\', \'Selesai\', \'Tiket Hilang\')),\n'
    '    FOREIGN KEY (id_jenis) REFERENCES jenis_kendaraan(id_jenis) ON UPDATE CASCADE,\n'
    '    FOREIGN KEY (id_area) REFERENCES area_parkir(id_area) ON UPDATE CASCADE,\n'
    '    FOREIGN KEY (id_petugas_masuk) REFERENCES petugas(id_petugas) ON UPDATE CASCADE,\n'
    '    FOREIGN KEY (id_petugas_keluar) REFERENCES petugas(id_petugas) ON UPDATE CASCADE\n'
    ');\n\n'
    '-- INDEX UNTUK PERFORMA QUERY\n'
    'CREATE INDEX IF NOT EXISTS idx_transaksi_tiket ON transaksi_parkir(no_tiket);\n'
    'CREATE INDEX IF NOT EXISTS idx_transaksi_plat ON transaksi_parkir(plat_nomor);\n'
    'CREATE INDEX IF NOT EXISTS idx_transaksi_status ON transaksi_parkir(status_parkir);\n\n'
    '-- SEEDER DATA INITIAL\n'
    'INSERT INTO petugas (nama_petugas, username, password, role, status_aktif) VALUES\n'
    '(\'Administrator Sistem\', \'admin\', \'admin123\', \'Administrator\', 1),\n'
    '(\'Budi Santoso\', \'budi_ops\', \'budi123\', \'Petugas\', 1),\n'
    '(\'Siti Rahma\', \'siti_ops\', \'siti123\', \'Petugas\', 1);\n\n'
    'INSERT INTO jenis_kendaraan (nama_jenis, tarif_per_jam, denda_tiket_hilang, keterangan, status_aktif) VALUES\n'
    '(\'Motor (Roda 2)\', 2000, 25000, \'Sepeda motor bebek, matic, sport\', 1),\n'
    '(\'Mobil (Roda 4)\', 5000, 50000, \'Sedan, minibus, SUV, city car\', 1),\n'
    '(\'Truk / Bus (Roda 6+)\', 10000, 100000, \'Kendaraan operasional besar\', 1);\n\n'
    'INSERT INTO area_parkir (kode_area, nama_area, kapasitas_total, kapasitas_terisi, status_area) VALUES\n'
    '(\'A-01\', \'Gedung A Zona Mobil\', 80, 0, \'Tersedia\'),\n'
    '(\'B-01\', \'Basement Timur Zona Motor\', 300, 0, \'Tersedia\'),\n'
    '(\'C-01\', \'Outdoor Barat Zona Khusus\', 30, 0, \'Tersedia\');'
)
add_code_block(sql_script)

# 6. Bab 5
add_header('5. Query Transaksional C# ADO.NET', level=1)
add_body('Implementasi SQL parametrik pada method C# untuk menjaga konsistensi data dan mencegah SQL Injection:')

csharp_queries = (
    '// 1. Check-In Kendaraan Masuk\n'
    'string sqlMasuk = @"\n'
    '    INSERT INTO transaksi_parkir (no_tiket, plat_nomor, id_jenis, id_area, id_petugas_masuk, waktu_masuk, status_parkir)\n'
    '    VALUES (@no_tiket, @plat_nomor, @id_jenis, @id_area, @id_petugas_masuk, @waktu_masuk, \'Parkir\');\n'
    '    UPDATE area_parkir SET kapasitas_terisi = kapasitas_terisi + 1 WHERE id_area = @id_area;";\n\n'
    '// 2. Check-Out Kendaraan Keluar\n'
    'string sqlKeluar = @"\n'
    '    UPDATE transaksi_parkir SET\n'
    '        waktu_keluar = @waktu_keluar,\n'
    '        id_petugas_keluar = @id_petugas_keluar,\n'
    '        durasi_jam = @durasi_jam,\n'
    '        total_biaya = @total_biaya,\n'
    '        status_parkir = \'Selesai\'\n'
    '    WHERE no_tiket = @no_tiket AND status_parkir = \'Parkir\';\n'
    '    UPDATE area_parkir SET kapasitas_terisi = MAX(0, kapasitas_terisi - 1) WHERE id_area = @id_area;";\n\n'
    '// 3. Query Tampil Data Grid Transaksi (JOIN Multi-Tabel)\n'
    'string sqlGrid = @"\n'
    '    SELECT \n'
    '        t.no_tiket, t.plat_nomor, j.nama_jenis, a.nama_area,\n'
    '        p_in.nama_petugas AS petugas_masuk, t.waktu_masuk,\n'
    '        COALESCE(p_out.nama_petugas, \'-\') AS petugas_keluar,\n'
    '        COALESCE(t.waktu_keluar, \'-\') AS waktu_keluar,\n'
    '        t.durasi_jam, t.total_biaya, t.status_parkir\n'
    '    FROM transaksi_parkir t\n'
    '    JOIN jenis_kendaraan j ON t.id_jenis = j.id_jenis\n'
    '    JOIN area_parkir a ON t.id_area = a.id_area\n'
    '    JOIN petugas p_in ON t.id_petugas_masuk = p_in.id_petugas\n'
    '    LEFT JOIN petugas p_out ON t.id_petugas_keluar = p_out.id_petugas\n'
    '    ORDER BY t.id_transaksi DESC;";'
)
add_code_block(csharp_queries)

out_file = r'C:\Users\RAZZ\Documents\FP PROGLAN\Struktur_Database_dan_Skrip_SQL_ParkirPro.docx'
doc.save(out_file)
print('Document successfully generated and saved to:', out_file)
