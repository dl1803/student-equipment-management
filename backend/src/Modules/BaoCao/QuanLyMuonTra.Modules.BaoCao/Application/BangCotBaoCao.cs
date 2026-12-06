namespace QuanLyMuonTra.Modules.BaoCao.Application;

public static class BangCotBaoCao
{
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
}
