"use client";

// Lập phiếu mượn ở SCR-NV-06 (UI-Screens 6.6 "Nút Lập phiếu mượn", "Hộp xác nhận", "Lỗi khi lập phiếu";
// UF-NV-02 bước 8–10; ĐX-UF-05, ĐX-UF-06; FA 3.11). Sở hữu: Thịnh. D16-T.
// - Nút bật khi bản nháp có ít nhất một thiết bị, mọi thiết bị có mô tả và không còn ảnh dở. KHÔNG xét
//   số lượng so với nguồn (G2 chưa chốt): máy chủ quyết định, client gửi đúng bản nháp.
// - Hộp xác nhận liệt kê SV, nguồn, từng thiết bị và mô tả, nêu hệ quả. Gửi qua useThaoTacGhi: bấm đúp
//   chỉ một yêu cầu; mất phản hồi thì khóa, kiểm tra phiếu đang mượn của SV trước khi cho lập lại.
// - Lỗi: hộp đóng, bản nháp giữ nguyên, khối thông báo ĐẦU vùng nội dung (UI-Screens 6.6, ĐX-WF-06);
//   thanh ghim cuối chỉ có lý do vô hiệu (ĐX-DS-11) và nút. Nội dung bước 3 truyền vào qua children.
// - Mất phản hồi: kiểm tra phiếu đang mượn của SV. Không có phiếu → mở khóa lập lại. Có phiếu → GIỮ
//   khóa; NV mở phiếu (tải chi tiết, sang bước 4) hoặc xác nhận các phiếu đó không phải phiếu vừa lập
//   (ví dụ SV đã có phiếu cũ đang mượn) rồi mới được lập lại.
// - Thành công: ghi phiếu vào ngữ cảnh rồi sang bước 4.
import { useRouter } from "next/navigation";
import { useEffect, useRef, useState, type ReactNode } from "react";
import {
  laApiError,
  laChuaBietKetQua,
  type ApiError,
} from "@/shared/api/apiError";
import type { PhieuMuonQuayTomTatPage } from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { formatNgayGio } from "@/shared/format/formatThoiGian";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { thongBaoTheoLoi, type ThongBao } from "@/shared/labels/thongDiepLoi";
import { nhanTrangThai } from "@/shared/labels/trangThai";
import { kiemTraBanNhap, thanhThietBiGiao } from "../banNhapThietBi";
import {
  useLapPhieuMuonMutation,
  useTaiChiTietPhieuMuon,
  useTaiPhieuDangMuonCuaSV,
} from "../hooks";
import { useLuongGiaoThietBi } from "../LuongGiaoThietBi";
import { THONG_DIEP_GIAO_THIET_BI as TD } from "../thongDiep";
import { TUYEN_BUOC } from "../tuyenBuoc";

type LoiLap = ThongBao & { chonLaiNguon?: boolean };

const SV_KHONG_DU = new Set([
  "SV_THE_HET_HAN",
  "SV_KHONG_CON_THEO_HOC",
  "SV_BI_KHOA_QUYEN_MUON",
  "VUOT_GIOI_HAN_THIET_BI",
]);

/** Bảng lỗi khi lập phiếu (UI-Screens 6.6); phân nhánh theo maLoi, không đọc detail. */
export function loiLapPhieu(loi: ApiError): LoiLap {
  switch (loi.maLoi) {
    case "THIET_BI_DA_DUOC_GIAO":
      return { tong: "warning", noiDung: TD.THIET_BI_DA_DUOC_GIAO };
    case "SO_LUONG_KHA_DUNG_THAY_DOI":
    case "XUNG_DOT_CAP_NHAT":
      return { tong: "warning", noiDung: TD.DU_LIEU_DA_DOI };
    case "GIU_CHO_HET_HAN":
    case "TRANG_THAI_KHONG_HOP_LE":
    case "KHONG_TIM_THAY":
      return { tong: "warning", noiDung: TD.NGUON_DA_DOI, chonLaiNguon: true };
    case "GIAO_SAU_GIO_DONG_CUA":
      return { tong: "danger", noiDung: TD.SAU_GIO_DONG_CUA };
    case "CHUA_CAU_HINH_GIO_QUAY":
      return { tong: "warning", noiDung: TD.CHUA_CAU_HINH_GIO_QUAY };
    case "DU_LIEU_KHONG_HOP_LE":
      return { tong: "danger", noiDung: TD.DU_LIEU_KHONG_HOP_LE };
    case "THIET_BI_KHONG_SAN_SANG":
      return { tong: "danger", noiDung: TD.THIET_BI_KHONG_SAN_SANG };
    case "THIET_BI_SAI_PHONG":
      return { tong: "danger", noiDung: TD.THIET_BI_SAI_PHONG };
    case "THIET_BI_SAI_LOAI":
      return { tong: "danger", noiDung: TD.THIET_BI_SAI_LOAI };
    default:
      if (loi.maLoi !== undefined && SV_KHONG_DU.has(loi.maLoi)) {
        return { tong: "danger", noiDung: TD.SV_KHONG_DU_DIEU_KIEN };
      }
      return thongBaoTheoLoi(loi);
  }
}

