param(
    [Parameter(Mandatory = $true)][string]$TenBienUri
)

$ErrorActionPreference = 'Stop'

$uri = [Environment]::GetEnvironmentVariable($TenBienUri)
if ([string]::IsNullOrWhiteSpace($uri)) {
    throw "Bien moi truong $TenBienUri chua duoc dat."
}

$thuMucTep = Join-Path (Split-Path -Parent $PSScriptRoot) 'tests\QuanLyMuonTra.IntegrationTests\BaoCao'
$cacTep = @(
    'D17-N-du-lieu-thu-kho.sql',
    'D17-N-du-lieu-thu-qua-han.sql',
    'D18-N-du-lieu-thu.sql',
    'D19-N-du-lieu-thu-vi-pham.sql',
    'D19-N-du-lieu-thu-bao-tri.sql'
) | ForEach-Object { Join-Path $thuMucTep $_ }

foreach ($tep in $cacTep) {
    if (-not (Test-Path -LiteralPath $tep -PathType Leaf)) {
        throw "Khong thay tep $tep."
    }
}

$sqlBoSung = "INSERT INTO danh_muc.lich_su_gia_tri (ma_lich_su, ma_thiet_bi, gia_tri) SELECT gen_random_uuid(), ma_thiet_bi, 1000000 FROM danh_muc.thiet_bi WHERE ma_thiet_bi LIKE 'D17-TB-%' OR ma_thiet_bi LIKE 'D18-TB-%'"

$env:PGCLIENTENCODING = 'UTF8'

$daCo = & psql -X -A -t -v ON_ERROR_STOP=1 "--dbname=$uri" -c "SELECT (SELECT count(*) FROM danh_muc.thiet_bi) + (SELECT count(*) FROM muon_tra.phieu_muon)"
if ($LASTEXITCODE -ne 0) {
    throw 'Khong ket noi duoc CSDL dich.'
}
if (([string]($daCo -join '')).Trim() -ne '0') {
    throw 'CSDL dich da co thiet bi hoac phieu muon. Chi nap vao CSDL nghiem thu moi, chua co du lieu.'
}

$doiSo = @('-X', '-q', '--single-transaction', '-v', 'ON_ERROR_STOP=1', "--dbname=$uri")
foreach ($tep in $cacTep) {
    $doiSo += '-f'
    $doiSo += $tep
}
$doiSo += '-c'
$doiSo += $sqlBoSung

& psql @doiSo
if ($LASTEXITCODE -ne 0) {
    throw "psql nap du lieu that bai (ma $LASTEXITCODE)."
}

Write-Host 'Da nap bo du lieu nghiem thu bao cao.'
