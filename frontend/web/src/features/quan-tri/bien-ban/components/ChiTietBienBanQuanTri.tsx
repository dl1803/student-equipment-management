"use client";

// Khối Chi tiết biên bản ngay dưới bảng của SCR-QT-10 (UI-Screens 7.10; ĐX-WF-16; UF-QT-04). Sở hữu: Thịnh.
// - Hủy biên bản: bật với Chưa nộp, Đã nộp. Điều chỉnh: bật chỉ với Chưa nộp; chỉ sửa số tiền của
//   khoản đã có (số nguyên không âm), không thêm/xóa khoản; chỉ gửi khoản có số tiền đổi (khoản không
//   nêu giữ nguyên). Tổng tiền do máy chủ tính lại, client không cộng.
// - Cả hai qua hộp xác nhận (ĐX-UF-05); hộp Hủy nêu hệ quả về quyền mượn. Không có ô lý do (hợp đồng
//   không có trường này).
// - 409 TRANG_THAI_KHONG_HOP_LE / XUNG_DOT_CAP_NHAT: tải lại, hiển thị trạng thái mới, không thực hiện
//   (E1). Mất phản hồi: khóa tới khi tải lại danh sách thành công (FA 3.11).
import { useState } from "react";
import { useForm } from "react-hook-form";
import { laChuaBietKetQua, type ApiError } from "@/shared/api/apiError";
import type { BienBanViPham, KhoanDieuChinh } from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { Card } from "@/shared/components/Card";
import { ConfirmDialog } from "@/shared/components/ConfirmDialog";
import { FormField } from "@/shared/components/FormField";
import { KeyValueList } from "@/shared/components/KeyValueList";
import { StatusBadge } from "@/shared/components/StatusBadge";
import { TextField } from "@/shared/components/TextField";
import { formatTien } from "@/shared/format/formatSo";
import { formatNgayGio } from "@/shared/format/formatThoiGian";
import { useThaoTacGhi } from "@/shared/hooks/useThaoTacGhi";
import { nhanTrangThai } from "@/shared/labels/trangThai";
import {
  THONG_DIEP_LOI_CHUNG,
  thongBaoTheoLoi,
  type ThongBao,
} from "@/shared/labels/thongDiepLoi";
import { useDieuChinhBienBanMutation, useHuyBienBanMutation } from "../hooks";

type GiaTriDieuChinh = { dsSoTien: string[] };

const MAU_SO_NGUYEN_KHONG_AM = /^\d+$/;

/** Bắt buộc nhập; số nguyên không âm (KhoanDieuChinh.soTien: integer int64, minimum 0). */
function kiemTraSoTien(giaTri: string): true | string {
  const chuoi = giaTri.trim();
  if (chuoi === "") return "Nhập số tiền";
  if (
    !MAU_SO_NGUYEN_KHONG_AM.test(chuoi) ||
    !Number.isSafeInteger(Number(chuoi))
  )
    return "Số tiền là số nguyên không âm (VNĐ)";
  return true;
}

type HopDangMo =
  { loai: "HUY" } | { loai: "DIEU_CHINH"; dsKhoan: KhoanDieuChinh[] };

export type ChiTietBienBanQuanTriProps = {
  bienBan: BienBanViPham;
  /** Kết quả thao tác hiển thị ở đầu màn hình. */
  onKetQua: (thongBao: ThongBao) => void;
  /** Tải lại danh sách; true nếu thành công. */
  taiLaiDanhSach: () => Promise<boolean>;
};

