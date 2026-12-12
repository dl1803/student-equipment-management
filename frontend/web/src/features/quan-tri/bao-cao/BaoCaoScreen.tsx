"use client";

// SCR-QT-12 Báo cáo
// Sở hữu: Thịnh. D27-T. UI-Screens 7.12; UF-QT-06; FA 4.11; Wireframes SCR-QT-12.
// - Chọn một trong sáu báo cáo; khoảng ngày mở một đầu (bỏ trống là không giới hạn), ẩn với tình
//   trạng kho; mốc lọc của báo cáo đang chọn ghi cạnh bộ chọn thời gian.
// - Xem báo cáo: dinhDang=json, bảng đúng cột UI-Screens, thời điểm tạo (taoLuc). Không vẽ biểu đồ.
// - Xuất Excel/CSV: cùng loại và khoảng ngày đang chọn, tải Blob, tên tệp theo FA 4.11 quy tắc 1.
// - Đến ngày sớm hơn từ ngày: client chặn trước khi gọi; 400 từ máy chủ cũng đặt lỗi tại bộ chọn
//   thời gian (E1). Không có dữ liệu: bảng trống kèm thông điệp, không phải lỗi (A1).
import { useState, type FormEvent, type ReactNode } from "react";
import { laApiError, type ApiError } from "@/shared/api/apiError";
import type { DinhDangBaoCao, LoaiBaoCao } from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { DataTable } from "@/shared/components/DataTable";
import { FormField } from "@/shared/components/FormField";
import { Select } from "@/shared/components/Select";
import { StateView } from "@/shared/components/StateView";
import { TextField } from "@/shared/components/TextField";
import { formatNgay, formatNgayGio } from "@/shared/format/formatThoiGian";
import { thongBaoTheoLoi, type ThongBao } from "@/shared/labels/thongDiepLoi";
import {
  coLocNgay,
  qtBaoCaoTep,
  taiBlobVeMay,
  tenTepBaoCao,
  type ThamBaoCao,
} from "./api";
import { CAU_HINH_BAO_CAO, DS_LOAI_BAO_CAO, oBaoCao } from "./cotBaoCao";
import { useBaoCaoQuery } from "./hooks";

type DinhDangTep = Exclude<DinhDangBaoCao, "json">;
type DongBang = { chiSo: number; o: ReadonlyArray<ReactNode> };

const LOI_KHOANG_NGAY = "Đến ngày không được sớm hơn từ ngày.";
const THONG_DIEP_RONG = "Không có dữ liệu trong kỳ đã chọn";

const laLoiDuLieu = (e: unknown): e is ApiError =>
  laApiError(e) && e.maLoi === "DU_LIEU_KHONG_HOP_LE";

function noiDungLoiNgay(e: ApiError): string {
  const ds = Object.values(e.errors ?? {}).flat();
  return ds.length > 0 ? ds.join(" ") : (e.detail ?? LOI_KHOANG_NGAY);
}

function moTaKy(tuNgay: string | null, denNgay: string | null): string {
  if (tuNgay === null && denNgay === null) return "toàn bộ thời gian";
  const tu = tuNgay === null ? "không giới hạn" : formatNgay(tuNgay);
  const den = denNgay === null ? "không giới hạn" : formatNgay(denNgay);
  return `từ ${tu} đến ${den}`;
}

