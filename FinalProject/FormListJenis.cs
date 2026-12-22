using System;
using System.Data;
using System.Windows.Forms;

namespace FinalProject
{
    internal class FormListJenis : ListFormBase
    {
        private readonly JenisController ctrl = new JenisController();

        public FormListJenis()
            : base("Data Jenis & Tarif", "Master jenis kendaraan, tarif per jam, dan kapasitas slot", "Cari kode atau jenis", false)
        {
        }

        protected override DataTable AmbilData(string kataKunci)
        {
            return ctrl.Daftar(kataKunci);
        }

        protected override void BukaEntri(string kunci)
        {
            JenisKendaraan data = kunci == null ? null : ctrl.Ambil(kunci);
            using (FormEntriJenis f = new FormEntriJenis(data))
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
