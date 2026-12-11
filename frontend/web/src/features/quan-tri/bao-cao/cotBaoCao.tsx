// Cột của sáu báo cáo — SCR-QT-12 (UI-Screens 7.12). Sở hữu: Thịnh.
// Tên cột là tên hiển thị do UI-Screens quy định; tệp xlsx/csv do máy chủ tạo dùng cùng các cột.
// Mã ketQuaKiemTra, loaiThucHien, ketQuaBaoTri, loaiBanGhi hiển thị bằng nhãn tiếng Việt.
// Client không tính lại số liệu (số ngày trễ, tổng…): chỉ định dạng giá trị máy chủ trả về.
import type { ReactNode } from "react";
import type {
  BaoCaoBaoTriThanhLyDong,
  BaoCaoHuHongMatDong,
  BaoCaoJson,
  BaoCaoQuaHanDong,
  BaoCaoTanSuatMuonDong,
  BaoCaoTinhTrangKhoDong,
  BaoCaoViPhamSinhVienDong,
  LoaiBaoCao,
} from "@/shared/api/types";
import {
  formatNgay,
  formatNgayGio,
  GIA_TRI_THIEU,
} from "@/shared/format/formatThoiGian";
import { nhanTrangThai, thongTinNhanPhatSinh } from "@/shared/labels/trangThai";

export type CotBaoCao<T> = {
  khoa: string;
  tieuDe: string;
  hienThi: (dong: T) => ReactNode;
  canLe?: "right";
  khongXuongDong?: boolean;
};

export type CauHinhBaoCao<T = unknown> = {
  nhan: string;
  /** null: ảnh chụp hiện tại, không lọc theo thời gian. */
  mocLoc: string | null;
  dsCot: ReadonlyArray<CotBaoCao<T>>;
};

const ma = (v: string) => <span className="type-code">{v}</span>;
const chuoi = (v: string | null | undefined) =>
  v === null || v === undefined || v === "" ? GIA_TRI_THIEU : v;
const so = <T,>(
  khoa: string,
  tieuDe: string,
  lay: (d: T) => number,
): CotBaoCao<T> => ({
  khoa,
  tieuDe,
  canLe: "right",
  khongXuongDong: true,
  hienThi: (d) => lay(d),
});
const ngayGio = <T,>(
  khoa: string,
  tieuDe: string,
  lay: (d: T) => string | null | undefined,
): CotBaoCao<T> => ({
  khoa,
  tieuDe,
  khongXuongDong: true,
  hienThi: (d) => formatNgayGio(lay(d)),
});

const TINH_TRANG_KHO: CauHinhBaoCao<BaoCaoTinhTrangKhoDong> = {
  nhan: "Tình trạng thiết bị trong kho",
  mocLoc: null,
  dsCot: [
    { khoa: "maLoai", tieuDe: "Mã loại", hienThi: (d) => ma(d.maLoai) },
    { khoa: "tenLoai", tieuDe: "Tên loại", hienThi: (d) => d.tenLoai },
    { khoa: "maPhong", tieuDe: "Mã phòng", hienThi: (d) => ma(d.maPhong) },
    { khoa: "tenPhong", tieuDe: "Phòng", hienThi: (d) => d.tenPhong },
    so("soSanSang", "Sẵn sàng", (d) => d.soSanSang),
    so("soDangDuocMuon", "Đang mượn", (d) => d.soDangDuocMuon),
    so("soDangBaoTriSuaChua", "Bảo trì/sửa chữa", (d) => d.soDangBaoTriSuaChua),
    so("soDaThanhLy", "Đã thanh lý", (d) => d.soDaThanhLy),
    so("soDaBaoMat", "Đã báo mất", (d) => d.soDaBaoMat),
    so("tong", "Tổng", (d) => d.tong),
  ],
};

const QUA_HAN: CauHinhBaoCao<BaoCaoQuaHanDong> = {
  nhan: "Sinh viên mượn quá hạn",
  mocLoc: "ngày giờ hẹn trả",
  dsCot: [
    { khoa: "maPhieu", tieuDe: "Mã phiếu", hienThi: (d) => ma(d.maPhieu) },
    { khoa: "maSV", tieuDe: "Mã SV", hienThi: (d) => ma(d.maSV) },
    { khoa: "hoTen", tieuDe: "Họ tên", hienThi: (d) => d.hoTen },
    { khoa: "lop", tieuDe: "Lớp", hienThi: (d) => chuoi(d.lop) },
    ngayGio("ngayGioMuon", "Ngày giờ mượn", (d) => d.ngayGioMuon),
    ngayGio("ngayGioHenTra", "Ngày giờ hẹn trả", (d) => d.ngayGioHenTra),
    so("soNgayTre", "Số ngày trễ", (d) => d.soNgayTre),
    {
      khoa: "maThietBi",
      tieuDe: "Mã thiết bị",
      hienThi: (d) => ma(d.maThietBi),
    },
    {
      khoa: "tenThietBi",
      tieuDe: "Tên thiết bị",
      hienThi: (d) => d.tenThietBi,
    },
    { khoa: "tenPhong", tieuDe: "Phòng", hienThi: (d) => d.tenPhong },
  ],
};

