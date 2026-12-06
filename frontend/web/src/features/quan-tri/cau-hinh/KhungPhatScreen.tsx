"use client";

// SCR-QT-07 Cấu hình: Khung phạt hư hỏng
// Sở hữu: Long (từ ngày làm việc 20). Người khác không sửa tệp này khi chưa thống nhất với Long.
// UI-Screens 7.7; UF-QT-02 (A1, E2, E3); Wireframes SCR-QT-07 (mẫu P-02, P-03, P-04).
// Khung đang sử dụng: menu Thao tác (Sửa, Tắt, Xóa); khung đã tắt: nút Sửa, Xóa trực tiếp.
// Thứ tự dòng do máy chủ quyết định (tỷ lệ tăng dần); đổi trang tải lại từ máy chủ (FA 3.10).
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
import { formatTyLePhanTram } from "@/shared/format/formatSo";
import type { ThongBao } from "@/shared/labels/thongDiepLoi";
import type { KhungPhat } from "./api";
import { KhungPhatDialog } from "./components/KhungPhatDialog";
import { XoaTatKhungPhatDialog } from "./components/XoaTatKhungPhatDialog";
import { useKhungPhatQuery } from "./hooks";
import { THONG_DIEP_CAU_HINH } from "./thongDiep";

type HopDangMo =
  | { loai: "BIEU_MAU"; khung: KhungPhat | null }
  | { loai: "XOA_TAT"; khung: KhungPhat; buocDau: "XOA" | "TAT" };

export function KhungPhatScreen() {
  const [trang, setTrang] = useState(1);
  const truyVan = useKhungPhatQuery({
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
  const layBanMoiNhat = async (maKhung: string) => {
    const ketQua = await truyVan.refetch();
    if (!ketQua.isSuccess) return null;
    return ketQua.data.danhSach.find((k) => k.maKhung === maKhung) ?? null;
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
      noiDung: THONG_DIEP_CAU_HINH.KHONG_CON_TON_TAI_KHUNG,
    });
    void truyVan.refetch();
  };

  return (
    <main className="flex flex-col gap-section">
      <div className="flex items-center justify-between gap-4">
        <h1 className="type-title-screen text-text-primary">
          Khung phạt hư hỏng
        </h1>
        <div className="flex gap-actions">
          <Button
            bieuTuong={<IconRefresh kichThuoc="md" />}
            onClick={() => void truyVan.refetch()}
            disabled={truyVan.isFetching}
          >
            Làm mới
          </Button>
          <Button
            bienThe="primary"
            onClick={() => moHop({ loai: "BIEU_MAU", khung: null })}
          >
            Thêm khung phạt
          </Button>
        </div>
      </div>

      {thongBao !== null ? (
        <Banner tong={thongBao.tong}>{thongBao.noiDung}</Banner>
      ) : null}

      <DataTable<KhungPhat>
        tieuDe="Khung phạt hư hỏng"
        dsCot={[
          { khoa: "tenKhung", tieuDe: "Tên khung", hienThi: (k) => k.tenKhung },
          {
            khoa: "tyLePhanTram",
            tieuDe: "Tỷ lệ (%)",
            canLe: "right",
            khongXuongDong: true,
            hienThi: (k) => formatTyLePhanTram(k.tyLePhanTram),
          },
          {
            khoa: "dangSuDung",
            tieuDe: "Trạng thái",
            hienThi: (k) => (
              <StatusBadge
                nhanPhatSinh={k.dangSuDung ? "DANG_SU_DUNG" : "DA_TAT"}
              />
            ),
          },
        ]}
        dsDong={truyVan.data?.danhSach ?? []}
        khoaDong={(k) => k.maKhung}
        trangThaiThan={trangThaiThanBang(truyVan, {
          thongDiep: THONG_DIEP_CAU_HINH.KHUNG_RONG,
        })}
        dangTaiLai={truyVan.isFetching && !truyVan.isPending}
        hanhDongDong={(k) => [
          {
            nhan: "Sửa",
            onClick: () => moHop({ loai: "BIEU_MAU", khung: k }),
          },
          {
            nhan: "Tắt",
            an: !k.dangSuDung,
            onClick: () => moHop({ loai: "XOA_TAT", khung: k, buocDau: "TAT" }),
          },
          {
            nhan: "Xóa",
            huyBo: true,
            onClick: () => moHop({ loai: "XOA_TAT", khung: k, buocDau: "XOA" }),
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

      {hop?.loai === "BIEU_MAU" ? (
        <KhungPhatDialog
          key={hop.khung?.maKhung ?? "moi"}
          khung={hop.khung}
          onDong={() => setHop(null)}
          onXong={ketThucHop}
          layBanMoiNhat={layBanMoiNhat}
          taiLaiDanhSach={taiLaiDanhSach}
          onKhongConTonTai={khongConTonTai}
        />
      ) : null}
      {hop?.loai === "XOA_TAT" ? (
        <XoaTatKhungPhatDialog
          key={`${hop.khung.maKhung}-${hop.buocDau}`}
          khung={hop.khung}
          buocDau={hop.buocDau}
          onDong={() => setHop(null)}
          onXong={ketThucHop}
          taiLaiDanhSach={taiLaiDanhSach}
        />
      ) : null}
    </main>
  );
}
