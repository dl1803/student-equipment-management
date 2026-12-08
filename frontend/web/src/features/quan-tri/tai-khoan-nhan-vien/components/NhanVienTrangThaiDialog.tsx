"use client";

// Hộp xác nhận Khóa / Mở khóa tài khoản nhân viên — SCR-QT-09 (UI-Screens 7.9; UF-QT-03; DS 9.2).
// Sở hữu: Long.
// - Khóa: nút xác nhận kiểu hủy bỏ (destructive), nêu token còn hạn bị từ chối ngay. Mở khóa: nút
//   chính, áp dụng cho cả Bị khóa và Tạm khóa đăng nhập. Không có biểu mẫu và không gửi body.
// - 409 TRANG_THAI_KHONG_HOP_LE (E4) và XUNG_DOT_CAP_NHAT: không tự thử lại; tải lại danh sách,
//   đóng hộp và báo ở màn hình (DS 9.3, 9.4). 404: màn hình báo và tải lại.
// - Mất kết nối sau khi gửi: chưa xác định được kết quả. Kiểm tra lại = tải danh sách rồi đóng hộp;
//   danh sách mới nhất cho biết thao tác đã có hiệu lực hay chưa (FA 3.11).
import { useState } from "react";
import { laChuaBietKetQua, type ApiError } from "@/shared/api/apiError";
import { Banner } from "@/shared/components/Banner";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { thongBaoTheoLoi, type ThongBao } from "@/shared/labels/thongDiepLoi";
import type { NhanVien } from "../api";
import { useKhoaNhanVienMutation, useMoKhoaNhanVienMutation } from "../hooks";
import {
  THONG_DIEP_NHAN_VIEN,
  daKhoaNhanVien,
  daMoKhoaNhanVien,
} from "../thongDiep";

export type HanhDongTrangThai = "KHOA" | "MO_KHOA";

export type NhanVienTrangThaiDialogProps = {
  nhanVien: NhanVien;
  hanhDong: HanhDongTrangThai;
  onDong: () => void;
  /** Kết thúc: màn hình đóng hộp và hiện thông báo (thành công hoặc trạng thái đã đổi). */
  onXong: (thongBao: ThongBao) => void;
  /** Tải lại danh sách; true nếu tải thành công. */
  taiLaiDanhSach: () => Promise<boolean>;
  /** Máy chủ trả 404: màn hình báo và đóng hộp. */
  onKhongConTonTai: () => void;
};

export function NhanVienTrangThaiDialog({
  nhanVien,
  hanhDong,
  onDong,
  onXong,
  taiLaiDanhSach,
  onKhongConTonTai,
}: NhanVienTrangThaiDialogProps) {
  const [loi, setLoi] = useState<ThongBao | null>(null);

  function xuLyLoi(e: ApiError) {
    if (laChuaBietKetQua(e)) return; // useThaoTacGhi giữ khóa và hiện nhánh chưa biết kết quả.
    if (
      e.maLoi === "TRANG_THAI_KHONG_HOP_LE" ||
      e.maLoi === "XUNG_DOT_CAP_NHAT"
    ) {
      void taiLaiDanhSach();
      onXong({
        tong: "warning",
        noiDung: THONG_DIEP_NHAN_VIEN.TRANG_THAI_DA_DOI,
      });
      return;
    }
    if (e.maLoi === "KHONG_TIM_THAY") {
      onKhongConTonTai();
      return;
    }
    setLoi(thongBaoTheoLoi(e));
  }

  const khoa = useThaoTacGhi(
    useKhoaNhanVienMutation({
      onSuccess: (daLuu) =>
        onXong({ tong: "success", noiDung: daKhoaNhanVien(daLuu.tenDangNhap) }),
      onError: xuLyLoi,
    }),
  );
  const moKhoa = useThaoTacGhi(
    useMoKhoaNhanVienMutation({
      onSuccess: (daLuu) =>
        onXong({
          tong: "success",
          noiDung: daMoKhoaNhanVien(daLuu.tenDangNhap),
        }),
      onError: xuLyLoi,
    }),
  );
  const laKhoa = hanhDong === "KHOA";
  const thaoTac = laKhoa ? khoa : moKhoa;

  // Tải lại thất bại thì giữ trạng thái chưa biết kết quả, hộp vẫn mở để kiểm tra lại sau.
  const kiemTraLai = async () => {
    if (!(await taiLaiDanhSach())) return;
    thaoTac.xacNhanDaKiemTra();
    onDong(); // Danh sách mới nhất cho biết thao tác đã có hiệu lực hay chưa.
  };

  const thongBaoTrongHop = (
    <>
      {thaoTac.chuaBietKetQua ? (
        <Banner
          tong="warning"
          hanhDong={{ nhan: "Kiểm tra lại", onClick: () => void kiemTraLai() }}
        >
          {THONG_DIEP_NHAN_VIEN.CHUA_BIET_KET_QUA_TRANG_THAI}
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
  );

  return (
    <ConfirmDialog
      open
      tieuDe={laKhoa ? "Khóa tài khoản" : "Mở khóa tài khoản"}
      tomTat={
        <KeyValueList
          dsDong={[
            { ten: "Tên đăng nhập", giaTri: nhanVien.tenDangNhap },
            { ten: "Họ tên", giaTri: nhanVien.hoTen },
            {
              ten: "Trạng thái hiện tại",
              giaTri: (
                <StatusBadge ho="TAI_KHOAN" ma={nhanVien.trangThaiKhoa} />
              ),
            },
          ]}
        />
      }
      heQua={
        laKhoa
          ? THONG_DIEP_NHAN_VIEN.HE_QUA_KHOA
          : THONG_DIEP_NHAN_VIEN.HE_QUA_MO_KHOA
      }
      nhanXacNhan={laKhoa ? "Khóa" : "Mở khóa"}
      bienThe={laKhoa ? "destructive" : "primary"}
      dangXuLy={thaoTac.dangGui}
      loi={thongBaoTrongHop}
      onXacNhan={() => {
        setLoi(null);
        thaoTac.gui(nhanVien.maNguoiDung);
      }}
      onDong={onDong}
    />
  );
}
