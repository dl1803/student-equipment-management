param(
    [Parameter(Mandatory = $true)][string]$TenBienUri,
    [Parameter(Mandatory = $true)][string]$ThuMucDich
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$uri = [Environment]::GetEnvironmentVariable($TenBienUri)
$goc = [Environment]::GetEnvironmentVariable('Supabase__Url')
$khoa = [Environment]::GetEnvironmentVariable('Supabase__ServiceRoleKey')
if ([string]::IsNullOrWhiteSpace($uri) -or [string]::IsNullOrWhiteSpace($goc) -or [string]::IsNullOrWhiteSpace($khoa)) {
    throw 'Thieu bien moi truong (URI CSDL, Supabase__Url, Supabase__ServiceRoleKey).'
}
$goc = $goc.TrimEnd('/')

$tab = [string][char]9
$dong = & psql -X -A -t -F $tab -v ON_ERROR_STOP=1 -c "SELECT ma_anh, bucket, khoa_luu_tru, loai_noi_dung, kich_thuoc FROM luu_tru.anh_tai_len ORDER BY ma_anh" $uri
if ($LASTEXITCODE -ne 0) { throw 'Khong doc duoc luu_tru.anh_tai_len.' }

New-Item -ItemType Directory -Force -Path $ThuMucDich | Out-Null
$headers = @{ Authorization = "Bearer $khoa"; apikey = $khoa }
$manifest = @()
$loi = @()

foreach ($d in $dong) {
    if ([string]::IsNullOrWhiteSpace($d)) { continue }
    $c = $d -split $tab
    $maAnh = $c[0]; $bucket = $c[1]; $khoaLuuTru = $c[2]; $loai = $c[3]; $kichThuoc = [int64]$c[4]
    $tepDich = Join-Path $ThuMucDich $maAnh
    try {
        $ky = Invoke-RestMethod -Method Post -Uri "$goc/storage/v1/object/sign/$bucket/$khoaLuuTru" -Headers $headers -ContentType 'application/json' -Body '{"expiresIn":600}'
        Invoke-WebRequest -Uri ("$goc/storage/v1" + $ky.signedURL) -OutFile $tepDich
    }
    catch {
        $loi += "$maAnh : khong tai duoc ($bucket/$khoaLuuTru)"
        continue
    }
    $kichThuocTep = (Get-Item $tepDich).Length
    if ($kichThuocTep -ne $kichThuoc) { $loi += "$maAnh : kich thuoc tep $kichThuocTep khac CSDL $kichThuoc" }
    $manifest += [pscustomobject]@{
        ma_anh = $maAnh; bucket = $bucket; khoa_luu_tru = $khoaLuuTru; loai_noi_dung = $loai
        kich_thuoc_csdl = $kichThuoc; kich_thuoc_tep = $kichThuocTep
        sha256 = (Get-FileHash -Algorithm SHA256 -Path $tepDich).Hash
    }
}

$manifest | Export-Csv -Path (Join-Path $ThuMucDich 'manifest.csv') -NoTypeInformation -Encoding UTF8
Write-Host "So anh trong manifest: $($manifest.Count)"
if ($loi.Count -gt 0) {
    $loi | ForEach-Object { Write-Host $_ }
    throw "Sao luu Storage co $($loi.Count) loi."
}
Write-Host 'Sao luu Storage xong, khong loi.'
