// Kết quả kiểm tra nguồn ở SCR-NV-05 (UI-Screens 6.5; Wireframes SCR-NV-05). Sở hữu: Thịnh.
// Hiển thị nguyên giá trị máy chủ trả: kết luận hopLe, lý do (thongDiep), SV của nguồn, phòng, loại và
// số lượng cần giao, vị trí lấy hàng. Cảnh báo khi SV của nguồn khác thẻ đã quét (ĐX-UI-14, CMP-24 tông
// warning); trong khi G1 còn mở, kèm câu nhắc không tiếp tục được.
import type { KetQuaKiemTraNguon, ViTriLayHang } from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Card } from "@/shared/components/Card";
import { DataTable } from "@/shared/components/DataTable";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { THONG_DIEP_GIAO_THIET_BI } from "../thongDiep";

export function KetQuaKiemTraNguonView({
  ketQua,
  svKhacThe,
}: {
  ketQua: KetQuaKiemTraNguon;
  svKhacThe: boolean;
}) {
  const { sinhVien } = ketQua;
  return (
    <Card bienThe="TINH" tieuDe="Kết quả kiểm tra nguồn">
      <div className="flex flex-col gap-4">
        <Banner
          tong={ketQua.hopLe ? "success" : "danger"}
          ketLuan={ketQua.hopLe ? "HOP_LE" : "KHONG_HOP_LE"}
          dsLyDo={ketQua.dsLyDo.map((lyDo) => lyDo.thongDiep)}
        />
        {svKhacThe ? (
          <Banner
            tong="warning"
            tieuDe={THONG_DIEP_GIAO_THIET_BI.SV_NGUON_KHAC}
          >
            {THONG_DIEP_GIAO_THIET_BI.CHAN_G1}
          </Banner>
        ) : null}
        <KeyValueList
          dsDong={[
            {
              ten: "Sinh viên của nguồn",
              giaTri: [sinhVien.maSV, sinhVien.hoTen, sinhVien.lop]
                .filter((x) => x != null && x !== "")
                .join(" · "),
            },
            { ten: "Phòng", giaTri: ketQua.tenPhong },
            {
              ten: "Cần giao",
              giaTri: ketQua.dsLoaiVaSoLuong
                .map((l) => `${l.tenLoai} × ${l.soLuong}`)
                .join(", "),
            },
          ]}
        />
        {ketQua.dsViTriLayHang.length > 0 ? (
          <DataTable<ViTriLayHang>
            tieuDe="Vị trí lấy hàng"
            dsCot={[
              { khoa: "tenLoai", tieuDe: "Loại", hienThi: (d) => d.tenLoai },
              { khoa: "tenPhong", tieuDe: "Phòng", hienThi: (d) => d.tenPhong },
              {
                khoa: "viTri",
                tieuDe: "Kệ / tủ",
                hienThi: (d) =>
                  d.viTriKe == null && d.viTriTu == null
                    ? THONG_DIEP_GIAO_THIET_BI.CHUA_GHI_VI_TRI
                    : [
                        d.viTriKe != null ? `Kệ ${d.viTriKe}` : null,
                        d.viTriTu != null ? `Tủ ${d.viTriTu}` : null,
                      ]
                        .filter((x) => x !== null)
                        .join(" · "),
              },
              {
                khoa: "soThietBiSanSang",
                tieuDe: "Sẵn sàng",
                canLe: "right",
                hienThi: (d) => d.soThietBiSanSang,
              },
            ]}
            dsDong={ketQua.dsViTriLayHang}
            khoaDong={(d) =>
              `${d.maLoai}-${d.tenPhong}-${d.viTriKe ?? ""}-${d.viTriTu ?? ""}`
            }
          />
        ) : null}
      </div>
    </Card>
  );
}
