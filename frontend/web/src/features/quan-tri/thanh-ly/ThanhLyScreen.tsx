"use client";

// SCR-QT-11 Thanh lý thiết bị
// Sở hữu: Thịnh. D26-T. UI-Screens 7.11; UF-QT-05; Wireframes SCR-QT-11 (P-02, P-03; ĐX-WF-19, 20).
// - Bảng chờ quyết định (thiết bị NV đề xuất sau bảo trì) có ô tích; tên loại tra theo maLoai từ danh
//   sách loại nạp đủ các trang. Chọn thêm từ danh mục qua bảng chọn có bộ lọc.
// - Danh sách đã chọn gộp hai nguồn, không trùng mã, bỏ chọn được. Ngày thanh lý bắt buộc; nút Lập bật
//   khi có ít nhất một thiết bị và có ngày. Hộp xác nhận liệt kê thiết bị và ngày, nêu hệ quả.
// - Kết quả: hộp quyết định vừa lập (mã, ngày, thiết bị); danh sách chờ tải lại. Không sửa quyết định
//   đã lập (không có chức năng ngoài hợp đồng).
// - 409: có thiết bị không còn thanh lý được → tải lại, nêu lý do, QT bỏ thiết bị đó rồi lập lại (E1).
//   400: lỗi tại trường (E2). Mất phản hồi: khóa tới khi tải lại danh sách thành công (FA 3.11).
import { useState } from "react";
import { laChuaBietKetQua, type ApiError } from "@/shared/api/apiError";
import {
  KICH_THUOC_TRANG_MAC_DINH,
  trangCanLuiVe,
} from "@/shared/api/phanTrang";
import type {
  QuyetDinhThanhLy,
  ThietBiChoQuyetDinhThanhLy,
} from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { DataTable } from "@/shared/components/DataTable";
import { Dialog } from "@/shared/components/Dialog";
import { FormField } from "@/shared/components/FormField";
import { IconRefresh } from "@/shared/components/icons/IconRefresh";
import { Pagination } from "@/shared/components/Pagination";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { TextField } from "@/shared/components/TextField";
import { trangThaiThanBang } from "@/shared/components/trangThaiThanBang";
import { formatTien } from "@/shared/format/formatSo";
import {
  formatNgay,
  formatNgayGio,
  GIA_TRI_THIEU,
} from "@/shared/format/formatThoiGian";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import {
  THONG_DIEP_LOI_CHUNG,
  thongBaoTheoLoi,
  type ThongBao,
} from "@/shared/labels/thongDiepLoi";
import {
  ChonTuDanhMucDialog,
  type ThietBiDaChon,
} from "./components/ChonTuDanhMucDialog";
import {
  useChoQuyetDinhQuery,
  useLapQuyetDinhMutation,
  useTatCaLoaiQuery,
} from "./hooks";

const KHOA_LOI_NGAY = /^\$?\.?ngayThanhLy$/i;
const KHOA_LOI_THIET_BI = /^\$?\.?dsMaThietBi(\[\d+\])?$/i;

