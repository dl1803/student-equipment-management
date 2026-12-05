"use client";

// SCR-NV-10 Lập biên bản vi phạm (UI-Screens 6.10; UF-NV-04 bước 1–3; E1, E3). Sở hữu: Thịnh. D20-T.
// - GET /quay/phieu-muon/{ma}/de-xuat-bien-ban: khoản, số ngày trễ, số tiền, tổng tiền, khung phạt đề
//   xuất — đều do máy chủ tính (BR-62). Không có ô sửa số tiền.
// - Khoản Hư hỏng: chọn khung trong các khung đang dùng, chọn sẵn khung đề xuất. Đổi khung khác đề xuất
//   thì số tiền khoản đó và tổng tiền mang nhãn Tạm tính; KHÔNG tính lại ở client. Số chính thức hiển thị
//   sau khi lập (ĐX-UI-10).
// - Không có khoản: báo, không có nút Lập biên bản.
// - Hộp xác nhận: số tiền từng khoản và tổng, nhấn mạnh số tiền không đổi sau khi lập, hệ quả Tạm khóa.
// - Gửi qua useThaoTacGhi (bấm đúp một yêu cầu; mất phản hồi thì tải lại đề xuất trước khi lập lại).
// - Lỗi: 422 THIEU_MO_TA_HOAC_KHUNG_PHAT đánh dấu khoản Hư hỏng thiếu khung; 409 tải lại đề xuất. Lỗi
//   không làm mất khung NV đã chọn (trừ khi tải lại đề xuất vì dữ liệu đã đổi).
// - Thành công: biên bản vừa lập và nút Thu phạt và mở khóa → SCR-NV-11 với mã số SV của biên bản.
// - Tham số ?maPhieu bắt buộc; thiếu thì về SCR-NV-08 (FA bảng tuyến).
import { useRouter, useSearchParams } from "next/navigation";
import { Suspense, useEffect, useState } from "react";
import { laApiError, laChuaBietKetQua } from "@/shared/api/apiError";
import type {
  BienBanViPham,
  ChiTietBienBan,
  DeXuatBienBan,
  KhoanDeXuat,
} from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { DataTable } from "@/shared/components/DataTable";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { Select } from "@/shared/components/Select";
import { StateView } from "@/shared/components/StateView";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { formatTien } from "@/shared/format/formatSo";
import { formatNgayGio, GIA_TRI_THIEU } from "@/shared/format/formatThoiGian";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import {
  THONG_DIEP_LOI_CHUNG,
  thongBaoTheoLoi,
  type ThongBao,
} from "@/shared/labels/thongDiepLoi";
import { BAN_DO_TUYEN } from "@/shared/tuyen/banDoTuyen";
import {
  useDeXuatBienBanQuery,
  useKhungPhatQuery,
  useLapBienBanMutation,
} from "./hooks";

const TUYEN_NHAN_TRA = BAN_DO_TUYEN["SCR-NV-08"].tuyen;
const TUYEN_THU_PHAT = BAN_DO_TUYEN["SCR-NV-11"].tuyen;

const khoaKhoan = (k: { maThietBi: string; loaiViPham: string }) =>
  `${k.maThietBi}|${k.loaiViPham}`;

export function LapBienBanScreen() {
  return (
    <Suspense fallback={null}>
      <ManHinhLapBienBan />
    </Suspense>
  );
}

