"use client";

// Bảng chọn thêm thiết bị từ danh mục — SCR-QT-11 (UI-Screens 7.11; ĐX-WF-19). Sở hữu: Thịnh.
// Bộ lọc tên, loại, phòng, tình trạng (GET /quan-tri/thiet-bi). Chỉ tích được thiết bị Sẵn sàng hoặc
// Đang bảo trì/sửa chữa; thiết bị đã có trong danh sách đã chọn hiện tích sẵn và không bỏ ở đây.
// Nút chuẩn: Đóng và Thêm vào danh sách (ĐX-WF-19).
import { useState, type FormEvent } from "react";
import { KICH_THUOC_TRANG_MAC_DINH } from "@/shared/api/phanTrang";
import type {
  LoaiThietBi,
  ThietBi,
  TinhTrangThietBi,
} from "@/shared/api/types";
import { Button } from "@/shared/components/Button";
import { DataTable } from "@/shared/components/DataTable";
import { Dialog } from "@/shared/components/Dialog";
import { FormField } from "@/shared/components/FormField";
import { Pagination } from "@/shared/components/Pagination";
import { Select } from "@/shared/components/Select";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { TextField } from "@/shared/components/TextField";
import { trangThaiThanBang } from "@/shared/components/trangThaiThanBang";
import { nhanTrangThai } from "@/shared/labels/trangThai";
import { useTatCaPhongQuery, useThietBiDanhMucQuery } from "../hooks";

export type ThietBiDaChon = { maThietBi: string; tenThietBi: string };

const DS_TINH_TRANG: ReadonlyArray<TinhTrangThietBi> = [
  "SAN_SANG",
  "DANG_DUOC_MUON",
  "DANG_BAO_TRI_SUA_CHUA",
  "DA_THANH_LY",
  "DA_BAO_MAT",
];

/** Tình trạng được phép đưa vào quyết định thanh lý (openapi qtLapQuyetDinhThanhLy). */
export const laTinhTrangThanhLyDuoc = (tt: TinhTrangThietBi) =>
  tt === "SAN_SANG" || tt === "DANG_BAO_TRI_SUA_CHUA";

export type ChonTuDanhMucDialogProps = {
  dsLoai: ReadonlyArray<LoaiThietBi>;
  dsKhoaDaCo: ReadonlySet<string>;
  onThem: (dsThietBi: ThietBiDaChon[]) => void;
  onDong: () => void;
};

