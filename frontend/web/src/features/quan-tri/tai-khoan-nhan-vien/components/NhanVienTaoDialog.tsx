"use client";

// Biểu mẫu Tạo tài khoản nhân viên — SCR-QT-09 (UI-Screens 7.9; UF-QT-03; DS 9.1, CMP-26 loại
// Biểu mẫu). Sở hữu: Long.
// - Theo DS 9.2 và Wireframes SCR-QT-09, Tạo tài khoản không có hộp xác nhận; hệ quả (tài khoản
//   Hoạt động, chưa có quyền phòng) nêu ngay trong biểu mẫu.
// - Mật khẩu chỉ nằm trong React Hook Form, không vào useState, URL hay thông báo lỗi (FC 5.6).
//   Sau khi có kết quả (thành công hoặc lỗi): reset() mutation và resetField("matKhau"), kể cả khi
//   biểu mẫu còn mounted (FA 3.5, 4.8). Các trường khác được giữ khi lỗi.
// - reset() chạy trong useEffect theo trạng thái mutation, KHÔNG trong onSuccess/onError của
//   mutation: reset trước khi mutation chuyển trạng thái cuối làm mất callback của useThaoTacGhi.
// - email để trống gửi null (máy chủ chỉ bỏ qua kiểm tra định dạng khi email là null).
import { useEffect, useState } from "react";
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
import { useTaoNhanVienMutation } from "../hooks";
import { THONG_DIEP_NHAN_VIEN, daTaoNhanVien } from "../thongDiep";

/** Tên trường trùng thuộc tính JSON của NhanVienTaoMoiRequest (kể cả `maNV`) để gắn lỗi máy chủ. */
type GiaTriTaoNhanVien = {
  tenDangNhap: string;
  matKhau: string;
  hoTen: string;
  maNV: string;
  email: string;
};

const MAC_DINH: GiaTriTaoNhanVien = {
  tenDangNhap: "",
  matKhau: "",
  hoTen: "",
  maNV: "",
  email: "",
};

/** NhanVienTaoMoiRequest.matKhau: minLength 8. */
const DO_DAI_MAT_KHAU_TOI_THIEU = 8;

const batBuoc = (thongDiep: string) => (v: string) =>
  v.trim() !== "" || thongDiep;

export type NhanVienTaoDialogProps = {
  onDong: () => void;
  /** Tạo thành công: màn hình đóng hộp và hiện thông báo. */
  onXong: (thongBao: ThongBao) => void;
  /** Tải lại danh sách; true nếu tải thành công. */
  taiLaiDanhSach: () => Promise<boolean>;
};

