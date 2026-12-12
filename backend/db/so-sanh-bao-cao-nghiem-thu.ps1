param(
    [Parameter(Mandatory = $true)][string]$UrlApi,
    [Parameter(Mandatory = $true)][string]$TenDangNhap,
    [Parameter(Mandatory = $true)][string]$TenBienMatKhau
)

$ErrorActionPreference = 'Stop'

$matKhau = [Environment]::GetEnvironmentVariable($TenBienMatKhau)
if ([string]::IsNullOrEmpty($matKhau)) {
    throw "Bien moi truong $TenBienMatKhau chua duoc dat."
}

$UrlApi = $UrlApi.TrimEnd('/')
$thuMucKetQua = Join-Path $PSScriptRoot 'seed-demo\D30-N-ket-qua-chuan'
$thuMucTam = Join-Path ([IO.Path]::GetTempPath()) 'd30n-so-sanh'
New-Item -ItemType Directory -Force -Path $thuMucTam | Out-Null
Add-Type -AssemblyName System.IO.Compression.FileSystem

$bodyDangNhap = @{ tenDangNhap = $TenDangNhap; matKhau = $matKhau } | ConvertTo-Json
$dangNhap = Invoke-RestMethod -Method Post -Uri "$UrlApi/api/v1/auth/nhan-vien/dang-nhap" -ContentType 'application/json' -Body $bodyDangNhap
$tieuDe = @{ Authorization = "Bearer $($dangNhap.accessToken)" }

function SoNgayTre($hen, $moc) {
    $gioVn = [TimeSpan]::FromHours(7)
    $soNgay = [int]($moc.ToOffset($gioVn).Date - $hen.ToOffset($gioVn).Date).TotalDays
    return [string][Math]::Max(1, $soNgay)
}

function DemHangXlsx($tep) {
    $zip = [IO.Compression.ZipFile]::OpenRead($tep)
    try {
        $muc = $zip.Entries | Where-Object { $_.FullName -eq 'xl/worksheets/sheet1.xml' } | Select-Object -First 1
        if ($null -eq $muc) {
            throw 'Khong thay xl/worksheets/sheet1.xml trong tep xlsx.'
        }
        $doc = New-Object IO.StreamReader($muc.Open())
        try {
            $xml = $doc.ReadToEnd()
        }
        finally {
            $doc.Dispose()
        }
        return ([regex]::Matches($xml, '<(?:x:)?row[\s>]')).Count
    }
    finally {
        $zip.Dispose()
    }
}

function SoSanhCsv($tep, $kyVong, $tieuDeKyVong, $loai, $truoc, $sau) {
    $dongDau = @(Get-Content -LiteralPath $tep -Encoding UTF8 -TotalCount 1)
    if ($dongDau.Count -eq 0 -or [string]::IsNullOrWhiteSpace($dongDau[0])) {
        return 'tep csv rong, thieu dong tieu de'
    }
    $tieuDeThucTe = $dongDau[0].TrimStart([char]0xFEFF)
    if ($tieuDeThucTe -ne $tieuDeKyVong) {
        return "sai tieu de csv: '$tieuDeThucTe', ky vong '$tieuDeKyVong'"
    }
    $thucTe = @(Import-Csv -LiteralPath $tep -Encoding UTF8)
    if ($thucTe.Count -ne $kyVong.Count) {
        return "so dong $($thucTe.Count), ky vong $($kyVong.Count)"
    }
    for ($i = 0; $i -lt $kyVong.Count; $i++) {
        $a = @($thucTe[$i].PSObject.Properties | ForEach-Object { [string]$_.Value })
        $e = @($kyVong[$i].PSObject.Properties | ForEach-Object { [string]$_.Value })
        if ($a.Count -ne $e.Count) {
            return "dong $($i + 1): so cot $($a.Count), ky vong $($e.Count)"
        }
        for ($c = 0; $c -lt $e.Count; $c++) {
            if ($loai -eq 'qua-han' -and $c -eq 6) {
                $hen = [DateTimeOffset]::Parse($e[5], [Globalization.CultureInfo]::InvariantCulture)
                $chapNhan = @((SoNgayTre $hen $truoc), (SoNgayTre $hen $sau))
                if ($chapNhan -notcontains $a[$c]) {
                    return "dong $($i + 1) cot $($c + 1): '$($a[$c])', ky vong mot trong $($chapNhan -join ', ')"
                }
                continue
            }
            if ($a[$c] -ne $e[$c]) {
                return "dong $($i + 1) cot $($c + 1): '$($a[$c])', ky vong '$($e[$c])'"
            }
        }
    }
    return ''
}

