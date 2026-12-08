"use client";

// SCR-NV-14 Bảo trì và sửa chữa (UI-Screens 6.14; UF-NV-07; FA 4.3, 6.2; A1, A2, E1, E2). Sở hữu: Thịnh.
// D24-T.
// - Hai tab Đến hạn bảo trì / Chờ tiếp nhận sửa chữa, cùng bộ lọc Phòng như SCR-NV-02 (chưa được cấp
//   phòng → báo, không gọi API). Đổi tab hay phòng về trang 1.
// - Đến hạn: Lập lịch bảo trì chỉ ở dòng Sẵn sàng; Đang được mượn ghi "Lập lịch sau khi thiết bị được
//   trả" (A2). Chờ tiếp nhận: Tiếp nhận sửa chữa ở mọi dòng, gửi kèm maPhieuMuon.
// - Hộp xác nhận nêu thiết bị, loại thực hiện và hệ quả. Thành công: bản ghi (maBaoTri, thiết bị, loại,
//   ngày lập) kèm Ghi hoàn thành.
// - G3 OPEN: hợp đồng không có GET bản ghi đang mở, nên Ghi hoàn thành chỉ có cho bản ghi vừa lập trong
//   phiên màn hình (ĐX-UI-11). Bản ghi giữ trong bộ nhớ của màn hình, không lưu sessionStorage/
//   localStorage, không tự bịa endpoint. Tải lại trang thì mất (màn hình nêu rõ).
// - 409 khi lập: tải lại danh sách (E1). 409 khi ghi hoàn thành: bản ghi đã đóng trước đó. Mất phản
//   hồi khi lập: khóa tới khi tải lại; khi ghi hoàn thành: báo chưa rõ, gửi lại an toàn vì máy chủ từ
//   chối bản ghi đã đóng (409).
import { useState } from "react";
import {
  laApiError,
  laChuaBietKetQua,
  type ApiError,
} from "@/shared/api/apiError";
import {
  KICH_THUOC_TRANG_MAC_DINH,
  trangCanLuiVe,
} from "@/shared/api/phanTrang";
import type {
  BaoTriSuaChua,
  LoaiThucHienBaoTri,
  ThietBiChoTiepNhanSuaChua,
  ThietBiDenHanBaoTri,
} from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { Card } from "@/shared/components/Card";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { DataTable } from "@/shared/components/DataTable";
import { FormField } from "@/shared/components/FormField";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { Pagination } from "@/shared/components/Pagination";
import { Select } from "@/shared/components/Select";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { Tabs } from "@/shared/components/Tabs";
import { IconRefresh } from "@/shared/components/icons/IconRefresh";
import { trangThaiThanBang } from "@/shared/components/trangThaiThanBang";
import {
  formatNgay,
  formatNgayGio,
  GIA_TRI_THIEU,
} from "@/shared/format/formatThoiGian";
import { useAuth } from "@/shared/hooks/useAuth";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import {
  THONG_DIEP_LOI_CHUNG,
  thongBaoTheoLoi,
  type ThongBao,
} from "@/shared/labels/thongDiepLoi";
import { GhiHoanThanhDialog } from "./components/GhiHoanThanhDialog";
import {
  useDsChoTiepNhanQuery,
  useDsDenHanQuery,
  useLapBaoTriMutation,
} from "./hooks";

type Tab = "DEN_HAN" | "CHO_TIEP_NHAN";
const DS_TAB: ReadonlyArray<{ khoa: Tab; nhan: string }> = [
  { khoa: "DEN_HAN", nhan: "Đến hạn bảo trì" },
  { khoa: "CHO_TIEP_NHAN", nhan: "Chờ tiếp nhận sửa chữa" },
];
const LOI_TAI_LAI = new Set(["TRANG_THAI_KHONG_HOP_LE", "XUNG_DOT_CAP_NHAT"]);
const NHAN_LOAI: Record<LoaiThucHienBaoTri, string> = {
  BAO_TRI_DINH_KY: "Bảo trì định kỳ",
  SUA_CHUA: "Sửa chữa",
};

type YeuCauLap = {
  loai: LoaiThucHienBaoTri;
  maThietBi: string;
  tenThietBi: string;
  maPhieuMuon: string | null;
};

