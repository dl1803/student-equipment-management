"use client";

// Biểu mẫu tham số hệ thống — SCR-QT-08 (UI-Screens 7.8; DS 9.1, 9.2; UF-QT-02 A2, E1, E3).
// Sở hữu: Long.
// - Tám trường trong MỘT biểu mẫu, MỘT nút Lưu cho cả bộ (không lưu từng tham số).
// - Client chỉ kiểm tra cú pháp số nguyên và quy tắc cặp giờ (thamSoBieuMau.ts); miền giá trị do
//   máy chủ kiểm tra (422 GIA_TRI_CAU_HINH_KHONG_HOP_LE). Không điền giờ mặc định (ĐX-03).
// - Lưu chỉ kiểm tra rồi mở hộp xác nhận nêu quy tắc không hồi tố (ĐX-UF-05); không có
//   type="submit" nên Enter không tự lưu (ĐX-DS-09).
import { useState } from "react";
import { useForm } from "react-hook-form";
import { laChuaBietKetQua, type ApiError } from "@/shared/api/apiError";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { Card } from "@/shared/components/Card";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { FormField } from "@/shared/components/FormField";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { TextField } from "@/shared/components/TextField";
import { docSoNguyen } from "@/shared/format/docSo";
import { formatGio } from "@/shared/format/formatThoiGian";
import { ganLoiMayChu } from "@/shared/hooks/ganLoiMayChu";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { thongBaoTheoLoi, type ThongBao } from "@/shared/labels/thongDiepLoi";
import type { ThamSoHeThong } from "../api";
import { useLuuThamSoMutation } from "../hooks";
import {
  TRUONG_SO_NGUYEN,
  giaTriBieuMau,
  kiemTraGioQuay,
  yeuCauTuBieuMau,
  type GiaTriThamSo,
} from "../thamSoBieuMau";
import { THONG_DIEP_CAU_HINH } from "../thongDiep";

/** Hai trường giờ quầy; giờ có thể để trống (cùng trống hoặc cùng có), nên không đánh dấu bắt buộc. */
const TRUONG_GIO = [
  { ten: "gioMoCua", nhan: "Giờ mở cửa quầy (giờ Việt Nam, HH:mm)" },
  { ten: "gioDongCua", nhan: "Giờ đóng cửa quầy (giờ Việt Nam, HH:mm)" },
] as const;

export type ThamSoBieuMauProps = {
  /** Bộ tham số đã lưu trên máy chủ (dữ liệu của truy vấn). */
  thamSo: ThamSoHeThong;
  /** Tải lại và trả bộ tham số mới nhất; null nếu tải thất bại. */
  layBanMoiNhat: () => Promise<ThamSoHeThong | null>;
  /** Tải lại; true nếu tải thành công. */
  taiLaiDuLieu: () => Promise<boolean>;
};

