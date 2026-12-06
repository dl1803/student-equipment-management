"use client";

// Xóa và tắt khung phạt — SCR-QT-07 (UI-Screens 7.7; UF-QT-02 E2; DS 9.2). Sở hữu: Long.
// 1. Xóa: hộp xác nhận hủy bỏ. 409 KHUNG_PHAT_DA_DUNG_KHONG_XOA: khung đang sử dụng → đề nghị Tắt
//    khung phạt; khung đã tắt → đóng hộp và báo (không đề nghị tắt lần nữa).
// 2. Tắt trực tiếp từ menu dùng cùng hộp ở bước TAT.
import { useState } from "react";
import { laChuaBietKetQua, type ApiError } from "@/shared/api/apiError";
import { Banner } from "@/shared/components/Banner";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { formatTyLePhanTram } from "@/shared/format/formatSo";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { thongBaoTheoLoi, type ThongBao } from "@/shared/labels/thongDiepLoi";
import type { KhungPhat } from "../api";
import { useTatKhungPhatMutation, useXoaKhungPhatMutation } from "../hooks";
import {
  THONG_DIEP_CAU_HINH,
  daTatKhungPhat,
  daXoaKhungPhat,
} from "../thongDiep";

type Buoc = "XOA" | "TAT_DO_DA_DUNG" | "TAT";

export type XoaTatKhungPhatDialogProps = {
  khung: KhungPhat;
  buocDau: "XOA" | "TAT";
  onDong: () => void;
  /** Kết thúc với thông báo hiển thị ở màn hình (thành công hoặc lý do không thực hiện được). */
  onXong: (thongBao: ThongBao) => void;
  /** Tải lại danh sách; true nếu tải thành công. */
  taiLaiDanhSach: () => Promise<boolean>;
};

export function XoaTatKhungPhatDialog({
  khung,
  buocDau,
  onDong,
  onXong,
  taiLaiDanhSach,
}: XoaTatKhungPhatDialogProps) {
  const [buoc, setBuoc] = useState<Buoc>(buocDau);
  const [loi, setLoi] = useState<ThongBao | null>(null);

  function xuLyLoiChung(e: ApiError) {
    if (laChuaBietKetQua(e)) return;
    if (e.maLoi === "KHONG_TIM_THAY") {
      void taiLaiDanhSach();
      onXong({
        tong: "warning",
        noiDung: THONG_DIEP_CAU_HINH.KHONG_CON_TON_TAI_KHUNG,
      });
      return;
    }
    if (e.maLoi === "XUNG_DOT_CAP_NHAT") {
      void taiLaiDanhSach();
      onXong({
        tong: "warning",
        noiDung: THONG_DIEP_CAU_HINH.XUNG_DOT_KHONG_NAP,
      });
      return;
    }
    setLoi(thongBaoTheoLoi(e));
  }

  const xoa = useThaoTacGhi(
    useXoaKhungPhatMutation({
      onSuccess: () =>
        onXong({ tong: "success", noiDung: daXoaKhungPhat(khung.tenKhung) }),
      onError: (e) => {
        if (e.maLoi === "KHUNG_PHAT_DA_DUNG_KHONG_XOA") {
          if (!khung.dangSuDung) {
            onXong({
              tong: "warning",
              noiDung: THONG_DIEP_CAU_HINH.DA_TAT_KHONG_XOA_KHUNG,
            });
          } else {
            setLoi(null);
            setBuoc("TAT_DO_DA_DUNG");
          }
          return;
        }
        xuLyLoiChung(e);
      },
    }),
  );
  const tat = useThaoTacGhi(
    useTatKhungPhatMutation({
      onSuccess: () =>
        onXong({ tong: "success", noiDung: daTatKhungPhat(khung.tenKhung) }),
      onError: xuLyLoiChung,
    }),
  );
  const thaoTac = buoc === "XOA" ? xoa : tat;

  // Tải lại thất bại thì giữ trạng thái chưa biết kết quả, hộp vẫn mở để kiểm tra lại sau.
  const kiemTraLai = async () => {
    if (!(await taiLaiDanhSach())) return;
    thaoTac.xacNhanDaKiemTra();
    onDong(); // Danh sách mới nhất cho biết thao tác đã có hiệu lực hay chưa.
  };

  const noiDung = {
    XOA: {
      tieuDe: "Xóa khung phạt",
      nhanXacNhan: "Xóa",
      heQua: THONG_DIEP_CAU_HINH.HE_QUA_XOA_KHUNG,
    },
    TAT_DO_DA_DUNG: {
      tieuDe: "Không xóa được khung phạt này",
      nhanXacNhan: "Tắt khung phạt",
      heQua: THONG_DIEP_CAU_HINH.HE_QUA_TAT_KHUNG,
    },
    TAT: {
      tieuDe: "Tắt khung phạt",
      nhanXacNhan: "Tắt khung phạt",
      heQua: THONG_DIEP_CAU_HINH.HE_QUA_TAT_KHUNG,
    },
  }[buoc];

  return (
    <ConfirmDialog
      open
      tieuDe={noiDung.tieuDe}
      tomTat={
        <KeyValueList
          dsDong={[
            { ten: "Tên khung", giaTri: khung.tenKhung },
            {
              ten: "Tỷ lệ phần trăm",
              giaTri: formatTyLePhanTram(khung.tyLePhanTram),
            },
          ]}
        />
      }
      nhanManh={
        buoc === "TAT_DO_DA_DUNG" ? (
          <Banner tong="warning">
            {THONG_DIEP_CAU_HINH.CHI_DUOC_TAT_KHUNG}
          </Banner>
        ) : undefined
      }
      heQua={noiDung.heQua}
      nhanXacNhan={noiDung.nhanXacNhan}
      bienThe="destructive"
      dangXuLy={thaoTac.dangGui}
      loi={
        <>
          {thaoTac.chuaBietKetQua ? (
            <Banner
              tong="warning"
              hanhDong={{
                nhan: "Kiểm tra lại",
                onClick: () => void kiemTraLai(),
              }}
            >
              {THONG_DIEP_CAU_HINH.CHUA_BIET_KET_QUA}
            </Banner>
          ) : null}
          {loi !== null ? (
            <Banner
              tong={loi.tong}
              {...(loi.traceId !== undefined ? { traceId: loi.traceId } : {})}
            >
              {loi.noiDung}
            </Banner>
          ) : null}
        </>
      }
      onXacNhan={() => {
        setLoi(null);
        if (buoc === "XOA") xoa.gui(khung.maKhung);
        else tat.gui(khung.maKhung);
      }}
      onDong={onDong}
    />
  );
}
