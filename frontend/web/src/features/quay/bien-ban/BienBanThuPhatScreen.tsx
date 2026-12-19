"use client";

// SCR-NV-11 Biên bản và thu phạt (UI-Screens 6.11; UF-NV-04 bước 4–7; A1, A2, E2, E4). Sở hữu: Thịnh.
// D21-T.
// - Bộ lọc: mã số SV (quét thẻ hoặc nhập; ?maSV từ SCR-NV-04/10/12 điền sẵn), trạng thái (mặc định Chưa
//   nộp; Đã nộp, Đã hủy, Tất cả — gửi một giá trị hoặc bỏ), phòng (các phòng được cấp quyền).
// - Hồ sơ SV khi lọc theo mã số: quyền mượn, số thiết bị đang mượn; Cấm mượn dài hạn nêu rõ nộp phạt
//   không tự mở khóa (E2). Xác nhận đã nhận đủ thiết bị → hiển thị daMoKhoa hoặc dsLyDoConKhoa[].thongDiep.
// - Danh sách biên bản, dòng mở rộng xem các khoản. Ghi nhận đã nộp ở biên bản Chưa nộp; Đã hủy chỉ xem.
// - Mở khóa chỉ do máy chủ xét; không có thao tác mở khóa thủ công. Sau mỗi thao tác tải lại hồ sơ và
//   danh sách. 409 khi ghi nhận: tải lại danh sách (E4). Mất phản hồi: khóa tới khi tải lại thành công.
import { useSearchParams } from "next/navigation";
import { Suspense, useState } from "react";
import {
  laApiError,
  laChuaBietKetQua,
  type ApiError,
} from "@/shared/api/apiError";
import { KICH_THUOC_TRANG_MAC_DINH } from "@/shared/api/phanTrang";
import type {
  BienBanViPham,
  TrangThaiBienBan,
  XacNhanNhanDuResponse,
} from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { Card } from "@/shared/components/Card";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { DataTable } from "@/shared/components/DataTable";
import { FormField } from "@/shared/components/FormField";
import { IconRefresh } from "@/shared/components/icons/IconRefresh";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { Pagination } from "@/shared/components/Pagination";
import { ScanInput } from "@/shared/components/ScanInput";
import { Select } from "@/shared/components/Select";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { TextLink } from "@/shared/components/TextLink";
import { trangThaiThanBang } from "@/shared/components/trangThaiThanBang";
import { formatTien } from "@/shared/format/formatSo";
import { formatNgayGio, GIA_TRI_THIEU } from "@/shared/format/formatThoiGian";
import { useAuth } from "@/shared/hooks/useAuth";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import {
  THONG_DIEP_LOI_CHUNG,
  thongBaoTheoLoi,
  type ThongBao,
} from "@/shared/labels/thongDiepLoi";
import { BAN_DO_TUYEN } from "@/shared/tuyen/banDoTuyen";
import {
  useDsBienBanQuery,
  useGhiNhanDaNopMutation,
  useHoSoSVQuery,
  useXacNhanNhanDuMutation,
} from "./hooks";

const TUYEN_NHAN_TRA = BAN_DO_TUYEN["SCR-NV-08"].tuyen;
const DS_TRANG_THAI: ReadonlyArray<{ giaTri: TrangThaiBienBan; nhan: string }> =
  [
    { giaTri: "CHUA_NOP", nhan: "Chưa nộp" },
    { giaTri: "DA_NOP", nhan: "Đã nộp" },
    { giaTri: "DA_HUY", nhan: "Đã hủy" },
  ];

export function BienBanThuPhatScreen() {
  return (
    <Suspense fallback={null}>
      <ManHinhThuPhat />
    </Suspense>
  );
}

