"use client";

// SCR-QT-05 Cấu hình: Quy định mượn theo nhóm sinh viên
// Sở hữu: Long (từ ngày làm việc 20). Người khác không sửa tệp này khi chưa thống nhất với Long.
// UI-Screens 7.5; UF-QT-02; Wireframes SCR-QT-05. Nhóm do nhà trường cung cấp: không thêm, không xóa.
import { useState, type ReactNode } from "react";
import { laApiError } from "@/shared/api/apiError";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { IconRefresh } from "@/shared/components/icons/IconRefresh";
import { StateView } from "@/shared/components/StateView";
import type { ThongBao } from "@/shared/labels/thongDiepLoi";
import type { QuyDinhNhom } from "./api";
import { QuyDinhNhomDialog } from "./components/QuyDinhNhomDialog";
import { TheQuyDinhNhom } from "./components/TheQuyDinhNhom";
import { useQuyDinhMuonQuery } from "./hooks";
import { THONG_DIEP_CAU_HINH } from "./thongDiep";

export function QuyDinhMuonScreen() {
  const truyVan = useQuyDinhMuonQuery();
  const [nhomDangSua, setNhomDangSua] = useState<QuyDinhNhom | null>(null);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);

  const taiLaiDuLieu = async () => (await truyVan.refetch()).isSuccess;

  // Tải thất bại thì trả null (không dùng dữ liệu cũ còn giữ lại); null cũng không có nghĩa là đã xóa.
  const layBanMoiNhat = async (maNhom: string) => {
    const ketQua = await truyVan.refetch();
    if (!ketQua.isSuccess) return null;
    return ketQua.data.dsNhom.find((nhom) => nhom.maNhom === maNhom) ?? null;
  };

  const moHop = (nhom: QuyDinhNhom) => {
    setThongBao(null);
    setNhomDangSua(nhom);
  };

  const khongConTonTai = () => {
    setNhomDangSua(null);
    setThongBao({
      tong: "warning",
      noiDung: THONG_DIEP_CAU_HINH.KHONG_CON_TON_TAI,
    });
    void truyVan.refetch();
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
  } else if (truyVan.data.dsNhom.length === 0) {
    noiDung = (
      <StateView loai="RONG" thongDiep={THONG_DIEP_CAU_HINH.NHOM_RONG} />
    );
  } else {
    noiDung = (
      <div
        className="flex flex-col gap-4"
        aria-busy={truyVan.isFetching || undefined}
      >
        {truyVan.data.dsNhom.map((nhom) => (
          <TheQuyDinhNhom
            key={nhom.maNhom}
            nhom={nhom}
            onSua={() => moHop(nhom)}
          />
        ))}
      </div>
    );
  }

  return (
    <main className="flex flex-col gap-section">
      <div className="flex items-center justify-between gap-4">
        <h1 className="type-title-screen text-text-primary">
          Quy định mượn theo nhóm sinh viên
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

      {noiDung}

      {nhomDangSua !== null ? (
        <QuyDinhNhomDialog
          key={nhomDangSua.maNhom}
          nhom={nhomDangSua}
          onDong={() => setNhomDangSua(null)}
          onXong={(tb) => {
            setNhomDangSua(null);
            setThongBao(tb);
          }}
          layBanMoiNhat={layBanMoiNhat}
          taiLaiDuLieu={taiLaiDuLieu}
          onKhongConTonTai={khongConTonTai}
        />
      ) : null}
    </main>
  );
}
