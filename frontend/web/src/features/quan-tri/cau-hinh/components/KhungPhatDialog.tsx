"use client";

// Biểu mẫu Thêm/Sửa khung phạt hư hỏng — SCR-QT-07 (UI-Screens 7.7; DS 9.1, 9.2, CMP-04 biến thể
// Số thập phân; UF-QT-02 A1). Sở hữu: Long.
// - Tỷ lệ nhập dạng chuỗi, đọc bằng docTyLePhanTram: `15,5` và `15.5` đều gửi JSON number 15.5;
//   không làm tròn, không chặn 0/âm/101 ở client (miền (0, 100] do máy chủ kiểm tra → 422).
// - Lưu ở biểu mẫu chỉ kiểm tra rồi mở hộp xác nhận nêu quy tắc không hồi tố (ĐX-UF-05).
import { useState } from "react";
import { useForm } from "react-hook-form";
import { laChuaBietKetQua, type ApiError } from "@/shared/api/apiError";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { Dialog } from "@/shared/components/Dialog";
import { FormField } from "@/shared/components/FormField";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { TextField } from "@/shared/components/TextField";
import { formatTyLePhanTram } from "@/shared/format/formatSo";
import { ganLoiMayChu } from "@/shared/hooks/ganLoiMayChu";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { thongBaoTheoLoi, type ThongBao } from "@/shared/labels/thongDiepLoi";
import type { KhungPhat, KhungPhatRequest } from "../api";
import { docTyLePhanTram } from "../docTyLePhanTram";
import { useLuuKhungPhatMutation } from "../hooks";
import {
  THONG_DIEP_CAU_HINH,
  daLuuKhungPhat,
  daThemKhungPhat,
} from "../thongDiep";

/** Tên trường trùng thuộc tính JSON của KhungPhatRequest; tỷ lệ nhập dạng chuỗi (FC 5.6). */
type GiaTriKhungPhat = { tenKhung: string; tyLePhanTram: string };

export type KhungPhatDialogProps = {
  /** null: thêm khung mới. */
  khung: KhungPhat | null;
  onDong: () => void;
  /** Lưu thành công: màn hình đóng hộp và hiện thông báo. */
  onXong: (thongBao: ThongBao) => void;
  /** Tải lại danh sách và tìm khung trong trang hiện tại; null nếu tải thất bại hoặc không thấy. */
  layBanMoiNhat: (maKhung: string) => Promise<KhungPhat | null>;
  /** Tải lại danh sách; true nếu tải thành công. */
  taiLaiDanhSach: () => Promise<boolean>;
  onKhongConTonTai: () => void;
};

function giaTriBanDau(khung: KhungPhat | null): GiaTriKhungPhat {
  return {
    tenKhung: khung?.tenKhung ?? "",
    tyLePhanTram: khung === null ? "" : String(khung.tyLePhanTram),
  };
}