export function LapPhieuMuon({ children }: { children: ReactNode }) {
  const router = useRouter();
  // Callback của useMutation và promise tải phiếu vẫn chạy khi màn hình đã gỡ (NV đổi tuyến lúc đang
  // chờ phản hồi): khi đó vẫn ghi phiếu vào ngữ cảnh (để không lập trùng) nhưng không kéo NV sang bước 4.
  const conGan = useRef(false);
  useEffect(() => {
    conGan.current = true;
    return () => {
      conGan.current = false;
    };
  }, []);
  const { sinhVien, nguon, dsThietBi, ghiNhanPhieuDaLap, danhDauQuayLai } =
    useLuongGiaoThietBi();
  const [moHop, setMoHop] = useState(false);
  const [loi, setLoi] = useState<LoiLap | null>(null);
  const mutation = useLapPhieuMuonMutation({
    onThanhCong: (phieu) => {
      setMoHop(false);
      ghiNhanPhieuDaLap(phieu);
      if (conGan.current) router.push(TUYEN_BUOC[3]);
    },
    onLoi: (e) => {
      setMoHop(false);
      // Mất phản hồi: useThaoTacGhi giữ khóa và bật chuaBietKetQua; không coi là thất bại.
      if (!laChuaBietKetQua(e)) setLoi(loiLapPhieu(e));
    },
  });
  const thaoTac = useThaoTacGhi(mutation);
  const taiPhieuCuaSV = useTaiPhieuDangMuonCuaSV();
  const taiChiTiet = useTaiChiTietPhieuMuon();
  const [phieuDangMuon, setPhieuDangMuon] =
    useState<PhieuMuonQuayTomTatPage | null>(null);
  const [dangKiemTra, setDangKiemTra] = useState(false);

  if (nguon === null || sinhVien === null) return null;
  const banNhap = kiemTraBanNhap(dsThietBi);
  const sanSang =
    banNhap.coThietBi &&
    banNhap.dsThieuMoTa.length === 0 &&
    banNhap.dsAnhChuaXong.length === 0;
  const svNguon = nguon.ketQua.sinhVien;
  const yeuCau = nguon.yeuCau;
  const maChungTu =
    yeuCau.nguon === "PHIEU_YEU_CAU"
      ? yeuCau.maYeuCau
      : yeuCau.nguon === "DANG_KY_CHO"
        ? yeuCau.maDangKy
        : null;

  const xacNhan = () => {
    const daGui = thaoTac.gui({
      ...yeuCau,
      dsThietBi: dsThietBi.map(thanhThietBiGiao),
    });
    if (daGui) {
      setLoi(null);
      setPhieuDangMuon(null);
    }
  };
  const baoLoiTai = (e: unknown) => {
    setDangKiemTra(false);
    setLoi(
      laApiError(e)
        ? thongBaoTheoLoi(e)
        : { tong: "danger", noiDung: TD.CHUA_BIET_KET_QUA_LAP },
    );
  };
  const kiemTraPhieuCuaSV = () => {
    // Banner không vô hiệu được nút hành động: chặn bấm lặp ở đây.
    if (dangKiemTra) return;
    setDangKiemTra(true);
    setLoi(null);
    taiPhieuCuaSV(svNguon.maSV).then((trang) => {
      setPhieuDangMuon(trang);
      setDangKiemTra(false);
      // Chỉ mở khóa khi chắc chắn chưa có phiếu; có phiếu thì NV quyết định ở khối kết quả.
      if (trang.danhSach.length === 0) thaoTac.xacNhanDaKiemTra();
    }, baoLoiTai);
  };
  const moPhieu = (maPhieu: string) => {
    if (dangKiemTra) return;
    setDangKiemTra(true);
    taiChiTiet(maPhieu).then((phieu) => {
      setDangKiemTra(false);
      ghiNhanPhieuDaLap(phieu);
      if (conGan.current) router.push(TUYEN_BUOC[3]);
    }, baoLoiTai);
  };
  const choLapLai = () => {
    setPhieuDangMuon(null);
    thaoTac.xacNhanDaKiemTra();
  };

  const chonLaiNguon = () => {
    danhDauQuayLai();
    router.push(TUYEN_BUOC[1]);
  };

  return (
    <>
      {thaoTac.chuaBietKetQua && phieuDangMuon === null ? (
        <Banner
          tong="warning"
          hanhDong={{
            nhan: dangKiemTra
              ? "Đang kiểm tra"
              : "Kiểm tra phiếu của sinh viên",
            onClick: kiemTraPhieuCuaSV,
          }}
        >
          {TD.CHUA_BIET_KET_QUA_LAP}
        </Banner>
      ) : null}
      {phieuDangMuon !== null && phieuDangMuon.danhSach.length === 0 ? (
        <Banner tong="info" tieuDe="Phiếu đang mượn của sinh viên">
          {TD.KHONG_CO_PHIEU_DANG_MUON}
        </Banner>
      ) : null}
      {phieuDangMuon !== null && phieuDangMuon.danhSach.length > 0 ? (
        <Banner
          tong="warning"
          tieuDe="Sinh viên đang có phiếu mượn"
          hanhDong={{ nhan: TD.KHONG_PHAI_PHIEU_VUA_LAP, onClick: choLapLai }}
        >
          <p>{TD.CO_PHIEU_DANG_MUON}</p>
          <ul className="flex flex-col gap-1">
            {phieuDangMuon.danhSach.map((p) => (
              <li key={p.maPhieu} className="flex items-center gap-3">
                <span>
                  <span className="type-code">{p.maPhieu}</span> · mượn lúc{" "}
                  {formatNgayGio(p.ngayGioMuon)}
                </span>
                <Button
                  bienThe="tertiary"
                  kichThuoc="sm"
                  onClick={() => moPhieu(p.maPhieu)}
                >
                  Mở phiếu {p.maPhieu}
                </Button>
              </li>
            ))}
          </ul>
        </Banner>
      ) : null}
      {loi !== null ? (
        <Banner
          tong={loi.tong}
          {...(loi.traceId !== undefined ? { traceId: loi.traceId } : {})}
          {...(loi.chonLaiNguon === true
            ? { hanhDong: { nhan: "Chọn lại nguồn", onClick: chonLaiNguon } }
            : {})}
        >
          {loi.noiDung}
        </Banner>
      ) : null}
      {children}

      <div className="sticky bottom-0 flex flex-col gap-2 border-t border-border-subtle bg-surface-default py-4">
        {!banNhap.coThietBi ? (
          <p className="type-caption text-text-secondary">
            {TD.CHUA_CO_THIET_BI_NGAN}
          </p>
        ) : null}
        {banNhap.dsThieuMoTa.length > 0 ? (
          <p className="type-caption text-text-secondary">
            Còn thiếu mô tả: {banNhap.dsThieuMoTa.join(", ")}
          </p>
        ) : null}
        {banNhap.dsAnhChuaXong.length > 0 ? (
          <p className="type-caption text-text-secondary">
            Còn ảnh đang tải hoặc lỗi chưa gỡ:{" "}
            {banNhap.dsAnhChuaXong.join(", ")}
          </p>
        ) : null}
        <div className="flex justify-end">
          <Button
            bienThe="primary"
            disabled={!sanSang || thaoTac.biKhoa}
            onClick={() => {
              setLoi(null);
              setMoHop(true);
            }}
          >
            Lập phiếu mượn
          </Button>
        </div>
      </div>

      {moHop ? (
        <ConfirmDialog
          open
          tieuDe="Lập phiếu mượn"
          tomTat={
            <div className="flex flex-col gap-2">
              <p>
                Sinh viên: <span className="type-code">{svNguon.maSV}</span> ·{" "}
                {svNguon.hoTen}
              </p>
              <p>
                Nguồn: {nhanTrangThai("NGUON_GIAO", yeuCau.nguon)}
                {maChungTu !== null ? (
                  <>
                    {" "}
                    <span className="type-code">{maChungTu}</span>
                  </>
                ) : null}
              </p>
              <ul className="flex flex-col gap-1">
                {dsThietBi.map((tb) => (
                  <li key={tb.thietBi.maThietBi}>
                    <span className="type-code">{tb.thietBi.maThietBi}</span> ·{" "}
                    {tb.thietBi.tenThietBi} · tình trạng: {tb.moTa.trim()}
                  </li>
                ))}
              </ul>
            </div>
          }
          heQua="Thiết bị chuyển Đang được mượn, giữ chỗ được giải phóng và nguồn chuyển Đã nhận. Hạn trả do hệ thống tính."
          nhanXacNhan="Lập phiếu mượn"
          bienThe="primary"
          dangXuLy={thaoTac.dangGui}
          onXacNhan={xacNhan}
          onDong={() => setMoHop(false)}
        />
      ) : null}
    </>
  );
}
