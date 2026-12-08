"use client";

// SCR-NV-13 Danh sách chờ của phòng (UI-Screens 6.13; UF-NV-06; ĐX-FA-20; FC 7.5; E2). Sở hữu: Thịnh.
// D23-T.
// - Lọc phòng (các phòng được cấp quyền; chưa được cấp phòng → báo, không gọi API) và loại thiết bị
//   (nguồn GET /quay/loai-thiet-bi theo phòng đang lọc). Đổi bộ lọc về trang 1.
// - Thứ tự, số thứ tự chờ, trạng thái, hạn giữ chỗ do máy chủ trả; web không đếm ngược và không tự đổi
//   trạng thái Hết hạn — NV thấy trạng thái mới khi tải lại (ĐX-UF-04).
// - Chuyển lượt chỉ ở dòng Đã thông báo; hộp xác nhận nêu SV, loại, Đã hủy, không tính vi phạm, SV kế
//   tiếp được thông báo hoặc số lượng trở lại khả dụng. Đăng ký Đang chờ không có hành động của NV.
// - 409 TRANG_THAI_KHONG_HOP_LE/XUNG_DOT_CAP_NHAT → tải lại và báo (E2). Mất phản hồi: khóa tới khi tải lại.
// - Giao cho SV đến lượt: bắt đầu ở SCR-NV-04 (quét thẻ) rồi chọn nguồn Danh sách chờ ở SCR-NV-05;
//   không giao trực tiếp từ danh sách.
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
import type { DangKyChoQuay } from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { DataTable } from "@/shared/components/DataTable";
import { FormField } from "@/shared/components/FormField";
import { Pagination } from "@/shared/components/Pagination";
import { Select } from "@/shared/components/Select";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { TextLink } from "@/shared/components/TextLink";
import { IconRefresh } from "@/shared/components/icons/IconRefresh";
import { trangThaiThanBang } from "@/shared/components/trangThaiThanBang";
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
  useChuyenLuotMutation,
  useDsDanhSachChoQuery,
  useDsLoaiThietBiQuery,
} from "./hooks";

const TUYEN_GIAO = BAN_DO_TUYEN["SCR-NV-04"].tuyen;
const LOI_TAI_LAI = new Set(["TRANG_THAI_KHONG_HOP_LE", "XUNG_DOT_CAP_NHAT"]);

