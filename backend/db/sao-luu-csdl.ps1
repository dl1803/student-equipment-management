param(
    [Parameter(Mandatory = $true)][string]$TenBienUri,
    [string]$ThuMucDich = (Join-Path $env:USERPROFILE 'sao-luu-quanly-muon-tra')
)

$ErrorActionPreference = 'Stop'
$uri = [Environment]::GetEnvironmentVariable($TenBienUri)
if ([string]::IsNullOrWhiteSpace($uri)) { throw "Bien moi truong $TenBienUri chua duoc dat." }

$cacSchema = 'tai_khoan', 'sinh_vien', 'danh_muc', 'quy_dinh', 'muon_tra', 'vi_pham', 'bao_tri', 'thong_bao', 'nhat_ky', 'luu_tru', 'truong_gia_lap'
New-Item -ItemType Directory -Force -Path $ThuMucDich | Out-Null
$tep = Join-Path $ThuMucDich ('csdl-' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '.dump')
$tepTam = "$tep.$([Guid]::NewGuid().ToString('N')).partial"

$doiSo = @('--format=custom', '--no-owner', "--file=$tepTam")
foreach ($s in $cacSchema) { $doiSo += "--schema=$s" }
$doiSo += $uri

try {
    & pg_dump @doiSo
    if ($LASTEXITCODE -ne 0) { throw "pg_dump that bai (ma $LASTEXITCODE)." }
    Move-Item -LiteralPath $tepTam -Destination $tep
}
finally {
    if (Test-Path -LiteralPath $tepTam) { Remove-Item -LiteralPath $tepTam }
}

$bam = (Get-FileHash -Algorithm SHA256 -Path $tep).Hash
"$bam  $(Split-Path $tep -Leaf)" | Set-Content -Path "$tep.sha256" -Encoding ascii
Write-Host "Da tao: $tep"
Write-Host "SHA-256: $bam"
