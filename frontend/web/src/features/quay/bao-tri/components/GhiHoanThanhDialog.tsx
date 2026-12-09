"use client";

// Hộp Ghi hoàn thành bảo trì/sửa chữa — SCR-NV-14 (UI-Screens 6.14; UF-NV-07; ĐX-UF-05; E2).
// Sở hữu: Thịnh.
// - Nội dung thực hiện bắt buộc (minLength 1, pattern \S); Kết quả chọn một (RadioGroup); Ngày hoàn
//   thành bắt buộc, ô datetime-local hiểu là giờ Việt Nam, gửi kèm +07:00 (FA 4.8, ĐX-FA-10). Ô có `min`
//   là ngayLap để gợi ý; điều kiện "không sớm hơn ngayLap" do máy chủ xét, lỗi 400 gắn cạnh ô.
// - Hệ quả hiện theo kết quả đã chọn. Không có nút type="submit" (ĐX-DS-09).
// - Lỗi 400 gắn trường; lỗi khác và mất phản hồi chuyển lên màn hình.
import { useEffect, useState } from "react";
import { Controller, useForm, useWatch } from "react-hook-form";
import type { ApiError } from "@/shared/api/apiError";
import type { BaoTriSuaChua, KetQuaBaoTri } from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { Dialog } from "@/shared/components/Dialog";
import { FormField } from "@/shared/components/FormField";
import { RadioGroup } from "@/shared/components/RadioGroup";
import { TextArea } from "@/shared/components/TextArea";
import { TextField } from "@/shared/components/TextField";
import {
  formatNgayGio,
  thanhChuoiGioVn,
  thanhGiaTriNhapGioVn,
} from "@/shared/format/formatThoiGian";
import { ganLoiMayChu } from "@/shared/hooks/ganLoiMayChu";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { useHoanThanhBaoTriMutation } from "../hooks";

type GiaTriBieuMau = {
  noiDungThucHien: string;
  ketQua: KetQuaBaoTri | null;
  ngayHoanThanh: string;
};

const DS_KET_QUA: ReadonlyArray<{ giaTri: KetQuaBaoTri; nhan: string }> = [
  { giaTri: "DUA_VE_SAN_SANG", nhan: "Đưa về Sẵn sàng" },
  { giaTri: "DE_XUAT_THANH_LY", nhan: "Đề xuất thanh lý" },
];

const HE_QUA: Record<KetQuaBaoTri, string> = {
  DUA_VE_SAN_SANG:
    "Thiết bị về Sẵn sàng. Nếu có sinh viên chờ đúng loại tại phòng, hệ thống giữ chỗ và thông báo cho người đứng đầu ngay; không có người chờ thì thiết bị trở lại khả dụng.",
  DE_XUAT_THANH_LY:
    "Thiết bị giữ trạng thái Đang bảo trì/sửa chữa và vào danh sách chờ quản trị viên quyết định thanh lý.",
};

