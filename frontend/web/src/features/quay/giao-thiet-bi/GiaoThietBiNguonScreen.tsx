"use client";

// SCR-NV-05 Giao thiết bị, bước 2: Chọn nguồn giao và kiểm tra nguồn (UI-Screens 6.5; UF-NV-02 bước 3,
// 4; A1, A2, E2; UF-NV-06). Sở hữu: Thịnh. D13-T: khung và điều kiện vào; D14-T: nội dung.
// - Đầu màn hình nhắc lại SV đã quét; bộ lọc Phòng (các phòng được cấp quyền) áp dụng cho cả ba nguồn.
// - Ba thẻ nguồn (CMP-15 Chọn được): Phiếu yêu cầu, Danh sách chờ, Mượn trực tiếp. Bảng nguồn ở
//   components/BangNguon.tsx.
// - Kiểm tra nguồn: POST /quay/phieu-muon/kiem-tra-nguon với đúng một biến thể theo `nguon`. Hiển thị
//   nguyên kết quả máy chủ; client không tự suy điều kiện.
// - Tiếp tục cần hopLe = true VÀ SV của nguồn trùng thẻ đã quét: trường hợp khác SV (G1) chưa có quyết
//   định nên nút Tiếp tục vô hiệu, kèm cảnh báo (ĐX-UI-14, UI-Screens 6.5).
// - E2: hopLe = false có GIU_CHO_HET_HAN → dừng, tải lại danh sách nguồn. SO_LUONG_KHA_DUNG_THAY_DOI →
//   tải lại danh sách loại. 404 → nguồn không còn, tải lại. 403 PHONG_CHUA_CAP_QUYEN → báo phòng.
// - Đổi phòng, đổi nguồn hay đổi dòng chọn thì bỏ kết quả kiểm tra cũ.
import { useQueryClient } from "@tanstack/react-query";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  KetQuaKiemTraNguon,
  KiemTraNguonRequest,
  NguonGiao,
  TraCuuThietBiItem,
} from "@/shared/api/types";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { Card } from "@/shared/components/Card";
import { FormField } from "@/shared/components/FormField";
import { Select } from "@/shared/components/Select";
import { QuantityStepper } from "@/shared/components/QuantityStepper";
import { docSoNguyen } from "@/shared/format/docSo";
import { useAuth } from "@/shared/hooks/useAuth";
import {
  THONG_DIEP_LOI_CHUNG,
  thongBaoTheoLoi,
  type ThongBao,
} from "@/shared/labels/thongDiepLoi";
import { nhanTrangThai } from "@/shared/labels/trangThai";
import { useBaoVeBuoc } from "./baoVeBuoc";
import {
  BangDangKyCho,
  BangLoaiTrucTiep,
  BangPhieuDaDuyet,
} from "./components/BangNguon";
import { KetQuaKiemTraNguonView } from "./components/KetQuaKiemTraNguonView";
import { KhungBuocGiao } from "./components/KhungBuocGiao";
import { useKiemTraNguonMutation } from "./hooks";
import { useLuongGiaoThietBi } from "./LuongGiaoThietBi";
import { THONG_DIEP_GIAO_THIET_BI } from "./thongDiep";
import { TUYEN_BUOC } from "./tuyenBuoc";

const DS_NGUON: ReadonlyArray<NguonGiao> = [
  "PHIEU_YEU_CAU",
  "DANG_KY_CHO",
  "TRUC_TIEP",
];

type KetQuaHienThi = {
  yeuCau: KiemTraNguonRequest;
  ketQua: KetQuaKiemTraNguon;
};

export function GiaoThietBiNguonScreen() {
  const duocHienThi = useBaoVeBuoc(2);
  if (!duocHienThi) return null;
  return (
    <KhungBuocGiao buoc={2}>
      <ManHinhNguon />
    </KhungBuocGiao>
  );
}

