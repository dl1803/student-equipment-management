"use client";

// Hộp Đặt lại mật khẩu nhân viên — SCR-QT-09 (UI-Screens 7.9; UF-QT-03; DS 9.1, 9.2; Wireframes P-04).
// Sở hữu: Long.
// - Một ô "Mật khẩu mới" (bắt buộc, tối thiểu 8 ký tự, không trim). Đặt lại mở hộp xác nhận
//   (ĐX-UF-05); thao tác ghi gửi ở hộp xác nhận. API trả 204, không có thân phản hồi.
// - Mật khẩu chỉ nằm trong React Hook Form, không vào useState, URL, thông báo lỗi hay hộp xác nhận
//   (FC 5.6). Sau khi có kết quả (thành công hoặc lỗi): reset() mutation và resetField, kể cả khi
//   biểu mẫu còn mounted (FA 3.5, 4.8). reset() chạy trong useEffect theo trạng thái mutation,
//   KHÔNG trong onSuccess/onError: reset trước khi mutation chuyển trạng thái cuối làm mất callback
//   của useThaoTacGhi (như NhanVienTaoDialog).
// - Mọi lỗi của thao tác ghi đóng hộp xác nhận và hiện ở biểu mẫu. Mất kết nối: chưa xác định được
//   kết quả; không có API đọc mật khẩu nên Kiểm tra lại chỉ tải lại danh sách rồi mở khóa Đặt lại,
//   người dùng nhập lại mật khẩu mới (mật khẩu cũ đã bị xóa khỏi biểu mẫu).
import { useEffect, useState } from "react";
import { useForm } from "react-hook-form";
import { laChuaBietKetQua, type ApiError } from "@/shared/api/apiError";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { Dialog } from "@/shared/components/Dialog";
import { FormField } from "@/shared/components/FormField";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { TextField } from "@/shared/components/TextField";
import { ganLoiMayChu } from "@/shared/hooks/ganLoiMayChu";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { thongBaoTheoLoi, type ThongBao } from "@/shared/labels/thongDiepLoi";
import type { NhanVien } from "../api";
import { useDatLaiMatKhauNhanVienMutation } from "../hooks";
import { THONG_DIEP_NHAN_VIEN, daDatLaiMatKhau } from "../thongDiep";

/** Tên trường trùng thuộc tính JSON của DatLaiMatKhauRequest để gắn lỗi máy chủ. */
type GiaTriDatLai = { matKhauMoi: string };

const MAC_DINH: GiaTriDatLai = { matKhauMoi: "" };

/** DatLaiMatKhauRequest.matKhauMoi: minLength 8. */
const DO_DAI_MAT_KHAU_TOI_THIEU = 8;

export type NhanVienDatLaiMatKhauDialogProps = {
  nhanVien: NhanVien;
  onDong: () => void;
  /** Đặt lại thành công: màn hình đóng hộp và hiện thông báo. */
  onXong: (thongBao: ThongBao) => void;
  /** Tải lại danh sách; true nếu tải thành công. */
  taiLaiDanhSach: () => Promise<boolean>;
  /** Máy chủ trả 404: màn hình báo và đóng hộp. */
  onKhongConTonTai: () => void;
};

