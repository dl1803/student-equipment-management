"use client";

// SCR-NV-08 Nhận trả, bước 1: Tìm thiết bị hoặc phiếu mượn (UI-Screens 6.8; UF-NV-03 bước 1, 2; A2; E1;
// UF-NV-04 "NV tìm phiếu"). Sở hữu: Thịnh. D17-T.
// - Theo mã thiết bị: GET /quay/thiet-bi/{maThietBi}/ban-giao → thông tin bàn giao (ảnh lúc giao) và
//   nút Nhận trả thiết bị này → SCR-NV-09 (?maPhieu&maThietBi, thiết bị chọn sẵn). Lỗi (422 không thuộc
//   phiếu, 404, 403 phòng) báo dưới ô, giữ mã.
// - Theo SV: ba tab Đang mượn, Quá hạn, Đã trả; mỗi lần gửi đúng MỘT giá trị trangThai. Phiếu Đang mượn,
//   Quá hạn → SCR-NV-09 chọn thiết bị từ phiếu; phiếu Đã trả → SCR-NV-10 (khoản phạt đề xuất).
// - Không chặn theo quyền mượn: SV bị khóa vẫn được trả (User-Flows 3.3).
// - Tham số tùy chọn ?maSV (từ SCR-NV-11) điền sẵn ô tìm theo SV (FA bảng tuyến).
import { useRouter, useSearchParams } from "next/navigation";
import { Suspense, useState } from "react";
import { laApiError } from "@/shared/api/apiError";
import { KICH_THUOC_TRANG_MAC_DINH } from "@/shared/api/phanTrang";
import type {
  BanGiaoThietBi,
  PhieuMuonQuayTomTat,
  TrangThaiPhieuMuon,
} from "@/shared/api/types";
import { AnhGallery } from "@/shared/components/AnhGallery";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { Card } from "@/shared/components/Card";
import { DataTable } from "@/shared/components/DataTable";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { Pagination } from "@/shared/components/Pagination";
import {
  ScanInput,
  type TrangThaiScanInput,
} from "@/shared/components/ScanInput";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { Tabs } from "@/shared/components/Tabs";
import { trangThaiThanBang } from "@/shared/components/trangThaiThanBang";
import { formatNgayGio } from "@/shared/format/formatThoiGian";
import {
  THONG_DIEP_LOI_CHUNG,
  thongBaoTheoLoi,
  type ThongBao,
} from "@/shared/labels/thongDiepLoi";
import { BAN_DO_TUYEN } from "@/shared/tuyen/banDoTuyen";
import { useDsPhieuCuaSVQuery, useTraBanGiao } from "./hooks";
import { THONG_DIEP_NHAN_TRA as TD } from "./thongDiep";

const TUYEN_KIEM_TRA = BAN_DO_TUYEN["SCR-NV-09"].tuyen;
const TUYEN_BIEN_BAN = BAN_DO_TUYEN["SCR-NV-10"].tuyen;

type TabPhieu = Extract<TrangThaiPhieuMuon, "DANG_MUON" | "QUA_HAN" | "DA_TRA">;
const DS_TAB: ReadonlyArray<{ khoa: TabPhieu; nhan: string }> = [
  { khoa: "DANG_MUON", nhan: "Đang mượn" },
  { khoa: "QUA_HAN", nhan: "Quá hạn" },
  { khoa: "DA_TRA", nhan: "Đã trả" },
];

const LOI_THIET_BI: Record<string, string> = {
  THIET_BI_KHONG_THUOC_PHIEU: TD.THIET_BI_KHONG_THUOC_PHIEU,
  KHONG_TIM_THAY: TD.KHONG_TIM_THAY_THIET_BI,
  PHONG_CHUA_CAP_QUYEN: THONG_DIEP_LOI_CHUNG.PHONG_CHUA_CAP_QUYEN,
};

export function NhanTraScreen() {
  // useSearchParams cần ranh giới Suspense khi dựng sẵn (Next App Router).
  return (
    <Suspense fallback={null}>
      <ManHinhNhanTra />
    </Suspense>
  );
}

