"use client";

// Biểu mẫu sửa quy định mượn của MỘT nhóm — SCR-QT-05 (UI-Screens 7.5; DS 9.1, 9.2; UF-QT-02).
// Sở hữu: Long.
// - Lưu mở hộp xác nhận (ĐX-UF-05): thay thế toàn bộ quy định của nhóm, không hồi tố.
// - Kiểm tra phía client chỉ theo openapi.yaml và UI-Screens 7.5: số nguyên lớn hơn 0 (FC 5.6).
//   Quy tắc nghiệp vụ do máy chủ kiểm tra (422 GIA_TRI_CAU_HINH_KHONG_HOP_LE).
// - Mọi lỗi của thao tác lưu đóng hộp xác nhận và hiện ở đầu biểu mẫu, nơi người dùng sửa được.
import { useState } from "react";
import { Controller, useFieldArray, useForm, useWatch } from "react-hook-form";
import { laChuaBietKetQua, type ApiError } from "@/shared/api/apiError";
import type { LoaiThietBi } from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { Dialog } from "@/shared/components/Dialog";
import { FormField } from "@/shared/components/FormField";
import { IconButton } from "@/shared/components/IconButton";
import { IconClose } from "@/shared/components/icons/IconClose";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { Select, type LuaChon } from "@/shared/components/Select";
import { TextField } from "@/shared/components/TextField";
import { docSoNguyen } from "@/shared/format/docSo";
import { ganLoiMayChu } from "@/shared/hooks/ganLoiMayChu";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { thongBaoTheoLoi, type ThongBao } from "@/shared/labels/thongDiepLoi";
import type { CapNhatQuyDinhMuonRequest, QuyDinhNhom } from "../api";
import { useLuuQuyDinhMuonMutation, useTatCaLoaiQuery } from "../hooks";
import { THONG_DIEP_CAU_HINH, daLuuQuyDinh } from "../thongDiep";

/** Một dòng ngoại lệ; số nhập dạng chuỗi, đổi bằng docSoNguyen trước khi gửi (FC 5.6). */
type DongNgoaiLe = { maLoai: string; thoiGianMuonToiDaGio: string };

/** Tên trường trùng thuộc tính JSON của CapNhatQuyDinhMuonRequest (FC 5.6). */
type GiaTriQuyDinh = {
  soThietBiToiDa: string;
  thoiGianMuonToiDaGio: string;
  dsNgoaiLeTheoLoai: DongNgoaiLe[];
};

export type QuyDinhNhomDialogProps = {
  nhom: QuyDinhNhom;
  onDong: () => void;
  /** Lưu thành công: màn hình đóng hộp và hiện thông báo. */
  onXong: (thongBao: ThongBao) => void;
  /** Tải lại quy định; null nếu tải thất bại hoặc không còn thấy nhóm. */
  layBanMoiNhat: (maNhom: string) => Promise<QuyDinhNhom | null>;
  /** Tải lại quy định; true nếu tải thành công. */
  taiLaiDuLieu: () => Promise<boolean>;
  onKhongConTonTai: () => void;
};

function giaTriBanDau(nhom: QuyDinhNhom): GiaTriQuyDinh {
  return {
    soThietBiToiDa: String(nhom.soThietBiToiDa),
    thoiGianMuonToiDaGio: String(nhom.thoiGianMuonToiDaGio),
    dsNgoaiLeTheoLoai: nhom.dsNgoaiLeTheoLoai.map((ngoaiLe) => ({
      maLoai: ngoaiLe.maLoai,
      thoiGianMuonToiDaGio: String(ngoaiLe.thoiGianMuonToiDaGio),
    })),
  };
}

/** CapNhatQuyDinhMuonRequest: các số phải là số nguyên lớn hơn 0 (UI-Screens 7.5). */
function kiemTraSoNguyenDuong(chuoi: string): true | string {
  const so = docSoNguyen(chuoi);
  return (so !== null && so >= 1) || "Nhập số nguyên lớn hơn 0";
}

