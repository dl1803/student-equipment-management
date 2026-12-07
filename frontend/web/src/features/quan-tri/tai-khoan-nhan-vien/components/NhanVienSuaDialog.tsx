"use client";

// Biểu mẫu Sửa tài khoản nhân viên — SCR-QT-09 (UI-Screens 7.9; UF-QT-03; DS 9.1). Sở hữu: Long.
// - Chỉ sửa họ tên và email; tên đăng nhập và mã nhân viên là ô chỉ đọc (không vô hiệu, DS CMP-04).
// - Sửa không có hộp xác nhận (DS 9.2). Không có mật khẩu trong yêu cầu này.
// - 400: lỗi cạnh trường; 409 XUNG_DOT_CAP_NHAT: tải lại giá trị mới nhất vào biểu mẫu; 404: đóng
//   hộp, báo ở màn hình; mất kết nối sau khi gửi: chưa xác định được kết quả.
import { useState } from "react";
import { useForm } from "react-hook-form";
import { laChuaBietKetQua, type ApiError } from "@/shared/api/apiError";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { Dialog } from "@/shared/components/Dialog";
import { FormField } from "@/shared/components/FormField";
import { TextField } from "@/shared/components/TextField";
import { ganLoiMayChu } from "@/shared/hooks/ganLoiMayChu";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { thongBaoTheoLoi, type ThongBao } from "@/shared/labels/thongDiepLoi";
import type { NhanVien } from "../api";
import { useSuaNhanVienMutation } from "../hooks";
import { THONG_DIEP_NHAN_VIEN, daLuuNhanVien } from "../thongDiep";

/** Tên trường trùng thuộc tính JSON của NhanVienCapNhatRequest. */
type GiaTriSuaNhanVien = { hoTen: string; email: string };

function giaTriBanDau(nhanVien: NhanVien): GiaTriSuaNhanVien {
  return { hoTen: nhanVien.hoTen, email: nhanVien.email ?? "" };
}

export type NhanVienSuaDialogProps = {
  nhanVien: NhanVien;
  onDong: () => void;
  /** Lưu thành công: màn hình đóng hộp và hiện thông báo. */
  onXong: (thongBao: ThongBao) => void;
  /** Tải lại danh sách và tìm nhân viên trong trang hiện tại; null nếu tải thất bại hoặc không thấy. */
  layBanMoiNhat: (maNguoiDung: string) => Promise<NhanVien | null>;
  /** Tải lại danh sách; true nếu tải thành công. */
  taiLaiDanhSach: () => Promise<boolean>;
  /** Máy chủ trả 404: màn hình báo và đóng hộp. */
  onKhongConTonTai: () => void;
};

