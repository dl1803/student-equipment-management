param(
    [Parameter(Mandatory = $true)][string]$TenBienUri,
    [string]$ThuMucDich = (Join-Path $env:USERPROFILE 'sao-luu-quanly-muon-tra')
)

$ErrorActionPreference = 'Stop'
$uri = [Environment]::GetEnvironmentVariable($TenBienUri)
if ([string]::IsNullOrWhiteSpace($uri)) { throw "Bien moi truong $TenBienUri chua duoc dat." }

$cacSchema = 'tai_khoan', 'sinh_vien', 'danh_muc', 'quy_dinh', 'muon_tra', 'vi_pham', 'bao_tri', 'thong_bao', 'nhat_ky', 'luu_tru', 'truong_gia_lap'
$ThuMucDich = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($ThuMucDich)
New-Item -ItemType Directory -Force -Path $ThuMucDich | Out-Null
$tep = Join-Path $ThuMucDich ('csdl-' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '.sql')
$tepTam = "$tep.$([Guid]::NewGuid().ToString('N')).partial"
$tepLichSu = "$tepTam.lich-su"

# pg_dump bo qua --schema khi co --table. Hai lan dump dung cung snapshot de
# luu lich su cung phien ban voi luoc do ma van gioi han cac doi tuong trong public.
$cauHinhPsql = New-Object System.Diagnostics.ProcessStartInfo
$cauHinhPsql.FileName = (Get-Command psql -CommandType Application).Source
$uriDaThoat = $uri -replace '(\\*)"', '$1$1\"' -replace '(\\+)$', '$1$1'
$cauHinhPsql.Arguments = "-X -qAt -w -v ON_ERROR_STOP=1 --dbname=`"$uriDaThoat`""
$cauHinhPsql.UseShellExecute = $false
$cauHinhPsql.CreateNoWindow = $true
$cauHinhPsql.RedirectStandardInput = $true
$cauHinhPsql.RedirectStandardOutput = $true

$phienSnapshot = [System.Diagnostics.Process]::Start($cauHinhPsql)

try {
    $phienSnapshot.StandardInput.WriteLine('BEGIN ISOLATION LEVEL REPEATABLE READ READ ONLY;')
    $phienSnapshot.StandardInput.WriteLine("SELECT pg_export_snapshot(), to_regclass('public.lich_su_migration') IS NOT NULL;")
    $phienSnapshot.StandardInput.Flush()
    $snapshot = $phienSnapshot.StandardOutput.ReadLine()
    if ($snapshot -notmatch '^([0-9A-Fa-f-]+)\|([tf])$') { throw 'Khong lay duoc snapshot PostgreSQL.' }
    $idSnapshot = $Matches[1]
    $coLichSu = $Matches[2] -eq 't'

    $doiSo = @('--format=plain', '--no-owner', "--snapshot=$idSnapshot", "--file=$tepTam")
    foreach ($s in $cacSchema) { $doiSo += "--schema=$s" }
    $doiSo += $uri
    & pg_dump @doiSo
    if ($LASTEXITCODE -ne 0) { throw "pg_dump that bai (ma $LASTEXITCODE)." }

    if ($coLichSu) {
        & pg_dump --format=plain --no-owner "--snapshot=$idSnapshot" '--table=public.lich_su_migration' "--file=$tepLichSu" $uri
        if ($LASTEXITCODE -ne 0) { throw "pg_dump lich su that bai (ma $LASTEXITCODE)." }

        $nguon = [IO.File]::OpenRead($tepLichSu)
        try {
            $dich = [IO.File]::Open($tepTam, [IO.FileMode]::Append)
            try { $nguon.CopyTo($dich) } finally { $dich.Dispose() }
        }
        finally { $nguon.Dispose() }
    }

    Move-Item -LiteralPath $tepTam -Destination $tep
}
finally {
    $phienSnapshot.StandardInput.Close()
    $phienSnapshot.WaitForExit()
    $phienSnapshot.Dispose()
    if (Test-Path -LiteralPath $tepTam) { Remove-Item -LiteralPath $tepTam }
    if (Test-Path -LiteralPath $tepLichSu) { Remove-Item -LiteralPath $tepLichSu }
}

$bam = (Get-FileHash -Algorithm SHA256 -Path $tep).Hash
"$bam  $(Split-Path $tep -Leaf)" | Set-Content -Path "$tep.sha256" -Encoding ascii
Write-Host "Da tao: $tep"
Write-Host "SHA-256: $bam"
