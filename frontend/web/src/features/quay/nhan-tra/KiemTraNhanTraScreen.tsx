"use client";

// SCR-NV-09 Nhận trả, bước 2: Kiểm tra và ghi kết quả (UI-Screens 6.9; UF-NV-03 bước 3–9; A1, A2; E1).
// Sở hữu: Thịnh. D17-T: đầu phiếu, danh sách thiết bị, thêm thiết bị vào lần ghi, khối đối chiếu
// (CMP-22) với mô tả và ảnh KHI_TRA. D18-T: kết quả kiểm tra, khung phạt, hộp xác nhận và ghi kết quả.
// - Tham số ?maPhieu (bắt buộc; thiếu thì về SCR-NV-08) và ?maThietBi (tùy chọn, chọn sẵn).
// - Chỉ thêm được thiết bị CỦA phiếu và CHƯA có kết quả (đối chiếu với dsChiTiet của chi tiết phiếu do máy
//   chủ trả). Mã ngoài phiếu bị từ chối ngay (E1); máy chủ vẫn kiểm tra lại khi ghi.
// - Nhập tay được mã thiết bị mất (A2): cùng ô nhập.
import { useRouter, useSearchParams } from "next/navigation";
import { Suspense, useEffect, useRef, useState } from "react";
import { laApiError } from "@/shared/api/apiError";
import type { ChiTietPhieuMuon, PhieuMuon } from "@/shared/api/types";
import { AnhGallery } from "@/shared/components/AnhGallery";
import { AnhUploader } from "@/shared/components/AnhUploader";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { Card } from "@/shared/components/Card";
import { ComparePanel } from "@/shared/components/ComparePanel";
import { DataTable } from "@/shared/components/DataTable";
import { FormField } from "@/shared/components/FormField";
import { KeyValueList } from "@/shared/components/KeyValueList";
import {
  ScanInput,
  type ScanInputHandle,
  type TrangThaiScanInput,
} from "@/shared/components/ScanInput";
import { StateView } from "@/shared/components/StateView";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { TextArea } from "@/shared/components/TextArea";
import { formatNgayGio } from "@/shared/format/formatThoiGian";
import { THONG_DIEP_LOI_CHUNG } from "@/shared/labels/thongDiepLoi";
import { BAN_DO_TUYEN } from "@/shared/tuyen/banDoTuyen";
import { useChiTietPhieuQuery } from "./hooks";
import { THONG_DIEP_NHAN_TRA as TD } from "./thongDiep";

const TUYEN_TIM = BAN_DO_TUYEN["SCR-NV-08"].tuyen;

/** Phần nhập lúc trả của một thiết bị trong lần ghi (D18-T thêm kết quả, khung phạt). */
export type NhapLucTra = { moTa: string; dsMaAnh: string[]; anhXong: boolean };

const NHAP_TRONG: NhapLucTra = { moTa: "", dsMaAnh: [], anhXong: true };

export function KiemTraNhanTraScreen() {
  return (
    <Suspense fallback={null}>
      <ManHinhKiemTra />
    </Suspense>
  );
}

function ManHinhKiemTra() {
  const router = useRouter();
  const thamSo = useSearchParams();
  const maPhieu = thamSo.get("maPhieu")?.trim() || null;
  const maThietBiChonSan = thamSo.get("maThietBi")?.trim() || null;

  useEffect(() => {
    if (maPhieu === null) router.replace(TUYEN_TIM);
  }, [maPhieu, router]);

  const truyVan = useChiTietPhieuQuery(maPhieu);
  if (maPhieu === null) return null;

  let noiDung;
  if (truyVan.isPending) {
    noiDung = <StateView loai="DANG_TAI" />;
  } else if (truyVan.data === undefined) {
    const loi = truyVan.error;
    const thuLai = () => void truyVan.refetch();
    noiDung =
      laApiError(loi) && loi.maLoi === "KHONG_TIM_THAY" ? (
        <Banner tong="warning">{TD.KHONG_TIM_THAY_PHIEU}</Banner>
      ) : laApiError(loi) && loi.maLoi === "PHONG_CHUA_CAP_QUYEN" ? (
        <Banner tong="danger">
          {THONG_DIEP_LOI_CHUNG.PHONG_CHUA_CAP_QUYEN}
        </Banner>
      ) : laApiError(loi) && loi.loai === "HTTP" ? (
        <StateView
          loai="LOI_HE_THONG"
          {...(loi.traceId !== undefined ? { traceId: loi.traceId } : {})}
          onThuLai={thuLai}
        />
      ) : (
        <StateView loai="LOI_MANG" onThuLai={thuLai} />
      );
  } else {
    // key theo phiếu: Next giữ tuyến đã ghé, đổi phiếu phải dựng lại lần ghi.
    noiDung = (
      <NoiDungPhieu
        key={truyVan.data.maPhieu}
        phieu={truyVan.data}
        maThietBiChonSan={maThietBiChonSan}
        onTaiLai={() => void truyVan.refetch()}
      />
    );
  }

  return (
    <main className="flex flex-col gap-section">
      <div className="flex items-center justify-between gap-4">
        <h1 className="type-title-screen text-text-primary">
          Nhận trả · phiếu <span className="type-code">{maPhieu}</span>
        </h1>
        <Button onClick={() => router.push(TUYEN_TIM)}>Về tìm phiếu</Button>
      </div>
      {noiDung}
    </main>
  );
}

