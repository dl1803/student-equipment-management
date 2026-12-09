using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using QuanLyMuonTra.Modules.BaoCao.Application;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

public class BaoCaoOpenApiSchemaTests
{
    private static readonly string[] KhoaTrenCung = ["loai", "tuNgay", "denNgay", "taoLuc", "dsDong"];
    private static readonly string[] KhoaBatBuocTrenCung = ["loai", "taoLuc", "dsDong"];

    [Fact]
    public void UC16_SauLoaiBaoCao_SchemaOpenApiKhopCotVaDtoTrongMa()
    {
        var saiLech = new List<string>();

        DoiChieu("BaoCaoTinhTrangKho", LoaiBaoCao.TinhTrangKho, BangCotBaoCao.TinhTrangKho, saiLech);
        DoiChieu("BaoCaoQuaHan", LoaiBaoCao.QuaHan, BangCotBaoCao.QuaHan, saiLech);
        DoiChieu("BaoCaoHuHongMat", LoaiBaoCao.HuHongMat, BangCotBaoCao.HuHongMat, saiLech);
        DoiChieu("BaoCaoTanSuatMuon", LoaiBaoCao.TanSuatMuon, BangCotBaoCao.TanSuatMuon, saiLech);
        DoiChieu("BaoCaoViPhamSinhVien", LoaiBaoCao.ViPhamSinhVien, BangCotBaoCao.ViPhamSinhVien, saiLech);
        DoiChieu("BaoCaoBaoTriThanhLy", LoaiBaoCao.BaoTriThanhLy, BangCotBaoCao.BaoTriThanhLy, saiLech);

        Assert.Empty(saiLech);
    }

    [Fact]
    public void UC16_LoaiVaDinhDangBaoCao_KhopEnumOpenApi()
    {
        Assert.Equal(
            DocSchema("LoaiBaoCao").GiaTri.Order(StringComparer.Ordinal).ToList(),
            LoaiBaoCao.TatCa.Order(StringComparer.Ordinal).ToList());
        Assert.Equal(
            DocSchema("DinhDangBaoCao").GiaTri.Order(StringComparer.Ordinal).ToList(),
            Enum.GetNames<DinhDangBaoCao>().Select(t => t.ToLowerInvariant()).Order(StringComparer.Ordinal).ToList());
    }

    private static void DoiChieu<TDong>(
        string tenSchema,
        string loai,
        IReadOnlyList<CotBaoCao<TDong>> cacCot,
        List<string> saiLech)
    {
        var schemaDong = DocSchema(tenSchema + "Dong");
        var khoaYaml = schemaDong.ThuocTinh.Select(t => t.Ten).ToList();
        var khoaCot = cacCot.Select(c => c.KhoaJson).ToList();

        if (!khoaCot.SequenceEqual(khoaYaml))
        {
            saiLech.Add($"{loai}: cột mã nguồn [{string.Join(",", khoaCot)}], openapi.yaml [{string.Join(",", khoaYaml)}]");
        }

        var nguCanhNull = new NullabilityInfoContext();
        var cacThuocTinhDto = typeof(TDong).GetProperties();
        var khoaDto = cacThuocTinhDto.Select(p => HoaThanhThuong(p.Name)).ToList();

        if (!khoaDto.Order(StringComparer.Ordinal).SequenceEqual(khoaYaml.Order(StringComparer.Ordinal)))
        {
            saiLech.Add($"{loai}: DTO [{string.Join(",", khoaDto)}], openapi.yaml [{string.Join(",", khoaYaml)}]");
        }

        foreach (var thuocTinhDto in cacThuocTinhDto)
        {
            var ten = HoaThanhThuong(thuocTinhDto.Name);
            var yaml = schemaDong.ThuocTinh.FirstOrDefault(t => t.Ten == ten);
            if (yaml is null)
            {
                continue;
            }

            var (kieu, dinhDang) = KieuOpenApi(thuocTinhDto.PropertyType);
            if (yaml.Kieu != kieu || yaml.DinhDang != dinhDang)
            {
                saiLech.Add($"{loai}.{ten}: kiểu mã nguồn {kieu}/{dinhDang}, openapi.yaml {yaml.Kieu}/{yaml.DinhDang}");
            }

            var choPhepNull = Nullable.GetUnderlyingType(thuocTinhDto.PropertyType) is not null
                || nguCanhNull.Create(thuocTinhDto).ReadState == NullabilityState.Nullable;
            if (yaml.ChoPhepNull != choPhepNull)
            {
                saiLech.Add($"{loai}.{ten}: nullable mã nguồn {choPhepNull}, openapi.yaml {yaml.ChoPhepNull}");
            }

            if (schemaDong.BatBuoc.Contains(ten) == choPhepNull)
            {
                saiLech.Add($"{loai}.{ten}: required openapi.yaml {schemaDong.BatBuoc.Contains(ten)} mâu thuẫn với nullable {choPhepNull}");
            }
        }

        var schemaGoc = DocSchema(tenSchema);
        if (!schemaGoc.ThuocTinh.Select(t => t.Ten).SequenceEqual(KhoaTrenCung))
        {
            saiLech.Add($"{loai}: khóa cấp trên của openapi.yaml [{string.Join(",", schemaGoc.ThuocTinh.Select(t => t.Ten))}]");
        }

        if (!schemaGoc.BatBuoc.Order(StringComparer.Ordinal).SequenceEqual(KhoaBatBuocTrenCung.Order(StringComparer.Ordinal)))
        {
            saiLech.Add($"{loai}: required cấp trên của openapi.yaml [{string.Join(",", schemaGoc.BatBuoc)}]");
        }

        var json = GhiJsonBaoCao.Ghi(
            loai,
            null,
            null,
            new DateTimeOffset(2026, 12, 9, 0, 0, 0, TimeSpan.Zero),
            cacCot,
            Array.Empty<TDong>());
        using var tai = JsonDocument.Parse(json);
        var khoaThat = tai.RootElement.EnumerateObject().Select(p => p.Name).ToList();
        if (!khoaThat.SequenceEqual(KhoaTrenCung))
        {
            saiLech.Add($"{loai}: JSON thật có khóa cấp trên [{string.Join(",", khoaThat)}]");
        }

        if (tai.RootElement.GetProperty("loai").GetString() != loai)
        {
            saiLech.Add($"{loai}: giá trị loai trong JSON khác {loai}");
        }
    }

