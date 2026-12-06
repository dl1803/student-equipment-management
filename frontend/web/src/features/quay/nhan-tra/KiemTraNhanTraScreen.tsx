"use client";

// SCR-NV-09 Nhận trả, bước 2: Kiểm tra và ghi kết quả (UI-Screens 6.9; UF-NV-03 bước 3–9; A1, A2; E1).
// Sở hữu: Thịnh. D17-T: đầu phiếu, danh sách thiết bị, thêm thiết bị vào lần ghi, khối đối chiếu
// (CMP-22). D18-T: Kết quả kiểm tra (CMP-08), khung phạt, hộp xác nhận, ghi kết quả và kết quả sau ghi.
// - Quy tắc theo kết quả (ketQuaTra.ts): Nguyên vẹn mô tả tùy chọn, không khung phạt; Hư hỏng/Thiếu phụ
//   kiện bắt buộc mô tả và khung phạt đang dùng; Mất không ảnh, không khung phạt.
// - Ghi một hoặc nhiều thiết bị cùng phiếu trong một lần (useThaoTacGhi: chống gửi trùng, mất phản hồi
//   thì tải lại phiếu trước khi cho ghi lại). Trạng thái phiếu và ngày trả lấy từ phản hồi máy chủ.
// - Tham số ?maPhieu (bắt buộc; thiếu thì về SCR-NV-08) và ?maThietBi (tùy chọn, chọn sẵn).
// - Chỉ thêm được thiết bị CỦA phiếu và CHƯA có kết quả (đối chiếu với dsChiTiet của chi tiết phiếu do máy
//   chủ trả). Mã ngoài phiếu bị từ chối ngay (E1); máy chủ vẫn kiểm tra lại khi ghi.
// - Nhập tay được mã thiết bị mất (A2): cùng ô nhập.
import { useRouter, useSearchParams } from "next/navigation";
import { Suspense, useEffect, useRef, useState } from "react";
import { laApiError, laChuaBietKetQua } from "@/shared/api/apiError";
import type {
  ChiTietPhieuMuon,
  KetQuaKiemTra,
  PhieuMuon,
} from "@/shared/api/types";
import { AnhGallery } from "@/shared/components/AnhGallery";
import { AnhUploader } from "@/shared/components/AnhUploader";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { Card } from "@/shared/components/Card";
import { ComparePanel } from "@/shared/components/ComparePanel";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { DataTable } from "@/shared/components/DataTable";
import { FormField } from "@/shared/components/FormField";
import { KeyValueList } from "@/shared/components/KeyValueList";
import {
  ScanInput,
  type ScanInputHandle,
  type TrangThaiScanInput,
} from "@/shared/components/ScanInput";
import { SegmentedControl } from "@/shared/components/SegmentedControl";
import { Select } from "@/shared/components/Select";
import { StateView } from "@/shared/components/StateView";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { TextArea } from "@/shared/components/TextArea";
import { formatNgayGio, GIA_TRI_THIEU } from "@/shared/format/formatThoiGian";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { THONG_DIEP_LOI_CHUNG } from "@/shared/labels/thongDiepLoi";
import { nhanTrangThai } from "@/shared/labels/trangThai";
import { BAN_DO_TUYEN } from "@/shared/tuyen/banDoTuyen";
import {
  useChiTietPhieuQuery,
  useGhiKetQuaMutation,
  useKhungPhatQuery,
} from "./hooks";
import {
  canKhungPhat,
  coLoi,
  loiCuaThietBi,
  loiGhiKetQua,
  NHAP_TRONG,
  thanhYeuCauGhi,
  type LoiGhi,
  type NhapLucTra,
} from "./ketQuaTra";
import { THONG_DIEP_NHAN_TRA as TD } from "./thongDiep";

const TUYEN_TIM = BAN_DO_TUYEN["SCR-NV-08"].tuyen;

const TUYEN_BIEN_BAN = BAN_DO_TUYEN["SCR-NV-10"].tuyen;

