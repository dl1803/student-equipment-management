"use client";

// Hộp Cấp quyền phòng — SCR-QT-09 (UI-Screens 7.9; UF-QT-03; DS 9.2; Wireframes P-04). Sở hữu: Long.
// - Chọn tập phòng bằng SelectNhieu (CMP-06 chọn nhiều). Lưu THAY THẾ TOÀN BỘ danh sách phòng của
//   nhân viên (PUT .../quyen-phong), kể cả danh sách trống (thu hồi hết). Lưu mở hộp xác nhận
//   (ĐX-UF-05); thao tác ghi gửi ở hộp xác nhận.
// - Nguồn phòng: GET /quan-tri/phong-thiet-bi tải đủ mọi trang. Phòng nhân viên đang có mà nguồn
//   chưa có (đang tải, lỗi, thiếu mục) vẫn nằm trong danh sách chọn để không âm thầm mất quyền.
// - Mọi lỗi của thao tác lưu đóng hộp xác nhận và hiện ở biểu mẫu, nơi người dùng sửa được.
//   409 XUNG_DOT_CAP_NHAT: nạp danh sách phòng mới nhất vào ô chọn. 404: màn hình báo và tải lại.
//   Mất kết nối: chưa xác định được kết quả, khóa Lưu cho tới khi Kiểm tra lại (FA 3.11).
import { useState } from "react";
import { laChuaBietKetQua, type ApiError } from "@/shared/api/apiError";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { Dialog } from "@/shared/components/Dialog";
import { FormField } from "@/shared/components/FormField";
import { KeyValueList } from "@/shared/components/KeyValueList";
import {
  SelectNhieu,
  type LuaChonNhieu,
} from "@/shared/components/SelectNhieu";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { thongBaoTheoLoi, type ThongBao } from "@/shared/labels/thongDiepLoi";
import type { NhanVien, PhongThietBi } from "../api";
import { useCapNhatQuyenPhongMutation, useTatCaPhongQuery } from "../hooks";
import { THONG_DIEP_NHAN_VIEN, daCapNhatQuyenPhong } from "../thongDiep";

const luaChonPhong = (p: PhongThietBi): LuaChonNhieu => ({
  giaTri: p.maPhong,
  nhan: p.tenPhong,
  moTa: p.coSo,
});

/** Thêm các mục đang gán vào cuối nguồn lựa chọn nếu nguồn chưa có (đang tải, lỗi, hoặc thiếu mục). */
function gopMucHienTai(
  nguon: ReadonlyArray<LuaChonNhieu>,
  hienTai: ReadonlyArray<LuaChonNhieu>,
): LuaChonNhieu[] {
  const daCo = new Set(nguon.map((lc) => lc.giaTri));
  return [...nguon, ...hienTai.filter((lc) => !daCo.has(lc.giaTri))];
}

export type NhanVienQuyenPhongDialogProps = {
  nhanVien: NhanVien;
  onDong: () => void;
  /** Lưu thành công: màn hình đóng hộp và hiện thông báo. */
  onXong: (thongBao: ThongBao) => void;
  /** Tải lại danh sách và tìm nhân viên trong trang hiện tại; null nếu tải thất bại hoặc không thấy. */
  layBanMoiNhat: (maNguoiDung: string) => Promise<NhanVien | null>;
  /** Tải lại danh sách; true nếu tải thành công. */
  taiLaiDanhSach: () => Promise<boolean>;
  /** Máy chủ trả 404: màn hình báo và đóng hộp. */
  onKhongConTonTai: () => void;
};

