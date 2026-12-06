"use client";

// Biểu mẫu sửa phí trả trễ của MỘT loại — SCR-QT-06 (UI-Screens 7.6; DS 9.1, 9.2; UF-QT-02).
// Sở hữu: Long.
// - Một trường: phí trả trễ mỗi ngày, số nguyên không âm (PhiTreRequest). Lưu mở hộp xác nhận
//   nêu quy tắc không hồi tố (ĐX-UF-05).
// - Client chỉ kiểm tra cú pháp số nguyên không âm (FC 5.6); giới hạn trên do máy chủ kiểm tra
//   (422 GIA_TRI_CAU_HINH_KHONG_HOP_LE).
// - Mọi lỗi của thao tác lưu đóng hộp xác nhận và hiện ở đầu biểu mẫu, nơi người dùng sửa được.
import { useState } from "react";
import { useForm } from "react-hook-form";
import { laChuaBietKetQua, type ApiError } from "@/shared/api/apiError";
import type { LoaiThietBi } from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { Dialog } from "@/shared/components/Dialog";
import { FormField } from "@/shared/components/FormField";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { TextField } from "@/shared/components/TextField";
import { docSoNguyen } from "@/shared/format/docSo";
import { formatTien } from "@/shared/format/formatSo";
import { ganLoiMayChu } from "@/shared/hooks/ganLoiMayChu";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { thongBaoTheoLoi, type ThongBao } from "@/shared/labels/thongDiepLoi";
import type { PhiTreRequest } from "../api";
import { useLuuPhiTreMutation } from "../hooks";
import { THONG_DIEP_CAU_HINH, daLuuPhiTre } from "../thongDiep";

/** Tên trường trùng thuộc tính JSON của PhiTreRequest; số nhập dạng chuỗi (FC 5.6). */
type GiaTriPhiTre = { phiTreMoiNgay: string };

export type SuaPhiTreDialogProps = {
  loai: LoaiThietBi;
  onDong: () => void;
  /** Lưu thành công: màn hình đóng hộp và hiện thông báo. */
  onXong: (thongBao: ThongBao) => void;
  /** Tải lại danh sách và tìm loại trong trang hiện tại; null nếu tải thất bại hoặc không thấy. */
  layBanMoiNhat: (maLoai: string) => Promise<LoaiThietBi | null>;
  /** Tải lại danh sách; true nếu tải thành công. */
  taiLaiDanhSach: () => Promise<boolean>;
  onKhongConTonTai: () => void;
};