function ManHinhLapBienBan() {
  const router = useRouter();
  const maPhieu = useSearchParams().get("maPhieu")?.trim() || null;
  useEffect(() => {
    if (maPhieu === null) router.replace(TUYEN_NHAN_TRA);
  }, [maPhieu, router]);
  const deXuat = useDeXuatBienBanQuery(maPhieu);
  // Giữ ở đây (không trong NoiDungDeXuat): lập xong hoặc 409 thì đề xuất tải lại và phần dưới dựng lại;
  // kết quả vừa lập và lời báo không được mất theo.
  const [daLap, setDaLap] = useState<BienBanViPham | null>(null);
  const [loi, setLoi] = useState<LoiLap | null>(null);
  if (maPhieu === null) return null;

  let noiDung;
  if (daLap !== null) {
    noiDung = (
      <KetQuaBienBan
        bienBan={daLap}
        onThuPhat={() =>
          router.push(
            `${TUYEN_THU_PHAT}?${new URLSearchParams({ maSV: daLap.maSV }).toString()}`,
          )
        }
      />
    );
  } else if (deXuat.isPending) {
    noiDung = <StateView loai="DANG_TAI" />;
  } else if (deXuat.data === undefined) {
    const loi = deXuat.error;
    const thuLai = () => void deXuat.refetch();
    noiDung =
      laApiError(loi) && loi.maLoi === "KHONG_TIM_THAY" ? (
        <Banner tong="warning">Không tìm thấy phiếu mượn</Banner>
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
    noiDung = (
      <NoiDungDeXuat
        // Đề xuất mới (tải lại) thì dựng lại lựa chọn khung theo đề xuất mới.
        key={deXuat.dataUpdatedAt}
        deXuat={deXuat.data}
        // Trả true khi tải lại đề xuất thành công; thất bại thì giữ dữ liệu cũ và báo lỗi.
        onTaiLai={() => deXuat.refetch().then((kq) => !kq.isError)}
        dangTaiLai={deXuat.isFetching}
        loi={loi}
        setLoi={setLoi}
        onDaLap={setDaLap}
      />
    );
  }

  return (
    <main className="flex flex-col gap-section">
      <h1 className="type-title-screen text-text-primary">
        Lập biên bản · phiếu <span className="type-code">{maPhieu}</span>
      </h1>
      {noiDung}
    </main>
  );
}

type LoiLap = ThongBao & { danhDauKhung?: boolean };

const LOI_TAI_LAI_DE_XUAT: LoiLap = {
  tong: "danger",
  noiDung:
    "Chưa tải lại được đề xuất. Kiểm tra kết nối rồi bấm Tải lại đề xuất trước khi lập lại.",
};

function loiLapBienBan(loi: Parameters<typeof thongBaoTheoLoi>[0]): LoiLap {
  switch (loi.maLoi) {
    case "THIEU_MO_TA_HOAC_KHUNG_PHAT":
      return {
        tong: "danger",
        noiDung: "Khoản Hư hỏng còn thiếu khung phạt. Chọn khung rồi lập lại.",
        danhDauKhung: true,
      };
    case "TRANG_THAI_KHONG_HOP_LE":
    case "XUNG_DOT_CAP_NHAT":
      return {
        tong: "warning",
        noiDung:
          "Phiếu hoặc đề xuất vừa thay đổi. Đề xuất đã được tải lại, kiểm tra rồi lập lại.",
      };
    default:
      return thongBaoTheoLoi(loi);
  }
}

function NoiDungDeXuat({
  deXuat,
  onTaiLai,
  dangTaiLai,
  loi,
  setLoi,
  onDaLap,
}: {
  deXuat: DeXuatBienBan;
  onTaiLai: () => Promise<boolean>;
  dangTaiLai: boolean;
  loi: LoiLap | null;
  setLoi: (loi: LoiLap | null) => void;
  onDaLap: (bienBan: BienBanViPham) => void;
}) {
  const khungPhat = useKhungPhatQuery({
    enabled: deXuat.dsKhoan.some((k) => k.loaiViPham === "HU_HONG"),
  });
  const [chonKhung, setChonKhung] = useState<Record<string, string | null>>(
    () =>
      Object.fromEntries(
        deXuat.dsKhoan
          .filter((k) => k.loaiViPham === "HU_HONG")
          .map((k) => [khoaKhoan(k), k.maKhungPhat ?? null]),
      ),
  );
  const [moHop, setMoHop] = useState(false);
  const mutation = useLapBienBanMutation({
    onThanhCong: (bb) => {
      setMoHop(false);
      setLoi(null);
      onDaLap(bb);
    },
    onLoi: (e) => {
      setMoHop(false);
      if (laChuaBietKetQua(e)) return;
      if (
        e.maLoi === "TRANG_THAI_KHONG_HOP_LE" ||
        e.maLoi === "XUNG_DOT_CAP_NHAT"
      ) {
        // Chỉ báo "đã tải lại" khi tải lại thật sự thành công.
        void onTaiLai().then((ok) =>
          setLoi(ok ? loiLapBienBan(e) : LOI_TAI_LAI_DE_XUAT),
        );
        return;
      }
      setLoi(loiLapBienBan(e));
    },
  });
  const thaoTac = useThaoTacGhi(mutation);

  if (deXuat.dsKhoan.length === 0) {
    return (
      <Banner tong="info">
        Phiếu này không có khoản vi phạm; không cần lập biên bản.
      </Banner>
    );
  }

  const dsKhungDangDung = (khungPhat.data?.danhSach ?? []).filter(
    (k) => k.dangSuDung,
  );
  // Khung đề xuất đã ngưng dùng vẫn hiện (đánh dấu) để ô chọn khớp giá trị đề xuất; NV đổi sang khung
  // đang dùng nếu cần.
  const luaChonKhung = (k: KhoanDeXuat) => {
    const ds = dsKhungDangDung.map((kp) => ({
      giaTri: kp.maKhung,
      nhan: `${kp.tenKhung} (${String(kp.tyLePhanTram).replace(".", ",")}%)`,
    }));
    const deXuatNgung = (khungPhat.data?.danhSach ?? []).find(
      (kp) => kp.maKhung === k.maKhungPhat && !kp.dangSuDung,
    );
    return deXuatNgung === undefined
      ? ds
      : [
          {
            giaTri: deXuatNgung.maKhung,
            nhan: `${deXuatNgung.tenKhung} (${String(deXuatNgung.tyLePhanTram).replace(".", ",")}%, ngưng dùng)`,
          },
          ...ds,
        ];
  };
  const doiKhung = (k: KhoanDeXuat) =>
    k.loaiViPham === "HU_HONG" &&
    (chonKhung[khoaKhoan(k)] ?? null) !== (k.maKhungPhat ?? null);
  const coTamTinh = deXuat.dsKhoan.some(doiKhung);
  const thieuKhung = deXuat.dsKhoan.filter(
    (k) =>
      k.loaiViPham === "HU_HONG" && (chonKhung[khoaKhoan(k)] ?? null) === null,
  );
  const danhDau = loi?.danhDauKhung === true;

  const lap = () =>
    thaoTac.gui({
      maPhieuMuon: deXuat.maPhieu,
      dsKhoan: deXuat.dsKhoan.map((k) => ({
        maThietBi: k.maThietBi,
        loaiViPham: k.loaiViPham,
        ...(k.loaiViPham === "HU_HONG"
          ? { maKhungPhat: chonKhung[khoaKhoan(k)] ?? null }
          : {}),
      })),
    });

  const nhanTien = (soTien: number, tamTinh: boolean) => (
    <span className="inline-flex items-center gap-2">
      {formatTien(soTien)}
      {tamTinh ? <StatusBadge nhanPhatSinh="TAM_TINH" /> : null}
    </span>
  );

  return (
    <>
      {thaoTac.chuaBietKetQua ? (
        <Banner
          tong="warning"
          hanhDong={{
            nhan: "Tải lại đề xuất",
            onClick: () => {
              // Mở khóa chỉ sau khi đã tải lại đề xuất thành công (kiểm tra trước khi lập lại).
              void onTaiLai().then((ok) => {
                if (ok) thaoTac.xacNhanDaKiemTra();
                else setLoi(LOI_TAI_LAI_DE_XUAT);
              });
            },
          }}
        >
          {THONG_DIEP_LOI_CHUNG.CHUA_BIET_KET_QUA}: biên bản có thể đã được lập.
          Tải lại đề xuất (phiếu đã lập biên bản sẽ không còn khoản) hoặc kiểm
          tra ở Biên bản và thu phạt trước khi lập lại.
        </Banner>
      ) : null}
      {loi !== null ? (
        <Banner
          tong={loi.tong}
          {...(loi.traceId !== undefined ? { traceId: loi.traceId } : {})}
        >
          {loi.noiDung}
        </Banner>
      ) : null}

      <DataTable<KhoanDeXuat>
        tieuDe="Khoản vi phạm đề xuất"
        dsCot={[
          {
            khoa: "thietBi",
            tieuDe: "Thiết bị",
            hienThi: (k) => (
              <>
                <span className="type-code">{k.maThietBi}</span> ·{" "}
                {k.tenThietBi}
              </>
            ),
          },
          {
            khoa: "loai",
            tieuDe: "Loại vi phạm",
            hienThi: (k) => <StatusBadge ho="LOAI_VI_PHAM" ma={k.loaiViPham} />,
          },
          {
            khoa: "soNgayTre",
            tieuDe: "Số ngày trễ",
            canLe: "right",
            hienThi: (k) =>
              k.loaiViPham === "TRA_TRE" && k.soNgayTre != null
                ? k.soNgayTre
                : GIA_TRI_THIEU,
          },
          {
            khoa: "khungPhat",
            tieuDe: "Khung phạt",
            hienThi: (k) =>
              k.loaiViPham !== "HU_HONG" ? (
                GIA_TRI_THIEU
              ) : (
                <div className="flex flex-col gap-1">
                  <label htmlFor={`khung-${khoaKhoan(k)}`} className="sr-only">
                    Khung phạt của {k.maThietBi}
                  </label>
                  <Select
                    id={`khung-${khoaKhoan(k)}`}
                    aria-invalid={
                      danhDau && (chonKhung[khoaKhoan(k)] ?? null) === null
                    }
                    dsLuaChon={luaChonKhung(k)}
                    giaTri={chonKhung[khoaKhoan(k)] ?? null}
                    onChange={(v) => {
                      setChonKhung((cu) => ({ ...cu, [khoaKhoan(k)]: v }));
                    }}
                    goiY="Chọn khung phạt"
                    dangTaiLuaChon={khungPhat.isPending}
                    {...(khungPhat.isError
                      ? {
                          loiTaiLuaChon: {
                            onThuLai: () => void khungPhat.refetch(),
                          },
                        }
                      : {})}
                  />
                  {danhDau && (chonKhung[khoaKhoan(k)] ?? null) === null ? (
                    <span
                      role="alert"
                      className="type-caption text-tone-danger-text"
                    >
                      Chọn khung phạt
                    </span>
                  ) : null}
                </div>
              ),
          },
          {
            khoa: "soTien",
            tieuDe: "Số tiền",
            canLe: "right",
            khongXuongDong: true,
            hienThi: (k) => nhanTien(k.soTien, doiKhung(k)),
          },
        ]}
        dsDong={deXuat.dsKhoan}
        khoaDong={khoaKhoan}
      />

      <KeyValueList
        dsDong={[
          { ten: "Tổng tiền", giaTri: nhanTien(deXuat.tongTien, coTamTinh) },
        ]}
      />
      {coTamTinh ? (
        <p className="type-caption text-text-secondary">
          Đã đổi khung phạt so với đề xuất: số tiền hiển thị là tạm tính; số
          tiền chính thức do hệ thống tính khi lập biên bản.
        </p>
      ) : null}
      {thieuKhung.length > 0 ? (
        <p className="type-caption text-text-secondary">
          Còn khoản Hư hỏng chưa có khung phạt:{" "}
          {thieuKhung.map((k) => k.maThietBi).join(", ")}
        </p>
      ) : null}

      <div className="flex justify-end">
        <Button
          bienThe="primary"
          disabled={thieuKhung.length > 0 || thaoTac.biKhoa || dangTaiLai}
          onClick={() => {
            setLoi(null);
            setMoHop(true);
          }}
        >
          Lập biên bản
        </Button>
      </div>

      {moHop ? (
        <ConfirmDialog
          open
          tieuDe="Lập biên bản vi phạm"
          tomTat={
            <ul className="flex flex-col gap-1">
              {deXuat.dsKhoan.map((k) => (
                <li key={khoaKhoan(k)}>
                  <span className="type-code">{k.maThietBi}</span> ·{" "}
                  {k.tenThietBi}: {formatTien(k.soTien)}
                  {doiKhung(k) ? " (tạm tính)" : ""}
                </li>
              ))}
              <li className="type-body-strong">
                Tổng tiền: {formatTien(deXuat.tongTien)}
                {coTamTinh ? " (tạm tính)" : ""}
              </li>
            </ul>
          }
          nhanManh={
            <Banner tong="warning">
              Số tiền không đổi sau khi lập; chỉ quản trị viên điều chỉnh hoặc
              hủy được biên bản.
            </Banner>
          }
          heQua="Biên bản ở trạng thái Chưa nộp; quyền mượn của sinh viên chuyển Tạm khóa và sinh viên được thông báo."
          nhanXacNhan="Lập biên bản"
          bienThe="primary"
          dangXuLy={thaoTac.dangGui}
          onXacNhan={lap}
          onDong={() => setMoHop(false)}
        />
      ) : null}
    </>
  );
}

function KetQuaBienBan({
  bienBan,
  onThuPhat,
}: {
  bienBan: BienBanViPham;
  onThuPhat: () => void;
}) {
  return (
    <>
      <Banner tong="success" tieuDe={`Đã lập biên bản ${bienBan.maBienBan}`} />
      <KeyValueList
        dsDong={[
          { ten: "Mã biên bản", giaTri: bienBan.maBienBan, laMa: true },
          { ten: "Sinh viên", giaTri: bienBan.maSV, laMa: true },
          { ten: "Ngày lập", giaTri: formatNgayGio(bienBan.ngayLap) },
          { ten: "Tổng tiền", giaTri: formatTien(bienBan.tongTien) },
          {
            ten: "Trạng thái",
            giaTri: <StatusBadge ho="BIEN_BAN" ma={bienBan.trangThai} />,
          },
        ]}
      />
      <DataTable<ChiTietBienBan>
        tieuDe="Các khoản của biên bản"
        dsCot={[
          {
            khoa: "maThietBi",
            tieuDe: "Thiết bị",
            hienThi: (c) => <span className="type-code">{c.maThietBi}</span>,
          },
          {
            khoa: "loai",
            tieuDe: "Loại vi phạm",
            hienThi: (c) => <StatusBadge ho="LOAI_VI_PHAM" ma={c.loaiViPham} />,
          },
          {
            khoa: "soNgayTre",
            tieuDe: "Số ngày trễ",
            canLe: "right",
            hienThi: (c) => c.soNgayTre ?? GIA_TRI_THIEU,
          },
          {
            khoa: "soTien",
            tieuDe: "Số tiền",
            canLe: "right",
            khongXuongDong: true,
            hienThi: (c) => formatTien(c.soTien),
          },
        ]}
        dsDong={bienBan.dsChiTiet}
        khoaDong={(c) => `${c.maThietBi}|${c.loaiViPham}`}
      />
      <div className="flex justify-end">
        <Button bienThe="primary" onClick={onThuPhat}>
          Thu phạt và mở khóa
        </Button>
      </div>
    </>
  );
}
