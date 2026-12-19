using System.Reflection;

namespace QuanLyMuonTra.ArchitectureTests;

public sealed class KienTrucModuleTests
{
    private const string TienToModule = "QuanLyMuonTra.Modules.";
    private const string HauToContracts = ".Contracts";
    private const string TenApi = "QuanLyMuonTra.Api";
    private const string TenInfrastructure = "QuanLyMuonTra.Infrastructure";
    private const string TenSharedKernel = "QuanLyMuonTra.SharedKernel";

    private static readonly IReadOnlyList<Assembly> TatCaAssemblyDuAn = TaiTatCaAssembly();

    private static readonly IReadOnlyList<Assembly> ModuleNghiepVu = TatCaAssemblyDuAn
        .Where(a => LaModuleChinh(a.GetName().Name!))
        .OrderBy(a => a.GetName().Name, StringComparer.Ordinal)
        .ToList();

    private static readonly IReadOnlyList<Assembly> ModuleContracts = TatCaAssemblyDuAn
        .Where(a => LaContracts(a.GetName().Name!))
        .OrderBy(a => a.GetName().Name, StringComparer.Ordinal)
        .ToList();

    [Fact]
    public void NapDuMuoiModuleVaContractsTrongSolution()
    {
        Assert.True(ModuleNghiepVu.Count >= 10, $"Số module chính nạp được: {ModuleNghiepVu.Count}");
        Assert.True(ModuleContracts.Count >= 10, $"Số assembly Contracts nạp được: {ModuleContracts.Count}");
    }

    [Fact]
    public void ModuleNghiepVu_KhongPhuThuocModuleKhacApiHoacInfrastructure()
    {
        var viPham = new List<string>();
        foreach (var module in ModuleNghiepVu)
        {
            var ten = module.GetName().Name!;
            foreach (var thamChieu in module.GetReferencedAssemblies())
            {
                var tenThamChieu = thamChieu.Name!;
                if (tenThamChieu == TenApi || tenThamChieu == TenInfrastructure)
                {
                    viPham.Add($"{ten} -> {tenThamChieu}");
                }
                else if (LaModuleChinh(tenThamChieu) && tenThamChieu != ten)
                {
                    viPham.Add($"{ten} -> {tenThamChieu} (phải đi qua Contracts)");
                }
            }
        }

        Assert.Empty(viPham);
    }

    [Fact]
    public void Contracts_KhongPhuThuocModuleNoiBoApiHoacInfrastructure()
    {
        var viPham = new List<string>();
        foreach (var contract in ModuleContracts)
        {
            var ten = contract.GetName().Name!;
            foreach (var thamChieu in contract.GetReferencedAssemblies())
            {
                var tenThamChieu = thamChieu.Name!;
                if (tenThamChieu == TenApi || tenThamChieu == TenInfrastructure || LaModuleChinh(tenThamChieu))
                {
                    viPham.Add($"{ten} -> {tenThamChieu}");
                }
            }
        }

        Assert.Empty(viPham);
    }

    [Fact]
    public void SharedKernel_KhongPhuThuocModuleInfrastructureHoacApi()
    {
        var sharedKernel = TatCaAssemblyDuAn.Single(a => a.GetName().Name == TenSharedKernel);
        var viPham = sharedKernel.GetReferencedAssemblies()
            .Select(r => r.Name!)
            .Where(ten => ten == TenApi || ten == TenInfrastructure || ten.StartsWith(TienToModule, StringComparison.Ordinal))
            .ToList();

        Assert.Empty(viPham);
    }

    [Fact]
    public void Infrastructure_KhongPhuThuocApiVaModuleNoiBo()
    {
        var infra = TatCaAssemblyDuAn.Single(a => a.GetName().Name == TenInfrastructure);
        var viPham = infra.GetReferencedAssemblies()
            .Select(r => r.Name!)
            .Where(ten => ten == TenApi || LaModuleChinh(ten))
            .ToList();

        Assert.Empty(viPham);
    }

