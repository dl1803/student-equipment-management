"use client";

// SCR-QT-10 Biên bản vi phạm (hủy hoặc điều chỉnh)
// Sở hữu: Thịnh. D25-T. UI-Screens 7.10; UF-QT-04; Wireframes SCR-QT-10 (P-02, P-03; ĐX-WF-16, 20).
// - Bộ lọc mã số SV và trạng thái (Chưa nộp, Đã nộp, Đã hủy, Tất cả — gửi một giá trị hoặc bỏ).
// - Bảng phân trang; chọn một dòng mở khối Chi tiết biên bản ngay dưới bảng. Chi tiết lấy từ chính
//   dòng của trang hiện tại (danh sách đã có dsChiTiet), nên tải lại cập nhật luôn khối chi tiết.
// - Không có chức năng ngoài hợp đồng: không thêm/xóa khoản, không nhập lý do, không mở khóa thủ công.
import { useState, type FormEvent } from "react";
import {
  KICH_THUOC_TRANG_MAC_DINH,
  trangCanLuiVe,
} from "@/shared/api/phanTrang";
import type { BienBanViPham, TrangThaiBienBan } from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { DataTable } from "@/shared/components/DataTable";
import { FormField } from "@/shared/components/FormField";
import { IconRefresh } from "@/shared/components/icons/IconRefresh";
import { Pagination } from "@/shared/components/Pagination";
import { Select } from "@/shared/components/Select";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { TextField } from "@/shared/components/TextField";
import { trangThaiThanBang } from "@/shared/components/trangThaiThanBang";
import { formatTien } from "@/shared/format/formatSo";
import { formatNgayGio } from "@/shared/format/formatThoiGian";
import type { ThongBao } from "@/shared/labels/thongDiepLoi";
import { ChiTietBienBanQuanTri } from "./components/ChiTietBienBanQuanTri";
import { useDsBienBanQuanTriQuery } from "./hooks";

const DS_TRANG_THAI: ReadonlyArray<{ giaTri: TrangThaiBienBan; nhan: string }> =
  [
    { giaTri: "CHUA_NOP", nhan: "Chưa nộp" },
    { giaTri: "DA_NOP", nhan: "Đã nộp" },
    { giaTri: "DA_HUY", nhan: "Đã hủy" },
  ];

export function BienBanQuanTriScreen() {
  const [oMaSV, setOMaSV] = useState("");
  const [maSV, setMaSV] = useState<string | null>(null);
  const [trangThai, setTrangThai] = useState<TrangThaiBienBan | null>(null);
  const [trang, setTrang] = useState(1);
  const [maChon, setMaChon] = useState<string | null>(null);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);

  const ds = useDsBienBanQuanTriQuery({
    trang,
    kichThuoc: KICH_THUOC_TRANG_MAC_DINH,
    ...(maSV !== null ? { maSV } : {}),
    ...(trangThai !== null ? { trangThai } : {}),
  });

  // Tổng số giảm làm trang vượt quá số trang → lùi về trang cuối (điều chỉnh khi render).
  if (ds.data !== undefined && !ds.isPlaceholderData) {
    const luiVe = trangCanLuiVe(
      trang,
      ds.data.tongSo,
      KICH_THUOC_TRANG_MAC_DINH,
    );
    if (luiVe !== null) setTrang(luiVe);
  }

  const bienBanChon =
    maChon === null || ds.isPlaceholderData
      ? null
      : (ds.data?.danhSach.find((b) => b.maBienBan === maChon) ?? null);

  const doiLoc = (f: () => void) => {
    f();
    setTrang(1);
    setMaChon(null);
    setThongBao(null);
  };

  const locTheoSV = (suKien: FormEvent) => {
    suKien.preventDefault();
    const ma = oMaSV.trim();
    doiLoc(() => setMaSV(ma === "" ? null : ma));
  };

  const taiLaiDanhSach = async () => !(await ds.refetch()).isError;

  return (
    <main className="flex flex-col gap-section">
      <div className="flex items-center justify-between gap-4">
        <h1 className="type-title-screen text-text-primary">
          Biên bản vi phạm
        </h1>
        <Button
          bieuTuong={<IconRefresh kichThuoc="md" />}
          onClick={() => void ds.refetch()}
          disabled={ds.isFetching}
        >
          Làm mới
        </Button>
      </div>

      <div className="flex flex-wrap items-end gap-4">
        <form
          onSubmit={locTheoSV}
          className="flex items-end gap-actions"
          role="search"
          aria-label="Lọc theo mã số sinh viên"
        >
          <FormField id="locMaSV" nhan="Mã số sinh viên">
            {(tt) => (
              <TextField
                {...tt}
                value={oMaSV}
                onChange={(e) => setOMaSV(e.target.value)}
                autoComplete="off"
              />
            )}
          </FormField>
          <Button type="submit">Lọc</Button>
        </form>
        <FormField id="locTrangThaiBienBanQT" nhan="Trạng thái">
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
            onClick={() =>
              doiLoc(() => {
                setOMaSV("");
                setMaSV(null);
              })
            }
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
            tieuDe: "Mã phiếu mượn",
            khongXuongDong: true,
            hienThi: (b) => <span className="type-code">{b.maPhieuMuon}</span>,
          },
          { khoa: "maSV", tieuDe: "Mã số SV", hienThi: (b) => b.maSV },
          {
            khoa: "ngayLap",
            tieuDe: "Ngày lập",
            khongXuongDong: true,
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
        ]}
        dsDong={ds.data?.danhSach ?? []}
        khoaDong={(b) => b.maBienBan}
        trangThaiThan={trangThaiThanBang(ds, {
          thongDiep: "Không có biên bản phù hợp bộ lọc",
        })}
        dangTaiLai={ds.isFetching && !ds.isPending}
        chonMot={{
          ten: "chonBienBanQT",
          tieuDeCot: "Chọn",
          khoaDaChon: maChon,
          onChon: (b) => {
            setThongBao(null);
            setMaChon(b.maBienBan);
          },
          nhanTruyCap: (b) => `Xem chi tiết biên bản ${b.maBienBan}`,
        }}
      />
      {ds.data !== undefined ? (
        <Pagination
          trang={trang}
          kichThuoc={KICH_THUOC_TRANG_MAC_DINH}
          tongSo={ds.data.tongSo}
          onDoiTrang={(t) => {
            setTrang(t);
            setMaChon(null);
          }}
          dangTai={ds.isFetching}
        />
      ) : null}

      {bienBanChon !== null ? (
        <ChiTietBienBanQuanTri
          key={bienBanChon.maBienBan}
          bienBan={bienBanChon}
          onKetQua={setThongBao}
          taiLaiDanhSach={taiLaiDanhSach}
        />
      ) : null}
    </main>
  );
}