$cacLoai = @('tinh-trang-kho', 'qua-han', 'hu-hong-mat', 'tan-suat-muon', 'vi-pham-sinh-vien', 'bao-tri-thanh-ly')
$cacBien = @{
    V0 = @('', '')
    V1 = @('2026-11-14', '2026-11-15')
    V2 = @('2030-01-01', '2030-01-31')
}
$soKhongDat = 0
$soKiemTra = 0

foreach ($loai in $cacLoai) {
    foreach ($bien in @('V0', 'V1', 'V2')) {
        if ($loai -eq 'tinh-trang-kho' -and $bien -ne 'V0') {
            continue
        }
        $tu = $cacBien[$bien][0]
        $den = $cacBien[$bien][1]
        $tepMauTieuDe = Join-Path $thuMucKetQua "$loai.V0.csv"
        if (-not (Test-Path -LiteralPath $tepMauTieuDe -PathType Leaf)) {
            throw "Khong thay tep mau tieu de $tepMauTieuDe."
        }
        $tieuDeKyVong = (@(Get-Content -LiteralPath $tepMauTieuDe -Encoding UTF8 -TotalCount 1))[0].TrimStart([char]0xFEFF)
        $kyVong = @()
        if ($bien -ne 'V2') {
            $tepKyVong = Join-Path $thuMucKetQua "$loai.$bien.csv"
            if (-not (Test-Path -LiteralPath $tepKyVong -PathType Leaf)) {
                throw "Khong thay tep ky vong $tepKyVong."
            }
            $kyVong = @(Import-Csv -LiteralPath $tepKyVong -Encoding UTF8)
        }
        foreach ($dinhDang in @('json', 'csv', 'xlsx')) {
            $uri = "$UrlApi/api/v1/quan-tri/bao-cao/${loai}?dinhDang=$dinhDang"
            if ($tu -ne '') {
                $uri = "$uri&tuNgay=$tu&denNgay=$den"
            }
            $truoc = [DateTimeOffset]::UtcNow
            $loi = ''
            try {
                if ($dinhDang -eq 'json') {
                    $json = Invoke-RestMethod -Method Get -Uri $uri -Headers $tieuDe
                    if ($null -eq $json -or -not ($json.PSObject.Properties.Name -contains 'dsDong') -or -not ($json.dsDong -is [System.Array])) {
                        $loi = 'json thieu truong dsDong hoac dsDong khong phai mang'
                    }
                    else {
                        $soDong = @($json.dsDong).Count
                        if ($soDong -ne $kyVong.Count) {
                            $loi = "so dong $soDong, ky vong $($kyVong.Count)"
                        }
                    }
                }
                else {
                    $tep = Join-Path $thuMucTam "$loai.$bien.$dinhDang"
                    Invoke-WebRequest -Method Get -Uri $uri -Headers $tieuDe -OutFile $tep -UseBasicParsing | Out-Null
                    $sau = [DateTimeOffset]::UtcNow
                    if ($dinhDang -eq 'csv') {
                        $loi = SoSanhCsv $tep $kyVong $tieuDeKyVong $loai $truoc $sau
                    }
                    else {
                        $soHang = (DemHangXlsx $tep) - 1
                        if ($soHang -ne $kyVong.Count) {
                            $loi = "so dong du lieu $soHang, ky vong $($kyVong.Count)"
                        }
                    }
                }
            }
            catch {
                $loi = $_.Exception.Message
            }
            $soKiemTra++
            if ($loi -eq '') {
                Write-Host "DAT       $loai $bien $dinhDang"
            }
            else {
                $soKhongDat++
                Write-Host "KHONG DAT $loai $bien $dinhDang : $loi"
            }
        }
    }
}

Write-Host "Tong: $soKiemTra phep kiem, $soKhongDat khong dat."
if ($soKhongDat -gt 0) {
    exit 1
}
