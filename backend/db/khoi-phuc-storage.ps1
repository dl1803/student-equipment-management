param(
    [Parameter(Mandatory = $true)][string]$ThuMucNguon,
    [string]$BucketDich = ''
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$goc = [Environment]::GetEnvironmentVariable('Supabase__Url')
$khoa = [Environment]::GetEnvironmentVariable('Supabase__ServiceRoleKey')
if ([string]::IsNullOrWhiteSpace($goc) -or [string]::IsNullOrWhiteSpace($khoa)) { throw 'Thieu Supabase__Url hoac Supabase__ServiceRoleKey.' }
$goc = $goc.TrimEnd('/')

$dsAnh = Import-Csv -Path (Join-Path $ThuMucNguon 'manifest.csv')
$headers = @{ Authorization = "Bearer $khoa"; apikey = $khoa }
$headersTai = @{ Authorization = "Bearer $khoa"; apikey = $khoa; 'x-upsert' = 'false' }
$loi = @()

foreach ($a in $dsAnh) {
    $bucket = $a.bucket
    $khoaDich = $a.khoa_luu_tru
    if ($BucketDich -ne '') {
        $bucket = $BucketDich
        $khoaDich = "$($a.bucket)/$($a.khoa_luu_tru)"
    }
    $tep = Join-Path $ThuMucNguon $a.ma_anh
    try {
        Invoke-RestMethod -Method Post -Uri "$goc/storage/v1/object/$bucket/$khoaDich" -Headers $headersTai -ContentType $a.loai_noi_dung -InFile $tep | Out-Null
        $ky = Invoke-RestMethod -Method Post -Uri "$goc/storage/v1/object/sign/$bucket/$khoaDich" -Headers $headers -ContentType 'application/json' -Body '{"expiresIn":600}'
        $tam = Join-Path $env:TEMP ('kiem-tra-' + $a.ma_anh)
        Invoke-WebRequest -Uri ("$goc/storage/v1" + $ky.signedURL) -OutFile $tam
        $bam = (Get-FileHash -Algorithm SHA256 -Path $tam).Hash
        Remove-Item $tam -Force
        if ($bam -ne $a.sha256) { $loi += "$($a.ma_anh) : SHA-256 khac manifest" }
    }
    catch {
        $loi += "$($a.ma_anh) : loi khi khoi phuc ($bucket/$khoaDich)"
    }
}

Write-Host "So anh da xu ly: $($dsAnh.Count)"
if ($loi.Count -gt 0) {
    $loi | ForEach-Object { Write-Host $_ }
    throw "Khoi phuc Storage co $($loi.Count) loi."
}
Write-Host 'Khoi phuc Storage xong, checksum khop manifest.'
