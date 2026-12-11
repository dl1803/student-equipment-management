// Bí danh kiểu từ hợp đồng API (ĐX-FC-02). Nguồn duy nhất là schema.d.ts sinh bởi `npm run gen:api`;
// không tự định nghĩa lại hình dạng yêu cầu hay phản hồi (FA 3.2). Thêm bí danh khi tính năng cần.
import type { components, operations, paths } from "./schema";

export type { components, operations, paths };

type Schemas = components["schemas"];

// Xác thực và phiên
export type VaiTro = Schemas["VaiTro"];
export type ThongTinToi = Schemas["ThongTinToi"];
export type TokenResponse = Schemas["TokenResponse"];
export type DangNhapNhanVienRequest = Schemas["DangNhapNhanVienRequest"];
export type LamMoiRequest = Schemas["LamMoiRequest"];
export type DangXuatRequest = Schemas["DangXuatRequest"];
export type PhongThietBi = Schemas["PhongThietBi"];

// Danh mục (SCR-QT-02, QT-03)
export type PhongThietBiRequest = Schemas["PhongThietBiRequest"];
export type PhongThietBiPage = Schemas["PhongThietBiPage"];
export type LoaiThietBi = Schemas["LoaiThietBi"];
export type LoaiThietBiTaoMoiRequest = Schemas["LoaiThietBiTaoMoiRequest"];
export type LoaiThietBiCapNhatRequest = Schemas["LoaiThietBiCapNhatRequest"];
export type LoaiThietBiPage = Schemas["LoaiThietBiPage"];

// Thiết bị và nhà cung cấp (SCR-QT-04)
export type ThietBi = Schemas["ThietBi"];
export type ThietBiPage = Schemas["ThietBiPage"];
export type ThietBiTaoMoiRequest = Schemas["ThietBiTaoMoiRequest"];
export type ThietBiCapNhatRequest = Schemas["ThietBiCapNhatRequest"];
export type GiaTriThietBiRequest = Schemas["GiaTriThietBiRequest"];
export type GiaTriThietBi = Schemas["GiaTriThietBi"];
export type NhaCungCap = Schemas["NhaCungCap"];
export type NhaCungCapPage = Schemas["NhaCungCapPage"];

// Ảnh (FA 3.9, 4.10)
export type GiaiDoanAnh = Schemas["GiaiDoanAnh"];
export type TaiAnhResponse = Schemas["TaiAnhResponse"];
export type AnhRef = Schemas["AnhRef"];

// Mã trạng thái (họ trạng thái theo DS 7.2, FC 3.5)
export type TinhTrangThietBi = Schemas["TinhTrangThietBi"];
export type TrangThaiPhieuYeuCauMuon = Schemas["TrangThaiPhieuYeuCauMuon"];

// Phiếu yêu cầu ở quầy (SCR-NV-02, NV-03)
export type PhieuYeuCauMuonQuay = Schemas["PhieuYeuCauMuonQuay"];
export type PhieuYeuCauMuonQuayPage = Schemas["PhieuYeuCauMuonQuayPage"];
export type KetQuaKiemTraPhieu = Schemas["KetQuaKiemTraPhieu"];
export type TuChoiRequest = Schemas["TuChoiRequest"];
export type KhaDungTheoLoai = Schemas["KhaDungTheoLoai"];
export type SinhVienTheInfo = Schemas["SinhVienTheInfo"];
export type KetQuaKiemTraNguon = Schemas["KetQuaKiemTraNguon"];
export type ViTriLayHang = Schemas["ViTriLayHang"];
export type KiemTraThietBiRequest = Schemas["KiemTraThietBiRequest"];
export type ThietBiKiemTra = Schemas["ThietBiKiemTra"];
export type ThietBiGiao = Schemas["ThietBiGiao"];
export type LapPhieuMuonRequest = Schemas["LapPhieuMuonRequest"];
export type PhieuMuonQuayTomTatPage = Schemas["PhieuMuonQuayTomTatPage"];
export type ChiTietPhieuMuon = Schemas["ChiTietPhieuMuon"];
export type KiemTraNguonRequest = Schemas["KiemTraNguonRequest"];
export type DangKyChoQuay = Schemas["DangKyChoQuay"];
export type DangKyChoQuayPage = Schemas["DangKyChoQuayPage"];
export type TraCuuThietBiItem = Schemas["TraCuuThietBiItem"];
export type TraCuuThietBiItemPage = Schemas["TraCuuThietBiItemPage"];
export type PhieuMuon = Schemas["PhieuMuon"];
export type PhieuMuonQuayTomTat = Schemas["PhieuMuonQuayTomTat"];
export type BanGiaoThietBi = Schemas["BanGiaoThietBi"];
export type DeXuatBienBan = Schemas["DeXuatBienBan"];
export type KhoanDeXuat = Schemas["KhoanDeXuat"];
export type LapBienBanRequest = Schemas["LapBienBanRequest"];
export type KhoanLapBienBan = Schemas["KhoanLapBienBan"];
export type BienBanViPham = Schemas["BienBanViPham"];
export type BienBanViPhamPage = Schemas["BienBanViPhamPage"];
export type XacNhanNhanDuResponse = Schemas["XacNhanNhanDuResponse"];
export type ChiTietBienBan = Schemas["ChiTietBienBan"];
export type DieuChinhBienBanRequest = Schemas["DieuChinhBienBanRequest"];
export type KhoanDieuChinh = Schemas["KhoanDieuChinh"];
export type ThietBiChoQuyetDinhThanhLy = Schemas["ThietBiChoQuyetDinhThanhLy"];
export type ThietBiChoQuyetDinhThanhLyPage =
  Schemas["ThietBiChoQuyetDinhThanhLyPage"];
