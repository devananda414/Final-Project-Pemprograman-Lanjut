using System;
using System.Data;
using System.Windows.Forms;

namespace FinalProject
{
    internal class FormListPetugas : ListFormBase
    {
        public FormListPetugas()
            : base("Data Petugas", "Master petugas parkir - tambah, ubah, dan hapus data", "Cari kode atau nama", false)
        {
        }

        protected override DataTable AmbilData(string kataKunci)
        {
            return ParkirDb.PetugasTable(kataKunci);
        }

        protected override void BukaEntri(string kunci)
        {
            Petugas data = kunci == null ? null : ParkirDb.GetPetugas(kunci);
            using (FormEntriPetugas f = new FormEntriPetugas(data))
            {
                if (f.ShowDialog(this) == DialogResult.OK) MuatData();
            }
        }

        protected override void HapusData(string kunci)
        {
            ParkirDb.HapusPetugas(kunci);
        }
    }
}
