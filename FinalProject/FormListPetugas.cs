using System;
using System.Data;
using System.Windows.Forms;

namespace FinalProject
{
    internal class FormListPetugas : ListFormBase
    {
        private readonly PetugasController ctrl = new PetugasController();

        public FormListPetugas()
            : base("Data Petugas", "Master petugas parkir - tambah, ubah, dan hapus data", "Cari kode atau nama", false)
        {
        }

        protected override DataTable AmbilData(string kataKunci)
        {
            return ctrl.Daftar(kataKunci);
        }

        protected override void BukaEntri(string kunci)
        {
            Petugas data = kunci == null ? null : ctrl.Ambil(kunci);
            using (FormEntriPetugas f = new FormEntriPetugas(data))
            {
                if (f.ShowDialog(this) == DialogResult.OK) MuatData();
            }
        }

        protected override void HapusData(string kunci)
        {
            ctrl.Hapus(kunci);
        }
    }
}