export function BaoCaoScreen() {
  const [loai, setLoai] = useState<LoaiBaoCao>("tinh-trang-kho");
  const [tuNgay, setTuNgay] = useState("");
  const [denNgay, setDenNgay] = useState("");
  const [loiNgay, setLoiNgay] = useState<string | null>(null);
  const [daXem, setDaXem] = useState<ThamBaoCao | null>(null);
  const [dangXuat, setDangXuat] = useState<DinhDangTep | null>(null);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);

  const bc = useBaoCaoQuery(daXem);
  const cauHinh = CAU_HINH_BAO_CAO[loai];
  const locNgay = coLocNgay(loai);

  /** Tham số đang chọn; null nếu khoảng ngày sai (đã đặt lỗi tại bộ chọn thời gian). */
  const thamHienTai = (): ThamBaoCao | null => {
    const tu = locNgay && tuNgay !== "" ? tuNgay : null;
    const den = locNgay && denNgay !== "" ? denNgay : null;
    // yyyy-MM-dd so sánh được theo chuỗi; đây là kiểm tra định dạng/giới hạn, không phải nghiệp vụ.
    if (tu !== null && den !== null && den < tu) {
      setLoiNgay(LOI_KHOANG_NGAY);
      return null;
    }
    setLoiNgay(null);
    return { loai, tuNgay: tu, denNgay: den };
  };

  const xem = (suKien: FormEvent) => {
    suKien.preventDefault();
    setThongBao(null);
    const tham = thamHienTai();
    if (tham === null) return;
    if (daXem !== null && JSON.stringify(daXem) === JSON.stringify(tham)) {
      void bc.refetch();
    } else {
      setDaXem(tham);
    }
  };

  const xuat = async (dinhDang: DinhDangTep) => {
    setThongBao(null);
    const tham = thamHienTai();
    if (tham === null) return;
    setDangXuat(dinhDang);
    try {
      const blob = await qtBaoCaoTep(tham, dinhDang);
      taiBlobVeMay(blob, tenTepBaoCao(tham, dinhDang));
    } catch (e) {
      if (laLoiDuLieu(e)) setLoiNgay(noiDungLoiNgay(e));
      else if (laApiError(e)) setThongBao(thongBaoTheoLoi(e));
      else throw e;
    } finally {
      setDangXuat(null);
    }
  };

  const doiLoai = (moi: LoaiBaoCao | null) => {
    if (moi === null) return;
    setLoai(moi);
    setLoiNgay(null);
    setThongBao(null);
    // Bảng đang xem thuộc báo cáo cũ: ẩn để bảng và tệp luôn cùng cột, cùng mốc lọc.
    setDaXem(null);
  };

  const loiTruyVan = bc.error;
  const loiNgayHienThi =
    loiNgay ?? (laLoiDuLieu(loiTruyVan) ? noiDungLoiNgay(loiTruyVan) : null);
  const cauHinhDaXem = daXem === null ? null : CAU_HINH_BAO_CAO[daXem.loai];
  const dsDong: DongBang[] = (
    bc.data === undefined ? [] : oBaoCao(bc.data)
  ).map((o, chiSo) => ({ chiSo, o }));

  const thanBang = () => {
    if (bc.isPending) return <StateView loai="DANG_TAI" />;
    if (bc.data === undefined) {
      const thuLai = () => void bc.refetch();
      if (laApiError(loiTruyVan) && loiTruyVan.loai === "HTTP")
        return (
          <StateView
            loai="LOI_HE_THONG"
            {...(loiTruyVan.traceId !== undefined
              ? { traceId: loiTruyVan.traceId }
              : {})}
            onThuLai={thuLai}
          />
        );
      return <StateView loai="LOI_MANG" onThuLai={thuLai} />;
    }
    if (dsDong.length === 0)
      return <StateView loai="RONG" thongDiep={THONG_DIEP_RONG} />;
    return undefined;
  };

  const banDangBan = dangXuat !== null;

  return (
    <main className="flex flex-col gap-section">
      <h1 className="type-title-screen text-text-primary">Báo cáo</h1>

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

      <form
        onSubmit={xem}
        aria-label="Chọn báo cáo"
        className="flex flex-col gap-4"
        noValidate
      >
        <FormField id="loaiBaoCao" nhan="Báo cáo">
          {(tt) => (
            <Select<LoaiBaoCao>
              {...tt}
              dsLuaChon={DS_LOAI_BAO_CAO.map((l) => ({
                giaTri: l,
                nhan: CAU_HINH_BAO_CAO[l].nhan,
              }))}
              giaTri={loai}
              onChange={doiLoai}
              className="w-auto"
            />
          )}
        </FormField>

        {locNgay ? (
          <fieldset className="flex flex-col gap-2">
            <legend className="sr-only">Khoảng thời gian</legend>
            <div className="flex flex-wrap items-end gap-4">
              <FormField id="tuNgayBaoCao" nhan="Từ ngày">
                {(tt) => (
                  <TextField
                    {...tt}
                    type="date"
                    value={tuNgay}
                    aria-invalid={loiNgayHienThi !== null}
                    onChange={(e) => {
                      setLoiNgay(null);
                      setTuNgay(e.target.value);
                    }}
                  />
                )}
              </FormField>
              <FormField id="denNgayBaoCao" nhan="Đến ngày">
                {(tt) => (
                  <TextField
                    {...tt}
                    type="date"
                    value={denNgay}
                    aria-invalid={loiNgayHienThi !== null}
                    onChange={(e) => {
                      setLoiNgay(null);
                      setDenNgay(e.target.value);
                    }}
                  />
                )}
              </FormField>
              <p className="type-caption text-text-secondary">
                Mốc lọc: {cauHinh.mocLoc}. Bỏ trống một đầu là không giới hạn
                đầu đó.
              </p>
            </div>
            {loiNgayHienThi !== null ? (
              <p role="alert" className="type-caption text-tone-danger-text">
                {loiNgayHienThi}
              </p>
            ) : null}
          </fieldset>
        ) : (
          <p className="type-caption text-text-secondary">
            Ảnh chụp tình trạng hiện tại, không lọc theo thời gian.
          </p>
        )}

        <div className="flex flex-wrap gap-actions">
          <Button
            type="submit"
            bienThe="primary"
            dangXuLy={daXem !== null && bc.isFetching}
          >
            Xem báo cáo
          </Button>
          <Button
            disabled={banDangBan}
            dangXuLy={dangXuat === "xlsx"}
            onClick={() => void xuat("xlsx")}
          >
            Xuất Excel
          </Button>
          <Button
            disabled={banDangBan}
            dangXuLy={dangXuat === "csv"}
            onClick={() => void xuat("csv")}
          >
            Xuất CSV
          </Button>
        </div>
      </form>

      {daXem !== null &&
      cauHinhDaXem !== null &&
      !(bc.data === undefined && laLoiDuLieu(loiTruyVan)) ? (
        <section
          aria-labelledby="tieu-de-bang-bao-cao"
          className="flex flex-col gap-3"
        >
          <div className="flex flex-wrap items-baseline justify-between gap-4">
            <h2
              id="tieu-de-bang-bao-cao"
              className="type-title-section text-text-primary"
            >
              {cauHinhDaXem.nhan}
            </h2>
            {bc.data !== undefined ? (
              <p className="type-caption text-text-secondary">
                {coLocNgay(daXem.loai)
                  ? `Kỳ: ${moTaKy(bc.data.tuNgay ?? null, bc.data.denNgay ?? null)} · `
                  : ""}
                Tạo lúc: {formatNgayGio(bc.data.taoLuc)}
              </p>
            ) : null}
          </div>
          <DataTable<DongBang>
            tieuDe={cauHinhDaXem.nhan}
            dsCot={cauHinhDaXem.dsCot.map((cot, viTri) => ({
              khoa: cot.khoa,
              tieuDe: cot.tieuDe,
              hienThi: (d) => d.o[viTri],
              ...(cot.canLe !== undefined ? { canLe: cot.canLe } : {}),
              ...(cot.khongXuongDong ? { khongXuongDong: true } : {}),
            }))}
            dsDong={dsDong}
            khoaDong={(d) => String(d.chiSo)}
            trangThaiThan={thanBang()}
            dangTaiLai={bc.isFetching && !bc.isPending}
          />
        </section>
      ) : null}
    </main>
  );
}
