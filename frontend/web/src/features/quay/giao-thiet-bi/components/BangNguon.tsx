"use client";

// Bảng của ba nguồn giao ở SCR-NV-05 (UI-Screens 6.5; Wireframes SCR-NV-05). Sở hữu: Thịnh.
// - Phiếu yêu cầu: phiếu Đã duyệt của phòng, KHÔNG lọc theo SV; dòng của SV đang giao được làm nổi bật
//   khi có trong trang đang xem (ĐX-UI-09, chỉ hiển thị).
// - Danh sách chờ: lọc được theo loại; chỉ dòng Đã thông báo chọn được.
// - Mượn trực tiếp: loại của phòng kèm số lượng khả dụng do máy chủ trả; chỉ loại còn hàng chọn được.
// Thứ tự dòng do máy chủ trả; client không sắp lại, không tự tính số lượng hay hạn giữ chỗ.
import { useState } from "react";
import {
  KICH_THUOC_TRANG_MAC_DINH,
  KICH_THUOC_TRANG_TOI_DA,
  trangCanLuiVe,
} from "@/shared/api/phanTrang";
import type {
  DangKyChoQuay,
  PhieuYeuCauMuonQuay,
  TraCuuThietBiItem,
} from "@/shared/api/types";
import { DataTable } from "@/shared/components/DataTable";
import { FormField } from "@/shared/components/FormField";
import { Pagination } from "@/shared/components/Pagination";
import { Select } from "@/shared/components/Select";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { trangThaiThanBang } from "@/shared/components/trangThaiThanBang";
import { formatNgayGio, GIA_TRI_THIEU } from "@/shared/format/formatThoiGian";
import {
  useDangKyChoQuery,
  useLoaiThietBiQuery,
  usePhieuDaDuyetQuery,
} from "../hooks";
import { THONG_DIEP_GIAO_THIET_BI } from "../thongDiep";

type ChonDong<T> = {
  maPhong: string;
  khoaDaChon: string | null;
  onChon: (dong: T) => void;
  /** Đổi trang hay bộ lọc: dòng đã chọn không còn nhìn thấy nên màn hình bỏ chọn (review PR #86). */
  onBoChon: () => void;
};

/** Trang của bảng: đổi trang thì bỏ chọn; danh sách co lại thì lùi về trang cuối (FC, như SCR-NV-02). */
function useTrangBang(onBoChon: () => void) {
  const [trang, setTrang] = useState<number>(1);
  const doiTrang = (moi: number) => {
    setTrang(moi);
    onBoChon();
  };
  const luiNeuCan = (truyVan: {
    data?: { tongSo: number };
    isPlaceholderData: boolean;
  }) => {
    if (truyVan.data === undefined || truyVan.isPlaceholderData) return;
    const luiVe = trangCanLuiVe(
      trang,
      truyVan.data.tongSo,
      KICH_THUOC_TRANG_MAC_DINH,
    );
    if (luiVe !== null) setTrang(luiVe);
  };
  return { trang, setTrang, doiTrang, luiNeuCan };
}

const CHU_SV_DANG_GIAO = "sinh viên đang giao";

function sv(s: { maSV: string; hoTen: string }): string {
  return `${s.maSV} · ${s.hoTen}`;
}