export function DanhSachChoScreen() {
  const { trangThai: phien } = useAuth();
  const dsPhong = phien.loai === "DA_DANG_NHAP" ? phien.nguoiDung.dsPhong : [];
  const coPhong = dsPhong.length > 0;
  const [maPhong, setMaPhong] = useState<string | null>(null);
  const [maLoai, setMaLoai] = useState<string | null>(null);
  const [trang, setTrang] = useState(1);
  const [chon, setChon] = useState<DangKyChoQuay | null>(null);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);

  const ds = useDsDanhSachChoQuery(
    {
      trang,
      kichThuoc: KICH_THUOC_TRANG_MAC_DINH,
      ...(maPhong !== null ? { maPhong } : {}),
      ...(maLoai !== null ? { maLoai } : {}),
    },
    { enabled: coPhong },
  );
  const loai = useDsLoaiThietBiQuery(maPhong !== null ? { maPhong } : {}, {
    enabled: coPhong,
  });
  // Một loại có thể ở nhiều phòng: gộp theo maLoai giữ thứ tự máy chủ trả.
  const dsLoai = [
    ...new Map(
      (loai.data ?? []).map((l) => [
        l.maLoai,
        { giaTri: l.maLoai, nhan: l.tenLoai },
      ]),
    ).values(),
  ];

  // Đăng ký hết hạn hoặc được chuyển lượt làm trang vượt quá số trang → lùi về trang cuối.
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

  /** Làm mới và nút trong banner cùng một đường: tải lại thành công thì mở khóa sau mất phản hồi. */
  const taiLai = () =>
    void ds.refetch().then((r) => {
      if (r.isError) setThongBao(thongBaoLoiTaiLai(r.error));
      else if (thaoTac.chuaBietKetQua) thaoTac.xacNhanDaKiemTra();
    });

  const mutation = useChuyenLuotMutation({
    onThanhCong: (dk) => {
      setChon(null);
      setThongBao({
        tong: "success",
        noiDung: `Đã chuyển lượt: đăng ký của ${dk.sinhVien.maSV} · ${dk.sinhVien.hoTen} (${dk.tenLoai}) chuyển Đã hủy, không tính vi phạm. Danh sách đã tải lại.`,
      });
    },
    onLoi: (e: ApiError) => {
      setChon(null);
      if (laChuaBietKetQua(e)) return;
      if (e.maLoi !== undefined && LOI_TAI_LAI.has(e.maLoi)) {
        void ds.refetch().then((r) =>
          setThongBao(
            r.isError
              ? thongBaoLoiTaiLai(r.error)
              : {
                  tong: "warning",
                  noiDung:
                    "Đăng ký không còn ở trạng thái Đã thông báo (đã nhận, hết hạn hoặc đã chuyển lượt). Danh sách đã tải lại theo trạng thái mới.",
                },
          ),
        );
        return;
      }
      setThongBao(thongBaoTheoLoi(e));
    },
  });
  const thaoTac = useThaoTacGhi(mutation);

  const doiLoc = (f: () => void) => {
    f();
    setTrang(1);
    setThongBao(null);
  };

  const tieuDe = (
    <h1 className="type-title-screen text-text-primary">
      Danh sách chờ của phòng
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
        <FormField id="locPhongCho" nhan="Phòng">
          {(tt) => (
            <Select
              {...tt}
              dsLuaChon={dsPhong.map((p) => ({
                giaTri: p.maPhong,
                nhan: p.coSo ? `${p.tenPhong} · ${p.coSo}` : p.tenPhong,
              }))}
              giaTri={maPhong}
              onChange={(v) =>
                doiLoc(() => {
                  setMaPhong(v);
                  setMaLoai(null);
                })
              }
              coMucTatCa
              nhanTatCa="Tất cả phòng được cấp quyền"
            />
          )}
        </FormField>
        <FormField id="locLoaiCho" nhan="Loại thiết bị">
          {(tt) => (
            <Select
              {...tt}
              dsLuaChon={dsLoai}
              giaTri={maLoai}
              onChange={(v) => doiLoc(() => setMaLoai(v))}
              coMucTatCa
              nhanTatCa="Tất cả loại"
              dangTaiLuaChon={loai.isPending}
              {...(loai.isError
                ? { loiTaiLuaChon: { onThuLai: () => void loai.refetch() } }
                : {})}
            />
          )}
        </FormField>
      </div>

      <p className="type-body text-text-secondary">
        Hạn giữ chỗ và trạng thái do hệ thống cập nhật; bấm Làm mới để xem trạng
        thái mới. Giao cho sinh viên đến lượt: mở{" "}
        <TextLink href={TUYEN_GIAO}>Giao thiết bị</TextLink>, quét thẻ rồi chọn
        nguồn Danh sách chờ.
      </p>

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
          lượt đã được chuyển chưa trước khi chuyển lại.
        </Banner>
      ) : null}

      <DataTable<DangKyChoQuay>
        tieuDe="Danh sách chờ"
        dsCot={[
          {
            khoa: "sinhVien",
            tieuDe: "Sinh viên",
            hienThi: (d) => `${d.sinhVien.maSV} · ${d.sinhVien.hoTen}`,
          },
          { khoa: "tenLoai", tieuDe: "Loại", hienThi: (d) => d.tenLoai },
          { khoa: "tenPhong", tieuDe: "Phòng", hienThi: (d) => d.tenPhong },
          {
            khoa: "soThuTuCho",
            tieuDe: "Số thứ tự",
            canLe: "right",
            hienThi: (d) =>
              d.trangThai === "DANG_CHO" && d.soThuTuCho != null
                ? d.soThuTuCho
                : GIA_TRI_THIEU,
          },
          {
            khoa: "trangThai",
            tieuDe: "Trạng thái",
            hienThi: (d) => <StatusBadge ho="DANG_KY_CHO" ma={d.trangThai} />,
          },
          {
            khoa: "hanGiuCho",
            tieuDe: "Hạn giữ chỗ",
            khongXuongDong: true,
            hienThi: (d) =>
              d.trangThai === "DA_THONG_BAO"
                ? formatNgayGio(d.hanGiuCho)
                : GIA_TRI_THIEU,
          },
          {
            khoa: "thoiDiemDangKy",
            tieuDe: "Đăng ký lúc",
            khongXuongDong: true,
            hienThi: (d) => formatNgayGio(d.thoiDiemDangKy),
          },
        ]}
        dsDong={ds.data?.danhSach ?? []}
        khoaDong={(d) => d.maDangKy}
        trangThaiThan={trangThaiThanBang(ds, {
          thongDiep: "Không có đăng ký chờ",
        })}
        dangTaiLai={ds.isFetching && !ds.isPending}
        hanhDongDong={(d) => [
          {
            nhan: "Chuyển lượt",
            onClick: () => {
              setThongBao(null);
              setChon(d);
            },
            an: d.trangThai !== "DA_THONG_BAO" || thaoTac.biKhoa,
          },
        ]}
      />
      {ds.data !== undefined ? (
        <Pagination
          trang={trang}
          kichThuoc={KICH_THUOC_TRANG_MAC_DINH}
          tongSo={ds.data.tongSo}
          onDoiTrang={setTrang}
          dangTai={ds.isFetching}
        />
      ) : null}

      {chon !== null ? (
        <ConfirmDialog
          open
          tieuDe="Chuyển lượt"
          tomTat={
            <p>
              Sinh viên <span className="type-code">{chon.sinhVien.maSV}</span>{" "}
              · {chon.sinhVien.hoTen} · {chon.tenLoai} · {chon.tenPhong}
            </p>
          }
          heQua="Đăng ký chuyển Đã hủy, không tính vi phạm. Sinh viên kế tiếp được giữ chỗ và thông báo; nếu không còn ai chờ, số lượng trở lại khả dụng."
          nhanXacNhan="Chuyển lượt"
          bienThe="destructive"
          dangXuLy={thaoTac.dangGui}
          onXacNhan={() => thaoTac.gui(chon.maDangKy)}
          onDong={() => setChon(null)}
        />
      ) : null}
    </main>
  );
}