const HU_HONG_MAT: CauHinhBaoCao<BaoCaoHuHongMatDong> = {
  nhan: "Thiết bị hư hỏng hoặc mất",
  mocLoc: "ngày giờ mượn của phiếu",
  dsCot: [
    {
      khoa: "maThietBi",
      tieuDe: "Mã thiết bị",
      hienThi: (d) => ma(d.maThietBi),
    },
    {
      khoa: "tenThietBi",
      tieuDe: "Tên thiết bị",
      hienThi: (d) => d.tenThietBi,
    },
    { khoa: "tenLoai", tieuDe: "Loại", hienThi: (d) => d.tenLoai },
    { khoa: "tenPhong", tieuDe: "Phòng", hienThi: (d) => d.tenPhong },
    {
      khoa: "ketQuaKiemTra",
      tieuDe: "Kết quả kiểm tra",
      hienThi: (d) => nhanTrangThai("KET_QUA_KIEM_TRA", d.ketQuaKiemTra),
    },
    {
      khoa: "tinhTrangKhiTra",
      tieuDe: "Tình trạng khi trả",
      hienThi: (d) => chuoi(d.tinhTrangKhiTra),
    },
    { khoa: "maPhieu", tieuDe: "Mã phiếu", hienThi: (d) => ma(d.maPhieu) },
    { khoa: "maSV", tieuDe: "Mã SV", hienThi: (d) => ma(d.maSV) },
    { khoa: "hoTen", tieuDe: "Họ tên", hienThi: (d) => d.hoTen },
    ngayGio("ngayGioMuon", "Ngày giờ mượn", (d) => d.ngayGioMuon),
    ngayGio(
      "ngayGioTraThucTe",
      "Ngày giờ trả thực tế",
      (d) => d.ngayGioTraThucTe,
    ),
    {
      khoa: "maBienBan",
      tieuDe: "Mã biên bản",
      hienThi: (d) => (d.maBienBan ? ma(d.maBienBan) : GIA_TRI_THIEU),
    },
  ],
};

const TAN_SUAT_MUON: CauHinhBaoCao<BaoCaoTanSuatMuonDong> = {
  nhan: "Tần suất mượn theo loại",
  mocLoc: "ngày giờ mượn của phiếu",
  dsCot: [
    { khoa: "maLoai", tieuDe: "Mã loại", hienThi: (d) => ma(d.maLoai) },
    { khoa: "tenLoai", tieuDe: "Tên loại", hienThi: (d) => d.tenLoai },
    so("soLuotMuon", "Số lượt mượn", (d) => d.soLuotMuon),
    so("soPhieuMuon", "Số phiếu mượn", (d) => d.soPhieuMuon),
  ],
};

const VI_PHAM_SINH_VIEN: CauHinhBaoCao<BaoCaoViPhamSinhVienDong> = {
  nhan: "Vi phạm theo sinh viên",
  mocLoc: "thời điểm ghi nhận vi phạm",
  dsCot: [
    { khoa: "maSV", tieuDe: "Mã SV", hienThi: (d) => ma(d.maSV) },
    { khoa: "hoTen", tieuDe: "Họ tên", hienThi: (d) => d.hoTen },
    { khoa: "lop", tieuDe: "Lớp", hienThi: (d) => chuoi(d.lop) },
    so("soTraTre", "Trả trễ", (d) => d.soTraTre),
    so("soHuHong", "Hư hỏng", (d) => d.soHuHong),
    so("soMat", "Mất", (d) => d.soMat),
    so("soKhongDenNhan", "Không đến nhận", (d) => d.soKhongDenNhan),
    so("tongSoViPham", "Tổng số vi phạm", (d) => d.tongSoViPham),
  ],
};

