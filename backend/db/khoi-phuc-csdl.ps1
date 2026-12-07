param(
    [Parameter(Mandatory = $true)][string]$TepSaoLuu,
    [Parameter(Mandatory = $true)][string]$TenBienUriDich
)

$ErrorActionPreference = 'Stop'
$uri = [Environment]::GetEnvironmentVariable($TenBienUriDich)
if ([string]::IsNullOrWhiteSpace($uri)) { throw "Bien moi truong $TenBienUriDich chua duoc dat." }
if (-not (Test-Path -LiteralPath $TepSaoLuu -PathType Leaf)) { throw "Khong thay tep sao luu $TepSaoLuu." }

$csdlTrong = (& psql -X -A -t -v ON_ERROR_STOP=1 -c "SELECT to_regclass('public.lich_su_migration') IS NULL AND NOT EXISTS (SELECT 1 FROM pg_namespace WHERE nspname IN ('tai_khoan','sinh_vien','danh_muc','quy_dinh','muon_tra','vi_pham','bao_tri','thong_bao','nhat_ky','luu_tru','truong_gia_lap'))" $uri)
if ($LASTEXITCODE -ne 0) { throw 'Khong ket noi duoc CSDL dich.' }
if (($csdlTrong -join '').Trim() -ne 't') { throw 'CSDL dich da co schema ung dung hoac bang lich su migration. Chi khoi phuc vao CSDL trong.' }

$coRole = (& psql -X -A -t -v ON_ERROR_STOP=1 -c "SELECT count(*) FROM pg_roles WHERE rolname = 'app_backend'" $uri)
if ($LASTEXITCODE -ne 0) { throw 'Khong kiem tra duoc role app_backend.' }
if ([int]($coRole -join '').Trim() -eq 0) {
    & psql -X -v ON_ERROR_STOP=1 -c "CREATE ROLE app_backend NOLOGIN" $uri
    if ($LASTEXITCODE -ne 0) { throw 'Khong tao duoc role app_backend.' }
}

if ([IO.Path]::GetExtension($TepSaoLuu) -eq '.sql') {
    & psql -X -q --single-transaction -v ON_ERROR_STOP=1 "--dbname=$uri" "--file=$TepSaoLuu"
    if ($LASTEXITCODE -ne 0) { throw "psql khoi phuc that bai (ma $LASTEXITCODE)." }
}
else {
    & pg_restore --no-owner --single-transaction "--dbname=$uri" $TepSaoLuu
    if ($LASTEXITCODE -ne 0) { throw "pg_restore that bai (ma $LASTEXITCODE)." }
}
Write-Host 'Khoi phuc xong.'