export function BangPhieuDaDuyet({
  maPhong,
  khoaDaChon,
  onChon,
  onBoChon,
  maSVDangGiao,
}: ChonDong<PhieuYeuCauMuonQuay> & { maSVDangGiao: string }) {
  const { trang, doiTrang, luiNeuCan } = useTrangBang(onBoChon);
  const truyVan = usePhieuDaDuyetQuery(
    {
      trangThai: "DA_DUYET",
      maPhong,
      trang,
      kichThuoc: KICH_THUOC_TRANG_MAC_DINH,
    },
    { enabled: true },
  );
  luiNeuCan(truyVan);
  return (
    <div className="flex flex-col gap-3">
      <DataTable<PhieuYeuCauMuonQuay>
        tieuDe="Phiếu yêu cầu Đã duyệt của phòng"
        dsCot={[
          {
            khoa: "maYeuCau",
            tieuDe: "Mã phiếu",
            khongXuongDong: true,
            hienThi: (d) => <span className="type-code">{d.maYeuCau}</span>,
          },
          {
            khoa: "sinhVien",
            tieuDe: "Sinh viên",
            hienThi: (d) => sv(d.sinhVien),
          },
          { khoa: "tenPhong", tieuDe: "Phòng", hienThi: (d) => d.tenPhong },
          {
            khoa: "loai",
            tieuDe: "Loại × số lượng",
            hienThi: (d) =>
              d.dsLoaiVaSoLuong
                .map((l) => `${l.tenLoai} × ${l.soLuong}`)
                .join(", "),
          },
          {
            khoa: "hanGiuCho",
            tieuDe: "Hạn giữ chỗ",
            khongXuongDong: true,
            hienThi: (d) => formatNgayGio(d.hanGiuCho),
          },
        ]}
        dsDong={truyVan.data?.danhSach ?? []}
        khoaDong={(d) => d.maYeuCau}
        trangThaiThan={trangThaiThanBang(truyVan, {
          thongDiep: THONG_DIEP_GIAO_THIET_BI.RONG_PHIEU,
        })}
        dangTaiLai={truyVan.isFetching && !truyVan.isPending}
        chonMot={{
          ten: "chonPhieuYeuCau",
          tieuDeCot: "Chọn",
          khoaDaChon,
          onChon,
          nhanTruyCap: (d) => `Chọn phiếu ${d.maYeuCau}`,
        }}
        lamNoiBat={(d) =>
          d.sinhVien.maSV === maSVDangGiao
            ? { kieu: "THONG_TIN", chuThayThe: CHU_SV_DANG_GIAO }
            : null
        }
      />
      {truyVan.data !== undefined ? (
        <Pagination
          trang={trang}
          kichThuoc={KICH_THUOC_TRANG_MAC_DINH}
          tongSo={truyVan.data.tongSo}
          onDoiTrang={doiTrang}
          dangTai={truyVan.isFetching}
        />
      ) : null}
    </div>
  );
}

export function BangDangKyCho({
  maPhong,
  khoaDaChon,
  onChon,
  onBoChon,
  maSVDangGiao,
}: ChonDong<DangKyChoQuay> & { maSVDangGiao: string }) {
  const { trang, setTrang, doiTrang, luiNeuCan } = useTrangBang(onBoChon);
  const [maLoai, setMaLoai] = useState<string | null>(null);
  const dsLoai = useLoaiThietBiQuery(
    { maPhong, trang: 1, kichThuoc: KICH_THUOC_TRANG_TOI_DA },
    { enabled: true },
  );
  const truyVan = useDangKyChoQuery(
    {
      maPhong,
      trang,
      kichThuoc: KICH_THUOC_TRANG_MAC_DINH,
      ...(maLoai !== null ? { maLoai } : {}),
    },
    { enabled: true },
  );
  luiNeuCan(truyVan);
  const doiLoai = (moi: string | null) => {
    setMaLoai(moi);
    setTrang(1);
    onBoChon();
  };
  return (
    <div className="flex flex-col gap-3">
      <div className="w-dialog-sm">
        <FormField id="locLoaiCho" nhan="Loại thiết bị">
          {(tt) => (
            <Select
              {...tt}
              dsLuaChon={(dsLoai.data?.danhSach ?? []).map((l) => ({
                giaTri: l.maLoai,
                nhan: l.tenLoai,
              }))}
              giaTri={maLoai}
              onChange={doiLoai}
              coMucTatCa
              dangTaiLuaChon={dsLoai.isPending}
            />
          )}
        </FormField>
      </div>
      <DataTable<DangKyChoQuay>
        tieuDe="Đăng ký chờ của phòng"
        dsCot={[
          {
            khoa: "sinhVien",
            tieuDe: "Sinh viên",
            hienThi: (d) => sv(d.sinhVien),
          },
          { khoa: "tenLoai", tieuDe: "Loại", hienThi: (d) => d.tenLoai },
          { khoa: "tenPhong", tieuDe: "Phòng", hienThi: (d) => d.tenPhong },
          {
            khoa: "thuTu",
            tieuDe: "Số thứ tự / hạn giữ chỗ",
            khongXuongDong: true,
            hienThi: (d) =>
              d.hanGiuCho != null
                ? formatNgayGio(d.hanGiuCho)
                : d.soThuTuCho != null
                  ? `Thứ ${d.soThuTuCho}`
                  : GIA_TRI_THIEU,
          },
          {
            khoa: "trangThai",
            tieuDe: "Trạng thái",
            hienThi: (d) => <StatusBadge ho="DANG_KY_CHO" ma={d.trangThai} />,
          },
        ]}
        dsDong={truyVan.data?.danhSach ?? []}
        khoaDong={(d) => d.maDangKy}
        trangThaiThan={trangThaiThanBang(truyVan, {
          thongDiep: THONG_DIEP_GIAO_THIET_BI.RONG_DANG_KY,
          ...(maLoai !== null ? { xoaBoLoc: () => doiLoai(null) } : {}),
        })}
        dangTaiLai={truyVan.isFetching && !truyVan.isPending}
        chonMot={{
          ten: "chonDangKyCho",
          tieuDeCot: "Chọn",
          khoaDaChon,
          onChon,
          coTheChon: (d) => d.trangThai === "DA_THONG_BAO",
          nhanTruyCap: (d) =>
            `Chọn đăng ký ${d.maDangKy} của ${d.sinhVien.hoTen}`,
        }}
        lamNoiBat={(d) =>
          d.sinhVien.maSV === maSVDangGiao
            ? { kieu: "THONG_TIN", chuThayThe: CHU_SV_DANG_GIAO }
            : null
        }
      />
      {truyVan.data !== undefined ? (
        <Pagination
          trang={trang}
          kichThuoc={KICH_THUOC_TRANG_MAC_DINH}
          tongSo={truyVan.data.tongSo}
          onDoiTrang={doiTrang}
          dangTai={truyVan.isFetching}
        />
      ) : null}
    </div>
  );
}