const DS_KET_QUA: ReadonlyArray<{ giaTri: KetQuaKiemTra; nhan: string }> = (
  ["NGUYEN_VEN", "HU_HONG", "THIEU_PHU_KIEN", "MAT"] as const
).map((k) => ({ giaTri: k, nhan: nhanTrangThai("KET_QUA_KIEM_TRA", k) }));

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
  const router = useRouter();
  const khungPhat = useKhungPhatQuery();
  const [daThuGui, setDaThuGui] = useState(false);
  const [moHop, setMoHop] = useState(false);
  const [thongBao, setThongBao] = useState<LoiGhi | null>(null);
  const [vuaGhi, setVuaGhi] = useState<PhieuMuon | null>(null);
  const mutation = useGhiKetQuaMutation({
    onThanhCong: (moi) => {
      setMoHop(false);
      setVuaGhi(moi);
      setDsDaThem([]);
      setNhap({});
      setDaThuGui(false);
    },
    onLoi: (e) => {
      setMoHop(false);
      if (laChuaBietKetQua(e)) return;
      const tb = loiGhiKetQua(e);
      setThongBao(tb);
      if (tb.danhDauTruong === true) setDaThuGui(true);
      if (tb.taiLaiPhieu === true) onTaiLai();
    },
  });
  const thaoTac = useThaoTacGhi(mutation);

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

  // Thiết bị đã có kết quả (sau khi tải lại phiếu) rời khỏi lần ghi.
  const dsThe = dsDaThem
    .map((ma) => phieu.dsChiTiet.find((ct) => ct.maThietBi === ma))
    .filter((ct): ct is ChiTietPhieuMuon => ct !== undefined && !coKetQua(ct));
  const nhapCua = (ma: string): NhapLucTra => nhap[ma] ?? NHAP_TRONG;
  const coLoiLanGhi = dsThe.some((ct) =>
    coLoi(loiCuaThietBi(nhapCua(ct.maThietBi))),
  );
  const coMat = dsThe.some((ct) => nhapCua(ct.maThietBi).ketQua === "MAT");
  const dsKhungDangDung = (khungPhat.data?.danhSach ?? []).filter(
    (k) => k.dangSuDung,
  );

  const moHopGhi = () => {
    setThongBao(null);
    setVuaGhi(null);
    if (coLoiLanGhi) {
      setDaThuGui(true);
      return;
    }
    setMoHop(true);
  };
  const ghi = () => {
    thaoTac.gui({
      maPhieu: phieu.maPhieu,
      yeuCau: thanhYeuCauGhi(
        dsThe.map((ct) => ({
          maThietBi: ct.maThietBi,
          nhap: nhapCua(ct.maThietBi),
        })),
      ),
    });
  };
  const kiemTraSauMatPhanHoi = () => {
    onTaiLai();
    thaoTac.xacNhanDaKiemTra();
  };
  const nhanManhPhat =
    vuaGhi !== null &&
    (vuaGhi.trangThai === "QUA_HAN" ||
      vuaGhi.dsChiTiet.some(
        (ct) => ct.ketQuaKiemTra != null && ct.ketQuaKiemTra !== "NGUYEN_VEN",
      ));

  return (
    <>
      {thaoTac.chuaBietKetQua ? (
        <Banner
          tong="warning"
          hanhDong={{ nhan: "Tải lại phiếu", onClick: kiemTraSauMatPhanHoi }}
        >
          {THONG_DIEP_LOI_CHUNG.CHUA_BIET_KET_QUA}: kiểm tra kết quả đã ghi của
          phiếu trước khi ghi lại.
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
      {vuaGhi !== null ? (
        <Banner tong="success" tieuDe="Đã ghi kết quả kiểm tra">
          <p>
            Trạng thái phiếu:{" "}
            <StatusBadge ho="PHIEU_MUON" ma={vuaGhi.trangThai} />
          </p>
          <div className="flex gap-actions">
            <Button
              bienThe={nhanManhPhat ? "primary" : "secondary"}
              onClick={() =>
                router.push(
                  `${TUYEN_BIEN_BAN}?${new URLSearchParams({ maPhieu: vuaGhi.maPhieu }).toString()}`,
                )
              }
            >
              Xem khoản phạt đề xuất
            </Button>
            <Button onClick={() => router.push(TUYEN_TIM)}>
              Nhận trả thiết bị khác
            </Button>
          </div>
        </Banner>
      ) : null}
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
            {
              khoa: "ngayGioTra",
              tieuDe: "Trả lúc",
              khongXuongDong: true,
              // Mất không có ngày giờ trả thực tế (UI-Screens 6.9).
              hienThi: (d) =>
                d.ngayGioTraThucTe != null
                  ? formatNgayGio(d.ngayGioTraThucTe)
                  : GIA_TRI_THIEU,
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
                        <PhanLucTra
                          ct={ct}
                          nhap={nhapCua(ct.maThietBi)}
                          loi={
                            daThuGui ? loiCuaThietBi(nhapCua(ct.maThietBi)) : {}
                          }
                          dsKhung={dsKhungDangDung}
                          dangTaiKhung={khungPhat.isPending}
                          onDoi={(thayDoi) => capNhat(ct.maThietBi, thayDoi)}
                        />
                      }
                    />
                  </Card>
                </li>
              );
            })}
          </ul>
        )}
        {dsThe.length > 0 ? (
          <div className="flex justify-end">
            <Button
              bienThe="primary"
              onClick={moHopGhi}
              disabled={thaoTac.biKhoa}
            >
              Ghi kết quả
            </Button>
          </div>
        ) : null}
      </section>

      {moHop ? (
        <ConfirmDialog
          open
          tieuDe="Ghi kết quả kiểm tra"
          tomTat={
            <ul className="flex flex-col gap-1">
              {dsThe.map((ct) => {
                const n = nhapCua(ct.maThietBi);
                return (
                  <li key={ct.maThietBi}>
                    <span className="type-code">{ct.maThietBi}</span> ·{" "}
                    {ct.tenThietBi}:{" "}
                    {n.ketQua !== null
                      ? nhanTrangThai("KET_QUA_KIEM_TRA", n.ketQua)
                      : ""}
                  </li>
                );
              })}
            </ul>
          }
          heQua="Kết quả không thể đổi sau khi ghi. Nguyên vẹn: thiết bị về Sẵn sàng; Hư hỏng, Thiếu phụ kiện: thiết bị vào bảo trì."
          {...(coMat
            ? {
                nhanManh: (
                  <Banner tong="warning">
                    Thiết bị có kết quả Mất sẽ chuyển Đã báo mất, không có ngày
                    giờ trả thực tế.
                  </Banner>
                ),
              }
            : {})}
          nhanXacNhan="Ghi kết quả"
          bienThe={coMat ? "destructive" : "primary"}
          dangXuLy={thaoTac.dangGui}
          onXacNhan={ghi}
          onDong={() => setMoHop(false)}
        />
      ) : null}
    </>
  );
}

