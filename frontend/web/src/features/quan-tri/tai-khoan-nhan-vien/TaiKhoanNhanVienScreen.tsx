"use client";

// SCR-QT-09 Tài khoản nhân viên
// Sở hữu: Long (từ ngày làm việc 20). Người khác không sửa tệp này khi chưa thống nhất với Long.
// UI-Screens 7.9; UF-QT-03; Wireframes SCR-QT-09 (mẫu P-02, P-04).
// D23-L: danh sách phân trang, Tạo tài khoản, Sửa (họ tên, email). D24-L: Cấp quyền phòng, Khóa,
// Mở khóa, Đặt lại mật khẩu; hành động ở dòng gom vào menu Thao tác (ĐX-DS-14). Màn hình không
// quản lý tài khoản QT hay SV và không mở khóa quyền mượn của SV (E5).
// Thứ tự dòng do máy chủ quyết định (tên đăng nhập tăng dần); đổi trang tải lại từ máy chủ (FA 3.10).
import { useState } from "react";
import {
  KICH_THUOC_TRANG_MAC_DINH,
  trangCanLuiVe,
} from "@/shared/api/phanTrang";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { DataTable } from "@/shared/components/DataTable";
import { IconRefresh } from "@/shared/components/icons/IconRefresh";
import { Pagination } from "@/shared/components/Pagination";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { trangThaiThanBang } from "@/shared/components/trangThaiThanBang";
import type { ThongBao } from "@/shared/labels/thongDiepLoi";
import type { NhanVien } from "./api";
import { NhanVienDatLaiMatKhauDialog } from "./components/NhanVienDatLaiMatKhauDialog";
import { NhanVienQuyenPhongDialog } from "./components/NhanVienQuyenPhongDialog";
import { NhanVienSuaDialog } from "./components/NhanVienSuaDialog";
import { NhanVienTaoDialog } from "./components/NhanVienTaoDialog";
import { NhanVienTrangThaiDialog } from "./components/NhanVienTrangThaiDialog";
import { useNhanVienQuery } from "./hooks";
import { THONG_DIEP_NHAN_VIEN } from "./thongDiep";

type HopDangMo =
  | { loai: "TAO" }
  | { loai: "SUA"; nhanVien: NhanVien }
  | { loai: "QUYEN_PHONG"; nhanVien: NhanVien }
  | { loai: "KHOA"; nhanVien: NhanVien }
  | { loai: "MO_KHOA"; nhanVien: NhanVien }
  | { loai: "DAT_LAI_MAT_KHAU"; nhanVien: NhanVien };

type TrangThaiKhoa = NhanVien["trangThaiKhoa"];

// UI-Screens 7.9: Khóa hiện khi Hoạt động hoặc Tạm khóa đăng nhập; Mở khóa hiện khi Bị khóa hoặc
// Tạm khóa đăng nhập (mở khóa áp dụng cho cả hai). Chỉ quyết định hành động nào hiện ở dòng.
const choPhepKhoa = (trangThai: TrangThaiKhoa) =>
  trangThai === "HOAT_DONG" || trangThai === "TAM_KHOA_DANG_NHAP";
const choPhepMoKhoa = (trangThai: TrangThaiKhoa) =>
  trangThai === "BI_KHOA" || trangThai === "TAM_KHOA_DANG_NHAP";

