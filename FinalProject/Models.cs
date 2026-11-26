namespace FinalProject
{
    internal class Petugas
    {
        public string Kode;
        public string Nama;
        public string Shift;
        public string Status;
    }

    internal class JenisKendaraan
    {
        public string Kode;
        public string Nama;
        public int TarifPerJam;
        public int KapasitasSlot;
        public string Keterangan;
    }

    internal class Kendaraan
    {
        public string Plat;
        public string KodeJenis;
        public string NamaJenis;
        public string Merk;
        public string Warna;
        public string StatusMember;
    }

    internal class TransaksiParkir
    {
        public string NoTiket;
        public string Plat;
        public string NamaJenis;
        public string KodePetugas;
        public string NamaPetugas;
        public string Tanggal;
        public string CheckIn;
        public string CheckOut;
        public string Status;
        public int Total;
        public int TarifPerJam;
    }
}
