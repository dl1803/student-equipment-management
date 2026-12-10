"use client";

// SCR-QT-06 Cấu hình: Phí trả trễ theo loại thiết bị
// Sở hữu: Long (từ ngày làm việc 20). Người khác không sửa tệp này khi chưa thống nhất với Long.
// UI-Screens 7.6; UF-QT-02; Wireframes SCR-QT-06 (mẫu P-02, P-03, P-04). Phí theo loại, không theo nhóm.
// Đổi bộ lọc không có; đổi trang tải lại từ máy chủ (FA 3.10).
import { useState } from "react";
import {
  KICH_THUOC_TRANG_MAC_DINH,
  trangCanLuiVe,
} from "@/shared/api/phanTrang";
import type { LoaiThietBi } from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { DataTable } from "@/shared/components/DataTable";
import { IconRefresh } from "@/shared/components/icons/IconRefresh";
import { Pagination } from "@/shared/components/Pagination";
import { trangThaiThanBang } from "@/shared/components/trangThaiThanBang";
import { formatTien } from "@/shared/format/formatSo";
import type { ThongBao } from "@/shared/labels/thongDiepLoi";
import { SuaPhiTreDialog } from "./components/SuaPhiTreDialog";
import { usePhiTreQuery } from "./hooks";
import { THONG_DIEP_CAU_HINH } from "./thongDiep";

export function PhiTreScreen() {
  const [trang, setTrang] = useState(1);
  const truyVan = usePhiTreQuery({
    trang,
    kichThuoc: KICH_THUOC_TRANG_MAC_DINH,
  });
  const [loaiDangSua, setLoaiDangSua] = useState<LoaiThietBi | null>(null);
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
  const layBanMoiNhat = async (maLoai: string) => {
    const ketQua = await truyVan.refetch();
    if (!ketQua.isSuccess) return null;
    return ketQua.data.danhSach.find((l) => l.maLoai === maLoai) ?? null;
  };

  const moHop = (loai: LoaiThietBi) => {
    setThongBao(null);
    setLoaiDangSua(loai);
  };

  const khongConTonTai = () => {
    setLoaiDangSua(null);
    setThongBao({
      tong: "warning",
      noiDung: THONG_DIEP_CAU_HINH.KHONG_CON_TON_TAI,
    });
    void truyVan.refetch();
  };

  return (
    <main className="flex flex-col gap-section">
      <div className="flex items-center justify-between gap-4">
        <h1 className="type-title-screen text-text-primary">
          Phí trả trễ theo loại thiết bị
        </h1>
        <Button
          bieuTuong={<IconRefresh kichThuoc="md" />}
          onClick={() => void truyVan.refetch()}
          disabled={truyVan.isFetching}
        >
          Làm mới
        </Button>
      </div>

      {thongBao !== null ? (
        <Banner tong={thongBao.tong}>{thongBao.noiDung}</Banner>
      ) : null}

      <DataTable<LoaiThietBi>
        tieuDe="Phí trả trễ theo loại thiết bị"
        dsCot={[
          { khoa: "tenLoai", tieuDe: "Tên loại", hienThi: (l) => l.tenLoai },
          {
            khoa: "phiTreMoiNgay",
            tieuDe: "Phí trả trễ mỗi ngày (VNĐ)",
            canLe: "right",
            khongXuongDong: true,
            hienThi: (l) => formatTien(l.phiTreMoiNgay),
          },
        ]}
        dsDong={truyVan.data?.danhSach ?? []}
        khoaDong={(l) => l.maLoai}
        trangThaiThan={trangThaiThanBang(truyVan, {
          thongDiep: THONG_DIEP_CAU_HINH.LOAI_RONG,
        })}
        dangTaiLai={truyVan.isFetching && !truyVan.isPending}
        hanhDongDong={(l) => [{ nhan: "Sửa phí", onClick: () => moHop(l) }]}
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

      {loaiDangSua !== null ? (
        <SuaPhiTreDialog
          key={loaiDangSua.maLoai}
          loai={loaiDangSua}
          onDong={() => setLoaiDangSua(null)}
          onXong={(tb) => {
            setLoaiDangSua(null);
            setThongBao(tb);
          }}
          layBanMoiNhat={layBanMoiNhat}
          taiLaiDanhSach={taiLaiDanhSach}
          onKhongConTonTai={khongConTonTai}
        />
      ) : null}
    </main>
  );
}