function dungYeuCau(
  maNhom: string,
  giaTri: GiaTriQuyDinh,
): CapNhatQuyDinhMuonRequest | null {
  const soThietBiToiDa = docSoNguyen(giaTri.soThietBiToiDa);
  const thoiGianMuonToiDaGio = docSoNguyen(giaTri.thoiGianMuonToiDaGio);
  if (soThietBiToiDa === null || thoiGianMuonToiDaGio === null) return null;
  const dsNgoaiLeTheoLoai: CapNhatQuyDinhMuonRequest["dsNgoaiLeTheoLoai"] = [];
  for (const dong of giaTri.dsNgoaiLeTheoLoai) {
    const gio = docSoNguyen(dong.thoiGianMuonToiDaGio);
    if (gio === null) return null;
    dsNgoaiLeTheoLoai.push({ maLoai: dong.maLoai, thoiGianMuonToiDaGio: gio });
  }
  return { maNhom, soThietBiToiDa, thoiGianMuonToiDaGio, dsNgoaiLeTheoLoai };
}

/** Loại đã ngưng sử dụng ghi kèm nhãn vì <option> không chứa được CMP-13 (DS CMP-06). */
function nhanLoai(loai: LoaiThietBi): string {
  return loai.ngungSuDung ? `${loai.tenLoai} (Đã ngưng sử dụng)` : loai.tenLoai;
}

/**
 * Lựa chọn của dòng `chiSo`: mọi loại trừ loại đã chọn ở dòng khác (mỗi loại tối đa một dòng,
 * DS 9.1). Loại đang chọn ở dòng này mà nguồn chưa có (đang tải, lỗi tải) vẫn được giữ, đặt tên
 * theo dữ liệu nhóm đang sửa để ô không hiện sai giá trị.
 */
function dsLuaChonCuaDong(
  nguon: ReadonlyArray<LoaiThietBi>,
  nhom: QuyDinhNhom,
  dsDangChon: ReadonlyArray<DongNgoaiLe>,
  chiSo: number,
): LuaChon[] {
  const daChonODongKhac = new Set(
    dsDangChon.filter((_, i) => i !== chiSo).map((dong) => dong.maLoai),
  );
  const dsLuaChon: LuaChon[] = nguon
    .filter((loai) => !daChonODongKhac.has(loai.maLoai))
    .map((loai) => ({ giaTri: loai.maLoai, nhan: nhanLoai(loai) }));
  const maHienTai = dsDangChon[chiSo]?.maLoai ?? "";
  if (maHienTai !== "" && !dsLuaChon.some((lc) => lc.giaTri === maHienTai)) {
    const tenLoai =
      nhom.dsNgoaiLeTheoLoai.find((ngoaiLe) => ngoaiLe.maLoai === maHienTai)
        ?.tenLoai ?? maHienTai;
    dsLuaChon.push({ giaTri: maHienTai, nhan: tenLoai });
  }
  return dsLuaChon;
}