function ManHinhNhanTra() {
  const maSVBanDau = useSearchParams().get("maSV")?.trim() ?? "";
  return (
    <main className="flex flex-col gap-section">
      <h1 className="type-title-screen text-text-primary">Nhận trả thiết bị</h1>
      <p className="type-caption text-text-secondary">
        {TD.GHI_CHU_KHOA_QUYEN}
      </p>
      <TraTheoThietBi />
      <TimTheoSinhVien maSVBanDau={maSVBanDau} />
    </main>
  );
}

function TraTheoThietBi() {
  const router = useRouter();
  const traBanGiao = useTraBanGiao();
  const [trangThaiO, setTrangThaiO] = useState<TrangThaiScanInput>("CHO_NHAP");
  const [loiO, setLoiO] = useState<string | undefined>(undefined);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);
  const [banGiao, setBanGiao] = useState<BanGiaoThietBi | null>(null);

  const xacNhan = (maThietBi: string) => {
    setTrangThaiO("DANG_TRA_CUU");
    setLoiO(undefined);
    setThongBao(null);
    setBanGiao(null);
    traBanGiao(maThietBi).then(
      (bg) => {
        setBanGiao(bg);
        setTrangThaiO("CHO_NHAP");
      },
      (loi: unknown) => {
        setTrangThaiO("LOI");
        if (!laApiError(loi)) {
          setThongBao({
            tong: "danger",
            noiDung: THONG_DIEP_LOI_CHUNG.HE_THONG,
          });
          return;
        }
        const rieng =
          loi.maLoi !== undefined ? LOI_THIET_BI[loi.maLoi] : undefined;
        if (rieng !== undefined) setLoiO(rieng);
        else setThongBao(thongBaoTheoLoi(loi));
      },
    );
  };

  const taiLaiAnh = () => {
    if (banGiao !== null) {
      void traBanGiao(banGiao.maThietBi).then(setBanGiao, () => undefined);
    }
  };

  return (
    <section
      aria-labelledby="tieu-de-theo-thiet-bi"
      className="flex flex-col gap-4"
    >
      <h2
        id="tieu-de-theo-thiet-bi"
        className="type-title-section text-text-primary"
      >
        Theo mã thiết bị
      </h2>
      <div className="max-w-web-form-max">
        <ScanInput
          id="maThietBiTra"
          nhan="Mã thiết bị"
          trangThai={trangThaiO}
          {...(loiO !== undefined ? { loi: loiO } : {})}
          onXacNhan={xacNhan}
          giuMaSauXuLy
        />
      </div>
      <div aria-live="polite" className="flex flex-col gap-4">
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
        {banGiao !== null ? (
          <Card bienThe="TINH" tieuDe="Thông tin bàn giao">
            <KeyValueList
              dsDong={[
                {
                  ten: "Thiết bị",
                  giaTri: `${banGiao.maThietBi} · ${banGiao.tenThietBi}`,
                },
                { ten: "Mã phiếu", giaTri: banGiao.maPhieu, laMa: true },
                {
                  ten: "Sinh viên",
                  giaTri: [
                    banGiao.sinhVien.maSV,
                    banGiao.sinhVien.hoTen,
                    banGiao.sinhVien.lop,
                  ]
                    .filter((x) => x != null && x !== "")
                    .join(" · "),
                },
                {
                  ten: "Ngày giờ mượn",
                  giaTri: formatNgayGio(banGiao.ngayGioMuon),
                },
                {
                  ten: "Hẹn trả",
                  giaTri: formatNgayGio(banGiao.ngayGioHenTra),
                },
                { ten: "Tình trạng ban đầu", giaTri: banGiao.tinhTrangBanDau },
              ]}
            />
            {banGiao.dsAnhBanDau.length > 0 ? (
              <AnhGallery
                dsAnh={banGiao.dsAnhBanDau}
                tenThietBi={`${banGiao.maThietBi} ${banGiao.tenThietBi}`}
                onTaiLai={taiLaiAnh}
              />
            ) : null}
            <div className="flex justify-end">
              <Button
                bienThe="primary"
                onClick={() =>
                  router.push(
                    `${TUYEN_KIEM_TRA}?${new URLSearchParams({
                      maPhieu: banGiao.maPhieu,
                      maThietBi: banGiao.maThietBi,
                    }).toString()}`,
                  )
                }
              >
                Nhận trả thiết bị này
              </Button>
            </div>
          </Card>
        ) : null}
      </div>
    </section>
  );
}