/** Bản ghi lập trong phiên màn hình; chuaRo: lần ghi hoàn thành trước mất phản hồi. */
type BanGhiPhien = { banGhi: BaoTriSuaChua; chuaRo: boolean };

export function BaoTriScreen() {
  const { trangThai: phien } = useAuth();
  const dsPhong = phien.loai === "DA_DANG_NHAP" ? phien.nguoiDung.dsPhong : [];
  const coPhong = dsPhong.length > 0;
  const [tab, setTab] = useState<Tab>("DEN_HAN");
  const [maPhong, setMaPhong] = useState<string | null>(null);
  const [trang, setTrang] = useState(1);
  const [yeuCau, setYeuCau] = useState<YeuCauLap | null>(null);
  const [dsBanGhi, setDsBanGhi] = useState<BanGhiPhien[]>([]);
  const [ghiChon, setGhiChon] = useState<BaoTriSuaChua | null>(null);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);
  /** Tab của lần lập gần nhất: mất phản hồi thì phải tải lại đúng danh sách của tab này (review PR #138). */
  const [tabLap, setTabLap] = useState<Tab>("DEN_HAN");

  const tham = {
    trang,
    kichThuoc: KICH_THUOC_TRANG_MAC_DINH,
    ...(maPhong !== null ? { maPhong } : {}),
  };
  const denHan = useDsDenHanQuery(tham, {
    enabled: coPhong && tab === "DEN_HAN",
  });
  const choTiepNhan = useDsChoTiepNhanQuery(tham, {
    enabled: coPhong && tab === "CHO_TIEP_NHAN",
  });
  const truyVanCua = (t: Tab) => (t === "DEN_HAN" ? denHan : choTiepNhan);
  const ds = truyVanCua(tab);

  if (ds.data !== undefined && !ds.isPlaceholderData) {
    const luiVe = trangCanLuiVe(
      trang,
      ds.data.tongSo,
      KICH_THUOC_TRANG_MAC_DINH,
    );
    if (luiVe !== null) setTrang(luiVe);
  }

  const thongBaoLoiTaiLai = (loi: unknown): ThongBao =>
    laApiError(loi)
      ? thongBaoTheoLoi(loi)
      : { tong: "danger", noiDung: THONG_DIEP_LOI_CHUNG.MANG };

  /**
   * Tải lại danh sách của tab t. Sau mất phản hồi khi lập, chỉ mở khóa khi tải lại thành công đúng
   * danh sách của tab đã lập (Làm mới ở tab kia không mở khóa).
   */
  const taiLaiTab = (t: Tab) =>
    void truyVanCua(t)
      .refetch()
      .then((r) => {
        if (r.isError) setThongBao(thongBaoLoiTaiLai(r.error));
        else if (thaoTacLap.chuaBietKetQua && t === tabLap)
          thaoTacLap.xacNhanDaKiemTra();
      });

  const lap = useLapBaoTriMutation({
    onThanhCong: (bg) => {
      setYeuCau(null);
      setDsBanGhi((cu) => [{ banGhi: bg, chuaRo: false }, ...cu]);
      setThongBao({
        tong: "success",
        noiDung: `Đã ${bg.loaiThucHien === "SUA_CHUA" ? "tiếp nhận sửa chữa" : "lập lịch bảo trì"} thiết bị ${bg.maThietBi}. Thiết bị chuyển Đang bảo trì/sửa chữa, không còn cho mượn.`,
      });
    },
    onLoi: (e: ApiError) => {
      setYeuCau(null);
      if (laChuaBietKetQua(e)) return;
      if (e.maLoi !== undefined && LOI_TAI_LAI.has(e.maLoi)) {
        void ds.refetch().then((r) =>
          setThongBao(
            r.isError
              ? thongBaoLoiTaiLai(r.error)
              : {
                  tong: "warning",
                  noiDung:
                    "Thiết bị không còn ở trạng thái phù hợp (đã được lập, đang được mượn hoặc đã tiếp nhận). Danh sách đã tải lại theo trạng thái mới.",
                },
          ),
        );
        return;
      }
      setThongBao(thongBaoTheoLoi(e));
    },
  });
  const thaoTacLap = useThaoTacGhi(lap);

  const capNhatBanGhi = (
    maBaoTri: string,
    doi: (bg: BanGhiPhien) => BanGhiPhien,
  ) =>
    setDsBanGhi((cu) =>
      cu.map((x) => (x.banGhi.maBaoTri === maBaoTri ? doi(x) : x)),
    );

  const xuLyLoiHoanThanh = (banGhi: BaoTriSuaChua, e: ApiError) => {
    setGhiChon(null);
    if (laChuaBietKetQua(e)) {
      capNhatBanGhi(banGhi.maBaoTri, (x) => ({ ...x, chuaRo: true }));
      setThongBao({
        tong: "warning",
        noiDung: `${THONG_DIEP_LOI_CHUNG.CHUA_BIET_KET_QUA}: chưa rõ bản ghi ${banGhi.maThietBi} đã được ghi hoàn thành chưa. Ghi lại an toàn: nếu đã ghi, hệ thống sẽ từ chối và màn hình đánh dấu đã hoàn thành.`,
      });
      return;
    }
    if (e.maLoi === "TRANG_THAI_KHONG_HOP_LE") {
      setDsBanGhi((cu) =>
        cu.filter((x) => x.banGhi.maBaoTri !== banGhi.maBaoTri),
      );
      setThongBao({
        tong: "warning",
        noiDung: `Bản ghi bảo trì của thiết bị ${banGhi.maThietBi} đã được đóng trước đó; không cần ghi hoàn thành lại.`,
      });
      return;
    }
    setThongBao(thongBaoTheoLoi(e));
  };

  const tieuDe = (
    <h1 className="type-title-screen text-text-primary">Bảo trì và sửa chữa</h1>
  );

  if (!coPhong) {
    return (
      <main className="flex flex-col gap-section">
        {tieuDe}
        <Banner tong="warning">
          Bạn chưa được cấp quyền phòng thiết bị nào; liên hệ quản trị viên
        </Banner>
      </main>
    );
  }

  const nutLapKhoa = thaoTacLap.biKhoa;

  return (
    <main className="flex flex-col gap-section">
      <div className="flex items-center justify-between gap-4">
        {tieuDe}
        <Button
          bieuTuong={<IconRefresh kichThuoc="md" />}
          onClick={() => {
            setThongBao(null);
            taiLaiTab(tab);
          }}
          disabled={ds.isFetching}
        >
          Làm mới
        </Button>
      </div>

      <div className="grid grid-cols-3 items-end gap-4">
        <FormField id="locPhongBaoTri" nhan="Phòng">
          {(tt) => (
            <Select
              {...tt}
              dsLuaChon={dsPhong.map((p) => ({
                giaTri: p.maPhong,
                nhan: p.coSo ? `${p.tenPhong} · ${p.coSo}` : p.tenPhong,
              }))}
              giaTri={maPhong}
              onChange={(v) => {
                setMaPhong(v);
                setTrang(1);
                setThongBao(null);
              }}
              coMucTatCa
              nhanTatCa="Tất cả phòng được cấp quyền"
            />
          )}
        </FormField>
      </div>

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

      {thaoTacLap.chuaBietKetQua ? (
        <Banner
          tong="warning"
          hanhDong={{
            nhan: "Tải lại danh sách",
            onClick: () => {
              // Đang ở tab khác: về tab đã lập để NV thấy đúng danh sách vừa tải lại.
              if (tab !== tabLap) setTab(tabLap);
              taiLaiTab(tabLap);
            },
          }}
        >
          {THONG_DIEP_LOI_CHUNG.CHUA_BIET_KET_QUA}: tải lại danh sách để xem
          thiết bị đã được lập chưa. Nếu thiết bị không còn trong danh sách thì
          bản ghi đã được lập nhưng màn hình không lấy lại được để ghi hoàn
          thành.
        </Banner>
      ) : null}

      {dsBanGhi.length > 0 ? (
        <section
          aria-labelledby="tieu-de-ban-ghi-phien"
          className="flex flex-col gap-3"
        >
          <h2
            id="tieu-de-ban-ghi-phien"
            className="type-title-section text-text-primary"
          >
            Bản ghi vừa lập
          </h2>
          <p className="type-body text-text-secondary">
            Hệ thống chưa hỗ trợ tìm lại bản ghi đang thực hiện sau khi tải lại
            trang; hãy ghi hoàn thành trước khi tải lại hoặc đăng xuất.
          </p>
          <ul className="flex flex-col gap-3">
            {dsBanGhi.map(({ banGhi, chuaRo }) => (
              <li key={banGhi.maBaoTri}>
                <TheBanGhi
                  banGhi={banGhi}
                  chuaRo={chuaRo}
                  onGhi={() => {
                    setThongBao(null);
                    setGhiChon(banGhi);
                  }}
                />
              </li>
            ))}
          </ul>
        </section>
      ) : null}

      <Tabs<Tab>
        tenNhom="Danh sách bảo trì"
        dsTab={DS_TAB}
        tabDangChon={tab}
        onDoiTab={(t) => {
          setTab(t);
          setTrang(1);
          setThongBao(null);
        }}
      >
        {tab === "DEN_HAN" ? (
          <DataTable<ThietBiDenHanBaoTri>
            tieuDe="Thiết bị đến hạn bảo trì"
            dsCot={[
              {
                khoa: "maThietBi",
                tieuDe: "Thiết bị",
                hienThi: (t) => (
                  <>
                    <span className="type-code">{t.maThietBi}</span> ·{" "}
                    {t.tenThietBi}
                  </>
                ),
              },
              { khoa: "tenLoai", tieuDe: "Loại", hienThi: (t) => t.tenLoai },
              { khoa: "tenPhong", tieuDe: "Phòng", hienThi: (t) => t.tenPhong },
              {
                khoa: "tinhTrang",
                tieuDe: "Tình trạng",
                hienThi: (t) => (
                  <span className="flex flex-col items-start gap-1">
                    <StatusBadge ho="TINH_TRANG_THIET_BI" ma={t.tinhTrang} />
                    {t.tinhTrang === "DANG_DUOC_MUON" ? (
                      <span className="type-caption text-text-secondary">
                        Lập lịch sau khi thiết bị được trả
                      </span>
                    ) : null}
                  </span>
                ),
              },
              {
                khoa: "ngayDenHan",
                tieuDe: "Ngày đến hạn",
                khongXuongDong: true,
                hienThi: (t) => formatNgay(t.ngayDenHan),
              },
            ]}
            dsDong={denHan.data?.danhSach ?? []}
            khoaDong={(t) => t.maThietBi}
            trangThaiThan={trangThaiThanBang(denHan, {
              thongDiep: "Không có thiết bị đến hạn bảo trì",
            })}
            dangTaiLai={denHan.isFetching && !denHan.isPending}
            hanhDongDong={(t) => [
              {
                nhan: "Lập lịch bảo trì",
                onClick: () =>
                  setYeuCau({
                    loai: "BAO_TRI_DINH_KY",
                    maThietBi: t.maThietBi,
                    tenThietBi: t.tenThietBi,
                    maPhieuMuon: null,
                  }),
                an: t.tinhTrang !== "SAN_SANG" || nutLapKhoa,
              },
            ]}
          />
        ) : (
          <DataTable<ThietBiChoTiepNhanSuaChua>
            tieuDe="Thiết bị chờ tiếp nhận sửa chữa"
            dsCot={[
              {
                khoa: "maThietBi",
                tieuDe: "Thiết bị",
                hienThi: (t) => (
                  <>
                    <span className="type-code">{t.maThietBi}</span> ·{" "}
                    {t.tenThietBi}
                  </>
                ),
              },
              { khoa: "tenPhong", tieuDe: "Phòng", hienThi: (t) => t.tenPhong },
              {
                khoa: "maPhieuMuon",
                tieuDe: "Phiếu mượn liên quan",
                khongXuongDong: true,
                hienThi: (t) =>
                  t.maPhieuMuon ? (
                    <span className="type-code">{t.maPhieuMuon}</span>
                  ) : (
                    GIA_TRI_THIEU
                  ),
              },
            ]}
            dsDong={choTiepNhan.data?.danhSach ?? []}
            khoaDong={(t) => t.maThietBi}
            trangThaiThan={trangThaiThanBang(choTiepNhan, {
              thongDiep: "Không có thiết bị chờ tiếp nhận sửa chữa",
            })}
            dangTaiLai={choTiepNhan.isFetching && !choTiepNhan.isPending}
            hanhDongDong={(t) => [
              {
                nhan: "Tiếp nhận sửa chữa",
                onClick: () =>
                  setYeuCau({
                    loai: "SUA_CHUA",
                    maThietBi: t.maThietBi,
                    tenThietBi: t.tenThietBi,
                    maPhieuMuon: t.maPhieuMuon ?? null,
                  }),
                an: nutLapKhoa,
              },
            ]}
          />
        )}
        {ds.data !== undefined ? (
          <Pagination
            trang={trang}
            kichThuoc={KICH_THUOC_TRANG_MAC_DINH}
            tongSo={ds.data.tongSo}
            onDoiTrang={setTrang}
            dangTai={ds.isFetching}
          />
        ) : null}
      </Tabs>

      {yeuCau !== null ? (
        <ConfirmDialog
          open
          tieuDe={
            yeuCau.loai === "SUA_CHUA"
              ? "Tiếp nhận sửa chữa"
              : "Lập lịch bảo trì"
          }
          tomTat={
            <div className="flex flex-col gap-1">
              <p>
                <span className="type-code">{yeuCau.maThietBi}</span> ·{" "}
                {yeuCau.tenThietBi}
              </p>
              <p>Loại thực hiện: {NHAN_LOAI[yeuCau.loai]}</p>
              {yeuCau.maPhieuMuon !== null ? (
                <p>
                  Phiếu mượn liên quan:{" "}
                  <span className="type-code">{yeuCau.maPhieuMuon}</span>
                </p>
              ) : null}
            </div>
          }
          heQua="Thiết bị chuyển Đang bảo trì/sửa chữa, không còn cho mượn cho tới khi ghi hoàn thành."
          nhanXacNhan={
            yeuCau.loai === "SUA_CHUA" ? "Tiếp nhận sửa chữa" : "Lập lịch"
          }
          bienThe="primary"
          dangXuLy={thaoTacLap.dangGui}
          onXacNhan={() => {
            setTabLap(yeuCau.loai === "SUA_CHUA" ? "CHO_TIEP_NHAN" : "DEN_HAN");
            thaoTacLap.gui({
              maThietBi: yeuCau.maThietBi,
              loaiThucHien: yeuCau.loai,
              ...(yeuCau.loai === "SUA_CHUA"
                ? { maPhieuMuon: yeuCau.maPhieuMuon }
                : {}),
            });
          }}
          onDong={() => setYeuCau(null)}
        />
      ) : null}

      {ghiChon !== null ? (
        <GhiHoanThanhDialog
          banGhi={ghiChon}
          onDong={() => setGhiChon(null)}
          onXong={(bg) => {
            setGhiChon(null);
            setDsBanGhi((cu) =>
              cu.filter((x) => x.banGhi.maBaoTri !== bg.maBaoTri),
            );
            setThongBao({
              tong: "success",
              noiDung:
                bg.ketQua === "DE_XUAT_THANH_LY"
                  ? `Đã ghi hoàn thành ${bg.maThietBi}: đề xuất thanh lý, chờ quản trị viên quyết định.`
                  : `Đã ghi hoàn thành ${bg.maThietBi}: thiết bị về Sẵn sàng (có người chờ thì đã được giữ chỗ).`,
            });
          }}
          onLoi={(e) => xuLyLoiHoanThanh(ghiChon, e)}
        />
      ) : null}
    </main>
  );
}

function TheBanGhi({
  banGhi,
  chuaRo,
  onGhi,
}: {
  banGhi: BaoTriSuaChua;
  chuaRo: boolean;
  onGhi: () => void;
}) {
  return (
    <Card bienThe="TINH">
      <KeyValueList
        dsDong={[
          {
            ten: "Mã bản ghi",
            giaTri: <span className="type-code">{banGhi.maBaoTri}</span>,
          },
          {
            ten: "Thiết bị",
            giaTri: `${banGhi.maThietBi} · ${banGhi.tenThietBi}`,
          },
          {
            ten: "Loại thực hiện",
            giaTri: <StatusBadge ho="LOAI_BAO_TRI" ma={banGhi.loaiThucHien} />,
          },
          { ten: "Ngày lập", giaTri: formatNgayGio(banGhi.ngayLap) },
        ]}
      />
      <div className="flex items-center justify-between gap-4">
        {chuaRo ? (
          <span className="type-caption text-text-secondary">
            Chưa rõ đã ghi hoàn thành chưa
          </span>
        ) : (
          <span />
        )}
        <Button onClick={onGhi}>
          {chuaRo ? "Ghi lại hoàn thành" : "Ghi hoàn thành"}
        </Button>
      </div>
    </Card>
  );
}
