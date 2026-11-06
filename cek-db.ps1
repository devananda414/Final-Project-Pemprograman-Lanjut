param(
    [string]$Db = "$PSScriptRoot\FinalProject\bin\Debug\parkir.db"
)

if (-not (Test-Path $Db)) {
    Write-Host "Database belum ada: $Db" -ForegroundColor Yellow
    Write-Host "Jalankan aplikasi dulu (FinalProject.exe)."
    exit 1
}

$dir = Split-Path $Db
Add-Type -Path (Join-Path $dir "System.Data.SQLite.dll")

$conn = New-Object System.Data.SQLite.SQLiteConnection("Data Source=$Db;Version=3;")
$conn.Open()
$cmd = $conn.CreateCommand()
$cmd.CommandText = "SELECT Id, Petugas, NoTiket, Plat, Tanggal, CheckIn, CheckOut, Jenis, Total FROM Transaksi ORDER BY Id"

$tabel = New-Object System.Data.DataTable
$tabel.Load($cmd.ExecuteReader())

$tabel | Format-Table -AutoSize
$total = ($tabel | Measure-Object Total -Sum).Sum
if ($null -eq $total) { $total = 0 }
Write-Host ("Jumlah transaksi : " + $tabel.Rows.Count)
Write-Host ("Total pendapatan : Rp " + $total.ToString("N0"))

$conn.Close()