function TimTheoSinhVien({ maSVBanDau }: { maSVBanDau: string }) {
  const router = useRouter();
  const [maSV, setMaSV] = useState<string | null>(
    maSVBanDau !== "" ? maSVBanDau : null,
  );
  const [tab, setTab] = useState<TabPhieu>("DANG_MUON");
  const [trang, setTrang] = useState(1);
  const truyVan = useDsPhieuCuaSVQuery(
    {
      maSV: maSV ?? "",
      trangThai: tab,
      trang,
      kichThuoc: KICH_THUOC_TRANG_MAC_DINH,
    },
    { enabled: maSV !== null },
  );

  const moPhieu = (p: PhieuMuonQuayTomTat) => {
    const q = new URLSearchParams({ maPhieu: p.maPhieu }).toString();
    router.push(
      p.trangThai === "DA_TRA"
        ? `${TUYEN_BIEN_BAN}?${q}`
        : `${TUYEN_KIEM_TRA}?${q}`,
    );
  };

  return (
    <section aria-labelledby="tieu-de-theo-sv" className="flex flex-col gap-4">
      <h2 id="tieu-de-theo-sv" className="type-title-section text-text-primary">
        Tìm phiếu theo sinh viên
      </h2>
      <div className="max-w-web-form-max">
        <ScanInput
          id="maSVTim"
          nhan="Mã số sinh viên"
          trangThai="CHO_NHAP"
          onXacNhan={(ma) => {
            setMaSV(ma);
            setTrang(1);
          }}
          giuMaSauXuLy
        />
      </div>
      {maSV !== null ? (
        <Tabs
          tenNhom="Trạng thái phiếu mượn"
          dsTab={DS_TAB}
          tabDangChon={tab}
          onDoiTab={(moi) => {
            setTab(moi);
            setTrang(1);
          }}
        >
          <div className="flex flex-col gap-3">
            <DataTable<PhieuMuonQuayTomTat>
              tieuDe={`Phiếu mượn của sinh viên ${maSV}`}
              dsCot={[
                {
                  khoa: "maPhieu",
                  tieuDe: "Mã phiếu",
                  khongXuongDong: true,
                  hienThi: (d) => (
                    <span className="type-code">{d.maPhieu}</span>
                  ),
                },
                {
                  khoa: "sinhVien",
                  tieuDe: "Sinh viên",
                  hienThi: (d) => `${d.sinhVien.maSV} · ${d.sinhVien.hoTen}`,
                },
                {
                  khoa: "ngayGioMuon",
                  tieuDe: "Mượn lúc",
                  khongXuongDong: true,
                  hienThi: (d) => formatNgayGio(d.ngayGioMuon),
                },
                {
                  khoa: "ngayGioHenTra",
                  tieuDe: "Hẹn trả",
                  khongXuongDong: true,
                  hienThi: (d) => formatNgayGio(d.ngayGioHenTra),
                },
                {
                  khoa: "trangThai",
                  tieuDe: "Trạng thái",
                  hienThi: (d) => (
                    <StatusBadge ho="PHIEU_MUON" ma={d.trangThai} />
                  ),
                },
                {
                  khoa: "soThietBi",
                  tieuDe: "Số thiết bị",
                  canLe: "right",
                  hienThi: (d) => d.soThietBi,
                },
              ]}
              dsDong={truyVan.data?.danhSach ?? []}
              khoaDong={(d) => d.maPhieu}
              trangThaiThan={trangThaiThanBang(truyVan, {
                thongDiep: TD.RONG_THEO_SV,
              })}
              dangTaiLai={truyVan.isFetching && !truyVan.isPending}
              hanhDongDong={(d) => [
                {
                  nhan:
                    d.trangThai === "DA_TRA" ? "Xem khoản phạt" : "Nhận trả",
                  onClick: () => moPhieu(d),
                },
              ]}
            />
            {truyVan.data !== undefined ? (
              <Pagination
                trang={trang}
                kichThuoc={KICH_THUOC_TRANG_MAC_DINH}
                tongSo={truyVan.data.tongSo}
                onDoiTrang={setTrang}
                dangTai={truyVan.isFetching}
              />
            ) : null}
          </div>
        </Tabs>
      ) : null}
    </section>
  );
}