export function NhanVienQuyenPhongDialog({
  nhanVien,
  onDong,
  onXong,
  layBanMoiNhat,
  taiLaiDanhSach,
  onKhongConTonTai,
}: NhanVienQuyenPhongDialogProps) {
  const nguon = useTatCaPhongQuery();
  // Phòng nhân viên đang được cấp; đổi khi nạp lại sau xung đột cập nhật.
  const [dsPhongHienTai, setDsPhongHienTai] = useState<PhongThietBi[]>(
    nhanVien.dsPhong,
  );
  const [daChon, setDaChon] = useState<string[]>(() =>
    nhanVien.dsPhong.map((p) => p.maPhong),
  );
  const [xacNhan, setXacNhan] = useState(false);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);
  const [loiKhongGan, setLoiKhongGan] = useState<string[]>([]);

  const dsLuaChon = gopMucHienTai(
    (nguon.data ?? []).map(luaChonPhong),
    dsPhongHienTai.map(luaChonPhong),
  );

  async function xuLyLoi(loi: ApiError) {
    setXacNhan(false);
    if (laChuaBietKetQua(loi)) return; // useThaoTacGhi giữ khóa và hiện nhánh chưa biết kết quả.
    if (loi.maLoi === "DU_LIEU_KHONG_HOP_LE") {
      // Chỉ có một trường (dsMaPhong, mảng): hiện mọi lý do ở đầu biểu mẫu (DS 9.1).
      const dsLyDo = Object.values(loi.errors ?? {}).flat();
      if (dsLyDo.length > 0) setLoiKhongGan(dsLyDo);
      else setThongBao(thongBaoTheoLoi(loi));
      return;
    }
    if (loi.maLoi === "XUNG_DOT_CAP_NHAT") {
      const banMoi = await layBanMoiNhat(nhanVien.maNguoiDung);
      if (banMoi === null) {
        // Không thấy trong trang hiện tại chưa chắc đã bị xóa: giữ lựa chọn đang có.
        setThongBao({
          tong: "warning",
          noiDung: THONG_DIEP_NHAN_VIEN.XUNG_DOT_KHONG_NAP,
        });
        return;
      }
      setDsPhongHienTai(banMoi.dsPhong);
      setDaChon(banMoi.dsPhong.map((p) => p.maPhong));
      setThongBao({ tong: "warning", noiDung: THONG_DIEP_NHAN_VIEN.XUNG_DOT });
      return;
    }
    if (loi.maLoi === "KHONG_TIM_THAY") {
      onKhongConTonTai();
      return;
    }
    setThongBao(thongBaoTheoLoi(loi));
  }

  const mutation = useCapNhatQuyenPhongMutation({
    onSuccess: (daLuu) =>
      onXong({
        tong: "success",
        noiDung: daCapNhatQuyenPhong(daLuu.tenDangNhap),
      }),
    onError: (loi) => void xuLyLoi(loi),
  });
  const thaoTac = useThaoTacGhi(mutation);

  // Lưu ở biểu mẫu chỉ mở hộp xác nhận; thao tác ghi gửi ở hộp xác nhận (ĐX-UF-05).
  const luu = () => {
    setThongBao(null);
    setLoiKhongGan([]);
    setXacNhan(true);
  };

  // Tải lại thất bại thì giữ trạng thái chưa biết kết quả để người dùng kiểm tra lại sau.
  const kiemTraLai = async () => {
    if (await taiLaiDanhSach()) thaoTac.xacNhanDaKiemTra();
  };

  const tenPhongDaChon =
    daChon.length === 0
      ? THONG_DIEP_NHAN_VIEN.CHUA_CAP_PHONG
      : daChon
          .map((ma) => dsLuaChon.find((lc) => lc.giaTri === ma)?.nhan ?? ma)
          .join(", ");

  return (
    <>
      <Dialog
        open
        tieuDe="Cấp quyền phòng"
        kichThuoc="md"
        khoaDong={thaoTac.dangGui}
        onDong={onDong}
        hangNut={
          <>
            <Button onClick={onDong} disabled={thaoTac.dangGui}>
              Hủy
            </Button>
            <Button
              bienThe="primary"
              onClick={luu}
              disabled={thaoTac.chuaBietKetQua}
            >
              Lưu
            </Button>
          </>
        }
      >
        {thaoTac.chuaBietKetQua ? (
          <Banner
            tong="warning"
            hanhDong={{
              nhan: "Kiểm tra lại",
              onClick: () => void kiemTraLai(),
            }}
          >
            {THONG_DIEP_NHAN_VIEN.CHUA_BIET_KET_QUA_QUYEN_PHONG}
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
        {loiKhongGan.length > 0 ? (
          <Banner tong="danger" dsLyDo={loiKhongGan} />
        ) : null}
        <KeyValueList
          dsDong={[
            { ten: "Tên đăng nhập", giaTri: nhanVien.tenDangNhap },
            { ten: "Họ tên", giaTri: nhanVien.hoTen },
          ]}
        />
        <form
          noValidate
          onSubmit={(suKien) => suKien.preventDefault()}
          className="flex flex-col gap-field"
        >
          <FormField
            id="dsMaPhong"
            nhan="Phòng được cấp quyền"
            moTa="Bỏ chọn hết để thu hồi toàn bộ quyền phòng"
          >
            {(tt) => (
              <SelectNhieu
                {...tt}
                dsLuaChon={dsLuaChon}
                giaTri={daChon}
                onChange={setDaChon}
                tomTat={(n) => `${n} phòng đã chọn`}
                goiY="Chọn phòng"
                dangTaiLuaChon={nguon.isPending}
                {...(nguon.data === undefined && nguon.isError
                  ? {
                      loiTaiLuaChon: { onThuLai: () => void nguon.refetch() },
                    }
                  : {})}
              />
            )}
          </FormField>
        </form>
      </Dialog>
      <ConfirmDialog
        open={xacNhan}
        tieuDe="Lưu quyền phòng"
        tomTat={
          <KeyValueList
            dsDong={[
              { ten: "Tên đăng nhập", giaTri: nhanVien.tenDangNhap },
              { ten: "Phòng được cấp", giaTri: tenPhongDaChon },
            ]}
          />
        }
        heQua={
          <>
            <p>{THONG_DIEP_NHAN_VIEN.HE_QUA_QUYEN_PHONG}</p>
            {daChon.length === 0 ? (
              <p>{THONG_DIEP_NHAN_VIEN.HE_QUA_QUYEN_PHONG_TRONG}</p>
            ) : null}
          </>
        }
        nhanXacNhan="Lưu quyền phòng"
        bienThe="primary"
        dangXuLy={thaoTac.dangGui}
        onXacNhan={() =>
          thaoTac.gui({
            maNguoiDung: nhanVien.maNguoiDung,
            yeuCau: { dsMaPhong: daChon },
          })
        }
        onDong={() => setXacNhan(false)}
      />
    </>
  );
}
