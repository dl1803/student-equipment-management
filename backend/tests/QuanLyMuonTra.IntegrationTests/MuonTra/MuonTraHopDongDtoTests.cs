using System.Reflection;
using System.Text;
using System.Text.Json;
using QuanLyMuonTra.Api.MuonTra;
using QuanLyMuonTra.IntegrationTests.Contracts;
using QuanLyMuonTra.Modules.DanhMuc.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Application;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public class MuonTraHopDongDtoTests
{
    private static readonly (string Schema, Type Dto)[] CacCapPhanHoi =
    [
        ("TraCuuThietBiItem", typeof(TraCuuThietBiItemDto)),
        ("TraCuuThietBiChiTiet", typeof(TraCuuThietBiChiTietDto)),
        ("AnhRef", typeof(AnhRefDto)),
        ("AnhRef", typeof(QuanLyMuonTra.SharedKernel.AnhRefDto)),
        ("PhieuYeuCauMuon", typeof(PhieuYeuCauMuonDto)),
        ("PhieuYeuCauMuonQuay", typeof(PhieuYeuCauMuonQuayDto)),
        ("LoaiVaSoLuong", typeof(LoaiVaSoLuongDto)),
        ("SinhVienTomTat", typeof(SinhVienTomTatDto)),
        ("LyDo", typeof(LyDoDto)),
        ("KhaDungTheoLoai", typeof(KhaDungTheoLoaiDto)),
        ("KetQuaKiemTraPhieu", typeof(KetQuaKiemTraPhieuDto)),
        ("DangKyCho", typeof(DangKyChoSvDto)),
        ("DangKyChoQuay", typeof(DangKyChoQuayDto)),
        ("PhieuMuonTomTat", typeof(PhieuMuonTomTatDto)),
        ("PhieuMuon", typeof(PhieuMuonDayDuDto)),
        ("PhieuMuonSV", typeof(PhieuMuonSvDto)),
        ("PhieuMuonQuayTomTat", typeof(PhieuMuonQuayTomTatDto)),
        ("ChiTietPhieuMuon", typeof(ChiTietPhieuMuonDayDuDto)),
        ("BienBanViPham", typeof(BienBanViPhamDto)),
        ("ChiTietBienBan", typeof(ChiTietBienBanDto)),
        ("PhieuQuaHan30Ngay", typeof(PhieuQuaHan30NgayDto)),
        ("ThietBiTomTat", typeof(ThietBiTomTatDto)),
        ("BanGiaoThietBi", typeof(BanGiaoThietBiDto)),
        ("KetQuaKiemTraNguon", typeof(KetQuaKiemTraNguonDto)),
        ("ViTriLayHang", typeof(ViTriLayHangDto)),
        ("ThietBiKiemTra", typeof(ThietBiKiemTraDto)),
        ("LoaiThietBiTomTat", typeof(LoaiThietBiTomTatDto)),
        ("PhongThietBi", typeof(PhongThietBiDto))
    ];

    private static readonly (string Trang, string PhanTu)[] CacCapTrang =
    [
        ("TraCuuThietBiItemPage", "TraCuuThietBiItem"),
        ("PhieuYeuCauMuonPage", "PhieuYeuCauMuon"),
        ("PhieuYeuCauMuonQuayPage", "PhieuYeuCauMuonQuay"),
        ("DangKyChoPage", "DangKyCho"),
        ("DangKyChoQuayPage", "DangKyChoQuay"),
        ("PhieuMuonTomTatPage", "PhieuMuonTomTat"),
        ("PhieuMuonQuayTomTatPage", "PhieuMuonQuayTomTat"),
        ("PhieuQuaHan30NgayPage", "PhieuQuaHan30Ngay"),
        ("PhongThietBiPage", "PhongThietBi"),
        ("LoaiThietBiTomTatPage", "LoaiThietBiTomTat")
    ];

    private static readonly (string Schema, Type Request)[] CacCapYeuCau =
    [
        ("GuiYeuCauMuonRequest", typeof(GuiYeuCauMuonRequest)),
        ("LoaiVaSoLuongRequest", typeof(LoaiVaSoLuongRequest)),
        ("TuChoiRequest", typeof(TuChoiRequest)),
        ("DangKyChoRequest", typeof(DangKyChoRequest)),
        ("KiemTraThietBiRequest", typeof(KiemTraThietBiRequest)),
        ("GhiKetQuaKiemTraRequest", typeof(GhiKetQuaKiemTraRequest)),
        ("KetQuaKiemTraThietBi", typeof(KetQuaKiemTraThietBiRequest)),
        ("ThietBiGiao", typeof(ThietBiGiaoRequest))
    ];

    [Fact]
    public void DtoPhanHoi_KhopSchemaOpenApi_VeTenTruongKhaNangRongVaKieu()
    {
        var luocDo = LuocDoOpenApi.Hien;
        var loi = new List<string>();

        foreach (var (tenSchema, kieuDto) in CacCapPhanHoi)
        {
            SoSanhPhanHoi(luocDo, tenSchema, kieuDto, loi);
        }

        Assert.True(loi.Count == 0, string.Join(Environment.NewLine, loi));
    }

    [Fact]
    public void PhanTrang_KhopKetQuaPhanTrangChuanVaPhanTuDanhSach()
    {
        var luocDo = LuocDoOpenApi.Hien;
        var loi = new List<string>();
        var tenTrongMa = typeof(KetQuaPhanTrang<>)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => JsonNamingPolicy.CamelCase.ConvertName(p.Name))
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.Equal("danhSach,kichThuoc,tongSo,trang", string.Join(',', tenTrongMa));

        foreach (var (tenTrang, tenPhanTu) in CacCapTrang)
        {
            var phang = luocDo.Phang(tenTrang);
            var tenYaml = phang.Truong.Keys.Order(StringComparer.Ordinal).ToList();
            if (!tenYaml.SequenceEqual(tenTrongMa))
            {
                loi.Add($"{tenTrang}: trường YAML [{string.Join(", ", tenYaml)}] khác KetQuaPhanTrang [{string.Join(", ", tenTrongMa)}]");
            }

            foreach (var ten in tenTrongMa.Where(t => !phang.BatBuoc.Contains(t)))
            {
                loi.Add($"{tenTrang}: '{ten}' luôn có trong JSON nhưng YAML không bắt buộc");
            }

            if (!phang.Truong.TryGetValue("danhSach", out var danhSach) || danhSach.RefPhanTu != tenPhanTu)
            {
                loi.Add($"{tenTrang}: danhSach phải là mảng {tenPhanTu}");
            }
        }

        Assert.True(loi.Count == 0, string.Join(Environment.NewLine, loi));
    }

    [Fact]
    public void DtoYeuCau_KhopTenTruongVaTruongBatBuocTrongYaml()
    {
        var luocDo = LuocDoOpenApi.Hien;
        var loi = new List<string>();

        foreach (var (tenSchema, kieuRequest) in CacCapYeuCau)
        {
            var phang = luocDo.Phang(tenSchema);
            var tenTrongMa = kieuRequest
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(p => JsonNamingPolicy.CamelCase.ConvertName(p.Name))
                .ToHashSet(StringComparer.Ordinal);

            foreach (var ten in phang.Truong.Keys.Where(k => !tenTrongMa.Contains(k)))
            {
                loi.Add($"{tenSchema}: YAML có '{ten}' nhưng {kieuRequest.Name} không có thuộc tính");
            }

            foreach (var ten in tenTrongMa.Where(t => !phang.Truong.ContainsKey(t)))
            {
                loi.Add($"{tenSchema}: {kieuRequest.Name} có '{ten}' nhưng YAML không khai báo");
            }
        }

        Assert.True(loi.Count == 0, string.Join(Environment.NewLine, loi));
    }

    [Theory]
    [InlineData("KiemTraNguonRequest", typeof(KiemTraNguonRequest))]
    [InlineData("LapPhieuMuonRequest", typeof(LapPhieuMuonRequest))]
    public void OneOfDiscriminator_KhopHangSoNguonVaTruongCuaRecordPhang(string tenSchema, Type kieuRequest)
    {
        var luocDo = LuocDoOpenApi.Hien;
        var schema = luocDo.Schema(tenSchema);
        var loi = new List<string>();

        if (schema.TenPhanBiet != "nguon")
        {
            loi.Add($"{tenSchema}: discriminator.propertyName là '{schema.TenPhanBiet}', kỳ vọng 'nguon'");
        }

        var hangSo = kieuRequest
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!)
            .Order(StringComparer.Ordinal)
            .ToList();
        var khoaAnhXa = schema.AnhXaPhanBiet.Keys.Order(StringComparer.Ordinal).ToList();
        if (!hangSo.SequenceEqual(khoaAnhXa))
        {
            loi.Add($"{tenSchema}: hằng số nguồn trong mã [{string.Join(", ", hangSo)}] khác mapping YAML [{string.Join(", ", khoaAnhXa)}]");
        }

        var tenTrongMa = kieuRequest
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => JsonNamingPolicy.CamelCase.ConvertName(p.Name))
            .ToHashSet(StringComparer.Ordinal);
        var hopTruongYaml = new HashSet<string>(StringComparer.Ordinal);

        foreach (var (giaTriNguon, tenBienThe) in schema.AnhXaPhanBiet)
        {
            if (!schema.OneOf.Contains(tenBienThe))
            {
                loi.Add($"{tenSchema}: mapping '{giaTriNguon}' trỏ {tenBienThe} nhưng không nằm trong oneOf");
            }

            var bienThe = luocDo.Phang(tenBienThe);
            if (!bienThe.Truong.TryGetValue("nguon", out var truongNguon)
                || truongNguon.GiaTriEnum.Count != 1
                || truongNguon.GiaTriEnum[0] != giaTriNguon)
            {
                loi.Add($"{tenBienThe}: trường nguon phải là enum một giá trị '{giaTriNguon}'");
            }

            hopTruongYaml.UnionWith(bienThe.Truong.Keys);
            foreach (var ten in bienThe.BatBuoc.Where(b => !tenTrongMa.Contains(b)))
            {
                loi.Add($"{tenBienThe}: trường bắt buộc '{ten}' không có trong {kieuRequest.Name}");
            }
        }

        if (!hopTruongYaml.SetEquals(tenTrongMa))
        {
            loi.Add($"{tenSchema}: hợp các biến thể YAML [{string.Join(", ", hopTruongYaml.Order(StringComparer.Ordinal))}] khác thuộc tính record phẳng [{string.Join(", ", tenTrongMa.Order(StringComparer.Ordinal))}]");
        }

        Assert.True(loi.Count == 0, string.Join(Environment.NewLine, loi));
    }

    [Fact]
    public void Enum_TrangThaiVaKetQuaKiemTra_KhopEnumTrongMaVaHangSoRequest()
    {
        var luocDo = LuocDoOpenApi.Hien;
        var loi = new List<string>();
        (string Schema, Type KieuEnum)[] cacCap =
        [
            ("TrangThaiPhieuYeuCauMuon", typeof(QuanLyMuonTra.Modules.MuonTra.Domain.TrangThaiYeuCauMuon)),
            ("TrangThaiPhieuMuon", typeof(QuanLyMuonTra.Modules.MuonTra.Domain.TrangThaiPhieuMuon)),
            ("TrangThaiDangKyCho", typeof(QuanLyMuonTra.Modules.MuonTra.Domain.TrangThaiDangKyCho)),
            ("KetQuaKiemTra", typeof(QuanLyMuonTra.Modules.MuonTra.Domain.KetQuaKiemTra))
        ];

        foreach (var (tenSchema, kieuEnum) in cacCap)
        {
            var yaml = luocDo.Schema(tenSchema).GiaTriEnum.Order(StringComparer.Ordinal).ToList();
            var trongMa = Enum.GetNames(kieuEnum).Select(ChuyenSangMa).Order(StringComparer.Ordinal).ToList();
            if (!yaml.SequenceEqual(trongMa))
            {
                loi.Add($"{tenSchema}: YAML [{string.Join(", ", yaml)}] khác enum {kieuEnum.Name} [{string.Join(", ", trongMa)}]");
            }
        }

        var ketQuaYaml = luocDo.Schema("KetQuaKiemTra").GiaTriEnum.Order(StringComparer.Ordinal).ToList();
        var ketQuaTrongChiTiet = luocDo.Schema("ChiTietPhieuMuon").Truong["ketQuaKiemTra"].GiaTriEnum.Order(StringComparer.Ordinal).ToList();
        if (!ketQuaYaml.SequenceEqual(ketQuaTrongChiTiet))
        {
            loi.Add($"ChiTietPhieuMuon.ketQuaKiemTra [{string.Join(", ", ketQuaTrongChiTiet)}] khác schema KetQuaKiemTra [{string.Join(", ", ketQuaYaml)}]");
        }

        var hangSoRequest = typeof(KetQuaKiemTraThietBiRequest)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!)
            .Order(StringComparer.Ordinal)
            .ToList();
        if (!ketQuaYaml.SequenceEqual(hangSoRequest))
        {
            loi.Add($"KetQuaKiemTraThietBiRequest [{string.Join(", ", hangSoRequest)}] khác schema KetQuaKiemTra [{string.Join(", ", ketQuaYaml)}]");
        }

        Assert.True(loi.Count == 0, string.Join(Environment.NewLine, loi));
    }

    [Fact]
    public void CamelCase_MaSV_GiuNguyenChuHoaSauTienToVaGhiNullRaJson()
    {
        Assert.Equal("maSV", JsonNamingPolicy.CamelCase.ConvertName("MaSV"));

        var json = JsonSerializer.Serialize(
            new SinhVienTomTatDto("D27V-SV", "Sinh viên D27-V", null),
            new JsonSerializerOptions(JsonSerializerDefaults.Web));
        using var tai = JsonDocument.Parse(json);

        Assert.Equal("D27V-SV", tai.RootElement.GetProperty("maSV").GetString());
        Assert.False(tai.RootElement.TryGetProperty("maSv", out _));
        Assert.Equal(JsonValueKind.Null, tai.RootElement.GetProperty("lop").ValueKind);
    }

    private static void SoSanhPhanHoi(LuocDoOpenApi luocDo, string tenSchema, Type kieuDto, List<string> loi)
    {
        var phang = luocDo.Phang(tenSchema);
        var nhanDienNull = new NullabilityInfoContext();
        var tenTrongMa = new HashSet<string>(StringComparer.Ordinal);

        foreach (var thuocTinh in kieuDto.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (thuocTinh.GetCustomAttribute<System.Text.Json.Serialization.JsonIgnoreAttribute>() is not null)
            {
                continue;
            }

            var tenJson = JsonNamingPolicy.CamelCase.ConvertName(thuocTinh.Name);
            tenTrongMa.Add(tenJson);
            if (!phang.Truong.TryGetValue(tenJson, out var truong))
            {
                loi.Add($"{tenSchema}: {kieuDto.FullName}.{thuocTinh.Name} sinh JSON '{tenJson}' nhưng YAML không khai báo");
                continue;
            }

            var choPhepNullTrongMa = Nullable.GetUnderlyingType(thuocTinh.PropertyType) is not null
                || (!thuocTinh.PropertyType.IsValueType
                    && nhanDienNull.Create(thuocTinh).ReadState == NullabilityState.Nullable);
            if (choPhepNullTrongMa != truong.ChoPhepNull)
            {
                loi.Add($"{tenSchema}.{tenJson}: mã cho phép null={choPhepNullTrongMa}, YAML nullable={truong.ChoPhepNull}");
            }

            if (!choPhepNullTrongMa && !phang.BatBuoc.Contains(tenJson))
            {
                loi.Add($"{tenSchema}.{tenJson}: mã luôn ghi trường này nhưng YAML không đưa vào required");
            }

            var loiKieu = KiemTraKieu(luocDo, thuocTinh.PropertyType, truong);
            if (loiKieu is not null)
            {
                loi.Add($"{tenSchema}.{tenJson}: {loiKieu}");
            }
        }

        foreach (var ten in phang.Truong.Keys.Where(k => !tenTrongMa.Contains(k)))
        {
            loi.Add($"{tenSchema}: YAML có '{ten}' nhưng {kieuDto.FullName} không có thuộc tính");
        }
    }

    private static string? KiemTraKieu(LuocDoOpenApi luocDo, Type kieuTrongMa, TruongLuocDo truong)
    {
        var goc = Nullable.GetUnderlyingType(kieuTrongMa) ?? kieuTrongMa;

        if (truong.Kieu == "array")
        {
            return goc != typeof(string) && typeof(System.Collections.IEnumerable).IsAssignableFrom(goc)
                ? null
                : $"YAML là array nhưng mã là {goc.Name}";
        }

        if (truong.Ref is not null)
        {
            if (luocDo.Schema(truong.Ref).Kieu == "string")
            {
                return goc == typeof(string) ? null : $"YAML tham chiếu enum chuỗi {truong.Ref} nhưng mã là {goc.Name}";
            }

            return goc.IsClass && goc != typeof(string) ? null : $"YAML tham chiếu object {truong.Ref} nhưng mã là {goc.Name}";
        }

        return truong.Kieu switch
        {
            "string" when truong.DinhDang == "uuid" => goc == typeof(Guid) ? null : $"YAML uuid nhưng mã là {goc.Name}",
            "string" when truong.DinhDang == "date-time" => goc == typeof(DateTimeOffset) ? null : $"YAML date-time nhưng mã là {goc.Name}",
            "string" => goc == typeof(string) ? null : $"YAML string nhưng mã là {goc.Name}",
            "integer" => goc == typeof(int) || goc == typeof(long) ? null : $"YAML integer nhưng mã là {goc.Name}",
            "boolean" => goc == typeof(bool) ? null : $"YAML boolean nhưng mã là {goc.Name}",
            _ => null
        };
    }

    private static string ChuyenSangMa(string ten)
    {
        var ketQua = new StringBuilder();
        for (var i = 0; i < ten.Length; i++)
        {
            if (i > 0 && char.IsUpper(ten[i]))
            {
                ketQua.Append('_');
            }

            ketQua.Append(char.ToUpperInvariant(ten[i]));
        }

        return ketQua.ToString();
    }
}