export function TaiKhoanNhanVienScreen() {
  const [trang, setTrang] = useState(1);
  const truyVan = useNhanVienQuery({
    trang,
    kichThuoc: KICH_THUOC_TRANG_MAC_DINH,
  });
  const [hop, setHop] = useState<HopDangMo | null>(null);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);

  // Tổng số giảm làm trang vượt quá số trang → lùi về trang cuối (điều chỉnh khi render).
  if (truyVan.data !== undefined && !truyVan.isPlaceholderData) {
    const luiVe = trangCanLuiVe(
      trang,
      truyVan.data.tongSo,
      KICH_THUOC_TRANG_MAC_DINH,
    );
    if (luiVe !== null) setTrang(luiVe);
  }

  const taiLaiDanhSach = async () => (await truyVan.refetch()).isSuccess;

  // API không có GET theo mã nên chỉ tìm được trong trang hiện tại; null không có nghĩa là đã xóa.
  // Tải thất bại thì trả null (không dùng dữ liệu cũ còn giữ lại).
  const layBanMoiNhat = async (maNguoiDung: string) => {
    const ketQua = await truyVan.refetch();
    if (!ketQua.isSuccess) return null;
    return (
      ketQua.data.danhSach.find((nv) => nv.maNguoiDung === maNguoiDung) ?? null
    );
  };

  const moHop = (moi: HopDangMo) => {
    setThongBao(null);
    setHop(moi);
  };

  const ketThucHop = (tb: ThongBao) => {
    setHop(null);
    setThongBao(tb);
  };

  const khongConTonTai = () => {
    ketThucHop({
      tong: "warning",
      noiDung: THONG_DIEP_NHAN_VIEN.KHONG_CON_TON_TAI,
    });
    void truyVan.refetch();
  };

  return (
    <main className="flex flex-col gap-section">
      <div className="flex items-center justify-between gap-4">
        <h1 className="type-title-screen text-text-primary">
          Tài khoản nhân viên
        </h1>
        <div className="flex gap-actions">
          <Button
            bieuTuong={<IconRefresh kichThuoc="md" />}
            onClick={() => void truyVan.refetch()}
            disabled={truyVan.isFetching}
          >
            Làm mới
          </Button>
          <Button bienThe="primary" onClick={() => moHop({ loai: "TAO" })}>
            Tạo tài khoản
          </Button>
        </div>
      </div>

      {thongBao !== null ? (
        <Banner tong={thongBao.tong}>{thongBao.noiDung}</Banner>
      ) : null}

      <DataTable<NhanVien>
        tieuDe="Tài khoản nhân viên"
        dsCot={[
          {
            khoa: "maNV",
            tieuDe: "Mã NV",
            khongXuongDong: true,
            hienThi: (nv) => nv.maNV,
          },
          {
            khoa: "tenDangNhap",
            tieuDe: "Tên đăng nhập",
            hienThi: (nv) => nv.tenDangNhap,
          },
          { khoa: "hoTen", tieuDe: "Họ tên", hienThi: (nv) => nv.hoTen },
          {
            khoa: "email",
            tieuDe: "Email",
            hienThi: (nv) => nv.email ?? THONG_DIEP_NHAN_VIEN.THIEU,
          },
          {
            khoa: "trangThaiKhoa",
            tieuDe: "Trạng thái",
            hienThi: (nv) => (
              <StatusBadge ho="TAI_KHOAN" ma={nv.trangThaiKhoa} />
            ),
          },
          {
            khoa: "dsPhong",
            tieuDe: "Phòng",
            hienThi: (nv) =>
              nv.dsPhong.length === 0
                ? THONG_DIEP_NHAN_VIEN.CHUA_CAP_PHONG
                : nv.dsPhong.map((p) => p.tenPhong).join(", "),
          },
        ]}
        dsDong={truyVan.data?.danhSach ?? []}
        khoaDong={(nv) => nv.maNguoiDung}
        trangThaiThan={trangThaiThanBang(truyVan, {
          thongDiep: THONG_DIEP_NHAN_VIEN.RONG,
        })}
        dangTaiLai={truyVan.isFetching && !truyVan.isPending}
        hanhDongDong={(nv) => [
          {
            nhan: "Sửa",
            onClick: () => moHop({ loai: "SUA", nhanVien: nv }),
          },
          {
            nhan: "Cấp quyền phòng",
            onClick: () => moHop({ loai: "QUYEN_PHONG", nhanVien: nv }),
          },
          {
            nhan: "Khóa",
            huyBo: true,
            an: !choPhepKhoa(nv.trangThaiKhoa),
            onClick: () => moHop({ loai: "KHOA", nhanVien: nv }),
          },
          {
            nhan: "Mở khóa",
            an: !choPhepMoKhoa(nv.trangThaiKhoa),
            onClick: () => moHop({ loai: "MO_KHOA", nhanVien: nv }),
          },
          {
            nhan: "Đặt lại mật khẩu",
            onClick: () => moHop({ loai: "DAT_LAI_MAT_KHAU", nhanVien: nv }),
          },
        ]}
      />

      {truyVan.data !== undefined ? (
        <Pagination
          trang={trang}
          kichThuoc={KICH_THUOC_TRANG_MAC_DINH}
          tongSo={truyVan.data.tongSo}
          onDoiTrang={setTrang}
          dangTai={truyVan.isFetching}
        />
      ) : null}

      {hop?.loai === "TAO" ? (
        <NhanVienTaoDialog
          onDong={() => setHop(null)}
          onXong={ketThucHop}
          taiLaiDanhSach={taiLaiDanhSach}
        />
      ) : null}
      {hop?.loai === "SUA" ? (
        <NhanVienSuaDialog
          key={hop.nhanVien.maNguoiDung}
          nhanVien={hop.nhanVien}
          onDong={() => setHop(null)}
          onXong={ketThucHop}
          layBanMoiNhat={layBanMoiNhat}
          taiLaiDanhSach={taiLaiDanhSach}
          onKhongConTonTai={khongConTonTai}
        />
      ) : null}
      {hop?.loai === "QUYEN_PHONG" ? (
        <NhanVienQuyenPhongDialog
          key={hop.nhanVien.maNguoiDung}
          nhanVien={hop.nhanVien}
          onDong={() => setHop(null)}
          onXong={ketThucHop}
          layBanMoiNhat={layBanMoiNhat}
          taiLaiDanhSach={taiLaiDanhSach}
          onKhongConTonTai={khongConTonTai}
        />
      ) : null}
      {hop?.loai === "KHOA" || hop?.loai === "MO_KHOA" ? (
        <NhanVienTrangThaiDialog
          key={hop.nhanVien.maNguoiDung}
          nhanVien={hop.nhanVien}
          hanhDong={hop.loai}
          onDong={() => setHop(null)}
          onXong={ketThucHop}
          taiLaiDanhSach={taiLaiDanhSach}
          onKhongConTonTai={khongConTonTai}
        />
      ) : null}
      {hop?.loai === "DAT_LAI_MAT_KHAU" ? (
        <NhanVienDatLaiMatKhauDialog
          key={hop.nhanVien.maNguoiDung}
          nhanVien={hop.nhanVien}
          onDong={() => setHop(null)}
          onXong={ketThucHop}
          taiLaiDanhSach={taiLaiDanhSach}
          onKhongConTonTai={khongConTonTai}
        />
      ) : null}
    </main>
  );
}