export function NhanVienSuaDialog({
  nhanVien,
  onDong,
  onXong,
  layBanMoiNhat,
  taiLaiDanhSach,
  onKhongConTonTai,
}: NhanVienSuaDialogProps) {
  const form = useForm<GiaTriSuaNhanVien>({
    defaultValues: giaTriBanDau(nhanVien),
  });
  const { register, formState } = form;
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);
  const [loiKhongGan, setLoiKhongGan] = useState<string[]>([]);

  async function xuLyLoi(loi: ApiError) {
    if (laChuaBietKetQua(loi)) return;
    if (loi.maLoi === "DU_LIEU_KHONG_HOP_LE") {
      setLoiKhongGan(ganLoiMayChu(loi, form));
      return;
    }
    if (loi.maLoi === "XUNG_DOT_CAP_NHAT") {
      const banMoi = await layBanMoiNhat(nhanVien.maNguoiDung);
      if (banMoi === null) {
        // Không thấy trong trang hiện tại chưa chắc đã bị xóa: giữ dữ liệu đang nhập.
        setThongBao({
          tong: "warning",
          noiDung: THONG_DIEP_NHAN_VIEN.XUNG_DOT_KHONG_NAP,
        });
        return;
      }
      form.reset(giaTriBanDau(banMoi));
      setThongBao({ tong: "warning", noiDung: THONG_DIEP_NHAN_VIEN.XUNG_DOT });
      return;
    }
    if (loi.maLoi === "KHONG_TIM_THAY") {
      onKhongConTonTai();
      return;
    }
    setThongBao(thongBaoTheoLoi(loi));
  }

  const mutation = useSuaNhanVienMutation({
    onSuccess: (daLuu) =>
      onXong({ tong: "success", noiDung: daLuuNhanVien(daLuu.tenDangNhap) }),
    onError: (loi) => void xuLyLoi(loi),
  });
  const thaoTac = useThaoTacGhi(mutation);

  const luu = () => {
    setThongBao(null);
    setLoiKhongGan([]);
    void form.handleSubmit((giaTri) => {
      const email = giaTri.email.trim();
      thaoTac.gui({
        maNguoiDung: nhanVien.maNguoiDung,
        yeuCau: {
          hoTen: giaTri.hoTen.trim(),
          email: email === "" ? null : email,
        },
      });
    })();
  };

  // Tải lại thất bại thì giữ trạng thái chưa biết kết quả để người dùng kiểm tra lại sau.
  const kiemTraLai = async () => {
    if (await taiLaiDanhSach()) thaoTac.xacNhanDaKiemTra();
  };

  const loi = formState.errors;

  return (
    <Dialog
      open
      tieuDe="Sửa tài khoản nhân viên"
      kichThuoc="md"
      khoaDong={thaoTac.dangGui}
      onDong={onDong}
      hangNut={
        <>
          <Button onClick={onDong} disabled={thaoTac.dangGui}>
            Hủy
          </Button>
          <Button
            bienThe="primary"
            onClick={luu}
            dangXuLy={thaoTac.dangGui}
            disabled={thaoTac.chuaBietKetQua}
          >
            Lưu
          </Button>
        </>
      }
    >
      {thaoTac.chuaBietKetQua ? (
        <Banner
          tong="warning"
          hanhDong={{ nhan: "Kiểm tra lại", onClick: () => void kiemTraLai() }}
        >
          {THONG_DIEP_NHAN_VIEN.CHUA_BIET_KET_QUA_SUA}
        </Banner>
      ) : null}
      {thongBao !== null ? (
        <Banner
          tong={thongBao.tong}
          {...(thongBao.traceId !== undefined
            ? { traceId: thongBao.traceId }
            : {})}
        >
          {thongBao.noiDung}
        </Banner>
      ) : null}
      {loiKhongGan.length > 0 ? (
        <Banner tong="danger" dsLyDo={loiKhongGan} />
      ) : null}
      <form
        noValidate
        onSubmit={(suKien) => suKien.preventDefault()}
        className="flex flex-col gap-field"
      >
        <p className="type-caption text-text-secondary">* Bắt buộc</p>
        <FormField id="tenDangNhap" nhan="Tên đăng nhập">
          {(tt) => <TextField {...tt} readOnly value={nhanVien.tenDangNhap} />}
        </FormField>
        <FormField id="maNV" nhan="Mã nhân viên">
          {(tt) => <TextField {...tt} readOnly value={nhanVien.maNV} />}
        </FormField>
        <FormField
          id="hoTen"
          nhan="Họ tên"
          batBuoc
          {...(loi.hoTen?.message !== undefined
            ? { loi: loi.hoTen.message }
            : {})}
        >
          {(tt) => (
            <TextField
              {...tt}
              {...register("hoTen", {
                // NhanVienCapNhatRequest.hoTen: required, minLength 1
                validate: (giaTri) =>
                  giaTri.trim() !== "" || THONG_DIEP_NHAN_VIEN.NHAP_HO_TEN,
              })}
              autoComplete="off"
            />
          )}
        </FormField>
        <FormField
          id="email"
          nhan="Email"
          {...(loi.email?.message !== undefined
            ? { loi: loi.email.message }
            : {})}
        >
          {(tt) => (
            <TextField
              {...tt}
              {...register("email")}
              inputMode="email"
              autoComplete="off"
            />
          )}
        </FormField>
      </form>
    </Dialog>
  );
}