export function NhanVienDatLaiMatKhauDialog({
  nhanVien,
  onDong,
  onXong,
  taiLaiDanhSach,
  onKhongConTonTai,
}: NhanVienDatLaiMatKhauDialogProps) {
  const form = useForm<GiaTriDatLai>({ defaultValues: MAC_DINH });
  const { register, formState, resetField } = form;
  const [xacNhan, setXacNhan] = useState(false);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);
  const [loiKhongGan, setLoiKhongGan] = useState<string[]>([]);

  function xuLyLoi(loi: ApiError) {
    setXacNhan(false);
    if (laChuaBietKetQua(loi)) return; // useThaoTacGhi giữ khóa và hiện nhánh chưa biết kết quả.
    if (loi.maLoi === "DU_LIEU_KHONG_HOP_LE") {
      setLoiKhongGan(ganLoiMayChu(loi, form));
      return;
    }
    if (loi.maLoi === "KHONG_TIM_THAY") {
      onKhongConTonTai();
      return;
    }
    setThongBao(thongBaoTheoLoi(loi));
  }

  const mutation = useDatLaiMatKhauNhanVienMutation({
    onSuccess: () =>
      onXong({
        tong: "success",
        noiDung: daDatLaiMatKhau(nhanVien.tenDangNhap),
      }),
    onError: xuLyLoi,
  });
  const thaoTac = useThaoTacGhi(mutation);

  // Dọn mật khẩu sau kết quả (FA 3.5, 4.8). Không reset khi đang chờ (status "pending").
  const trangThaiGhi = mutation.status;
  const resetMutation = mutation.reset;
  useEffect(() => {
    if (trangThaiGhi === "success" || trangThaiGhi === "error") {
      resetField("matKhauMoi", { keepError: true });
      resetMutation();
    }
  }, [trangThaiGhi, resetField, resetMutation]);

  // Đặt lại ở biểu mẫu chỉ kiểm tra rồi mở hộp xác nhận; thao tác ghi gửi ở hộp xác nhận.
  const datLai = () => {
    setThongBao(null);
    setLoiKhongGan([]);
    void form.handleSubmit(() => {
      setXacNhan(true);
    })();
  };

  // Tải lại thất bại thì giữ trạng thái chưa biết kết quả để người dùng kiểm tra lại sau.
  const kiemTraLai = async () => {
    if (await taiLaiDanhSach()) thaoTac.xacNhanDaKiemTra();
  };

  const loi = formState.errors;

  return (
    <>
      <Dialog
        open
        tieuDe="Đặt lại mật khẩu nhân viên"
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
              onClick={datLai}
              disabled={thaoTac.chuaBietKetQua}
            >
              Đặt lại
            </Button>
          </>
        }
      >
        {thaoTac.chuaBietKetQua ? (
          <Banner
            tong="warning"
            hanhDong={{
              nhan: "Kiểm tra lại",
              onClick: () => void kiemTraLai(),
            }}
          >
            {THONG_DIEP_NHAN_VIEN.CHUA_BIET_KET_QUA_DAT_LAI}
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
        <KeyValueList
          dsDong={[
            { ten: "Tên đăng nhập", giaTri: nhanVien.tenDangNhap },
            { ten: "Họ tên", giaTri: nhanVien.hoTen },
          ]}
        />
        <form
          noValidate
          onSubmit={(suKien) => suKien.preventDefault()}
          className="flex flex-col gap-field"
        >
          <FormField
            id="matKhauMoi"
            nhan="Mật khẩu mới"
            batBuoc
            moTa="Tối thiểu 8 ký tự"
            {...(loi.matKhauMoi?.message !== undefined
              ? { loi: loi.matKhauMoi.message }
              : {})}
          >
            {(tt) => (
              <TextField
                {...tt}
                {...register("matKhauMoi", {
                  // DatLaiMatKhauRequest.matKhauMoi: required, minLength 8; không trim mật khẩu
                  validate: (giaTri) =>
                    giaTri === ""
                      ? THONG_DIEP_NHAN_VIEN.NHAP_MAT_KHAU_MOI
                      : giaTri.length >= DO_DAI_MAT_KHAU_TOI_THIEU ||
                        THONG_DIEP_NHAN_VIEN.MAT_KHAU_NGAN,
                })}
                type="password"
                autoComplete="new-password"
              />
            )}
          </FormField>
        </form>
      </Dialog>
      <ConfirmDialog
        open={xacNhan}
        tieuDe="Đặt lại mật khẩu"
        tomTat={
          <KeyValueList
            dsDong={[
              { ten: "Tên đăng nhập", giaTri: nhanVien.tenDangNhap },
              { ten: "Họ tên", giaTri: nhanVien.hoTen },
            ]}
          />
        }
        heQua={THONG_DIEP_NHAN_VIEN.HE_QUA_DAT_LAI_MAT_KHAU}
        nhanXacNhan="Đặt lại mật khẩu"
        bienThe="primary"
        dangXuLy={thaoTac.dangGui}
        onXacNhan={() =>
          thaoTac.gui({
            maNguoiDung: nhanVien.maNguoiDung,
            yeuCau: { matKhauMoi: form.getValues("matKhauMoi") },
          })
        }
        onDong={() => setXacNhan(false)}
      />
    </>
  );
}
