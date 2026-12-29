"use client";

// SCR-NV-12 Phiếu chưa trả quá 30 ngày (UI-Screens 6.12; UF-NV-05; BR-60, BR-61; A1, E1). Sở hữu: Thịnh.
// D22-T.
// - Danh sách do máy chủ lọc (ngày lịch VN từ hạn trả > 30 và còn thiết bị chưa trả); client không tự
//   tính quá hạn, số ngày trễ hay tiền phạt, không tự chuyển mất theo đồng hồ.
// - Ô tích chọn ít nhất một thiết bị của đúng một phiếu: chọn sang phiếu khác thì bỏ chọn phiếu cũ (báo
//   rõ); đổi phòng thì bỏ chọn; đổi trang giữ lựa chọn (thanh chọn nêu mã phiếu). Sau khi danh sách tải
//   lại, chỉ giữ thiết bị còn trong phiếu.
// - Lập biên bản mất: hộp xác nhận nêu phiếu, SV, thiết bị và hệ quả; gửi khoản MAT, số tiền 100% giá
//   trị hiện hành do máy chủ tính. Kết quả: mã, tổng tiền, Chưa nộp; nút Thu phạt và mở khóa → SCR-NV-11.
// - 409/422 (thiết bị vừa được trả, phiếu đổi trạng thái): tải lại danh sách và báo (E1). Mất phản hồi:
//   khóa nút tới khi tải lại danh sách thành công; không tự gửi lại.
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
import type { BienBanViPham, PhieuQuaHan30Ngay } from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { Card } from "@/shared/components/Card";
import { Checkbox } from "@/shared/components/Checkbox";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { FormField } from "@/shared/components/FormField";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { Pagination } from "@/shared/components/Pagination";
import { Select } from "@/shared/components/Select";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { TextLink } from "@/shared/components/TextLink";
import { trangThaiThanBang } from "@/shared/components/trangThaiThanBang";
import { IconRefresh } from "@/shared/components/icons/IconRefresh";
import { formatTien } from "@/shared/format/formatSo";
import { formatNgayGio } from "@/shared/format/formatThoiGian";
import { useAuth } from "@/shared/hooks/useAuth";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import {
  THONG_DIEP_LOI_CHUNG,
  thongBaoTheoLoi,
  type ThongBao,
} from "@/shared/labels/thongDiepLoi";
import { BAN_DO_TUYEN } from "@/shared/tuyen/banDoTuyen";
import { useDsQuaHan30NgayQuery, useLapBienBanMatMutation } from "./hooks";

const TUYEN_THU_PHAT = BAN_DO_TUYEN["SCR-NV-11"].tuyen;
const LOI_TAI_LAI = new Set([
  "THIET_BI_KHONG_THUOC_PHIEU",
  "TRANG_THAI_KHONG_HOP_LE",
  "XUNG_DOT_CAP_NHAT",
]);

/** trang: trang đang xem lúc chọn, để phân biệt "đang xem trang khác" với "phiếu đã biến mất". */
type LuaChon = {
  phieu: PhieuQuaHan30Ngay;
  dsMa: ReadonlySet<string>;
  trang: number;
};

/**
 * Lựa chọn hiệu lực theo dữ liệu vừa tải (review PR #136):
 * - danh sách rỗng → bỏ chọn;
 * - phiếu có trong trang đang xem → lấy bản mới nhất, chỉ giữ thiết bị còn chưa trả;
 * - phiếu không còn trong CHÍNH trang đã chọn (dữ liệu mới, không phải placeholder) → bỏ chọn;
 * - đang xem trang khác → giữ lựa chọn (thanh chọn nêu mã phiếu).
 */
function luaChonHieuLuc(
  luaChon: LuaChon | null,
  duLieu: {
    trang: number;
    tongSo: number;
    danhSach: ReadonlyArray<PhieuQuaHan30Ngay>;
    laDuLieuMoi: boolean;
  } | null,
): LuaChon | null {
  if (luaChon === null) return null;
  if (duLieu === null) return luaChon;
  if (duLieu.laDuLieuMoi && duLieu.tongSo === 0) return null;
  const moi = duLieu.danhSach.find((p) => p.maPhieu === luaChon.phieu.maPhieu);
  if (moi === undefined) {
    return duLieu.laDuLieuMoi && duLieu.trang === luaChon.trang
      ? null
      : luaChon;
  }
  const conLai = new Set(
    moi.dsThietBiChuaTra
      .map((t) => t.maThietBi)
      .filter((ma) => luaChon.dsMa.has(ma)),
  );
  return conLai.size === 0
    ? null
    : { phieu: moi, dsMa: conLai, trang: luaChon.trang };
}