export function ThamSoBieuMau({
  thamSo,
  layBanMoiNhat,
  taiLaiDuLieu,
}: ThamSoBieuMauProps) {
  const form = useForm<GiaTriThamSo>({
    defaultValues: giaTriBieuMau(thamSo),
  });
  const { register, formState } = form;
  const [xacNhan, setXacNhan] = useState<ThamSoHeThong | null>(null);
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
      const banMoi = await layBanMoiNhat();
      if (banMoi === null) {
        // Tải lại thất bại: giữ dữ liệu đang nhập.
        setThongBao({
          tong: "warning",
          noiDung: THONG_DIEP_CAU_HINH.XUNG_DOT_KHONG_NAP,
        });
        return;
      }
      form.reset(giaTriBieuMau(banMoi));
      setThongBao({ tong: "warning", noiDung: THONG_DIEP_CAU_HINH.XUNG_DOT });
      return;
    }
    if (loi.maLoi === "GIA_TRI_CAU_HINH_KHONG_HOP_LE") {
      // 422 thường không có errors theo trường; nếu có thì vẫn gắn vào đúng ô.
      setLoiKhongGan(ganLoiMayChu(loi, form));
      setThongBao({
        tong: "danger",
        noiDung: THONG_DIEP_CAU_HINH.KHONG_HOP_LE_THAM_SO,
      });
      return;
    }
    setThongBao(thongBaoTheoLoi(loi));
  }

  const mutation = useLuuThamSoMutation({
    onSuccess: (duLieu) => {
      setXacNhan(null);
      form.reset(giaTriBieuMau(duLieu));
      setThongBao({
        tong: "success",
        noiDung: THONG_DIEP_CAU_HINH.DA_LUU_THAM_SO,
      });
    },
    onError: (loi) => void xuLyLoi(loi),
  });
  const thaoTac = useThaoTacGhi(mutation);

  // Lưu ở biểu mẫu chỉ kiểm tra rồi mở hộp xác nhận; thao tác ghi gửi ở hộp xác nhận.
  const luu = () => {
    setThongBao(null);
    setLoiKhongGan([]);
    void form.handleSubmit((giaTri) => {
      const yeuCau = yeuCauTuBieuMau(giaTri);
      if (yeuCau === null) return; // Đã chặn bởi validate; giữ cho chắc kiểu.
      setXacNhan(yeuCau);
    })();
  };

  // Tải lại thất bại thì giữ trạng thái chưa biết kết quả để người dùng kiểm tra lại sau.
  const kiemTraLai = async () => {
    if (await taiLaiDuLieu()) thaoTac.xacNhanDaKiemTra();
  };

  return (
    <>
      <form
        noValidate
        onSubmit={(suKien) => suKien.preventDefault()}
        className="flex flex-col gap-section"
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

        <Card bienThe="TINH">
          <div className="flex flex-col gap-field">
            <p className="type-caption text-text-secondary">* Bắt buộc</p>
            {/* Hai cột, thứ tự trái sang phải (Wireframes SCR-QT-08); cặp giờ quầy cùng một hàng;
                ô nhập cùng hàng thẳng nhau dù nhãn xuống dòng (canTheoHangLuoi). */}
            <div className="grid grid-cols-2 gap-x-section gap-y-field">
              {TRUONG_SO_NGUYEN.map((truong) => {
                const loi = formState.errors[truong.ten]?.message;
                return (
                  <FormField
                    key={truong.ten}
                    id={truong.ten}
                    nhan={truong.nhan}
                    canTheoHangLuoi
                    batBuoc
                    {...(loi !== undefined ? { loi } : {})}
                  >
                    {(tt) => (
                      <TextField
                        {...tt}
                        {...register(truong.ten, {
                          // ThamSoHeThong: số nguyên; miền giá trị do máy chủ kiểm tra.
                          validate: (giaTri) =>
                            docSoNguyen(giaTri) !== null ||
                            THONG_DIEP_CAU_HINH.SO_NGUYEN_KHONG_AM,
                        })}
                        inputMode="numeric"
                        hauTo={truong.hauTo}
                      />
                    )}
                  </FormField>
                );
              })}
              {TRUONG_GIO.map((truong) => {
                const loi = formState.errors[truong.ten]?.message;
                const chuaThietLap =
                  thamSo[truong.ten] === null || thamSo[truong.ten] === "";
                return (
                  <FormField
                    key={truong.ten}
                    id={truong.ten}
                    nhan={truong.nhan}
                    canTheoHangLuoi
                    {...(loi !== undefined ? { loi } : {})}
                    {...(chuaThietLap
                      ? { moTa: THONG_DIEP_CAU_HINH.CHUA_THIET_LAP }
                      : {})}
                  >
                    {(tt) => (
                      <TextField
                        {...tt}
                        {...register(truong.ten, {
                          // PUT tham-so: cùng trống hoặc cùng có; giờ mở nhỏ hơn giờ đóng.
                          validate: (_gio, giaTri) =>
                            kiemTraGioQuay(giaTri.gioMoCua, giaTri.gioDongCua)[
                              truong.ten
                            ] ?? true,
                        })}
                        type="time"
                      />
                    )}
                  </FormField>
                );
              })}
            </div>
          </div>
        </Card>

        <div className="flex justify-end">
          <Button bienThe="primary" onClick={luu} disabled={thaoTac.biKhoa}>
            Lưu
          </Button>
        </div>
      </form>

      <ConfirmDialog
        open={xacNhan !== null}
        tieuDe="Lưu cấu hình"
        tomTat={
          <KeyValueList
            dsDong={
              xacNhan === null
                ? []
                : [
                    ...TRUONG_SO_NGUYEN.map((truong) => ({
                      ten: truong.nhan,
                      giaTri: `${xacNhan[truong.ten]} ${truong.hauTo}`,
                    })),
                    {
                      ten: "Giờ mở cửa quầy",
                      giaTri:
                        xacNhan.gioMoCua === null
                          ? THONG_DIEP_CAU_HINH.CHUA_THIET_LAP
                          : formatGio(xacNhan.gioMoCua),
                    },
                    {
                      ten: "Giờ đóng cửa quầy",
                      giaTri:
                        xacNhan.gioDongCua === null
                          ? THONG_DIEP_CAU_HINH.CHUA_THIET_LAP
                          : formatGio(xacNhan.gioDongCua),
                    },
                  ]
            }
          />
        }
        heQua={<p>{THONG_DIEP_CAU_HINH.KHONG_HOI_TO}</p>}
        nhanXacNhan="Lưu cấu hình"
        bienThe="primary"
        dangXuLy={thaoTac.dangGui}
        onXacNhan={() => {
          if (xacNhan !== null) thaoTac.gui(xacNhan);
        }}
        onDong={() => setXacNhan(null)}
      />
    </>
  );
}