    [Fact]
    public void DoThiPhuThuocGiuaCacModule_KhongCoChuTrinh()
    {
        var doThi = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var module in ModuleNghiepVu)
        {
            var tenModule = module.GetName().Name!;
            var danhSachKe = module.GetReferencedAssemblies()
                .Select(r => r.Name!)
                .Where(LaContracts)
                .Select(tenContract => tenContract[..^HauToContracts.Length])
                .Where(dich => dich != tenModule)
                .Distinct(StringComparer.Ordinal)
                .ToList();
            doThi[tenModule] = danhSachKe;
        }

        var trangThai = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var nut in doThi.Keys)
        {
            Assert.False(CoChuTrinh(nut, doThi, trangThai), $"Phát hiện chu trình phụ thuộc bắt đầu từ {nut}.");
        }
    }

    [Fact]
    public void TangDomain_KhongPhuThuocApplicationHoacInfrastructure()
    {
        var viPham = new List<string>();
        foreach (var module in ModuleNghiepVu)
        {
            foreach (var kieu in module.GetTypes().Where(t => LaNamespaceDomain(t.Namespace)))
            {
                foreach (var phuThuoc in LayCacKieuLienQuan(kieu))
                {
                    if (LaNamespaceApplicationHoacInfrastructure(phuThuoc.Namespace))
                    {
                        viPham.Add($"{kieu.FullName} -> {phuThuoc.FullName}");
                    }
                }
            }
        }

        Assert.Empty(viPham);
    }

    private static IReadOnlyList<Assembly> TaiTatCaAssembly()
    {
        var thuMuc = AppContext.BaseDirectory;
        var ketQua = new List<Assembly>();
        foreach (var tep in Directory.GetFiles(thuMuc, "QuanLyMuonTra*.dll"))
        {
            var ten = AssemblyName.GetAssemblyName(tep);
            if (ten.Name is not null && !ten.Name.EndsWith("Tests", StringComparison.Ordinal))
            {
                ketQua.Add(Assembly.Load(ten));
            }
        }

        return ketQua;
    }

    private static bool LaModuleChinh(string ten) =>
        ten.StartsWith(TienToModule, StringComparison.Ordinal) && !ten.EndsWith(HauToContracts, StringComparison.Ordinal);

    private static bool LaContracts(string ten) =>
        ten.StartsWith(TienToModule, StringComparison.Ordinal) && ten.EndsWith(HauToContracts, StringComparison.Ordinal);

    private static bool CoChuTrinh(
        string nut,
        Dictionary<string, List<string>> doThi,
        Dictionary<string, int> trangThai)
    {
        if (trangThai.TryGetValue(nut, out var tt))
        {
            return tt == 1;
        }

        trangThai[nut] = 1;
        if (doThi.TryGetValue(nut, out var ke))
        {
            foreach (var dich in ke)
            {
                if (CoChuTrinh(dich, doThi, trangThai))
                {
                    return true;
                }
            }
        }

        trangThai[nut] = 2;
        return false;
    }

    private static bool LaNamespaceDomain(string? ns) =>
        ns is not null && (ns.EndsWith(".Domain", StringComparison.Ordinal) || ns.Contains(".Domain.", StringComparison.Ordinal));

    private static bool LaNamespaceApplicationHoacInfrastructure(string? ns) =>
        ns is not null
        && (ns.EndsWith(".Application", StringComparison.Ordinal)
            || ns.Contains(".Application.", StringComparison.Ordinal)
            || ns.EndsWith(".Infrastructure", StringComparison.Ordinal)
            || ns.Contains(".Infrastructure.", StringComparison.Ordinal));

    private static IEnumerable<Type> LayCacKieuLienQuan(Type kieu)
    {
        if (kieu.BaseType is not null)
        {
            yield return kieu.BaseType;
        }

        foreach (var giaoDien in kieu.GetInterfaces())
        {
            yield return giaoDien;
        }

        const BindingFlags co = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (var field in kieu.GetFields(co))
        {
            yield return field.FieldType;
        }

        foreach (var prop in kieu.GetProperties(co))
        {
            yield return prop.PropertyType;
        }

        foreach (var ctor in kieu.GetConstructors(co))
        {
            foreach (var p in ctor.GetParameters())
            {
                yield return p.ParameterType;
            }
        }

        foreach (var method in kieu.GetMethods(co))
        {
            yield return method.ReturnType;
            foreach (var p in method.GetParameters())
            {
                yield return p.ParameterType;
            }
        }
    }
}