function coKetQua(ct: ChiTietPhieuMuon): boolean {
  return ct.ketQuaKiemTra != null;
}

function NoiDungPhieu({
  phieu,
  maThietBiChonSan,
  onTaiLai,
}: {
  phieu: PhieuMuon;
  maThietBiChonSan: string | null;
  onTaiLai: () => void;
}) {
  const chonSanHopLe =
    maThietBiChonSan !== null &&
    phieu.dsChiTiet.some(
      (ct) => ct.maThietBi === maThietBiChonSan && !coKetQua(ct),
    );
  const [dsDaThem, setDsDaThem] = useState<string[]>(
    chonSanHopLe && maThietBiChonSan !== null ? [maThietBiChonSan] : [],
  );
  const [nhap, setNhap] = useState<Record<string, NhapLucTra>>({});
  const [trangThaiO, setTrangThaiO] = useState<TrangThaiScanInput>("CHO_NHAP");
  const [loiO, setLoiO] = useState<string | undefined>(undefined);
  const oMa = useRef<ScanInputHandle>(null);

  const them = (maThietBi: string): string | null => {
    const ct = phieu.dsChiTiet.find((x) => x.maThietBi === maThietBi);
    if (ct === undefined) return TD.NGOAI_PHIEU;
    if (coKetQua(ct)) return TD.DA_CO_KET_QUA;
    if (dsDaThem.includes(maThietBi)) return TD.DA_THEM;
    setDsDaThem((cu) => [...cu, maThietBi]);
    return null;
  };

  const xacNhanMa = (ma: string) => {
    const loi = them(ma);
    if (loi === null) {
      // Đã xử lý: làm trống ô và lấy lại tiêu điểm (CMP-11).
      setLoiO(undefined);
      setTrangThaiO("CHO_NHAP");
      oMa.current?.xoaVaTapTrung();
    } else {
      setLoiO(loi);
      setTrangThaiO("LOI");
    }
  };

  const capNhat = (ma: string, thayDoi: Partial<NhapLucTra>) =>
    setNhap((cu) => ({
      ...cu,
      [ma]: { ...(cu[ma] ?? NHAP_TRONG), ...thayDoi },
    }));

  const dsThe = dsDaThem
    .map((ma) => phieu.dsChiTiet.find((ct) => ct.maThietBi === ma))
    .filter((ct): ct is ChiTietPhieuMuon => ct !== undefined);

  return (
    <>
      <KeyValueList
        dsDong={[
          { ten: "Mã phiếu", giaTri: phieu.maPhieu, laMa: true },
          { ten: "Sinh viên", giaTri: phieu.maSV, laMa: true },
          { ten: "Ngày giờ mượn", giaTri: formatNgayGio(phieu.ngayGioMuon) },
          { ten: "Hẹn trả", giaTri: formatNgayGio(phieu.ngayGioHenTra) },
          {
            ten: "Trạng thái",
            giaTri: <StatusBadge ho="PHIEU_MUON" ma={phieu.trangThai} />,
          },
        ]}
      />

      <section
        aria-labelledby="tieu-de-ds-thiet-bi"
        className="flex flex-col gap-3"
      >
        <h2
          id="tieu-de-ds-thiet-bi"
          className="type-title-section text-text-primary"
        >
          Thiết bị của phiếu
        </h2>
        <DataTable<ChiTietPhieuMuon>
          tieuDe="Thiết bị của phiếu và kết quả đã ghi"
          dsCot={[
            {
              khoa: "maThietBi",
              tieuDe: "Mã",
              khongXuongDong: true,
              hienThi: (d) => <span className="type-code">{d.maThietBi}</span>,
            },
            { khoa: "tenThietBi", tieuDe: "Tên", hienThi: (d) => d.tenThietBi },
            { khoa: "tenLoai", tieuDe: "Loại", hienThi: (d) => d.tenLoai },
            {
              khoa: "ketQua",
              tieuDe: "Kết quả đã ghi",
              hienThi: (d) =>
                d.ketQuaKiemTra != null ? (
                  <StatusBadge ho="KET_QUA_KIEM_TRA" ma={d.ketQuaKiemTra} />
                ) : (
                  <StatusBadge nhanPhatSinh="CHUA_TRA" />
                ),
            },
          ]}
          dsDong={phieu.dsChiTiet}
          khoaDong={(d) => d.maChiTiet}
          hanhDongDong={(d) => [
            {
              nhan: "Thêm vào lần ghi",
              onClick: () => {
                const loi = them(d.maThietBi);
                if (loi !== null) {
                  setLoiO(loi);
                  setTrangThaiO("LOI");
                }
              },
              an: coKetQua(d) || dsDaThem.includes(d.maThietBi),
            },
          ]}
        />
      </section>

      <section
        aria-labelledby="tieu-de-lan-ghi"
        className="flex flex-col gap-4"
      >
        <h2
          id="tieu-de-lan-ghi"
          className="type-title-section text-text-primary"
        >
          Lần ghi này
        </h2>
        <div className="max-w-web-form-max">
          <ScanInput
            ref={oMa}
            id="maThietBiKiemTra"
            nhan="Mã thiết bị"
            trangThai={trangThaiO}
            {...(loiO !== undefined ? { loi: loiO } : {})}
            onXacNhan={xacNhanMa}
          />
        </div>
        {dsThe.length === 0 ? (
          <p className="type-body text-text-secondary">
            {TD.CHUA_CHON_THIET_BI}
          </p>
        ) : (
          <ul
            className="flex flex-col gap-4"
            aria-label="Thiết bị trong lần ghi"
          >
            {dsThe.map((ct) => {
              const n = nhap[ct.maThietBi];
              return (
                <li key={ct.maThietBi}>
                  <Card bienThe="TINH">
                    <div className="flex items-start justify-between gap-4">
                      <p className="type-title-card text-text-primary">
                        <span className="type-code">{ct.maThietBi}</span> ·{" "}
                        {ct.tenThietBi} · {ct.tenLoai}
                      </p>
                      <Button
                        bienThe="tertiary"
                        kichThuoc="sm"
                        onClick={() =>
                          setDsDaThem((cu) =>
                            cu.filter((m) => m !== ct.maThietBi),
                          )
                        }
                      >
                        Bỏ khỏi lần ghi
                      </Button>
                    </div>
                    <ComparePanel
                      lucGiao={
                        <>
                          <p className="type-body text-text-primary">
                            {ct.tinhTrangBanDau}
                          </p>
                          {ct.dsAnhBanDau.length > 0 ? (
                            <AnhGallery
                              dsAnh={ct.dsAnhBanDau}
                              tenThietBi={`${ct.maThietBi} ${ct.tenThietBi}`}
                              onTaiLai={onTaiLai}
                            />
                          ) : null}
                        </>
                      }
                      lucTra={
                        <>
                          <FormField
                            id={`moTaTra-${ct.maThietBi}`}
                            nhan="Mô tả tình trạng lúc trả"
                          >
                            {(tt) => (
                              <TextArea
                                {...tt}
                                value={n?.moTa ?? ""}
                                onChange={(e) =>
                                  capNhat(ct.maThietBi, {
                                    moTa: e.target.value,
                                  })
                                }
                              />
                            )}
                          </FormField>
                          <AnhUploader
                            key={ct.maThietBi}
                            giaiDoan="KHI_TRA"
                            tenThietBi={`${ct.maThietBi} ${ct.tenThietBi}`}
                            onThayDoi={(gt) =>
                              capNhat(ct.maThietBi, {
                                dsMaAnh: gt.dsMaAnh,
                                anhXong: gt.coTheGui,
                              })
                            }
                          />
                        </>
                      }
                    />
                  </Card>
                </li>
              );
            })}
          </ul>
        )}
      </section>
    </>
  );
}