export function ChiTietBienBanQuanTri({
  bienBan,
  onKetQua,
  taiLaiDanhSach,
}: ChiTietBienBanQuanTriProps) {
  const [dangDieuChinh, setDangDieuChinh] = useState(false);
  const [hop, setHop] = useState<HopDangMo | null>(null);
  const [loi, setLoi] = useState<ThongBao | null>(null);
  const [dsLyDo, setDsLyDo] = useState<string[]>([]);
  const form = useForm<GiaTriDieuChinh>({
    defaultValues: { dsSoTien: bienBan.dsChiTiet.map((c) => String(c.soTien)) },
  });
  const loiTruong = form.formState.errors.dsSoTien;

  const xuLyLoi = (e: ApiError) => {
    setHop(null);
    if (laChuaBietKetQua(e)) return; // useThaoTacGhi giữ khóa; banner Tải lại danh sách.
    if (
      e.maLoi === "TRANG_THAI_KHONG_HOP_LE" ||
      e.maLoi === "XUNG_DOT_CAP_NHAT"
    ) {
      setDangDieuChinh(false);
      void taiLaiDanhSach().then((ok) =>
        onKetQua(
          ok
            ? {
                tong: "warning",
                noiDung: `Biên bản ${bienBan.maBienBan} vừa được thay đổi nên thao tác không thực hiện. Danh sách đã tải lại theo trạng thái mới.`,
              }
            : { tong: "danger", noiDung: THONG_DIEP_LOI_CHUNG.MANG },
        ),
      );
      return;
    }
    if (e.maLoi === "KHONG_TIM_THAY") {
      setDangDieuChinh(false);
      void taiLaiDanhSach();
      onKetQua({
        tong: "warning",
        noiDung: `Không tìm thấy biên bản ${bienBan.maBienBan}. Danh sách đã tải lại.`,
      });
      return;
    }
    if (e.maLoi === "DU_LIEU_KHONG_HOP_LE") {
      // Máy chủ có thể trả 400 không kèm errors: hiện detail (chỉ hiển thị, không phân nhánh, FC 5.5).
      const theoTruong = Object.values(e.errors ?? {}).flat();
      setDsLyDo(
        theoTruong.length > 0
          ? theoTruong
          : [e.detail ?? "Dữ liệu điều chỉnh không hợp lệ."],
      );
      return;
    }
    setLoi(thongBaoTheoLoi(e));
  };

  const huy = useThaoTacGhi(
    useHuyBienBanMutation({
      onThanhCong: (bb) => {
        setHop(null);
        onKetQua({
          tong: "success",
          noiDung: `Đã hủy biên bản ${bb.maBienBan}. Biên bản không còn tính là chưa nộp; hệ thống đã xét lại quyền mượn của sinh viên ${bb.maSV}.`,
        });
      },
      onLoi: xuLyLoi,
    }),
  );
  const dieuChinh = useThaoTacGhi(
    useDieuChinhBienBanMutation({
      onThanhCong: (bb) => {
        setHop(null);
        setDangDieuChinh(false);
        onKetQua({
          tong: "success",
          noiDung: `Đã điều chỉnh biên bản ${bb.maBienBan}. Tổng tiền do hệ thống tính lại: ${formatTien(bb.tongTien)}.`,
        });
      },
      onLoi: xuLyLoi,
    }),
  );
  const biKhoa = huy.biKhoa || dieuChinh.biKhoa;
  const chuaBietKetQua = huy.chuaBietKetQua || dieuChinh.chuaBietKetQua;
  const choPhepHuy =
    bienBan.trangThai === "CHUA_NOP" || bienBan.trangThai === "DA_NOP";
  const choPhepDieuChinh = bienBan.trangThai === "CHUA_NOP";

  const xoaLoi = () => {
    setLoi(null);
    setDsLyDo([]);
  };

  const batDauDieuChinh = () => {
    xoaLoi();
    form.reset({
      dsSoTien: bienBan.dsChiTiet.map((c) => String(c.soTien)),
    });
    setDangDieuChinh(true);
  };

  const luuDieuChinh = () => {
    xoaLoi();
    void form.handleSubmit(({ dsSoTien }) => {
      const dsKhoan: KhoanDieuChinh[] = [];
      bienBan.dsChiTiet.forEach((c, i) => {
        const moi = Number((dsSoTien[i] ?? "").trim());
        if (moi !== c.soTien)
          dsKhoan.push({
            maThietBi: c.maThietBi,
            loaiViPham: c.loaiViPham,
            soTien: moi,
          });
      });
      if (dsKhoan.length === 0) {
        setDsLyDo(["Chưa có khoản nào thay đổi số tiền."]);
        return;
      }
      setHop({ loai: "DIEU_CHINH", dsKhoan });
    })();
  };

  const kiemTraLai = async () => {
    if (!(await taiLaiDanhSach())) return;
    huy.xacNhanDaKiemTra();
    dieuChinh.xacNhanDaKiemTra();
    setDangDieuChinh(false);
  };

  return (
    <Card bienThe="TINH" tieuDe="Chi tiết biên bản">
      {chuaBietKetQua ? (
        <Banner
          tong="warning"
          hanhDong={{
            nhan: "Tải lại danh sách",
            onClick: () => void kiemTraLai(),
          }}
        >
          {THONG_DIEP_LOI_CHUNG.CHUA_BIET_KET_QUA}: tải lại danh sách để xem
          trạng thái và số tiền hiện tại của biên bản trước khi thao tác lại.
        </Banner>
      ) : null}
      {loi !== null ? (
        <Banner
          tong={loi.tong}
          {...(loi.traceId !== undefined ? { traceId: loi.traceId } : {})}
        >
          {loi.noiDung}
        </Banner>
      ) : null}
      {dsLyDo.length > 0 ? <Banner tong="danger" dsLyDo={dsLyDo} /> : null}
      <KeyValueList
        dsDong={[
          {
            ten: "Biên bản",
            giaTri: <span className="type-code">{bienBan.maBienBan}</span>,
          },
          {
            ten: "Phiếu mượn",
            giaTri: <span className="type-code">{bienBan.maPhieuMuon}</span>,
          },
          { ten: "Mã số SV", giaTri: bienBan.maSV },
          { ten: "Ngày lập", giaTri: formatNgayGio(bienBan.ngayLap) },
          {
            ten: "Trạng thái",
            giaTri: <StatusBadge ho="BIEN_BAN" ma={bienBan.trangThai} />,
          },
          ...(bienBan.trangThai === "DA_NOP"
            ? [{ ten: "Nộp lúc", giaTri: formatNgayGio(bienBan.thoiDiemNop) }]
            : []),
        ]}
      />
      <form
        noValidate
        onSubmit={(suKien) => suKien.preventDefault()}
        aria-label={`Các khoản của biên bản ${bienBan.maBienBan}`}
      >
        <ul className="flex flex-col gap-2">
          {bienBan.dsChiTiet.map((c, i) => (
            <li
              key={`${c.maThietBi}|${c.loaiViPham}`}
              className="flex flex-wrap items-center gap-3"
            >
              <span className="type-code">{c.maThietBi}</span>
              <StatusBadge ho="LOAI_VI_PHAM" ma={c.loaiViPham} />
              {c.soNgayTre != null ? <span>{c.soNgayTre} ngày trễ</span> : null}
              {dangDieuChinh ? (
                <FormField
                  id={`soTien-${i}`}
                  nhan={`Số tiền ${c.maThietBi} · ${nhanTrangThai("LOAI_VI_PHAM", c.loaiViPham)}`}
                  batBuoc
                  {...(loiTruong?.[i]?.message !== undefined
                    ? { loi: loiTruong[i].message }
                    : {})}
                >
                  {(tt) => (
                    <TextField
                      {...tt}
                      {...form.register(`dsSoTien.${i}`, {
                        validate: kiemTraSoTien,
                      })}
                      inputMode="numeric"
                      hauTo="VNĐ"
                      autoComplete="off"
                    />
                  )}
                </FormField>
              ) : (
                <span>{formatTien(c.soTien)}</span>
              )}
            </li>
          ))}
        </ul>
      </form>
      <p className="type-body text-text-primary">
        Tổng tiền: {formatTien(bienBan.tongTien)}
        {dangDieuChinh ? (
          <span className="text-text-secondary">
            {" "}
            (hệ thống tính lại sau khi lưu)
          </span>
        ) : null}
      </p>
      <div className="flex justify-end gap-actions">
        {dangDieuChinh ? (
          <>
            <Button
              onClick={() => {
                xoaLoi();
                setDangDieuChinh(false);
              }}
              disabled={dieuChinh.dangGui}
            >
              Bỏ điều chỉnh
            </Button>
            <Button bienThe="primary" onClick={luuDieuChinh} disabled={biKhoa}>
              Lưu điều chỉnh
            </Button>
          </>
        ) : (
          <>
            <Button
              bienThe="destructive"
              onClick={() => {
                xoaLoi();
                setHop({ loai: "HUY" });
              }}
              disabled={!choPhepHuy || biKhoa}
            >
              Hủy biên bản
            </Button>
            <Button
              bienThe="primary"
              onClick={batDauDieuChinh}
              disabled={!choPhepDieuChinh || biKhoa}
            >
              Điều chỉnh
            </Button>
          </>
        )}
      </div>

      <ConfirmDialog
        open={hop?.loai === "HUY"}
        tieuDe="Hủy biên bản"
        tomTat={
          <p>
            Biên bản <span className="type-code">{bienBan.maBienBan}</span> ·
            sinh viên {bienBan.maSV} · {formatTien(bienBan.tongTien)}
          </p>
        }
        heQua="Biên bản chuyển Đã hủy và không còn tính là chưa nộp. Hệ thống xét lại việc mở khóa quyền mượn của sinh viên; nhật ký ghi giá trị trước và sau."
        nhanXacNhan="Hủy biên bản"
        bienThe="destructive"
        dangXuLy={huy.dangGui}
        onXacNhan={() => huy.gui(bienBan.maBienBan)}
        onDong={() => setHop(null)}
      />
      <ConfirmDialog
        open={hop?.loai === "DIEU_CHINH"}
        tieuDe="Điều chỉnh biên bản"
        tomTat={
          hop?.loai === "DIEU_CHINH" ? (
            <ul className="flex flex-col gap-1">
              {hop.dsKhoan.map((k) => {
                const cu = bienBan.dsChiTiet.find(
                  (c) =>
                    c.maThietBi === k.maThietBi &&
                    c.loaiViPham === k.loaiViPham,
                );
                return (
                  <li key={`${k.maThietBi}|${k.loaiViPham}`}>
                    <span className="type-code">{k.maThietBi}</span> ·{" "}
                    {nhanTrangThai("LOAI_VI_PHAM", k.loaiViPham)}:{" "}
                    {formatTien(cu?.soTien)} → {formatTien(k.soTien)}
                  </li>
                );
              })}
            </ul>
          ) : null
        }
        heQua="Số tiền các khoản trên được thay bằng giá trị mới; khoản khác giữ nguyên. Hệ thống tính lại tổng tiền và ghi nhật ký giá trị trước và sau."
        nhanXacNhan="Lưu điều chỉnh"
        bienThe="primary"
        dangXuLy={dieuChinh.dangGui}
        onXacNhan={() => {
          if (hop?.loai === "DIEU_CHINH")
            dieuChinh.gui({
              maBienBan: bienBan.maBienBan,
              yeuCau: { dsKhoan: hop.dsKhoan },
            });
        }}
        onDong={() => setHop(null)}
      />
    </Card>
  );
}