const BAO_TRI_THANH_LY: CauHinhBaoCao<BaoCaoBaoTriThanhLyDong> = {
  nhan: "Lịch sử bảo trì và thanh lý",
  mocLoc: "ngày lập (bảo trì) hoặc ngày thanh lý",
  dsCot: [
    {
      khoa: "loaiBanGhi",
      tieuDe: "Loại bản ghi",
      hienThi: (d) =>
        d.loaiBanGhi === "BAO_TRI" || d.loaiBanGhi === "THANH_LY"
          ? thongTinNhanPhatSinh(d.loaiBanGhi).nhan
          : String(d.loaiBanGhi),
    },
    {
      khoa: "maThietBi",
      tieuDe: "Mã thiết bị",
      hienThi: (d) => ma(d.maThietBi),
    },
    {
      khoa: "tenThietBi",
      tieuDe: "Tên thiết bị",
      hienThi: (d) => d.tenThietBi,
    },
    { khoa: "tenPhong", tieuDe: "Phòng", hienThi: (d) => d.tenPhong },
    {
      khoa: "loaiThucHien",
      tieuDe: "Loại thực hiện",
      hienThi: (d) =>
        d.loaiThucHien
          ? nhanTrangThai("LOAI_BAO_TRI", d.loaiThucHien)
          : GIA_TRI_THIEU,
    },
    ngayGio("ngayLap", "Ngày lập", (d) => d.ngayLap),
    ngayGio("ngayHoanThanh", "Ngày hoàn thành", (d) => d.ngayHoanThanh),
    {
      khoa: "ketQuaBaoTri",
      tieuDe: "Kết quả bảo trì",
      hienThi: (d) =>
        d.ketQuaBaoTri
          ? nhanTrangThai("KET_QUA_BAO_TRI", d.ketQuaBaoTri)
          : GIA_TRI_THIEU,
    },
    {
      khoa: "noiDungThucHien",
      tieuDe: "Nội dung thực hiện",
      hienThi: (d) => chuoi(d.noiDungThucHien),
    },
    {
      khoa: "maQuyetDinh",
      tieuDe: "Mã quyết định",
      hienThi: (d) => (d.maQuyetDinh ? ma(d.maQuyetDinh) : GIA_TRI_THIEU),
    },
    {
      khoa: "ngayThanhLy",
      tieuDe: "Ngày thanh lý",
      khongXuongDong: true,
      hienThi: (d) => formatNgay(d.ngayThanhLy),
    },
  ],
};

/** Thông tin cột không phụ thuộc kiểu dòng: đủ để dựng tiêu đề bảng khi chưa có dữ liệu. */
export type ThongTinCot = Omit<CotBaoCao<never>, "hienThi">;
export type ThongTinBaoCao = {
  nhan: string;
  mocLoc: string | null;
  dsCot: ReadonlyArray<ThongTinCot>;
};

const thongTin = <T,>({ nhan, mocLoc, dsCot }: CauHinhBaoCao<T>) => ({
  nhan,
  mocLoc,
  dsCot: dsCot.map(({ khoa, tieuDe, canLe, khongXuongDong }) => ({
    khoa,
    tieuDe,
    ...(canLe !== undefined ? { canLe } : {}),
    ...(khongXuongDong !== undefined ? { khongXuongDong } : {}),
  })),
});

const oCua = <T,>(c: CauHinhBaoCao<T>, ds: ReadonlyArray<T>) =>
  ds.map((d) => c.dsCot.map((cot) => cot.hienThi(d)));

/** Ô đã định dạng của từng dòng, cùng thứ tự với dsCot; phân nhánh theo loai (discriminator). */
export function oBaoCao(bc: BaoCaoJson): ReactNode[][] {
  switch (bc.loai) {
    case "tinh-trang-kho":
      return oCua(TINH_TRANG_KHO, bc.dsDong);
    case "qua-han":
      return oCua(QUA_HAN, bc.dsDong);
    case "hu-hong-mat":
      return oCua(HU_HONG_MAT, bc.dsDong);
    case "tan-suat-muon":
      return oCua(TAN_SUAT_MUON, bc.dsDong);
    case "vi-pham-sinh-vien":
      return oCua(VI_PHAM_SINH_VIEN, bc.dsDong);
    case "bao-tri-thanh-ly":
      return oCua(BAO_TRI_THANH_LY, bc.dsDong);
    default:
      return [];
  }
}

export const DS_LOAI_BAO_CAO: ReadonlyArray<LoaiBaoCao> = [
  "tinh-trang-kho",
  "qua-han",
  "hu-hong-mat",
  "tan-suat-muon",
  "vi-pham-sinh-vien",
  "bao-tri-thanh-ly",
];

export const CAU_HINH_BAO_CAO: Readonly<Record<LoaiBaoCao, ThongTinBaoCao>> = {
  "tinh-trang-kho": thongTin(TINH_TRANG_KHO),
  "qua-han": thongTin(QUA_HAN),
  "hu-hong-mat": thongTin(HU_HONG_MAT),
  "tan-suat-muon": thongTin(TAN_SUAT_MUON),
  "vi-pham-sinh-vien": thongTin(VI_PHAM_SINH_VIEN),
  "bao-tri-thanh-ly": thongTin(BAO_TRI_THANH_LY),
};
