param(
    [Parameter(Mandatory = $true)][string]$TepSaoLuu,
    [Parameter(Mandatory = $true)][string]$TenBienUriDich
)

$ErrorActionPreference = 'Stop'
$uri = [Environment]::GetEnvironmentVariable($TenBienUriDich)
if ([string]::IsNullOrWhiteSpace($uri)) { throw "Bien moi truong $TenBienUriDich chua duoc dat." }
if (-not (Test-Path $TepSaoLuu)) { throw "Khong thay tep sao luu $TepSaoLuu." }

$soSchema = (& psql -X -A -t -v ON_ERROR_STOP=1 -c "SELECT count(*) FROM pg_namespace WHERE nspname IN ('tai_khoan','sinh_vien','danh_muc','quy_dinh','muon_tra','vi_pham','bao_tri','thong_bao','nhat_ky','luu_tru','truong_gia_lap')" $uri)
if ($LASTEXITCODE -ne 0) { throw 'Khong ket noi duoc CSDL dich.' }
if ([int]($soSchema -join '').Trim() -ne 0) { throw 'CSDL dich da co schema ung dung. Chi khoi phuc vao CSDL trong.' }

$coRole = (& psql -X -A -t -v ON_ERROR_STOP=1 -c "SELECT count(*) FROM pg_roles WHERE rolname = 'app_backend'" $uri)
if ($LASTEXITCODE -ne 0) { throw 'Khong kiem tra duoc role app_backend.' }
if ([int]($coRole -join '').Trim() -eq 0) {
    & psql -X -v ON_ERROR_STOP=1 -c "CREATE ROLE app_backend NOLOGIN" $uri
    if ($LASTEXITCODE -ne 0) { throw 'Khong tao duoc role app_backend.' }
}

& pg_restore --no-owner --exit-on-error "--dbname=$uri" $TepSaoLuu
if ($LASTEXITCODE -ne 0) { throw "pg_restore that bai (ma $LASTEXITCODE)." }
Write-Host 'Khoi phuc xong.'