function ManHinhThuPhat() {
  const maSVBanDau = useSearchParams().get("maSV")?.trim() || null;
  const { trangThai: phien } = useAuth();
  const dsPhong = phien.loai === "DA_DANG_NHAP" ? phien.nguoiDung.dsPhong : [];
  const [maSV, setMaSV] = useState<string | null>(maSVBanDau);
  const [trangThai, setTrangThai] = useState<TrangThaiBienBan | null>(
    "CHUA_NOP",
  );
  const [maPhong, setMaPhong] = useState<string | null>(null);
  const [trang, setTrang] = useState(1);
  const [thongBao, setThongBao] = useState<
    (ThongBao & { taiLai?: boolean }) | null
  >(null);
  // Đếm lần ghi nhận nộp thành công: kết quả "xác nhận nhận đủ" trước đó hết hiệu lực (D-D33T-01).
  const [soLanNop, setSoLanNop] = useState(0);

  const ds = useDsBienBanQuery({
    trang,
    kichThuoc: KICH_THUOC_TRANG_MAC_DINH,
    ...(maSV !== null ? { maSV } : {}),
    ...(trangThai !== null ? { trangThai } : {}),
    ...(maPhong !== null ? { maPhong } : {}),
  });

  const doiLoc = (f: () => void) => {
    f();
    setTrang(1);
    setThongBao(null);
  };

  return (
    <main className="flex flex-col gap-section">
      <div className="flex items-center justify-between gap-4">
        <h1 className="type-title-screen text-text-primary">
          Biên bản và thu phạt
        </h1>
        {/* Nút Làm mới của web (UI-Screens 3.1; D28-T). */}
        <Button
          bieuTuong={<IconRefresh kichThuoc="md" />}
          onClick={() => void ds.refetch()}
          disabled={ds.isFetching}
        >
          Làm mới
        </Button>
      </div>
      {/* Căn đỉnh: ScanInput (CMP-11) cao control-lg và có chú thích dưới ô, nên căn đáy làm lệch nhãn. */}
      <div className="grid grid-cols-3 items-start gap-4">
        <ScanInput
          id="maSVThuPhat"
          nhan="Mã số sinh viên"
          trangThai="CHO_NHAP"
          giuMaSauXuLy
          onXacNhan={(ma) => doiLoc(() => setMaSV(ma))}
        />
        <FormField id="locTrangThaiBienBan" nhan="Trạng thái">
          {(tt) => (
            <Select
              {...tt}
              dsLuaChon={DS_TRANG_THAI}
              giaTri={trangThai}
              onChange={(v) => doiLoc(() => setTrangThai(v))}
              coMucTatCa
            />
          )}
        </FormField>
        <FormField id="locPhongBienBan" nhan="Phòng">
          {(tt) => (
            <Select
              {...tt}
              dsLuaChon={dsPhong.map((p) => ({
                giaTri: p.maPhong,
                nhan: p.tenPhong,
              }))}
              giaTri={maPhong}
              onChange={(v) => doiLoc(() => setMaPhong(v))}
              coMucTatCa
              nhanTatCa="Tất cả phòng được cấp quyền"
            />
          )}
        </FormField>
      </div>
      {maSV !== null ? (
        <div className="flex items-center gap-4">
          <p className="type-body text-text-secondary">
            Đang lọc theo sinh viên{" "}
            <span className="type-code text-text-primary">{maSV}</span>
          </p>
          <Button
            bienThe="tertiary"
            kichThuoc="sm"
            onClick={() => doiLoc(() => setMaSV(null))}
          >
            Bỏ lọc sinh viên
          </Button>
        </div>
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

      {maSV !== null ? (
        <HoSoSV key={maSV} maSV={maSV} soLanNop={soLanNop} />
      ) : null}

      <DanhSachBienBan
        truyVan={ds}
        trang={trang}
        setTrang={setTrang}
        setThongBao={setThongBao}
        onDaNop={() => setSoLanNop((n) => n + 1)}
      />
    </main>
  );
}

function HoSoSV({ maSV, soLanNop }: { maSV: string; soLanNop: number }) {
  const hoSo = useHoSoSVQuery(maSV);
  const [moHop, setMoHop] = useState(false);
  // Gắn kết quả với số lần nộp lúc nhận; có lần nộp mới thì không hiện kết quả cũ nữa.
  const [ketQuaGhi, setKetQuaGhi] = useState<{
    kq: XacNhanNhanDuResponse;
    soLanNop: number;
  } | null>(null);
  const ketQua =
    ketQuaGhi !== null && ketQuaGhi.soLanNop === soLanNop ? ketQuaGhi.kq : null;
  const setKetQua = (kq: XacNhanNhanDuResponse | null) =>
    setKetQuaGhi(kq === null ? null : { kq, soLanNop });
  const [loi, setLoi] = useState<ThongBao | null>(null);
  const mutation = useXacNhanNhanDuMutation({
    onThanhCong: (kq) => {
      setMoHop(false);
      setKetQua(kq);
    },
    onLoi: (e) => {
      setMoHop(false);
      if (!laChuaBietKetQua(e)) setLoi(thongBaoTheoLoi(e));
    },
  });
  const thaoTac = useThaoTacGhi(mutation);

  if (hoSo.isPending)
    return (
      <p className="type-body text-text-secondary">Đang tải hồ sơ sinh viên</p>
    );
  if (hoSo.data === undefined) {
    return (
      <Banner tong="warning">
        {laApiError(hoSo.error) && hoSo.error.maLoi === "KHONG_TIM_THAY"
          ? "Không tìm thấy sinh viên"
          : THONG_DIEP_LOI_CHUNG.MANG}
      </Banner>
    );
  }
  const sv = hoSo.data;
  const camDaiHan = sv.trangThaiQuyenMuon === "CAM_MUON_DAI_HAN";

  return (
    <Card bienThe="TINH" tieuDe="Hồ sơ sinh viên">
      <KeyValueList
        dsDong={[
          { ten: "Sinh viên", giaTri: `${sv.maSV} · ${sv.hoTen}` },
          { ten: "Lớp", giaTri: sv.lop },
          { ten: "Nhóm", giaTri: sv.tenNhom },
          {
            ten: "Quyền mượn",
            giaTri: <StatusBadge ho="QUYEN_MUON" ma={sv.trangThaiQuyenMuon} />,
          },
          {
            ten: "Đang mượn",
            giaTri: `${sv.soThietBiDangMuon} / ${sv.soThietBiToiDa} thiết bị`,
          },
        ]}
      />
      {camDaiHan ? (
        <Banner tong="warning">
          Sinh viên đang Cấm mượn dài hạn: nộp phạt không tự mở khóa; chờ quản
          trị viên gỡ cấm.
        </Banner>
      ) : null}
      {thaoTac.chuaBietKetQua ? (
        <Banner
          tong="warning"
          hanhDong={{
            nhan: "Tải lại hồ sơ",
            onClick: () =>
              void hoSo.refetch().then((r) => {
                if (!r.isError) thaoTac.xacNhanDaKiemTra();
              }),
          }}
        >
          {THONG_DIEP_LOI_CHUNG.CHUA_BIET_KET_QUA}: tải lại hồ sơ để xem quyền
          mượn hiện tại trước khi xác nhận lại.
        </Banner>
      ) : null}
      {loi !== null ? <Banner tong={loi.tong}>{loi.noiDung}</Banner> : null}
      {ketQua !== null ? (
        <Banner
          tong={
            ketQua.daMoKhoa
              ? "success"
              : ketQua.trangThaiQuyenMuon === "BINH_THUONG"
                ? "info"
                : "warning"
          }
          tieuDe={
            ketQua.daMoKhoa
              ? "Đã mở khóa quyền mượn"
              : // D-D33T-02: không mở khóa vì vốn không bị khóa; chỉ đọc trạng thái máy chủ trả về.
                ketQua.trangThaiQuyenMuon === "BINH_THUONG"
                ? "Quyền mượn đang bình thường"
                : "Quyền mượn vẫn bị khóa"
          }
          dsLyDo={(ketQua.dsLyDoConKhoa ?? []).map((l) => l.thongDiep)}
        >
          <span className="inline-flex items-center gap-2">
            Trạng thái quyền mượn:{" "}
            <StatusBadge ho="QUYEN_MUON" ma={ketQua.trangThaiQuyenMuon} />
          </span>
        </Banner>
      ) : null}
      <div className="flex items-center justify-between gap-4">
        <TextLink
          href={`${TUYEN_NHAN_TRA}?${new URLSearchParams({ maSV }).toString()}`}
        >
          Tìm phiếu của sinh viên
        </TextLink>
        <Button
          onClick={() => {
            setLoi(null);
            setKetQua(null);
            setMoHop(true);
          }}
          disabled={thaoTac.biKhoa}
        >
          Xác nhận đã nhận đủ thiết bị
        </Button>
      </div>
      {moHop ? (
        <ConfirmDialog
          open
          tieuDe="Xác nhận đã nhận đủ thiết bị"
          tomTat={
            <p>
              Sinh viên <span className="type-code">{sv.maSV}</span> ·{" "}
              {sv.hoTen}
            </p>
          }
          heQua="Xác nhận sinh viên đã trả đủ thiết bị của các phiếu quá hạn. Hệ thống xét mở khóa; phiếu chưa đến hạn không giữ khóa."
          nhanXacNhan="Xác nhận đã nhận đủ"
          bienThe="primary"
          dangXuLy={thaoTac.dangGui}
          onXacNhan={() => thaoTac.gui(sv.maSV)}
          onDong={() => setMoHop(false)}
        />
      ) : null}
    </Card>
  );
}

function DanhSachBienBan({
  truyVan,
  trang,
  setTrang,
  setThongBao,
  onDaNop,
}: {
  truyVan: ReturnType<typeof useDsBienBanQuery>;
  trang: number;
  setTrang: (t: number) => void;
  setThongBao: (tb: ThongBao | null) => void;
  onDaNop: () => void;
}) {
  const [chon, setChon] = useState<BienBanViPham | null>(null);
  const mutation = useGhiNhanDaNopMutation({
    onThanhCong: (bb) => {
      setChon(null);
      onDaNop();
      setThongBao({
        tong: "success",
        noiDung: `Đã ghi nhận nộp tiền biên bản ${bb.maBienBan}. Hệ thống đã xét mở khóa; hồ sơ được tải lại.`,
      });
    },
    onLoi: (e: ApiError) => {
      setChon(null);
      if (laChuaBietKetQua(e)) return;
      if (
        e.maLoi === "TRANG_THAI_KHONG_HOP_LE" ||
        e.maLoi === "XUNG_DOT_CAP_NHAT"
      ) {
        void truyVan.refetch().then((r) =>
          setThongBao(
            r.isError
              ? { tong: "danger", noiDung: THONG_DIEP_LOI_CHUNG.MANG }
              : {
                  tong: "warning",
                  noiDung:
                    "Biên bản đã được nộp hoặc đã bị hủy. Danh sách đã tải lại theo trạng thái mới.",
                },
          ),
        );
        return;
      }
      setThongBao(thongBaoTheoLoi(e));
    },
  });
  const thaoTac = useThaoTacGhi(mutation);

  return (
    <section
      aria-labelledby="tieu-de-ds-bien-ban"
      className="flex flex-col gap-3"
    >
      <h2
        id="tieu-de-ds-bien-ban"
        className="type-title-section text-text-primary"
      >
        Biên bản
      </h2>
      {thaoTac.chuaBietKetQua ? (
        <Banner
          tong="warning"
          hanhDong={{
            nhan: "Tải lại danh sách",
            onClick: () =>
              void truyVan.refetch().then((r) => {
                if (!r.isError) thaoTac.xacNhanDaKiemTra();
              }),
          }}
        >
          {THONG_DIEP_LOI_CHUNG.CHUA_BIET_KET_QUA}: tải lại danh sách để xem
          biên bản đã được ghi nhận chưa.
        </Banner>
      ) : null}
      <DataTable<BienBanViPham>
        tieuDe="Biên bản vi phạm"
        dsCot={[
          {
            khoa: "maBienBan",
            tieuDe: "Mã biên bản",
            khongXuongDong: true,
            hienThi: (b) => <span className="type-code">{b.maBienBan}</span>,
          },
          {
            khoa: "maPhieuMuon",
            tieuDe: "Mã phiếu",
            khongXuongDong: true,
            hienThi: (b) => <span className="type-code">{b.maPhieuMuon}</span>,
          },
          { khoa: "maSV", tieuDe: "Mã số SV", hienThi: (b) => b.maSV },
          {
            khoa: "ngayLap",
            tieuDe: "Ngày lập",
            // Cho ngày và giờ xuống dòng để bảng vừa khung 1280px, không khuất cột Thao tác (D28-T).
            hienThi: (b) => formatNgayGio(b.ngayLap),
          },
          {
            khoa: "tongTien",
            tieuDe: "Tổng tiền",
            canLe: "right",
            khongXuongDong: true,
            hienThi: (b) => formatTien(b.tongTien),
          },
          {
            khoa: "trangThai",
            tieuDe: "Trạng thái",
            hienThi: (b) => <StatusBadge ho="BIEN_BAN" ma={b.trangThai} />,
          },
          {
            khoa: "thoiDiemNop",
            tieuDe: "Nộp lúc",
            // Cho ngày và giờ xuống dòng để bảng vừa khung 1280px, không khuất cột Thao tác (D28-T).
            hienThi: (b) =>
              b.trangThai === "DA_NOP"
                ? formatNgayGio(b.thoiDiemNop)
                : GIA_TRI_THIEU,
          },
        ]}
        dsDong={truyVan.data?.danhSach ?? []}
        khoaDong={(b) => b.maBienBan}
        trangThaiThan={trangThaiThanBang(truyVan, {
          thongDiep: "Không có biên bản phù hợp bộ lọc",
        })}
        dangTaiLai={truyVan.isFetching && !truyVan.isPending}
        moRong={{
          nhanTruyCap: (b) => `Các khoản của biên bản ${b.maBienBan}`,
          noiDung: (b) => (
            <ul className="flex flex-col gap-1">
              {b.dsChiTiet.map((c) => (
                <li
                  key={`${c.maThietBi}|${c.loaiViPham}`}
                  className="flex flex-wrap items-center gap-3"
                >
                  <span className="type-code">{c.maThietBi}</span>
                  <StatusBadge ho="LOAI_VI_PHAM" ma={c.loaiViPham} />
                  {c.soNgayTre != null ? (
                    <span>{c.soNgayTre} ngày trễ</span>
                  ) : null}
                  <span>{formatTien(c.soTien)}</span>
                </li>
              ))}
            </ul>
          ),
        }}
        hanhDongDong={(b) => [
          {
            nhan: "Ghi nhận đã nộp",
            onClick: () => setChon(b),
            an: b.trangThai !== "CHUA_NOP" || thaoTac.biKhoa,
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
      {chon !== null ? (
        <ConfirmDialog
          open
          tieuDe="Ghi nhận đã nộp tiền"
          tomTat={
            <p>
              Biên bản <span className="type-code">{chon.maBienBan}</span> ·{" "}
              {formatTien(chon.tongTien)}
            </p>
          }
          heQua="Xác nhận sinh viên đã nộp tiền trực tiếp tại quầy; hệ thống chỉ ghi nhận rồi xét mở khóa."
          nhanXacNhan="Ghi nhận đã nộp"
          bienThe="primary"
          dangXuLy={thaoTac.dangGui}
          onXacNhan={() => thaoTac.gui(chon.maBienBan)}
          onDong={() => setChon(null)}
        />
      ) : null}
    </section>
  );
}
