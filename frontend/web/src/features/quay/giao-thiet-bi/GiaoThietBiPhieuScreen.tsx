"use client";

// SCR-NV-07 Giao thiết bị, bước 4: Phiếu mượn vừa lập (UI-Screens 6.7; UF-NV-02 bước 10). Sở hữu: Thịnh.
// D13-T: khung, điều kiện vào; D16-T: nội dung.
// - Chỉ xem, không sửa. Dữ liệu là phản hồi POST /quay/phieu-muon đã lưu trong ngữ cảnh.
// - Mã SV lấy từ `maSV` của phiếu trả về. Họ tên chỉ ghép từ SV của nguồn đã kiểm tra khi mã khớp;
//   không ghép tên từ thẻ đã quét.
// - Hạn trả do hệ thống tính; client chỉ định dạng.
// - Giao cho sinh viên khác: đặt lại luồng, về bước 1 trống. Về trang chủ: SCR-NV-01.
import { useRouter } from "next/navigation";
import type { ChiTietPhieuMuon } from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { DataTable } from "@/shared/components/DataTable";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { formatNgayGio } from "@/shared/format/formatThoiGian";
import { BAN_DO_TUYEN } from "@/shared/tuyen/banDoTuyen";
import { useBaoVeBuoc } from "./baoVeBuoc";
import { KhungBuocGiao } from "./components/KhungBuocGiao";
import { useLuongGiaoThietBi } from "./LuongGiaoThietBi";
import { TUYEN_BUOC } from "./tuyenBuoc";

export function GiaoThietBiPhieuScreen() {
  const duocHienThi = useBaoVeBuoc(4);
  if (!duocHienThi) return null;
  return (
    <KhungBuocGiao buoc={4}>
      <ManHinhPhieu />
    </KhungBuocGiao>
  );
}

function ManHinhPhieu() {
  const router = useRouter();
  const { phieuDaLap: phieu, nguon, datLai } = useLuongGiaoThietBi();
  if (phieu === null) return null;

  const svNguon = nguon?.ketQua.sinhVien;
  const hoTen =
    svNguon !== undefined && svNguon.maSV === phieu.maSV ? svNguon.hoTen : null;

  const giaoChoSVKhac = () => {
    datLai();
    router.push(TUYEN_BUOC[0]);
  };

  return (
    <>
      <Banner tong="success" tieuDe={`Đã lập phiếu mượn ${phieu.maPhieu}`} />
      <KeyValueList
        dsDong={[
          { ten: "Mã phiếu", giaTri: phieu.maPhieu, laMa: true },
          {
            ten: "Sinh viên",
            giaTri: hoTen !== null ? `${phieu.maSV} · ${hoTen}` : phieu.maSV,
          },
          { ten: "Ngày giờ mượn", giaTri: formatNgayGio(phieu.ngayGioMuon) },
          { ten: "Hẹn trả", giaTri: formatNgayGio(phieu.ngayGioHenTra) },
          {
            ten: "Trạng thái",
            giaTri: <StatusBadge ho="PHIEU_MUON" ma={phieu.trangThai} />,
          },
        ]}
      />
      <DataTable<ChiTietPhieuMuon>
        tieuDe="Thiết bị trong phiếu mượn"
        dsCot={[
          {
            khoa: "maThietBi",
            tieuDe: "Mã thiết bị",
            khongXuongDong: true,
            hienThi: (d) => <span className="type-code">{d.maThietBi}</span>,
          },
          {
            khoa: "tenThietBi",
            tieuDe: "Tên thiết bị",
            hienThi: (d) => d.tenThietBi,
          },
          { khoa: "tenLoai", tieuDe: "Loại", hienThi: (d) => d.tenLoai },
          {
            khoa: "tinhTrangBanDau",
            tieuDe: "Tình trạng ban đầu",
            hienThi: (d) => d.tinhTrangBanDau,
          },
        ]}
        dsDong={phieu.dsChiTiet}
        khoaDong={(d) => d.maChiTiet}
      />
      <div className="flex justify-end gap-actions">
        <Button onClick={() => router.push(BAN_DO_TUYEN["SCR-NV-01"].tuyen)}>
          Về trang chủ
        </Button>
        <Button bienThe="primary" onClick={giaoChoSVKhac}>
          Giao cho sinh viên khác
        </Button>
      </div>
    </>
  );
}