    private static string HoaThanhThuong(string ten) => char.ToLowerInvariant(ten[0]) + ten[1..];

    private static (string Kieu, string? DinhDang) KieuOpenApi(Type kieu)
    {
        var goc = Nullable.GetUnderlyingType(kieu) ?? kieu;
        if (goc == typeof(int))
        {
            return ("integer", null);
        }

        if (goc == typeof(string))
        {
            return ("string", null);
        }

        if (goc == typeof(Guid))
        {
            return ("string", "uuid");
        }

        if (goc == typeof(DateTimeOffset))
        {
            return ("string", "date-time");
        }

        if (goc == typeof(DateOnly))
        {
            return ("string", "date");
        }

        return ("?" + goc.Name, null);
    }

    private static SchemaOpenApi DocSchema(string ten)
    {
        var ketQua = new SchemaOpenApi();
        var trongComponents = false;
        var trongSchemas = false;
        var dungSchema = false;
        string? pha = null;
        ThuocTinhOpenApi? hienTai = null;

        foreach (var d in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "openapi.yaml")))
        {
            if (d.Length > 0 && !char.IsWhiteSpace(d[0]))
            {
                trongComponents = d.StartsWith("components:", StringComparison.Ordinal);
                trongSchemas = false;
                dungSchema = false;
                continue;
            }

            if (!trongComponents)
            {
                continue;
            }

            var khopMuc = Regex.Match(d, @"^  (\w+):\s*$");
            if (khopMuc.Success)
            {
                trongSchemas = khopMuc.Groups[1].Value == "schemas";
                dungSchema = false;
                continue;
            }

            if (!trongSchemas)
            {
                continue;
            }

            var khopSchema = Regex.Match(d, @"^    (\w+):\s*$");
            if (khopSchema.Success)
            {
                dungSchema = khopSchema.Groups[1].Value == ten;
                pha = null;
                hienTai = null;
                continue;
            }

            if (!dungSchema)
            {
                continue;
            }

            var khopPha = Regex.Match(d, @"^      (\w+):");
            if (khopPha.Success)
            {
                pha = khopPha.Groups[1].Value;
                continue;
            }

            if (pha == "properties")
            {
                var khopTen = Regex.Match(d, @"^        (\w+):\s*$");
                if (khopTen.Success)
                {
                    hienTai = new ThuocTinhOpenApi(khopTen.Groups[1].Value);
                    ketQua.ThuocTinh.Add(hienTai);
                    continue;
                }

                var khopGiaTri = Regex.Match(d, @"^          (type|format): (\S+)\s*$");
                if (khopGiaTri.Success && hienTai is not null)
                {
                    if (khopGiaTri.Groups[1].Value == "type")
                    {
                        hienTai.Kieu = khopGiaTri.Groups[2].Value;
                    }
                    else
                    {
                        hienTai.DinhDang = khopGiaTri.Groups[2].Value;
                    }

                    continue;
                }

                if (Regex.IsMatch(d, @"^          nullable: true\s*$") && hienTai is not null)
                {
                    hienTai.ChoPhepNull = true;
                }
            }
            else if (pha == "required")
            {
                var khopBatBuoc = Regex.Match(d, @"^      - (\w+)\s*$");
                if (khopBatBuoc.Success)
                {
                    ketQua.BatBuoc.Add(khopBatBuoc.Groups[1].Value);
                }
            }
            else if (pha == "enum")
            {
                var khopGiaTriEnum = Regex.Match(d, @"^      - (\S+)\s*$");
                if (khopGiaTriEnum.Success)
                {
                    ketQua.GiaTri.Add(khopGiaTriEnum.Groups[1].Value.Trim('\''));
                }
            }
        }

        return ketQua;
    }

    private sealed class ThuocTinhOpenApi(string ten)
    {
        public string Ten { get; } = ten;

        public string? Kieu { get; set; }

        public string? DinhDang { get; set; }

        public bool ChoPhepNull { get; set; }
    }

    private sealed class SchemaOpenApi
    {
        public List<ThuocTinhOpenApi> ThuocTinh { get; } = [];

        public List<string> BatBuoc { get; } = [];

        public List<string> GiaTri { get; } = [];
    }
}