export function GhiHoanThanhDialog({
  banGhi,
  onDong,
  onXong,
  onLoi,
}: {
  banGhi: BaoTriSuaChua;
  onDong: () => void;
  onXong: (banGhi: BaoTriSuaChua) => void;
  /** Lỗi không thuộc trường nào (409, 404, mất phản hồi…): màn hình đóng hộp và xử lý. */
  onLoi: (loi: ApiError) => void;
}) {
  const form = useForm<GiaTriBieuMau>({
    defaultValues: { noiDungThucHien: "", ketQua: null, ngayHoanThanh: "" },
  });
  const { register, formState, control } = form;
  const ketQua = useWatch({ control, name: "ketQua" });
  const [loiKhongGan, setLoiKhongGan] = useState<string[]>([]);

  useEffect(() => {
    form.setFocus("noiDungThucHien");
  }, [form]);

  const thaoTac = useThaoTacGhi(
    useHoanThanhBaoTriMutation({
      onThanhCong: onXong,
      onLoi: (e) => {
        if (e.maLoi === "DU_LIEU_KHONG_HOP_LE") {
          const khongGan = ganLoiMayChu(e, form);
          // Máy chủ có thể trả 400 không kèm errors (đã gặp trên API thật, D24-T): không nuốt lỗi,
          // hiện detail (không phân nhánh theo detail, FC 5.5) hoặc thông điệp chung ở đầu hộp.
          const coLoiTruong = Object.keys(e.errors ?? {}).length > 0;
          setLoiKhongGan(
            coLoiTruong
              ? khongGan
              : [e.detail ?? "Dữ liệu không hợp lệ; kiểm tra lại các trường."],
          );
          return;
        }
        onLoi(e);
      },
    }),
  );

  const ghi = () => {
    setLoiKhongGan([]);
    void form.handleSubmit((gt) => {
      const ngay = thanhChuoiGioVn(gt.ngayHoanThanh);
      if (gt.ketQua === null || ngay === null) return;
      thaoTac.gui({
        maBaoTri: banGhi.maBaoTri,
        yeuCau: {
          noiDungThucHien: gt.noiDungThucHien.trim(),
          ketQua: gt.ketQua,
          ngayHoanThanh: ngay,
        },
      });
    })();
  };

  const loiNoiDung = formState.errors.noiDungThucHien?.message;
  const loiKetQua = formState.errors.ketQua?.message;
  const loiNgay = formState.errors.ngayHoanThanh?.message;

  return (
    <Dialog
      open
      tieuDe="Ghi hoàn thành"
      kichThuoc="md"
      khoaDong={thaoTac.dangGui}
      onDong={onDong}
      hangNut={
        <>
          <Button onClick={onDong} disabled={thaoTac.dangGui}>
            Hủy
          </Button>
          <Button bienThe="primary" onClick={ghi} dangXuLy={thaoTac.dangGui}>
            Ghi hoàn thành
          </Button>
        </>
      }
    >
      <p className="type-body">
        <span className="type-code">{banGhi.maThietBi}</span> ·{" "}
        {banGhi.tenThietBi} · lập lúc {formatNgayGio(banGhi.ngayLap)}
      </p>
      {loiKhongGan.length > 0 ? (
        <Banner tong="danger" dsLyDo={loiKhongGan} />
      ) : null}
      <form
        noValidate
        onSubmit={(suKien) => suKien.preventDefault()}
        className="flex flex-col gap-field"
      >
        <FormField
          id="noiDungThucHien"
          nhan="Nội dung thực hiện"
          batBuoc
          {...(loiNoiDung !== undefined ? { loi: loiNoiDung } : {})}
        >
          {(tt) => (
            <TextArea
              {...tt}
              {...register("noiDungThucHien", {
                validate: (v) => v.trim() !== "" || "Nhập nội dung thực hiện",
              })}
            />
          )}
        </FormField>
        <Controller
          control={control}
          name="ketQua"
          rules={{
            validate: (v) => v !== null || "Chọn kết quả",
          }}
          render={({ field }) => (
            <RadioGroup<KetQuaBaoTri>
              tenNhom="Kết quả"
              name="ketQua"
              batBuoc
              dsLuaChon={DS_KET_QUA}
              giaTri={field.value}
              onChange={field.onChange}
              ref={field.ref}
              {...(loiKetQua !== undefined ? { loi: loiKetQua } : {})}
            />
          )}
        />
        <FormField
          id="ngayHoanThanh"
          nhan="Ngày hoàn thành"
          batBuoc
          moTa={`Ngày và giờ (giờ Việt Nam), không sớm hơn lúc lập ${formatNgayGio(banGhi.ngayLap)}`}
          {...(loiNgay !== undefined ? { loi: loiNgay } : {})}
        >
          {(tt) => (
            <TextField
              {...tt}
              type="datetime-local"
              min={thanhGiaTriNhapGioVn(banGhi.ngayLap)}
              {...register("ngayHoanThanh", {
                validate: (v) =>
                  v === ""
                    ? "Nhập ngày hoàn thành"
                    : thanhChuoiGioVn(v) !== null ||
                      "Ngày hoàn thành không đúng định dạng",
              })}
            />
          )}
        </FormField>
      </form>
      {ketQua !== null ? (
        <Banner tong="info" tieuDe="Hệ quả">
          {HE_QUA[ketQua]}
        </Banner>
      ) : null}
    </Dialog>
  );
}