function PhanLucTra({
  ct,
  nhap,
  loi,
  dsKhung,
  dangTaiKhung,
  onDoi,
}: {
  ct: ChiTietPhieuMuon;
  nhap: NhapLucTra;
  loi: ReturnType<typeof loiCuaThietBi>;
  dsKhung: ReadonlyArray<{
    maKhung: string;
    tenKhung: string;
    tyLePhanTram: number;
  }>;
  dangTaiKhung: boolean;
  onDoi: (thayDoi: Partial<NhapLucTra>) => void;
}) {
  const goc = ct.maThietBi;
  const batBuoc = canKhungPhat(nhap.ketQua);
  return (
    <>
      <div className="flex flex-col gap-field-label">
        <span
          id={`ketQua-${goc}-nhan`}
          className="type-label text-text-primary"
        >
          Kết quả kiểm tra <span aria-hidden="true">*</span>
        </span>
        <SegmentedControl<KetQuaKiemTra>
          tenNhom={`Kết quả kiểm tra ${goc}`}
          dsLuaChon={DS_KET_QUA}
          giaTri={nhap.ketQua}
          onChange={(k) =>
            onDoi({
              ketQua: k,
              // Đổi sang kết quả không cần khung phạt thì bỏ khung đã chọn.
              ...(canKhungPhat(k) ? {} : { maKhungPhat: null }),
            })
          }
          {...(loi.ketQua !== undefined ? { idLoi: `ketQua-${goc}-loi` } : {})}
        />
        {loi.ketQua !== undefined ? (
          <p
            id={`ketQua-${goc}-loi`}
            role="alert"
            className="type-caption text-tone-danger-text"
          >
            {loi.ketQua}
          </p>
        ) : null}
      </div>
      <FormField
        id={`moTaTra-${goc}`}
        nhan="Mô tả tình trạng lúc trả"
        batBuoc={batBuoc}
        {...(loi.moTa !== undefined ? { loi: loi.moTa } : {})}
      >
        {(tt) => (
          <TextArea
            {...tt}
            value={nhap.moTa}
            onChange={(e) => onDoi({ moTa: e.target.value })}
          />
        )}
      </FormField>
      {batBuoc ? (
        <FormField
          id={`khungPhat-${goc}`}
          nhan="Khung phạt"
          batBuoc
          {...(loi.maKhungPhat !== undefined ? { loi: loi.maKhungPhat } : {})}
        >
          {(tt) => (
            <Select
              {...tt}
              dsLuaChon={dsKhung.map((k) => ({
                giaTri: k.maKhung,
                nhan: `${k.tenKhung} (${String(k.tyLePhanTram).replace(".", ",")}%)`,
              }))}
              giaTri={nhap.maKhungPhat}
              onChange={(v) => onDoi({ maKhungPhat: v })}
              goiY="Chọn khung phạt"
              dangTaiLuaChon={dangTaiKhung}
            />
          )}
        </FormField>
      ) : null}
      <AnhUploader
        key={goc}
        giaiDoan="KHI_TRA"
        tenThietBi={`${goc} ${ct.tenThietBi}`}
        onThayDoi={(gt) => onDoi({ dsMaAnh: gt.dsMaAnh, anhXong: gt.coTheGui })}
        {...(nhap.ketQua === "MAT"
          ? { lyDoVoHieu: "Kết quả Mất không có ảnh" }
          : {})}
      />
      {loi.anh !== undefined ? (
        <p role="alert" className="type-caption text-tone-danger-text">
          {loi.anh}
        </p>
      ) : null}
    </>
  );
}