export function BangLoaiTrucTiep({
  maPhong,
  khoaDaChon,
  onChon,
  onBoChon,
}: ChonDong<TraCuuThietBiItem>) {
  const { trang, doiTrang, luiNeuCan } = useTrangBang(onBoChon);
  const truyVan = useLoaiThietBiQuery(
    { maPhong, trang, kichThuoc: KICH_THUOC_TRANG_MAC_DINH },
    { enabled: true },
  );
  luiNeuCan(truyVan);
  return (
    <div className="flex flex-col gap-3">
      <DataTable<TraCuuThietBiItem>
        tieuDe="Loại thiết bị của phòng và số lượng khả dụng"
        dsCot={[
          { khoa: "tenLoai", tieuDe: "Loại", hienThi: (d) => d.tenLoai },
          {
            khoa: "hangSanXuat",
            tieuDe: "Hãng sản xuất",
            hienThi: (d) => d.hangSanXuat ?? GIA_TRI_THIEU,
          },
          {
            khoa: "soLuongKhaDung",
            tieuDe: "Khả dụng",
            canLe: "right",
            khongXuongDong: true,
            hienThi: (d) =>
              d.soLuongKhaDung > 0 ? (
                d.soLuongKhaDung
              ) : (
                <StatusBadge nhanPhatSinh="HET_HANG" />
              ),
          },
        ]}
        dsDong={truyVan.data?.danhSach ?? []}
        khoaDong={(d) => d.maLoai}
        trangThaiThan={trangThaiThanBang(truyVan, {
          thongDiep: THONG_DIEP_GIAO_THIET_BI.RONG_LOAI,
        })}
        dangTaiLai={truyVan.isFetching && !truyVan.isPending}
        chonMot={{
          ten: "chonLoaiTrucTiep",
          tieuDeCot: "Chọn",
          khoaDaChon,
          onChon,
          coTheChon: (d) => d.soLuongKhaDung > 0,
          nhanTruyCap: (d) => `Chọn loại ${d.tenLoai}`,
        }}
      />
      {truyVan.data !== undefined ? (
        <Pagination
          trang={trang}
          kichThuoc={KICH_THUOC_TRANG_MAC_DINH}
          tongSo={truyVan.data.tongSo}
          onDoiTrang={doiTrang}
          dangTai={truyVan.isFetching}
        />
      ) : null}
    </div>
  );
}