export function QuaHan30NgayScreen() {
  const { trangThai: phien } = useAuth();
  const dsPhong = phien.loai === "DA_DANG_NHAP" ? phien.nguoiDung.dsPhong : [];
  const [maPhong, setMaPhong] = useState<string | null>(null);
  const [trang, setTrang] = useState(1);
  const [luaChonGoc, setLuaChon] = useState<LuaChon | null>(null);
  const [moHop, setMoHop] = useState(false);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);
  const [ketQua, setKetQua] = useState<BienBanViPham | null>(null);

  const coPhong = dsPhong.length > 0;
  const ds = useDsQuaHan30NgayQuery(
    {
      trang,
      kichThuoc: KICH_THUOC_TRANG_MAC_DINH,
      ...(maPhong !== null ? { maPhong } : {}),
    },
    { enabled: coPhong },
  );
  // Lập biên bản hoặc trả thiết bị làm trang vượt quá số trang → lùi về trang cuối (như SCR-NV-02).
  if (ds.data !== undefined && !ds.isPlaceholderData) {
    const luiVe = trangCanLuiVe(
      trang,
      ds.data.tongSo,
      KICH_THUOC_TRANG_MAC_DINH,
    );
    if (luiVe !== null) setTrang(luiVe);
  }
  const luaChon = luaChonHieuLuc(
    luaChonGoc,
    ds.data === undefined
      ? null
      : {
          trang,
          tongSo: ds.data.tongSo,
          danhSach: ds.data.danhSach,
          laDuLieuMoi: !ds.isPlaceholderData,
        },
  );

  const thongBaoLoiTaiLai = (loi: unknown): ThongBao =>
    laApiError(loi)
      ? thongBaoTheoLoi(loi)
      : { tong: "danger", noiDung: THONG_DIEP_LOI_CHUNG.MANG };

  /** Làm mới và nút trong banner cùng một đường: tải lại thành công thì mở khóa sau mất phản hồi. */
  const taiLai = () =>
    void ds.refetch().then((r) => {
      if (r.isError) setThongBao(thongBaoLoiTaiLai(r.error));
      else if (thaoTac.chuaBietKetQua) thaoTac.xacNhanDaKiemTra();
    });

  const taiLaiSauXungDot = () =>
    void ds.refetch().then((r) =>
      setThongBao(
        r.isError
          ? thongBaoLoiTaiLai(r.error)
          : {
              tong: "warning",
              noiDung:
                "Phiếu hoặc thiết bị vừa thay đổi (có thể vừa được trả). Danh sách đã tải lại theo trạng thái mới; chọn lại thiết bị nếu vẫn cần lập biên bản.",
            },
      ),
    );

  const mutation = useLapBienBanMatMutation({
    onThanhCong: (bb) => {
      setMoHop(false);
      setLuaChon(null);
      setKetQua(bb);
    },
    onLoi: (e: ApiError) => {
      setMoHop(false);
      if (laChuaBietKetQua(e)) return;
      if (e.maLoi !== undefined && LOI_TAI_LAI.has(e.maLoi)) {
        setLuaChon(null);
        taiLaiSauXungDot();
        return;
      }
      setThongBao(thongBaoTheoLoi(e));
    },
  });
  const thaoTac = useThaoTacGhi(mutation);

  const doiChon = (phieu: PhieuQuaHan30Ngay, ma: string, chon: boolean) => {
    setKetQua(null);
    if (luaChon === null || luaChon.phieu.maPhieu !== phieu.maPhieu) {
      if (!chon) return;
      setThongBao(
        luaChon !== null
          ? {
              tong: "info",
              noiDung: `Mỗi biên bản chỉ cho một phiếu: đã bỏ chọn thiết bị của phiếu ${luaChon.phieu.maPhieu}.`,
            }
          : null,
      );
      setLuaChon({ phieu, dsMa: new Set([ma]), trang });
      return;
    }
    const dsMa = new Set(luaChon.dsMa);
    if (chon) dsMa.add(ma);
    else dsMa.delete(ma);
    setLuaChon(dsMa.size === 0 ? null : { phieu, dsMa, trang: luaChon.trang });
  };

  const thietBiDaChon =
    luaChon === null
      ? []
      : luaChon.phieu.dsThietBiChuaTra.filter((t) =>
          luaChon.dsMa.has(t.maThietBi),
        );

  const tieuDe = (
    <h1 className="type-title-screen text-text-primary">
      Phiếu chưa trả quá 30 ngày
    </h1>
  );

  // NV chưa được cấp phòng nào: báo, không gọi danh sách (như SCR-NV-02).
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

  return (
    <main className="flex flex-col gap-section">
      <div className="flex items-center justify-between gap-4">
        {tieuDe}
        <Button
          bieuTuong={<IconRefresh kichThuoc="md" />}
          onClick={() => {
            setThongBao(null);
            taiLai();
          }}
          disabled={ds.isFetching}
        >
          Làm mới
        </Button>
      </div>
      <div className="grid grid-cols-3 items-end gap-4">
        <FormField id="locPhongQuaHan30" nhan="Phòng">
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
                setLuaChon(null);
                setThongBao(null);
                setKetQua(null);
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

      {thaoTac.chuaBietKetQua ? (
        <Banner
          tong="warning"
          hanhDong={{
            nhan: "Tải lại danh sách",
            onClick: taiLai,
          }}
        >
          {THONG_DIEP_LOI_CHUNG.CHUA_BIET_KET_QUA}: tải lại danh sách để xem
          biên bản mất đã được lập chưa trước khi lập lại.
        </Banner>
      ) : null}

      {ketQua !== null ? <KetQuaLapBienBan bienBan={ketQua} /> : null}

      <div
        role="region"
        aria-label="Thiết bị đã chọn"
        className="flex items-center justify-between gap-4 rounded-lg border border-border-subtle bg-surface-default p-4"
      >
        <p
          id="ly-do-lap-bien-ban-mat"
          className="type-body text-text-secondary"
          aria-live="polite"
        >
          {luaChon === null ? (
            "Chưa chọn thiết bị. Chọn ít nhất một thiết bị của một phiếu để lập biên bản mất."
          ) : (
            <>
              Đã chọn {luaChon.dsMa.size} thiết bị của phiếu{" "}
              <span className="type-code text-text-primary">
                {luaChon.phieu.maPhieu}
              </span>
            </>
          )}
        </p>
        <div className="flex items-center gap-2">
          {luaChon !== null ? (
            <Button
              bienThe="tertiary"
              kichThuoc="sm"
              onClick={() => setLuaChon(null)}
            >
              Bỏ chọn
            </Button>
          ) : null}
          <Button
            bienThe="destructive"
            disabled={luaChon === null || thaoTac.biKhoa}
            // Lý do vô hiệu (TC-12) gắn với nút để trình đọc màn hình đọc kèm (D29-T).
            aria-describedby="ly-do-lap-bien-ban-mat"
            onClick={() => {
              setThongBao(null);
              setKetQua(null);
              setMoHop(true);
            }}
          >
            Lập biên bản mất
          </Button>
        </div>
      </div>

      <section
        aria-labelledby="tieu-de-ds-qua-han-30"
        className="flex flex-col gap-3"
      >
        <h2
          id="tieu-de-ds-qua-han-30"
          className="type-title-section text-text-primary"
        >
          Danh sách phiếu
        </h2>
        {trangThaiThanBang(ds, {
          thongDiep: "Không có phiếu chưa trả quá 30 ngày",
        }) ?? (
          <ul className="flex flex-col gap-3" aria-busy={ds.isFetching}>
            {(ds.data?.danhSach ?? []).map((p) => (
              <li key={p.maPhieu}>
                <ThePhieu
                  phieu={p}
                  dsMaDaChon={
                    luaChon?.phieu.maPhieu === p.maPhieu
                      ? luaChon.dsMa
                      : undefined
                  }
                  khoa={thaoTac.biKhoa}
                  onDoiChon={(ma, chon) => doiChon(p, ma, chon)}
                />
              </li>
            ))}
          </ul>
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
      </section>

      {moHop && luaChon !== null ? (
        <ConfirmDialog
          open
          tieuDe="Lập biên bản mất"
          tomTat={
            <div className="flex flex-col gap-2">
              <p>
                Phiếu <span className="type-code">{luaChon.phieu.maPhieu}</span>{" "}
                · Sinh viên{" "}
                <span className="type-code">{luaChon.phieu.sinhVien.maSV}</span>{" "}
                · {luaChon.phieu.sinhVien.hoTen}
              </p>
              <ul className="flex list-disc flex-col gap-1 pl-6">
                {thietBiDaChon.map((t) => (
                  <li key={t.maThietBi}>
                    <span className="type-code">{t.maThietBi}</span> ·{" "}
                    {t.tenThietBi}
                  </li>
                ))}
              </ul>
            </div>
          }
          heQua="Lập biên bản Chưa nộp với khoản Mất theo 100% giá trị hiện hành của từng thiết bị (số tiền do hệ thống tính). Thiết bị chuyển Đã báo mất; sinh viên chuyển Tạm khóa và được thông báo."
          nhanXacNhan="Lập biên bản mất"
          bienThe="destructive"
          dangXuLy={thaoTac.dangGui}
          onXacNhan={() =>
            thaoTac.gui({
              maPhieuMuon: luaChon.phieu.maPhieu,
              dsKhoan: thietBiDaChon.map((t) => ({
                maThietBi: t.maThietBi,
                loaiViPham: "MAT",
              })),
            })
          }
          onDong={() => setMoHop(false)}
        />
      ) : null}
    </main>
  );
}

function ThePhieu({
  phieu,
  dsMaDaChon,
  khoa,
  onDoiChon,
}: {
  phieu: PhieuQuaHan30Ngay;
  dsMaDaChon: ReadonlySet<string> | undefined;
  khoa: boolean;
  onDoiChon: (ma: string, chon: boolean) => void;
}) {
  const idNhom = `thiet-bi-${phieu.maPhieu}`;
  return (
    <Card bienThe="TINH">
      <KeyValueList
        dsDong={[
          {
            ten: "Mã phiếu",
            giaTri: <span className="type-code">{phieu.maPhieu}</span>,
          },
          {
            ten: "Sinh viên",
            giaTri: `${phieu.sinhVien.maSV} · ${phieu.sinhVien.hoTen}`,
          },
          { ten: "Hẹn trả", giaTri: formatNgayGio(phieu.ngayGioHenTra) },
          { ten: "Số ngày trễ", giaTri: `${phieu.soNgayTre} ngày` },
        ]}
      />
      <fieldset className="flex flex-col gap-1">
        <legend id={idNhom} className="type-label text-text-secondary">
          Thiết bị chưa trả của phiếu {phieu.maPhieu}
        </legend>
        {phieu.dsThietBiChuaTra.map((t) => (
          <Checkbox
            key={t.maThietBi}
            id={`${idNhom}-${t.maThietBi}`}
            nhan={
              <>
                <span className="type-code">{t.maThietBi}</span> ·{" "}
                {t.tenThietBi}
              </>
            }
            checked={dsMaDaChon?.has(t.maThietBi) ?? false}
            disabled={khoa}
            onChange={(chon) => onDoiChon(t.maThietBi, chon)}
          />
        ))}
      </fieldset>
    </Card>
  );
}

function KetQuaLapBienBan({ bienBan }: { bienBan: BienBanViPham }) {
  return (
    <Card bienThe="TONG" tong="success" tieuDe="Đã lập biên bản mất">
      <KeyValueList
        dsDong={[
          {
            ten: "Mã biên bản",
            giaTri: <span className="type-code">{bienBan.maBienBan}</span>,
          },
          { ten: "Tổng tiền", giaTri: formatTien(bienBan.tongTien) },
          {
            ten: "Trạng thái",
            giaTri: <StatusBadge ho="BIEN_BAN" ma={bienBan.trangThai} />,
          },
        ]}
      />
      <TextLink
        href={`${TUYEN_THU_PHAT}?${new URLSearchParams({ maSV: bienBan.maSV }).toString()}`}
      >
        Thu phạt và mở khóa
      </TextLink>
    </Card>
  );
}