export function QuyDinhNhomDialog({
  nhom,
  onDong,
  onXong,
  layBanMoiNhat,
  taiLaiDuLieu,
  onKhongConTonTai,
}: QuyDinhNhomDialogProps) {
  const form = useForm<GiaTriQuyDinh>({ defaultValues: giaTriBanDau(nhom) });
  const { register, control, formState } = form;
  const { fields, append, remove } = useFieldArray({
    control,
    name: "dsNgoaiLeTheoLoai",
  });
  const dsDangChon = useWatch({ control, name: "dsNgoaiLeTheoLoai" });
  const nguon = useTatCaLoaiQuery();
  const [xacNhan, setXacNhan] = useState<CapNhatQuyDinhMuonRequest | null>(
    null,
  );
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
      const banMoi = await layBanMoiNhat(nhom.maNhom);
      if (banMoi === null) {
        // Tải lại thất bại hoặc không thấy nhóm: giữ dữ liệu đang nhập, không coi là đã xóa.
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
    if (loi.maLoi === "KHONG_TIM_THAY") {
      onKhongConTonTai();
      return;
    }
    if (loi.maLoi === "GIA_TRI_CAU_HINH_KHONG_HOP_LE") {
      setThongBao({
        tong: "danger",
        noiDung: THONG_DIEP_CAU_HINH.KHONG_HOP_LE_QUY_DINH,
      });
      return;
    }
    setThongBao(thongBaoTheoLoi(loi));
  }

  const mutation = useLuuQuyDinhMuonMutation({
    onSuccess: (daLuu) =>
      onXong({ tong: "success", noiDung: daLuuQuyDinh(daLuu.tenNhom) }),
    onError: (loi) => void xuLyLoi(loi),
  });
  const thaoTac = useThaoTacGhi(mutation);

  // Lưu ở biểu mẫu chỉ kiểm tra rồi mở hộp xác nhận; thao tác ghi gửi ở hộp xác nhận.
  const luu = () => {
    setThongBao(null);
    setLoiKhongGan([]);
    void form.handleSubmit((giaTri) => {
      const yeuCau = dungYeuCau(nhom.maNhom, giaTri);
      if (yeuCau === null) return; // Đã chặn bởi validate; giữ cho chắc kiểu.
      setXacNhan(yeuCau);
    })();
  };

  // Tải lại thất bại thì giữ trạng thái chưa biết kết quả để người dùng kiểm tra lại sau.
  const kiemTraLai = async () => {
    if (await taiLaiDuLieu()) thaoTac.xacNhanDaKiemTra();
  };

  const loiCua = (truong: "soThietBiToiDa" | "thoiGianMuonToiDaGio") => {
    const thongDiep = formState.errors[truong]?.message;
    return thongDiep !== undefined ? { loi: thongDiep } : {};
  };

  const loiDong = (
    chiSo: number,
    truong: "maLoai" | "thoiGianMuonToiDaGio",
  ) => {
    const thongDiep =
      formState.errors.dsNgoaiLeTheoLoai?.[chiSo]?.[truong]?.message;
    return thongDiep !== undefined ? { loi: thongDiep } : {};
  };

  const dsLoai = nguon.data ?? [];
  const loiTaiLoai =
    nguon.data === undefined && nguon.isError
      ? { onThuLai: () => void nguon.refetch() }
      : undefined;
  const conLoaiChuaChon = dsLoai.some(
    (loai) => !dsDangChon.some((dong) => dong.maLoai === loai.maLoai),
  );
  const lyDoKhongThemDuoc =
    nguon.data === undefined
      ? nguon.isError
        ? THONG_DIEP_CAU_HINH.LOI_TAI_LOAI
        : THONG_DIEP_CAU_HINH.DANG_TAI_LOAI
      : conLoaiChuaChon
        ? null
        : THONG_DIEP_CAU_HINH.HET_LOAI_CHON;

  return (
    <>
      <Dialog
        open
        tieuDe={`Sửa quy định nhóm ${nhom.tenNhom}`}
        kichThuoc="md"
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
            id="soThietBiToiDa"
            nhan="Số thiết bị tối đa mượn cùng lúc"
            batBuoc
            moTa="Tính trên tổng số thiết bị, không phân biệt loại."
            {...loiCua("soThietBiToiDa")}
          >
            {(tt) => (
              <TextField
                {...tt}
                {...register("soThietBiToiDa", {
                  // CapNhatQuyDinhMuonRequest.soThietBiToiDa: required, integer, phải lớn hơn 0
                  validate: kiemTraSoNguyenDuong,
                })}
                inputMode="numeric"
                hauTo="thiết bị"
              />
            )}
          </FormField>
          <FormField
            id="thoiGianMuonToiDaGio"
            nhan="Thời gian mượn tối đa (giờ)"
            batBuoc
            {...loiCua("thoiGianMuonToiDaGio")}
          >
            {(tt) => (
              <TextField
                {...tt}
                {...register("thoiGianMuonToiDaGio", {
                  // CapNhatQuyDinhMuonRequest.thoiGianMuonToiDaGio: required, integer, phải lớn hơn 0
                  validate: kiemTraSoNguyenDuong,
                })}
                inputMode="numeric"
                hauTo="giờ"
              />
            )}
          </FormField>
          <fieldset className="flex flex-col gap-field">
            <legend className="type-label text-text-primary">
              Ngoại lệ thời gian theo loại
            </legend>
            {fields.map((dong, chiSo) => (
              <div key={dong.id} className="flex items-end gap-3">
                <div className="flex-1">
                  <Controller
                    control={control}
                    name={`dsNgoaiLeTheoLoai.${chiSo}.maLoai`}
                    rules={{
                      // CapNhatQuyDinhMuonRequest.dsNgoaiLeTheoLoai[].maLoai: required
                      validate: (giaTri) =>
                        giaTri !== "" || "Chọn loại thiết bị",
                    }}
                    render={({ field }) => (
                      <FormField
                        id={`ngoaiLe-${chiSo}-maLoai`}
                        nhan="Loại thiết bị"
                        batBuoc
                        {...loiDong(chiSo, "maLoai")}
                      >
                        {(tt) => (
                          <Select<string>
                            {...tt}
                            dsLuaChon={dsLuaChonCuaDong(
                              dsLoai,
                              nhom,
                              dsDangChon,
                              chiSo,
                            )}
                            giaTri={field.value === "" ? null : field.value}
                            onChange={(giaTri) => field.onChange(giaTri ?? "")}
                            goiY="Chọn loại"
                            dangTaiLuaChon={nguon.isPending}
                            loiTaiLuaChon={loiTaiLoai}
                          />
                        )}
                      </FormField>
                    )}
                  />
                </div>
                <div className="flex-1">
                  <FormField
                    id={`ngoaiLe-${chiSo}-gio`}
                    nhan="Số giờ tối đa"
                    batBuoc
                    {...loiDong(chiSo, "thoiGianMuonToiDaGio")}
                  >
                    {(tt) => (
                      <TextField
                        {...tt}
                        {...register(
                          `dsNgoaiLeTheoLoai.${chiSo}.thoiGianMuonToiDaGio`,
                          {
                            // CapNhatQuyDinhMuonRequest.dsNgoaiLeTheoLoai[].thoiGianMuonToiDaGio:
                            // required, integer, phải lớn hơn 0
                            validate: kiemTraSoNguyenDuong,
                          },
                        )}
                        inputMode="numeric"
                        hauTo="giờ"
                      />
                    )}
                  </FormField>
                </div>
                <IconButton
                  nhanTruyCap={`Xóa dòng ${chiSo + 1}`}
                  bieuTuong={<IconClose kichThuoc="lg" />}
                  onClick={() => remove(chiSo)}
                />
              </div>
            ))}
            <div className="flex items-center gap-3">
              <Button
                bienThe="tertiary"
                onClick={() => append({ maLoai: "", thoiGianMuonToiDaGio: "" })}
                disabled={lyDoKhongThemDuoc !== null}
              >
                Thêm dòng
              </Button>
              {lyDoKhongThemDuoc !== null ? (
                <p className="type-caption text-text-secondary">
                  {lyDoKhongThemDuoc}
                </p>
              ) : null}
              {nguon.data === undefined && nguon.isError ? (
                <Button
                  bienThe="tertiary"
                  kichThuoc="sm"
                  onClick={() => void nguon.refetch()}
                >
                  Thử lại
                </Button>
              ) : null}
            </div>
          </fieldset>
        </form>
      </Dialog>
      <ConfirmDialog
        open={xacNhan !== null}
        tieuDe="Lưu cấu hình"
        tomTat={
          <KeyValueList
            dsDong={[{ ten: "Nhóm sinh viên", giaTri: nhom.tenNhom }]}
          />
        }
        heQua={
          <>
            <p>{THONG_DIEP_CAU_HINH.THAY_THE_NHOM}</p>
            <p>{THONG_DIEP_CAU_HINH.KHONG_HOI_TO}</p>
          </>
        }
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