export function NhanVienTaoDialog({
  onDong,
  onXong,
  taiLaiDanhSach,
}: NhanVienTaoDialogProps) {
  const form = useForm<GiaTriTaoNhanVien>({ defaultValues: MAC_DINH });
  const { register, formState, resetField } = form;
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);
  const [loiKhongGan, setLoiKhongGan] = useState<string[]>([]);

  function xuLyLoi(loi: ApiError) {
    if (laChuaBietKetQua(loi)) return; // useThaoTacGhi giữ khóa và hiện nhánh chưa biết kết quả.
    if (loi.maLoi === "TEN_DANG_NHAP_TRUNG") {
      form.setError(
        "tenDangNhap",
        { type: "server", message: THONG_DIEP_NHAN_VIEN.TEN_DANG_NHAP_TRUNG },
        { shouldFocus: true },
      );
      return;
    }
    if (loi.maLoi === "MA_NV_TRUNG") {
      form.setError(
        "maNV",
        { type: "server", message: THONG_DIEP_NHAN_VIEN.MA_NV_TRUNG },
        { shouldFocus: true },
      );
      return;
    }
    if (loi.maLoi === "DU_LIEU_KHONG_HOP_LE") {
      setLoiKhongGan(ganLoiMayChu(loi, form));
      return;
    }
    setThongBao(thongBaoTheoLoi(loi));
  }

  const mutation = useTaoNhanVienMutation({
    onSuccess: (daTao) =>
      onXong({ tong: "success", noiDung: daTaoNhanVien(daTao.tenDangNhap) }),
    onError: xuLyLoi,
  });
  const thaoTac = useThaoTacGhi(mutation);

  // Dọn mật khẩu sau kết quả (FA 3.5, 4.8). Không reset khi đang chờ (status "pending").
  const trangThaiGhi = mutation.status;
  const resetMutation = mutation.reset;
  useEffect(() => {
    if (trangThaiGhi === "success" || trangThaiGhi === "error") {
      resetField("matKhau", { keepError: true });
      resetMutation();
    }
  }, [trangThaiGhi, resetField, resetMutation]);

  const tao = () => {
    setThongBao(null);
    setLoiKhongGan([]);
    void form.handleSubmit((giaTri) => {
      const email = giaTri.email.trim();
      thaoTac.gui({
        tenDangNhap: giaTri.tenDangNhap.trim(),
        matKhau: giaTri.matKhau,
        hoTen: giaTri.hoTen.trim(),
        maNV: giaTri.maNV.trim(),
        email: email === "" ? null : email,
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
      tieuDe="Tạo tài khoản"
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
            onClick={tao}
            dangXuLy={thaoTac.dangGui}
            disabled={thaoTac.chuaBietKetQua}
          >
            Tạo
          </Button>
        </>
      }
    >
      {thaoTac.chuaBietKetQua ? (
        <Banner
          tong="warning"
          hanhDong={{ nhan: "Kiểm tra lại", onClick: () => void kiemTraLai() }}
        >
          {THONG_DIEP_NHAN_VIEN.CHUA_BIET_KET_QUA_TAO}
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
        <FormField
          id="tenDangNhap"
          nhan="Tên đăng nhập"
          batBuoc
          {...(loi.tenDangNhap?.message !== undefined
            ? { loi: loi.tenDangNhap.message }
            : {})}
        >
          {(tt) => (
            <TextField
              {...tt}
              {...register("tenDangNhap", {
                // NhanVienTaoMoiRequest.tenDangNhap: required, minLength 1
                validate: batBuoc(THONG_DIEP_NHAN_VIEN.NHAP_TEN_DANG_NHAP),
              })}
              autoComplete="off"
            />
          )}
        </FormField>
        <FormField
          id="matKhau"
          nhan="Mật khẩu"
          batBuoc
          moTa="Tối thiểu 8 ký tự"
          {...(loi.matKhau?.message !== undefined
            ? { loi: loi.matKhau.message }
            : {})}
        >
          {(tt) => (
            <TextField
              {...tt}
              {...register("matKhau", {
                // NhanVienTaoMoiRequest.matKhau: required, minLength 8; không trim mật khẩu
                validate: (giaTri) =>
                  giaTri === ""
                    ? THONG_DIEP_NHAN_VIEN.NHAP_MAT_KHAU
                    : giaTri.length >= DO_DAI_MAT_KHAU_TOI_THIEU ||
                      THONG_DIEP_NHAN_VIEN.MAT_KHAU_NGAN,
              })}
              type="password"
              autoComplete="new-password"
            />
          )}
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
                // NhanVienTaoMoiRequest.hoTen: required, minLength 1
                validate: batBuoc(THONG_DIEP_NHAN_VIEN.NHAP_HO_TEN),
              })}
              autoComplete="off"
            />
          )}
        </FormField>
        <FormField
          id="maNV"
          nhan="Mã nhân viên"
          batBuoc
          {...(loi.maNV?.message !== undefined
            ? { loi: loi.maNV.message }
            : {})}
        >
          {(tt) => (
            <TextField
              {...tt}
              {...register("maNV", {
                // NhanVienTaoMoiRequest.maNV: required, minLength 1
                validate: batBuoc(THONG_DIEP_NHAN_VIEN.NHAP_MA_NV),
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
        <p className="type-caption text-text-secondary">
          {THONG_DIEP_NHAN_VIEN.HE_QUA_TAO}
        </p>
      </form>
    </Dialog>
  );
}
