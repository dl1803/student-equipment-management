// Thẻ quy định mượn của một nhóm sinh viên — SCR-QT-05 (UI-Screens 7.5; Wireframes SCR-QT-05).
// Sở hữu: Long. Chỉ hiển thị giá trị máy chủ trả về; không tính, không sắp xếp lại (FA 3.10).
import { Button } from "@/shared/components/Button";
import { Card } from "@/shared/components/Card";
import { KeyValueList } from "@/shared/components/KeyValueList";
import type { QuyDinhNhom } from "../api";

export type TheQuyDinhNhomProps = {
  nhom: QuyDinhNhom;
  onSua: () => void;
};

export function TheQuyDinhNhom({ nhom, onSua }: TheQuyDinhNhomProps) {
  return (
    <Card bienThe="TINH" tieuDe={`Nhóm: ${nhom.tenNhom}`}>
      <KeyValueList
        dsDong={[
          { ten: "Số thiết bị tối đa", giaTri: nhom.soThietBiToiDa },
          {
            ten: "Thời gian mượn tối đa",
            giaTri: `${nhom.thoiGianMuonToiDaGio} giờ`,
          },
          {
            ten: "Ngoại lệ theo loại",
            giaTri:
              nhom.dsNgoaiLeTheoLoai.length === 0 ? null : (
                <ul className="flex flex-col gap-1">
                  {nhom.dsNgoaiLeTheoLoai.map((ngoaiLe) => (
                    <li key={ngoaiLe.maLoai}>
                      {ngoaiLe.tenLoai} · {ngoaiLe.thoiGianMuonToiDaGio} giờ
                    </li>
                  ))}
                </ul>
              ),
            giaTriThieu: "Không có ngoại lệ",
          },
        ]}
      />
      <div className="flex justify-end">
        <Button
          onClick={onSua}
          aria-label={`Sửa quy định nhóm ${nhom.tenNhom}`}
        >
          Sửa
        </Button>
      </div>
    </Card>
  );
}
