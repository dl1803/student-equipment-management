using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public static class BangCotBaoCao
{
    private static readonly IReadOnlyDictionary<(string Loai, string KhoaJson), string> TieuDeEnTheoBaoCao =
        new Dictionary<(string Loai, string KhoaJson), string>
        {
            [(LoaiBaoCao.TinhTrangKho, "maLoai")] = "Type ID",
            [(LoaiBaoCao.TinhTrangKho, "tenLoai")] = "Equipment type",
            [(LoaiBaoCao.TinhTrangKho, "maPhong")] = "Room ID",
            [(LoaiBaoCao.TinhTrangKho, "tenPhong")] = "Room",
            [(LoaiBaoCao.TinhTrangKho, "soSanSang")] = "Available",
            [(LoaiBaoCao.TinhTrangKho, "soDangDuocMuon")] = "On loan",
            [(LoaiBaoCao.TinhTrangKho, "soDangBaoTriSuaChua")] = "Under maintenance or repair",
            [(LoaiBaoCao.TinhTrangKho, "soDaThanhLy")] = "Disposed",
            [(LoaiBaoCao.TinhTrangKho, "soDaBaoMat")] = "Reported lost",
            [(LoaiBaoCao.TinhTrangKho, "tong")] = "Total",

            [(LoaiBaoCao.QuaHan, "maPhieu")] = "Loan ID",
            [(LoaiBaoCao.QuaHan, "maSV")] = "Student ID",
            [(LoaiBaoCao.QuaHan, "hoTen")] = "Full name",
            [(LoaiBaoCao.QuaHan, "lop")] = "Class",
            [(LoaiBaoCao.QuaHan, "ngayGioMuon")] = "Checked out at",
            [(LoaiBaoCao.QuaHan, "ngayGioHenTra")] = "Due at",
            [(LoaiBaoCao.QuaHan, "soNgayTre")] = "Days overdue",
            [(LoaiBaoCao.QuaHan, "maThietBi")] = "Equipment ID",
            [(LoaiBaoCao.QuaHan, "tenThietBi")] = "Equipment name",
            [(LoaiBaoCao.QuaHan, "tenPhong")] = "Room",

            [(LoaiBaoCao.HuHongMat, "maThietBi")] = "Equipment ID",
            [(LoaiBaoCao.HuHongMat, "tenThietBi")] = "Equipment name",
            [(LoaiBaoCao.HuHongMat, "tenLoai")] = "Equipment type",
            [(LoaiBaoCao.HuHongMat, "tenPhong")] = "Room",
            [(LoaiBaoCao.HuHongMat, "ketQuaKiemTra")] = "Inspection result",
            [(LoaiBaoCao.HuHongMat, "tinhTrangKhiTra")] = "Condition on return",
            [(LoaiBaoCao.HuHongMat, "maPhieu")] = "Loan ID",
            [(LoaiBaoCao.HuHongMat, "maSV")] = "Student ID",
            [(LoaiBaoCao.HuHongMat, "hoTen")] = "Full name",
            [(LoaiBaoCao.HuHongMat, "ngayGioMuon")] = "Checked out at",
            [(LoaiBaoCao.HuHongMat, "ngayGioTraThucTe")] = "Returned at",
            [(LoaiBaoCao.HuHongMat, "maBienBan")] = "Violation record ID",

            [(LoaiBaoCao.TanSuatMuon, "maLoai")] = "Type ID",
            [(LoaiBaoCao.TanSuatMuon, "tenLoai")] = "Equipment type",
            [(LoaiBaoCao.TanSuatMuon, "soLuotMuon")] = "Times borrowed",
            [(LoaiBaoCao.TanSuatMuon, "soPhieuMuon")] = "Loan count",

            [(LoaiBaoCao.ViPhamSinhVien, "maSV")] = "Student ID",
            [(LoaiBaoCao.ViPhamSinhVien, "hoTen")] = "Full name",
            [(LoaiBaoCao.ViPhamSinhVien, "lop")] = "Class",
            [(LoaiBaoCao.ViPhamSinhVien, "soTraTre")] = "Late returns",
            [(LoaiBaoCao.ViPhamSinhVien, "soHuHong")] = "Damage incidents",
            [(LoaiBaoCao.ViPhamSinhVien, "soMat")] = "Losses",
            [(LoaiBaoCao.ViPhamSinhVien, "soKhongDenNhan")] = "Missed pickups",
            [(LoaiBaoCao.ViPhamSinhVien, "tongSoViPham")] = "Total violations",

            [(LoaiBaoCao.BaoTriThanhLy, "loaiBanGhi")] = "Record type",
            [(LoaiBaoCao.BaoTriThanhLy, "maThietBi")] = "Equipment ID",
            [(LoaiBaoCao.BaoTriThanhLy, "tenThietBi")] = "Equipment name",
            [(LoaiBaoCao.BaoTriThanhLy, "tenPhong")] = "Room",
            [(LoaiBaoCao.BaoTriThanhLy, "loaiThucHien")] = "Work type",
            [(LoaiBaoCao.BaoTriThanhLy, "ngayLap")] = "Created on",
            [(LoaiBaoCao.BaoTriThanhLy, "ngayHoanThanh")] = "Completed on",
            [(LoaiBaoCao.BaoTriThanhLy, "ketQuaBaoTri")] = "Outcome",
            [(LoaiBaoCao.BaoTriThanhLy, "noiDungThucHien")] = "Work performed",
            [(LoaiBaoCao.BaoTriThanhLy, "maQuyetDinh")] = "Disposal decision ID",
            [(LoaiBaoCao.BaoTriThanhLy, "ngayThanhLy")] = "Disposal date"
        };

    public static IReadOnlyList<CotBaoCao<DongBaoCaoTinhTrangKhoDto>> TinhTrangKho { get; } =
    [
        new("maLoai", "Mã loại", d => d.MaLoai),
        new("tenLoai", "Tên loại", d => d.TenLoai),
        new("maPhong", "Mã phòng", d => d.MaPhong),
        new("tenPhong", "Phòng", d => d.TenPhong),
        new("soSanSang", "Sẵn sàng", d => d.SoSanSang),
        new("soDangDuocMuon", "Đang mượn", d => d.SoDangDuocMuon),
        new("soDangBaoTriSuaChua", "Bảo trì/sửa chữa", d => d.SoDangBaoTriSuaChua),
        new("soDaThanhLy", "Đã thanh lý", d => d.SoDaThanhLy),
        new("soDaBaoMat", "Đã báo mất", d => d.SoDaBaoMat),
        new("tong", "Tổng", d => d.Tong)
    ];

    public static IReadOnlyList<CotBaoCao<DongBaoCaoQuaHanDto>> QuaHan { get; } =
    [
        new("maPhieu", "Mã phiếu mượn", d => d.MaPhieu),
        new("maSV", "MSSV", d => d.MaSV),
        new("hoTen", "Họ tên", d => d.HoTen),
        new("lop", "Lớp", d => d.Lop),
        new("ngayGioMuon", "Ngày giờ mượn", d => d.NgayGioMuon),
        new("ngayGioHenTra", "Hẹn trả", d => d.NgayGioHenTra),
        new("soNgayTre", "Số ngày trễ", d => d.SoNgayTre),
        new("maThietBi", "Mã thiết bị", d => d.MaThietBi),
        new("tenThietBi", "Tên thiết bị", d => d.TenThietBi),
        new("tenPhong", "Phòng", d => d.TenPhong)
    ];

    public static IReadOnlyList<CotBaoCao<DongBaoCaoHuHongMatDto>> HuHongMat { get; } =
    [
        new("maThietBi", "Mã thiết bị", d => d.MaThietBi),
        new("tenThietBi", "Tên thiết bị", d => d.TenThietBi),
        new("tenLoai", "Loại", d => d.TenLoai),
        new("tenPhong", "Phòng", d => d.TenPhong),
        new("ketQuaKiemTra", "Kết quả kiểm tra", d => d.KetQuaKiemTra),
        new("tinhTrangKhiTra", "Tình trạng khi trả", d => d.TinhTrangKhiTra),
        new("maPhieu", "Mã phiếu mượn", d => d.MaPhieu),
        new("maSV", "MSSV", d => d.MaSV),
        new("hoTen", "Họ tên", d => d.HoTen),
        new("ngayGioMuon", "Ngày giờ mượn", d => d.NgayGioMuon),
        new("ngayGioTraThucTe", "Ngày giờ trả", d => d.NgayGioTraThucTe),
        new("maBienBan", "Mã biên bản", d => d.MaBienBan)
    ];

    public static IReadOnlyList<CotBaoCao<DongBaoCaoTanSuatMuonDto>> TanSuatMuon { get; } =
    [
        new("maLoai", "Mã loại", d => d.MaLoai),
        new("tenLoai", "Tên loại", d => d.TenLoai),
        new("soLuotMuon", "Số lượt mượn", d => d.SoLuotMuon),
        new("soPhieuMuon", "Số phiếu mượn", d => d.SoPhieuMuon)
    ];

    public static IReadOnlyList<CotBaoCao<DongBaoCaoViPhamSinhVienDto>> ViPhamSinhVien { get; } =
    [
        new("maSV", "MSSV", d => d.MaSV),
        new("hoTen", "Họ tên", d => d.HoTen),
        new("lop", "Lớp", d => d.Lop),
        new("soTraTre", "Trả trễ", d => d.SoTraTre),
        new("soHuHong", "Hư hỏng", d => d.SoHuHong),
        new("soMat", "Mất", d => d.SoMat),
        new("soKhongDenNhan", "Không đến nhận", d => d.SoKhongDenNhan),
        new("tongSoViPham", "Tổng số vi phạm", d => d.TongSoViPham)
    ];

    public static IReadOnlyList<CotBaoCao<DongBaoCaoBaoTriThanhLyDto>> BaoTriThanhLy { get; } =
    [
        new("loaiBanGhi", "Loại bản ghi", d => d.LoaiBanGhi),
        new("maThietBi", "Mã thiết bị", d => d.MaThietBi),
        new("tenThietBi", "Tên thiết bị", d => d.TenThietBi),
        new("tenPhong", "Phòng", d => d.TenPhong),
        new("loaiThucHien", "Loại thực hiện", d => d.LoaiThucHien),
        new("ngayLap", "Ngày lập", d => d.NgayLap),
        new("ngayHoanThanh", "Ngày hoàn thành", d => d.NgayHoanThanh),
        new("ketQuaBaoTri", "Kết quả", d => d.KetQuaBaoTri),
        new("noiDungThucHien", "Nội dung thực hiện", d => d.NoiDungThucHien),
        new("maQuyetDinh", "Mã quyết định thanh lý", d => d.MaQuyetDinh),
        new("ngayThanhLy", "Ngày thanh lý", d => d.NgayThanhLy)
    ];

    public static IReadOnlyList<CotBaoCao<TDong>> LayCot<TDong>(
        string loai,
        IReadOnlyList<CotBaoCao<TDong>> cotGoc,
        NgonNguUngDung ngonNgu,
        out NgonNguUngDung ngonNguThucTe)
    {
        if (ngonNgu != NgonNguUngDung.En)
        {
            ngonNguThucTe = NgonNguUngDung.Vi;
            return cotGoc;
        }

        var ketQua = new CotBaoCao<TDong>[cotGoc.Count];
        for (var i = 0; i < cotGoc.Count; i++)
        {
            var cot = cotGoc[i];
            if (!TieuDeEnTheoBaoCao.TryGetValue((loai, cot.KhoaJson), out var tieuDeEn)
                || string.IsNullOrWhiteSpace(tieuDeEn))
            {
                ngonNguThucTe = NgonNguUngDung.Vi;
                return cotGoc;
            }

            ketQua[i] = new CotBaoCao<TDong>(cot.KhoaJson, tieuDeEn, cot.LayGiaTri);
        }

        ngonNguThucTe = NgonNguUngDung.En;
        return ketQua;
    }
}
