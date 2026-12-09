using System.Text.RegularExpressions;
using QuanLyMuonTra.Modules.BaoTri.Domain;
using QuanLyMuonTra.Modules.DanhMuc.Domain;

namespace QuanLyMuonTra.UnitTests;

public class BonModuleEnumOpenApiTests
{
    [Fact]
    public void TinhTrangThietBi_KhopEnumOpenApi()
    {
        var tuMa = Enum.GetValues<TinhTrangThietBi>().Select(t => TinhTrangThietBiMa.ToMa(t)).ToList();

        Assert.Equal(
            DocGiaTriEnum("TinhTrangThietBi").Order(StringComparer.Ordinal).ToList(),
            tuMa.Order(StringComparer.Ordinal).ToList());
    }

    [Fact]
    public void LoaiThucHienBaoTri_KhopEnumOpenApi()
    {
        var tuMa = Enum.GetValues<LoaiThucHienBaoTri>().Select(l => LoaiThucHienBaoTriMa.ToMa(l)).ToList();
        var trongYaml = DocGiaTriEnum("LoaiThucHienBaoTri");

        Assert.Equal(trongYaml.Order(StringComparer.Ordinal).ToList(), tuMa.Order(StringComparer.Ordinal).ToList());
        foreach (var giaTri in trongYaml)
        {
            Assert.True(LoaiThucHienBaoTriMa.TryParse(giaTri, out var loai));
            Assert.Equal(giaTri, LoaiThucHienBaoTriMa.ToMa(loai));
        }
    }

    [Fact]
    public void KetQuaBaoTri_KhopEnumOpenApi()
    {
        var tuMa = new[] { KetQuaBaoTriMa.DuaVeSanSang, KetQuaBaoTriMa.DeXuatThanhLy };
        var trongYaml = DocGiaTriEnum("KetQuaBaoTri");

        Assert.Equal(trongYaml.Order(StringComparer.Ordinal).ToList(), tuMa.Order(StringComparer.Ordinal).ToList());
        Assert.All(trongYaml, giaTri => Assert.True(KetQuaBaoTriMa.HopLe(giaTri)));
        Assert.False(KetQuaBaoTriMa.HopLe("GIA_TRI_KHAC"));
    }

    private static List<string> DocGiaTriEnum(string ten)
    {
        var ketQua = new List<string>();
        var trongComponents = false;
        var trongSchemas = false;
        var dungSchema = false;
        var trongEnum = false;

        foreach (var d in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "openapi.yaml")))
        {
            if (d.Length > 0 && !char.IsWhiteSpace(d[0]))
            {
                trongComponents = d.StartsWith("components:", StringComparison.Ordinal);
                trongSchemas = false;
                dungSchema = false;
                trongEnum = false;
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
                trongEnum = false;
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
                trongEnum = false;
                continue;
            }

            if (!dungSchema)
            {
                continue;
            }

            if (Regex.IsMatch(d, @"^      enum:\s*$"))
            {
                trongEnum = true;
                continue;
            }

            if (trongEnum)
            {
                var khopGiaTri = Regex.Match(d, @"^      - (\S+)\s*$");
                if (khopGiaTri.Success)
                {
                    ketQua.Add(khopGiaTri.Groups[1].Value.Trim('\''));
                }
                else
                {
                    trongEnum = false;
                }
            }
        }

        return ketQua;
    }
}
