using System;
using System.Data;
using System.Windows.Forms;

namespace FinalProject
{
    internal class FormListKendaraan : ListFormBase
    {
        public FormListKendaraan()
            : base("Data Kendaraan", "Master kendaraan terdaftar beserta jenis dan status member", "Cari plat atau merk", false)
        {
        }

        protected override DataTable AmbilData(string kataKunci)
        {
            return ParkirDb.KendaraanTable(kataKunci);
        }

        protected override void BukaEntri(string kunci)
        {
            Kendaraan data = kunci == null ? null : ParkirDb.GetKendaraan(kunci);
            using (FormEntriKendaraan f = new FormEntriKendaraan(data))
            {
                if (f.ShowDialog(this) == DialogResult.OK) MuatData();
            }
        }

        protected override void HapusData(string kunci)
        {
            ParkirDb.HapusKendaraan(kunci);
        }
    }
}