export function ThanhLyScreen() {
  const [trang, setTrang] = useState(1);
  const ds = useChoQuyetDinhQuery({
    trang,
    kichThuoc: KICH_THUOC_TRANG_MAC_DINH,
  });
  const loai = useTatCaLoaiQuery();
  const tenLoai = new Map((loai.data ?? []).map((l) => [l.maLoai, l.tenLoai]));

  const [daChon, setDaChon] = useState<ReadonlyMap<string, ThietBiDaChon>>(
    new Map(),
  );
  const [ngayThanhLy, setNgayThanhLy] = useState("");
  const [moChonThem, setMoChonThem] = useState(false);
  const [xacNhan, setXacNhan] = useState(false);
  const [ketQua, setKetQua] = useState<QuyetDinhThanhLy | null>(null);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);
  const [dsLyDo, setDsLyDo] = useState<string[]>([]);
  const [loiNgay, setLoiNgay] = useState<string | null>(null);
  const [loiThietBi, setLoiThietBi] = useState<string | null>(null);

  if (ds.data !== undefined && !ds.isPlaceholderData) {
    const luiVe = trangCanLuiVe(
      trang,
      ds.data.tongSo,
      KICH_THUOC_TRANG_MAC_DINH,
    );
    if (luiVe !== null) setTrang(luiVe);
  }

  const xoaThongBao = () => {
    setThongBao(null);
    setDsLyDo([]);
    setLoiNgay(null);
    setLoiThietBi(null);
  };

  const them = (dsMoi: ReadonlyArray<ThietBiDaChon>) => {
    xoaThongBao();
    setDaChon((cu) => {
      const moi = new Map(cu);
      for (const tb of dsMoi)
        if (!moi.has(tb.maThietBi)) moi.set(tb.maThietBi, tb);
      return moi;
    });
  };
  const bo = (ma: string) => {
    xoaThongBao();
    setDaChon((cu) => {
      const moi = new Map(cu);
      moi.delete(ma);
      return moi;
    });
  };

  const xuLyLoi = (e: ApiError) => {
    setXacNhan(false);
    if (laChuaBietKetQua(e)) return;
    if (
      e.maLoi === "TRANG_THAI_KHONG_HOP_LE" ||
      e.maLoi === "XUNG_DOT_CAP_NHAT"
    ) {
      void ds.refetch();
      setThongBao({
        tong: "warning",
        noiDung:
          "Có thiết bị không còn ở trạng thái được thanh lý (đang được mượn, đã báo mất hoặc đã thanh lý). Bỏ thiết bị đó khỏi danh sách đã chọn rồi lập lại; danh sách chờ đã tải lại.",
      });
      // detail chỉ để hiển thị (thường nêu thiết bị vi phạm), không phân nhánh theo detail (FC 5.5).
      setDsLyDo(e.detail !== undefined ? [e.detail] : []);
      return;
    }
    if (e.maLoi === "DU_LIEU_KHONG_HOP_LE") {
      const khac: string[] = [];
      for (const [khoa, ds] of Object.entries(e.errors ?? {})) {
        const noiDung = ds.join(" ");
        if (KHOA_LOI_NGAY.test(khoa)) setLoiNgay(noiDung);
        else if (KHOA_LOI_THIET_BI.test(khoa)) setLoiThietBi(noiDung);
        else khac.push(noiDung);
      }
      const coLoiTruong = Object.keys(e.errors ?? {}).length > 0;
      setDsLyDo(
        coLoiTruong
          ? khac
          : [
              e.detail ??
                "Dữ liệu không hợp lệ; kiểm tra thiết bị đã chọn và ngày thanh lý.",
            ],
      );
      return;
    }
    setThongBao(thongBaoTheoLoi(e));
  };

  const thaoTac = useThaoTacGhi(
    useLapQuyetDinhMutation({
      onThanhCong: (qd) => {
        setXacNhan(false);
        setDaChon(new Map());
        setNgayThanhLy("");
        setKetQua(qd);
      },
      onLoi: xuLyLoi,
    }),
  );

  const coTheLap = daChon.size > 0 && ngayThanhLy !== "" && !thaoTac.biKhoa;
  const dsDaChon = [...daChon.values()];

  const doiChonDeXuat = (khoa: string, chon: boolean) => {
    if (!chon) return bo(khoa);
    const tb = ds.data?.danhSach.find((t) => t.maThietBi === khoa);
    if (tb !== undefined)
      them([{ maThietBi: tb.maThietBi, tenThietBi: tb.tenThietBi }]);
  };

  return (
    <main className="flex flex-col gap-section">
      <div className="flex items-center justify-between gap-4">
        <h1 className="type-title-screen text-text-primary">
          Thanh lý thiết bị
        </h1>
        <Button
          bieuTuong={<IconRefresh kichThuoc="md" />}
          onClick={() => void ds.refetch()}
          disabled={ds.isFetching}
        >
          Làm mới
        </Button>
      </div>

      {thaoTac.chuaBietKetQua ? (
        <Banner
          tong="warning"
          hanhDong={{
            nhan: "Tải lại danh sách",
            onClick: () =>
              void ds.refetch().then((r) => {
                if (!r.isError) thaoTac.xacNhanDaKiemTra();
              }),
          }}
        >
          {THONG_DIEP_LOI_CHUNG.CHUA_BIET_KET_QUA}: tải lại danh sách để xem
          quyết định đã được lập chưa trước khi lập lại.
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
      {dsLyDo.length > 0 ? <Banner tong="danger" dsLyDo={dsLyDo} /> : null}

      <section
        aria-labelledby="tieu-de-cho-quyet-dinh"
        className="flex flex-col gap-3"
      >
        <div className="flex items-center justify-between gap-4">
          <h2
            id="tieu-de-cho-quyet-dinh"
            className="type-title-section text-text-primary"
          >
            Danh sách chờ quyết định thanh lý
          </h2>
          <Button onClick={() => setMoChonThem(true)}>
            Chọn thêm từ danh mục
          </Button>
        </div>
        <DataTable<ThietBiChoQuyetDinhThanhLy>
          tieuDe="Thiết bị chờ quyết định thanh lý"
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
            {
              khoa: "maLoai",
              tieuDe: "Loại",
              hienThi: (t) => tenLoai.get(t.maLoai) ?? GIA_TRI_THIEU,
            },
            { khoa: "tenPhong", tieuDe: "Phòng", hienThi: (t) => t.tenPhong },
            {
              khoa: "noiDungThucHien",
              tieuDe: "Nội dung thực hiện",
              hienThi: (t) => t.noiDungThucHien ?? GIA_TRI_THIEU,
            },
            {
              khoa: "ngayHoanThanh",
              tieuDe: "Hoàn thành",
              khongXuongDong: true,
              hienThi: (t) => formatNgayGio(t.ngayHoanThanh),
            },
            {
              khoa: "giaTriHienHanh",
              tieuDe: "Giá trị hiện hành",
              canLe: "right",
              khongXuongDong: true,
              hienThi: (t) => formatTien(t.giaTriHienHanh),
            },
          ]}
          dsDong={ds.data?.danhSach ?? []}
          khoaDong={(t) => t.maThietBi}
          trangThaiThan={trangThaiThanBang(ds, {
            thongDiep: "Không có thiết bị chờ quyết định thanh lý",
          })}
          dangTaiLai={ds.isFetching && !ds.isPending}
          chon={{
            dsKhoaDaChon: new Set(daChon.keys()),
            onDoiChon: doiChonDeXuat,
            nhanTruyCap: (t) => `Chọn ${t.maThietBi}`,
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
      </section>

      <section
        aria-labelledby="tieu-de-da-chon"
        className="flex flex-col gap-3 rounded-lg border border-border-subtle p-4"
      >
        <div className="flex items-center justify-between gap-4">
          <h2
            id="tieu-de-da-chon"
            className="type-title-section text-text-primary"
          >
            Danh sách đã chọn ({daChon.size})
          </h2>
          {daChon.size > 0 ? (
            <Button
              bienThe="tertiary"
              kichThuoc="sm"
              onClick={() => {
                xoaThongBao();
                setDaChon(new Map());
              }}
            >
              Bỏ chọn tất cả
            </Button>
          ) : null}
        </div>
        {dsDaChon.length === 0 ? (
          <p className="type-body text-text-secondary">
            Chưa chọn thiết bị nào.
          </p>
        ) : (
          <ul className="flex flex-col gap-1">
            {dsDaChon.map((tb) => (
              <li key={tb.maThietBi} className="flex items-center gap-3">
                <span>
                  <span className="type-code">{tb.maThietBi}</span> ·{" "}
                  {tb.tenThietBi}
                </span>
                <Button
                  bienThe="tertiary"
                  kichThuoc="sm"
                  aria-label={`Bỏ chọn ${tb.maThietBi}`}
                  onClick={() => bo(tb.maThietBi)}
                >
                  Bỏ chọn
                </Button>
              </li>
            ))}
          </ul>
        )}
        {loiThietBi !== null ? (
          <p role="alert" className="type-caption text-tone-danger-text">
            {loiThietBi}
          </p>
        ) : null}
      </section>

      <div className="flex items-end justify-between gap-4">
        <FormField
          id="ngayThanhLy"
          nhan="Ngày thanh lý"
          batBuoc
          {...(loiNgay !== null ? { loi: loiNgay } : {})}
        >
          {(tt) => (
            <TextField
              {...tt}
              type="date"
              value={ngayThanhLy}
              onChange={(e) => {
                setLoiNgay(null);
                setNgayThanhLy(e.target.value);
              }}
            />
          )}
        </FormField>
        <Button
          bienThe="primary"
          disabled={!coTheLap}
          onClick={() => {
            xoaThongBao();
            setXacNhan(true);
          }}
        >
          Lập quyết định thanh lý
        </Button>
      </div>

      {moChonThem ? (
        <ChonTuDanhMucDialog
          dsLoai={loai.data ?? []}
          dsKhoaDaCo={new Set(daChon.keys())}
          onThem={(dsMoi) => {
            them(dsMoi);
            setMoChonThem(false);
          }}
          onDong={() => setMoChonThem(false)}
        />
      ) : null}

      <ConfirmDialog
        open={xacNhan}
        tieuDe="Lập quyết định thanh lý"
        tomTat={
          <div className="flex flex-col gap-1">
            <p>
              Ngày thanh lý: {formatNgay(ngayThanhLy)} · {daChon.size} thiết bị
            </p>
            <ul className="flex flex-col gap-1">
              {dsDaChon.map((tb) => (
                <li key={tb.maThietBi}>
                  <span className="type-code">{tb.maThietBi}</span> ·{" "}
                  {tb.tenThietBi}
                </li>
              ))}
            </ul>
          </div>
        }
        heQua="Các thiết bị trên chuyển Đã thanh lý, vẫn giữ lịch sử và không còn xuất hiện trong số lượng khả dụng. Quyết định đã lập không sửa được."
        nhanXacNhan="Lập quyết định thanh lý"
        bienThe="destructive"
        dangXuLy={thaoTac.dangGui}
        onXacNhan={() =>
          thaoTac.gui({
            ngayThanhLy,
            dsMaThietBi: dsDaChon.map((tb) => tb.maThietBi),
          })
        }
        onDong={() => setXacNhan(false)}
      />

      {ketQua !== null ? (
        <Dialog
          open
          tieuDe="Quyết định thanh lý"
          kichThuoc="sm"
          onDong={() => setKetQua(null)}
          hangNut={
            <Button bienThe="primary" onClick={() => setKetQua(null)}>
              Đóng
            </Button>
          }
        >
          <p className="type-body text-text-primary">
            <span className="type-code">{ketQua.maQuyetDinh}</span> · ngày{" "}
            {formatNgay(ketQua.ngayThanhLy)}
          </p>
          <ul className="flex flex-col gap-1">
            {ketQua.dsThietBi.map((tb) => (
              <li key={tb.maThietBi} className="flex items-center gap-2">
                <span className="type-code">{tb.maThietBi}</span> ·{" "}
                {tb.tenThietBi}
                <StatusBadge ho="TINH_TRANG_THIET_BI" ma="DA_THANH_LY" />
              </li>
            ))}
          </ul>
        </Dialog>
      ) : null}
    </main>
  );
}