function ManHinhNguon() {
  const router = useRouter();
  const queryClient = useQueryClient();
  const { trangThai } = useAuth();
  const dsPhong =
    trangThai.loai === "DA_DANG_NHAP" ? trangThai.nguoiDung.dsPhong : [];
  const { sinhVien, ghiNhanNguon } = useLuongGiaoThietBi();
  const kiemTra = useKiemTraNguonMutation();

  const [maPhong, setMaPhong] = useState<string | null>(
    dsPhong[0]?.maPhong ?? null,
  );
  const [nguon, setNguon] = useState<NguonGiao>("PHIEU_YEU_CAU");
  const [khoaDaChon, setKhoaDaChon] = useState<string | null>(null);
  const [loaiDaChon, setLoaiDaChon] = useState<TraCuuThietBiItem | null>(null);
  const [soLuong, setSoLuong] = useState("1");
  const [ketQua, setKetQua] = useState<KetQuaHienThi | null>(null);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);

  // useBaoVeBuoc đã bảo đảm có SV hợp lệ trước khi vẽ phần này.
  if (sinhVien === null) return null;

  const boKetQua = () => {
    setKetQua(null);
    setThongBao(null);
    kiemTra.reset();
  };
  const doiPhong = (moi: string | null) => {
    setMaPhong(moi);
    setKhoaDaChon(null);
    setLoaiDaChon(null);
    boKetQua();
  };
  const doiNguon = (moi: NguonGiao) => {
    setNguon(moi);
    setKhoaDaChon(null);
    setLoaiDaChon(null);
    boKetQua();
  };
  const boChon = () => {
    setKhoaDaChon(null);
    setLoaiDaChon(null);
    boKetQua();
  };
  const chon = (khoa: string) => {
    setKhoaDaChon(khoa);
    boKetQua();
  };

  // Số lượng của Mượn trực tiếp: số nguyên từ 1 tới số khả dụng máy chủ trả (UI-Screens 6.5).
  const soLuongSo = docSoNguyen(soLuong);
  const loiSoLuong =
    nguon === "TRUC_TIEP" && loaiDaChon !== null
      ? soLuongSo === null || soLuongSo < 1
        ? "Nhập số nguyên từ 1"
        : soLuongSo > loaiDaChon.soLuongKhaDung
          ? `Tối đa ${loaiDaChon.soLuongKhaDung}`
          : undefined
      : undefined;

  const yeuCau: KiemTraNguonRequest | null =
    khoaDaChon === null || maPhong === null
      ? null
      : nguon === "PHIEU_YEU_CAU"
        ? { nguon, maYeuCau: khoaDaChon }
        : nguon === "DANG_KY_CHO"
          ? { nguon, maDangKy: khoaDaChon }
          : loaiDaChon !== null &&
              soLuongSo !== null &&
              loiSoLuong === undefined
            ? {
                nguon,
                maSV: sinhVien.maSV,
                maPhong,
                dsLoaiVaSoLuong: [
                  { maLoai: loaiDaChon.maLoai, soLuong: soLuongSo },
                ],
              }
            : null;

  const taiLaiNguon = () => {
    void queryClient.invalidateQueries({
      queryKey: TIEN_TO_KHOA.quayPhieuYeuCau,
    });
    void queryClient.invalidateQueries({
      queryKey: TIEN_TO_KHOA.quayDanhSachCho,
    });
    void queryClient.invalidateQueries({
      queryKey: TIEN_TO_KHOA.quayLoaiThietBi,
    });
  };

  const guiKiemTra = () => {
    if (yeuCau === null) return;
    setKetQua(null);
    setThongBao(null);
    kiemTra.mutate(yeuCau, {
      onSuccess: (kq) => {
        setKetQua({ yeuCau, ketQua: kq });
        const dsMa = kq.dsLyDo.map((lyDo) => lyDo.maLoi);
        if (dsMa.includes("GIU_CHO_HET_HAN")) {
          setThongBao({
            tong: "warning",
            noiDung: THONG_DIEP_GIAO_THIET_BI.GIU_CHO_HET_HAN,
          });
          setKhoaDaChon(null);
          setLoaiDaChon(null);
          taiLaiNguon();
        } else if (dsMa.includes("SO_LUONG_KHA_DUNG_THAY_DOI")) {
          // Số khả dụng đã đổi: bỏ dòng đã chọn để NV chọn lại theo số mới, không giữ bản cũ.
          setKhoaDaChon(null);
          setLoaiDaChon(null);
          taiLaiNguon();
        }
      },
      onError: (loi) => {
        if (loi.maLoi === "PHONG_CHUA_CAP_QUYEN") {
          setThongBao({
            tong: "danger",
            noiDung: THONG_DIEP_LOI_CHUNG.PHONG_CHUA_CAP_QUYEN,
          });
        } else if (loi.maLoi === "KHONG_TIM_THAY") {
          setKhoaDaChon(null);
          setLoaiDaChon(null);
          setThongBao({
            tong: "warning",
            noiDung: THONG_DIEP_GIAO_THIET_BI.NGUON_KHONG_CON,
          });
          taiLaiNguon();
        } else {
          setThongBao(thongBaoTheoLoi(loi));
        }
      },
    });
  };

  const svKhacThe =
    ketQua !== null && ketQua.ketQua.sinhVien.maSV !== sinhVien.maSV;
  const choTiepTuc =
    ketQua !== null && ketQua.ketQua.hopLe === true && !svKhacThe;

  const tiepTuc = () => {
    if (ketQua === null || !choTiepTuc) return;
    ghiNhanNguon(ketQua);
    router.push(TUYEN_BUOC[2]);
  };

  if (dsPhong.length === 0 || maPhong === null) {
    return (
      <Banner tong="warning">{THONG_DIEP_GIAO_THIET_BI.CHUA_CAP_PHONG}</Banner>
    );
  }

  return (
    <>
      <div className="flex flex-wrap items-end justify-between gap-4">
        <p className="type-body text-text-primary">
          <span className="text-text-secondary">Sinh viên: </span>
          <span className="type-code">{sinhVien.maSV}</span> · {sinhVien.hoTen}
        </p>
        <div className="w-dialog-sm">
          <FormField id="locPhongNguon" nhan="Phòng">
            {(tt) => (
              <Select
                {...tt}
                dsLuaChon={dsPhong.map((p) => ({
                  giaTri: p.maPhong,
                  nhan: p.coSo ? `${p.tenPhong} · ${p.coSo}` : p.tenPhong,
                }))}
                giaTri={maPhong}
                onChange={doiPhong}
              />
            )}
          </FormField>
        </div>
      </div>

      <div
        role="radiogroup"
        aria-label="Nguồn giao"
        className="grid grid-cols-3 gap-4"
      >
        {DS_NGUON.map((n) => (
          <Card
            key={n}
            bienThe="CHON_DUOC"
            tieuDe={nhanTrangThai("NGUON_GIAO", n)}
            duocChon={nguon === n}
            onChon={() => doiNguon(n)}
          />
        ))}
      </div>

      {/* key theo phòng: đổi phòng thì bảng về trang 1, bộ lọc loại về Tất cả. */}
      {nguon === "PHIEU_YEU_CAU" ? (
        <BangPhieuDaDuyet
          key={maPhong}
          onBoChon={boChon}
          maPhong={maPhong}
          khoaDaChon={khoaDaChon}
          onChon={(d) => chon(d.maYeuCau)}
          maSVDangGiao={sinhVien.maSV}
        />
      ) : nguon === "DANG_KY_CHO" ? (
        <BangDangKyCho
          key={maPhong}
          onBoChon={boChon}
          maPhong={maPhong}
          khoaDaChon={khoaDaChon}
          onChon={(d) => chon(d.maDangKy)}
          maSVDangGiao={sinhVien.maSV}
        />
      ) : (
        <>
          <BangLoaiTrucTiep
            key={maPhong}
            onBoChon={boChon}
            maPhong={maPhong}
            khoaDaChon={khoaDaChon}
            onChon={(d) => {
              chon(d.maLoai);
              setLoaiDaChon(d);
              setSoLuong("1");
            }}
          />
          {loaiDaChon !== null ? (
            <div className="w-dialog-sm">
              <FormField
                id="soLuongTrucTiep"
                nhan={`Số lượng ${loaiDaChon.tenLoai}`}
                batBuoc
                moTa={`Từ 1 đến ${loaiDaChon.soLuongKhaDung}`}
                {...(loiSoLuong !== undefined ? { loi: loiSoLuong } : {})}
              >
                {(tt) => (
                  <QuantityStepper
                    {...tt}
                    giaTri={soLuong}
                    toiThieu={1}
                    toiDa={loaiDaChon.soLuongKhaDung}
                    nhanTruyCap={`số lượng ${loaiDaChon.tenLoai}`}
                    onChange={(v) => {
                      setSoLuong(v);
                      boKetQua();
                    }}
                  />
                )}
              </FormField>
            </div>
          ) : null}
        </>
      )}

      <div>
        <Button
          onClick={guiKiemTra}
          disabled={yeuCau === null}
          dangXuLy={kiemTra.isPending}
        >
          Kiểm tra nguồn
        </Button>
      </div>

      <div aria-live="polite" className="flex flex-col gap-section">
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
        {ketQua !== null ? (
          <KetQuaKiemTraNguonView
            ketQua={ketQua.ketQua}
            svKhacThe={svKhacThe}
          />
        ) : null}
      </div>

      <div className="flex justify-end gap-actions">
        <Button bienThe="primary" disabled={!choTiepTuc} onClick={tiepTuc}>
          Tiếp tục
        </Button>
      </div>
    </>
  );
}