export function ChonTuDanhMucDialog({
  dsLoai,
  dsKhoaDaCo,
  onThem,
  onDong,
}: ChonTuDanhMucDialogProps) {
  const [oTen, setOTen] = useState("");
  const [ten, setTen] = useState<string | null>(null);
  const [maLoai, setMaLoai] = useState<string | null>(null);
  const [maPhong, setMaPhong] = useState<string | null>(null);
  const [tinhTrang, setTinhTrang] = useState<TinhTrangThietBi | null>(null);
  const [trang, setTrang] = useState(1);
  const [tam, setTam] = useState<ReadonlyMap<string, ThietBiDaChon>>(new Map());

  const phong = useTatCaPhongQuery({ enabled: true });
  const ds = useThietBiDanhMucQuery({
    trang,
    kichThuoc: KICH_THUOC_TRANG_MAC_DINH,
    ...(ten !== null ? { ten } : {}),
    ...(maLoai !== null ? { maLoai } : {}),
    ...(maPhong !== null ? { maPhong } : {}),
    ...(tinhTrang !== null ? { tinhTrang } : {}),
  });

  const doiLoc = (f: () => void) => {
    f();
    setTrang(1);
  };
  const timTheoTen = (suKien: FormEvent) => {
    suKien.preventDefault();
    const chuoi = oTen.trim();
    doiLoc(() => setTen(chuoi === "" ? null : chuoi));
  };

  const dsKhoaHienTich = new Set([...dsKhoaDaCo, ...tam.keys()]);
  const doiChon = (khoa: string, chon: boolean) => {
    const tb = ds.data?.danhSach.find((t) => t.maThietBi === khoa);
    setTam((cu) => {
      const moi = new Map(cu);
      if (chon && tb !== undefined)
        moi.set(khoa, { maThietBi: tb.maThietBi, tenThietBi: tb.tenThietBi });
      else moi.delete(khoa);
      return moi;
    });
  };

  return (
    <Dialog
      open
      tieuDe="Chọn thêm từ danh mục"
      kichThuoc="md"
      onDong={onDong}
      hangNut={
        <>
          <Button onClick={onDong}>Đóng</Button>
          <Button
            bienThe="primary"
            disabled={tam.size === 0}
            onClick={() => onThem([...tam.values()])}
          >
            Thêm vào danh sách
          </Button>
        </>
      }
    >
      <div className="grid grid-cols-2 items-end gap-4">
        <form
          onSubmit={timTheoTen}
          className="col-span-2 flex items-end gap-actions"
          role="search"
          aria-label="Tìm thiết bị theo tên"
        >
          <FormField id="locTenThietBiThanhLy" nhan="Tên thiết bị">
            {(tt) => (
              <TextField
                {...tt}
                value={oTen}
                onChange={(e) => setOTen(e.target.value)}
                autoComplete="off"
              />
            )}
          </FormField>
          <Button type="submit">Tìm</Button>
        </form>
        <FormField id="locLoaiThanhLy" nhan="Loại">
          {(tt) => (
            <Select
              {...tt}
              dsLuaChon={dsLoai.map((l) => ({
                giaTri: l.maLoai,
                nhan: l.tenLoai,
              }))}
              giaTri={maLoai}
              onChange={(v) => doiLoc(() => setMaLoai(v))}
              coMucTatCa
            />
          )}
        </FormField>
        <FormField id="locPhongThanhLy" nhan="Phòng">
          {(tt) => (
            <Select
              {...tt}
              dsLuaChon={(phong.data ?? []).map((p) => ({
                giaTri: p.maPhong,
                nhan: p.tenPhong,
              }))}
              giaTri={maPhong}
              onChange={(v) => doiLoc(() => setMaPhong(v))}
              coMucTatCa
              dangTaiLuaChon={phong.isPending}
              {...(phong.isError
                ? { loiTaiLuaChon: { onThuLai: () => void phong.refetch() } }
                : {})}
            />
          )}
        </FormField>
        <FormField id="locTinhTrangThanhLy" nhan="Tình trạng">
          {(tt) => (
            <Select
              {...tt}
              dsLuaChon={DS_TINH_TRANG.map((t) => ({
                giaTri: t,
                nhan: nhanTrangThai("TINH_TRANG_THIET_BI", t),
              }))}
              giaTri={tinhTrang}
              onChange={(v) => doiLoc(() => setTinhTrang(v))}
              coMucTatCa
            />
          )}
        </FormField>
      </div>
      <p className="type-caption text-text-secondary">
        Chỉ chọn được thiết bị Sẵn sàng cho mượn hoặc Đang bảo trì/sửa chữa.
      </p>
      <DataTable<ThietBi>
        tieuDe="Thiết bị trong danh mục"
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
              <StatusBadge ho="TINH_TRANG_THIET_BI" ma={t.tinhTrang} />
            ),
          },
        ]}
        dsDong={ds.data?.danhSach ?? []}
        khoaDong={(t) => t.maThietBi}
        trangThaiThan={trangThaiThanBang(ds, {
          thongDiep: "Không có thiết bị phù hợp bộ lọc",
        })}
        dangTaiLai={ds.isFetching && !ds.isPending}
        chon={{
          dsKhoaDaChon: dsKhoaHienTich,
          onDoiChon: doiChon,
          nhanTruyCap: (t) => `Chọn ${t.maThietBi}`,
          coTheChon: (t) =>
            laTinhTrangThanhLyDuoc(t.tinhTrang) && !dsKhoaDaCo.has(t.maThietBi),
        }}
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
    </Dialog>
  );
}
