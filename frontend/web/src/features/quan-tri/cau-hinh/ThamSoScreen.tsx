"use client";

// SCR-QT-08 Cấu hình: Tham số hệ thống
// Sở hữu: Long (từ ngày làm việc 20). Người khác không sửa tệp này khi chưa thống nhất với Long.
// UI-Screens 7.8; UF-QT-02 (A2, E1, E3); Wireframes SCR-QT-08 (mẫu P-03). Một biểu mẫu, lưu cả bộ.
// Cảnh báo giờ quầy dựa trên giá trị ĐÃ LƯU của máy chủ (cả hai giờ trống), không dựa trên ô đang nhập.
import type { ReactNode } from "react";
import { laApiError } from "@/shared/api/apiError";
import { Banner } from "@/shared/components/Banner";
import { StateView } from "@/shared/components/StateView";
import { ThamSoBieuMau } from "./components/ThamSoBieuMau";
import { useThamSoQuery } from "./hooks";
import { chuaThietLapGioQuay } from "./thamSoBieuMau";
import { THONG_DIEP_CAU_HINH } from "./thongDiep";

export function ThamSoScreen() {
  const truyVan = useThamSoQuery();

  const taiLaiDuLieu = async () => (await truyVan.refetch()).isSuccess;

  // Tải thất bại thì trả null (không dùng dữ liệu cũ còn giữ lại).
  const layBanMoiNhat = async () => {
    const ketQua = await truyVan.refetch();
    return ketQua.isSuccess ? ketQua.data : null;
  };

  const thuLai = () => void truyVan.refetch();

  let noiDung: ReactNode;
  if (truyVan.isPending) {
    noiDung = <StateView loai="DANG_TAI" />;
  } else if (truyVan.data === undefined) {
    const loi = truyVan.error;
    noiDung =
      laApiError(loi) && loi.loai === "HTTP" ? (
        <StateView
          loai="LOI_HE_THONG"
          {...(loi.traceId !== undefined ? { traceId: loi.traceId } : {})}
          onThuLai={thuLai}
        />
      ) : (
        <StateView loai="LOI_MANG" onThuLai={thuLai} />
      );
  } else {
    noiDung = (
      <ThamSoBieuMau
        thamSo={truyVan.data}
        layBanMoiNhat={layBanMoiNhat}
        taiLaiDuLieu={taiLaiDuLieu}
      />
    );
  }

  return (
    <main className="flex flex-col gap-section">
      <h1 className="type-title-screen text-text-primary">Tham số hệ thống</h1>

      {truyVan.data !== undefined && chuaThietLapGioQuay(truyVan.data) ? (
        <Banner
          tong="warning"
          tieuDe={THONG_DIEP_CAU_HINH.CANH_BAO_GIO_QUAY_TIEU_DE}
        >
          {THONG_DIEP_CAU_HINH.CANH_BAO_GIO_QUAY}
        </Banner>
      ) : null}

      {noiDung}
    </main>
  );
}