export type LapQuyetDinhThanhLyRequest = Schemas["LapQuyetDinhThanhLyRequest"];
export type QuyetDinhThanhLy = Schemas["QuyetDinhThanhLy"];
export type ThietBiTomTat = Schemas["ThietBiTomTat"];
export type PhieuQuaHan30Ngay = Schemas["PhieuQuaHan30Ngay"];
export type PhieuQuaHan30NgayPage = Schemas["PhieuQuaHan30NgayPage"];
export type GhiKetQuaKiemTraRequest = Schemas["GhiKetQuaKiemTraRequest"];
export type KetQuaKiemTraThietBi = Schemas["KetQuaKiemTraThietBi"];
export type KhungPhat = Schemas["KhungPhat"];
export type KhungPhatPage = Schemas["KhungPhatPage"];
export type TrangThaiPhieuMuon = Schemas["TrangThaiPhieuMuon"];
export type TrangThaiDangKyCho = Schemas["TrangThaiDangKyCho"];
export type KetQuaKiemTra = Schemas["KetQuaKiemTra"];
export type TrangThaiBienBan = Schemas["TrangThaiBienBan"];
export type LoaiViPham = Schemas["LoaiViPham"];
export type TrangThaiHoc = Schemas["TrangThaiHoc"];
export type TrangThaiQuyenMuon = Schemas["TrangThaiQuyenMuon"];
export type TrangThaiKhoa = Schemas["TrangThaiKhoa"];
export type LoaiThucHienBaoTri = Schemas["LoaiThucHienBaoTri"];
export type KetQuaBaoTri = Schemas["KetQuaBaoTri"];
export type ThietBiDenHanBaoTri = Schemas["ThietBiDenHanBaoTri"];
export type ThietBiDenHanBaoTriPage = Schemas["ThietBiDenHanBaoTriPage"];
export type ThietBiChoTiepNhanSuaChua = Schemas["ThietBiChoTiepNhanSuaChua"];
export type ThietBiChoTiepNhanSuaChuaPage =
  Schemas["ThietBiChoTiepNhanSuaChuaPage"];
export type BaoTriSuaChua = Schemas["BaoTriSuaChua"];
export type LapBaoTriRequest = Schemas["LapBaoTriRequest"];
export type HoanThanhBaoTriRequest = Schemas["HoanThanhBaoTriRequest"];
export type NguonGiao = Schemas["LapPhieuMuonRequest"]["nguon"];
export type LoaiThongBao = Schemas["LoaiThongBao"];

// Báo cáo (SCR-QT-12)
export type LoaiBaoCao = Schemas["LoaiBaoCao"];
export type DinhDangBaoCao = Schemas["DinhDangBaoCao"];
export type BaoCaoJson = Schemas["BaoCaoJson"];
export type BaoCaoTinhTrangKhoDong = Schemas["BaoCaoTinhTrangKhoDong"];
export type BaoCaoQuaHanDong = Schemas["BaoCaoQuaHanDong"];
export type BaoCaoHuHongMatDong = Schemas["BaoCaoHuHongMatDong"];
export type BaoCaoTanSuatMuonDong = Schemas["BaoCaoTanSuatMuonDong"];
export type BaoCaoViPhamSinhVienDong = Schemas["BaoCaoViPhamSinhVienDong"];
export type BaoCaoBaoTriThanhLyDong = Schemas["BaoCaoBaoTriThanhLyDong"];

// Lỗi
export type MaLoi = Schemas["MaLoi"];
export type ProblemDetails = Schemas["ProblemDetails"];
export type ValidationProblemDetails = Schemas["ValidationProblemDetails"];