export function KhungPhatDialog({
  khung,
  onDong,
  onXong,
  layBanMoiNhat,
  taiLaiDanhSach,
  onKhongConTonTai,
}: KhungPhatDialogProps) {
  const laThem = khung === null;
  const form = useForm<GiaTriKhungPhat>({
    defaultValues: giaTriBanDau(khung),
  });
  const { register, formState } = form;
  const [xacNhan, setXacNhan] = useState<KhungPhatRequest | null>(null);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);
  const [loiKhongGan, setLoiKhongGan] = useState<string[]>([]);

  async function xuLyLoi(loi: ApiError) {
    setXacNhan(null);
    if (laChuaBietKetQua(loi)) return;
    if (loi.maLoi === "DU_LIEU_KHONG_HOP_LE") {
      setLoiKhongGan(ganLoiMayChu(loi, form));
      return;
    }
    if (khung !== null && loi.maLoi === "XUNG_DOT_CAP_NHAT") {
      const banMoi = await layBanMoiNhat(khung.maKhung);
      if (banMoi === null) {
        // Tải lại thất bại hoặc không thấy trong trang hiện tại: giữ dữ liệu đang nhập.
        setThongBao({
          tong: "warning",
          noiDung: THONG_DIEP_CAU_HINH.XUNG_DOT_KHONG_NAP,
        });
        return;
      }
      form.reset(giaTriBanDau(banMoi));
      setThongBao({ tong: "warning", noiDung: THONG_DIEP_CAU_HINH.XUNG_DOT });
      return;
    }
    if (khung !== null && loi.maLoi === "KHONG_TIM_THAY") {
      onKhongConTonTai();
      return;
    }
    if (loi.maLoi === "GIA_TRI_CAU_HINH_KHONG_HOP_LE") {
      setThongBao({
        tong: "danger",
        noiDung: THONG_DIEP_CAU_HINH.KHONG_HOP_LE_KHUNG_PHAT,
      });
      return;
    }
    setThongBao(thongBaoTheoLoi(loi));
  }

  const mutation = useLuuKhungPhatMutation({
    onSuccess: (daLuu) => {
      const tyLe = formatTyLePhanTram(daLuu.tyLePhanTram);
      onXong({
        tong: "success",
        noiDung: laThem
          ? daThemKhungPhat(daLuu.tenKhung, tyLe)
          : daLuuKhungPhat(daLuu.tenKhung, tyLe),
      });
    },
    onError: (loi) => void xuLyLoi(loi),
  });
  const thaoTac = useThaoTacGhi(mutation);

  const luu = () => {
    setThongBao(null);
    setLoiKhongGan([]);
    void form.handleSubmit((giaTri) => {
      const tyLePhanTram = docTyLePhanTram(giaTri.tyLePhanTram);
      if (tyLePhanTram === null) return; // Đã chặn bởi validate; giữ cho chắc kiểu.
      setXacNhan({ tenKhung: giaTri.tenKhung.trim(), tyLePhanTram });
    })();
  };

  // Tải lại thất bại thì giữ trạng thái chưa biết kết quả để người dùng kiểm tra lại sau.
  const kiemTraLai = async () => {
    if (await taiLaiDanhSach()) thaoTac.xacNhanDaKiemTra();
  };

  const loiTen = formState.errors.tenKhung?.message;
  const loiTyLe = formState.errors.tyLePhanTram?.message;

  return (
    <>
      <Dialog
        open
        tieuDe={laThem ? "Thêm khung phạt" : "Sửa khung phạt"}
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
          <FormField
            id="tenKhung"
            nhan="Tên khung"
            batBuoc
            {...(loiTen !== undefined ? { loi: loiTen } : {})}
          >
            {(tt) => (
              <TextField
                {...tt}
                {...register("tenKhung", {
                  validate: (giaTri) =>
                    giaTri.trim() !== "" || THONG_DIEP_CAU_HINH.NHAP_TEN_KHUNG,
                })}
              />
            )}
          </FormField>
          <FormField
            id="tyLePhanTram"
            nhan="Tỷ lệ phần trăm"
            batBuoc
            {...(loiTyLe !== undefined ? { loi: loiTyLe } : {})}
          >
            {(tt) => (
              <TextField
                {...tt}
                {...register("tyLePhanTram", {
                  // KhungPhatRequest.tyLePhanTram: required, number; miền (0, 100] do BE kiểm tra.
                  validate: (giaTri) =>
                    docTyLePhanTram(giaTri) !== null ||
                    THONG_DIEP_CAU_HINH.TY_LE_SAI_CU_PHAP,
                })}
                inputMode="decimal"
                hauTo="%"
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
              { ten: "Tên khung", giaTri: xacNhan?.tenKhung },
              {
                ten: "Tỷ lệ phần trăm",
                giaTri:
                  xacNhan !== null
                    ? formatTyLePhanTram(xacNhan.tyLePhanTram)
                    : null,
              },
            ]}
          />
        }
        heQua={<p>{THONG_DIEP_CAU_HINH.KHONG_HOI_TO}</p>}
        nhanXacNhan="Lưu cấu hình"
        bienThe="primary"
        dangXuLy={thaoTac.dangGui}
        onXacNhan={() => {
          if (xacNhan !== null)
            thaoTac.gui({
              maKhung: khung?.maKhung ?? null,
              yeuCau: xacNhan,
            });
        }}
        onDong={() => setXacNhan(null)}
      />
    </>
  );
}