export function SuaPhiTreDialog({
  loai,
  onDong,
  onXong,
  layBanMoiNhat,
  taiLaiDanhSach,
  onKhongConTonTai,
}: SuaPhiTreDialogProps) {
  const form = useForm<GiaTriPhiTre>({
    defaultValues: { phiTreMoiNgay: String(loai.phiTreMoiNgay) },
  });
  const { register, formState } = form;
  const [xacNhan, setXacNhan] = useState<PhiTreRequest | null>(null);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);
  const [loiKhongGan, setLoiKhongGan] = useState<string[]>([]);

  async function xuLyLoi(loi: ApiError) {
    setXacNhan(null);
    if (laChuaBietKetQua(loi)) return;
    if (loi.maLoi === "DU_LIEU_KHONG_HOP_LE") {
      setLoiKhongGan(ganLoiMayChu(loi, form));
      return;
    }
    if (loi.maLoi === "XUNG_DOT_CAP_NHAT") {
      const banMoi = await layBanMoiNhat(loai.maLoai);
      if (banMoi === null) {
        // Tải lại thất bại hoặc không thấy trong trang hiện tại: giữ dữ liệu đang nhập.
        setThongBao({
          tong: "warning",
          noiDung: THONG_DIEP_CAU_HINH.XUNG_DOT_KHONG_NAP,
        });
        return;
      }
      form.reset({ phiTreMoiNgay: String(banMoi.phiTreMoiNgay) });
      setThongBao({ tong: "warning", noiDung: THONG_DIEP_CAU_HINH.XUNG_DOT });
      return;
    }
    if (loi.maLoi === "KHONG_TIM_THAY") {
      onKhongConTonTai();
      return;
    }
    if (loi.maLoi === "GIA_TRI_CAU_HINH_KHONG_HOP_LE") {
      setThongBao({
        tong: "danger",
        noiDung: THONG_DIEP_CAU_HINH.KHONG_HOP_LE_PHI_TRE,
      });
      return;
    }
    setThongBao(thongBaoTheoLoi(loi));
  }

  const mutation = useLuuPhiTreMutation({
    onSuccess: (daLuu) =>
      onXong({
        tong: "success",
        noiDung: daLuuPhiTre(loai.tenLoai, formatTien(daLuu.phiTreMoiNgay)),
      }),
    onError: (loi) => void xuLyLoi(loi),
  });
  const thaoTac = useThaoTacGhi(mutation);

  // Lưu ở biểu mẫu chỉ kiểm tra rồi mở hộp xác nhận; thao tác ghi gửi ở hộp xác nhận.
  const luu = () => {
    setThongBao(null);
    setLoiKhongGan([]);
    void form.handleSubmit((giaTri) => {
      const phiTreMoiNgay = docSoNguyen(giaTri.phiTreMoiNgay);
      if (phiTreMoiNgay === null) return; // Đã chặn bởi validate; giữ cho chắc kiểu.
      setXacNhan({ phiTreMoiNgay });
    })();
  };

  // Tải lại thất bại thì giữ trạng thái chưa biết kết quả để người dùng kiểm tra lại sau.
  const kiemTraLai = async () => {
    if (await taiLaiDanhSach()) thaoTac.xacNhanDaKiemTra();
  };

  const loiPhi = formState.errors.phiTreMoiNgay?.message;

  return (
    <>
      <Dialog
        open
        tieuDe="Sửa phí trả trễ"
        kichThuoc="sm"
        khoaDong={thaoTac.dangGui}
        onDong={onDong}
        hangNut={
          <>
            <Button onClick={onDong} disabled={thaoTac.dangGui}>
              Hủy
            </Button>
            <Button bienThe="primary" onClick={luu} disabled={thaoTac.biKhoa}>
              Lưu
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
            {THONG_DIEP_CAU_HINH.CHUA_BIET_KET_QUA}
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
          <KeyValueList dsDong={[{ ten: "Loại", giaTri: loai.tenLoai }]} />
          <FormField
            id="phiTreMoiNgay"
            nhan="Phí trả trễ mỗi ngày"
            batBuoc
            {...(loiPhi !== undefined ? { loi: loiPhi } : {})}
          >
            {(tt) => (
              <TextField
                {...tt}
                {...register("phiTreMoiNgay", {
                  // PhiTreRequest.phiTreMoiNgay: required, integer, không âm
                  validate: (giaTri) =>
                    docSoNguyen(giaTri) !== null || "Nhập số nguyên không âm",
                })}
                inputMode="numeric"
                hauTo="VNĐ"
              />
            )}
          </FormField>
        </form>
      </Dialog>
      <ConfirmDialog
        open={xacNhan !== null}
        tieuDe="Lưu cấu hình"
        tomTat={
          <KeyValueList
            dsDong={[
              { ten: "Loại thiết bị", giaTri: loai.tenLoai },
              {
                ten: "Phí trả trễ mỗi ngày",
                giaTri:
                  xacNhan !== null ? formatTien(xacNhan.phiTreMoiNgay) : null,
              },
            ]}
          />
        }
        heQua={
          <>
            <p>{THONG_DIEP_CAU_HINH.KHONG_HOI_TO_PHI_TRE}</p>
            <p>{THONG_DIEP_CAU_HINH.KHONG_HOI_TO}</p>
          </>
        }
        nhanXacNhan="Lưu cấu hình"
        bienThe="primary"
        dangXuLy={thaoTac.dangGui}
        onXacNhan={() => {
          if (xacNhan !== null)
            thaoTac.gui({ maLoai: loai.maLoai, yeuCau: xacNhan });
        }}
        onDong={() => setXacNhan(null)}
      />
    </>
  );
}
