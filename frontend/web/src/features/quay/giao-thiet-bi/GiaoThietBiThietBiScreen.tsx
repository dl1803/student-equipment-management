"use client";

// SCR-NV-06 Giao thiết bị, bước 3: Thêm thiết bị và ghi tình trạng ban đầu (UI-Screens 6.6; UF-NV-02
// bước 5–9; A3, E3–E7). Sở hữu: Thịnh. D13-T: khung, điều kiện vào; D15-T: thêm thiết bị, mô tả, ảnh;
// D16-T: lập phiếu (components/LapPhieuMuon.tsx).
// - Cột trái: danh sách cần giao từ kết quả kiểm tra nguồn (loại, số cần giao, số đã thêm, vị trí lấy
//   hàng); dòng chọn được là loại đích nhận thiết bị tiếp theo.
// - Cột phải: ô nhập mã thiết bị (CMP-11). Mỗi mã qua POST /quay/phieu-muon/kiem-tra-thiet-bi
//   (maPhong của nguồn, maLoai đang chọn); đạt thì thêm thẻ, bị từ chối (A3) thì nêu lý do dưới ô và
//   KHÔNG thêm. Mã đã có trong bản nháp thì báo ngay, không gọi API.
// - Thẻ thiết bị: thông tin máy chủ trả, mô tả tình trạng ban đầu (bắt buộc), ảnh BAN_DAU (AnhUploader),
//   nút Xóa. Bản nháp nằm trong ngữ cảnh LuongGiaoThietBi (FA 4.7).
// - Số lượng: chỉ hiển thị để đối chiếu; không chặn thiếu/thừa, không tự bắt khớp (G2 chưa chốt).
import { useState } from "react";
import type { ThietBiKiemTra, ViTriLayHang } from "@/shared/api/types";
import { AnhUploader } from "@/shared/components/AnhUploader";
import { Banner } from "@/shared/components/Banner";
import { Button } from "@/shared/components/Button";
import { Card } from "@/shared/components/Card";
import { DataTable } from "@/shared/components/DataTable";
import { FormField } from "@/shared/components/FormField";
import { KeyValueList } from "@/shared/components/KeyValueList";
import {
  ScanInput,
  type TrangThaiScanInput,
} from "@/shared/components/ScanInput";
import { TextArea } from "@/shared/components/TextArea";
import { GIA_TRI_THIEU } from "@/shared/format/formatThoiGian";
import {
  THONG_DIEP_LOI_CHUNG,
  thongBaoTheoLoi,
  type ThongBao,
} from "@/shared/labels/thongDiepLoi";
import { daCoTrongBanNhap, soDaThemTheoLoai } from "./banNhapThietBi";
import { useBaoVeBuoc } from "./baoVeBuoc";
import { KhungBuocGiao } from "./components/KhungBuocGiao";
import { LapPhieuMuon } from "./components/LapPhieuMuon";
import { useKiemTraThietBiMutation } from "./hooks";
import { useLuongGiaoThietBi } from "./LuongGiaoThietBi";
import { THONG_DIEP_GIAO_THIET_BI } from "./thongDiep";

const LOI_THIET_BI: Record<string, string> = {
  THIET_BI_KHONG_SAN_SANG: THONG_DIEP_GIAO_THIET_BI.THIET_BI_KHONG_SAN_SANG,
  THIET_BI_SAI_PHONG: THONG_DIEP_GIAO_THIET_BI.THIET_BI_SAI_PHONG,
  THIET_BI_SAI_LOAI: THONG_DIEP_GIAO_THIET_BI.THIET_BI_SAI_LOAI,
  KHONG_TIM_THAY: THONG_DIEP_GIAO_THIET_BI.THIET_BI_KHONG_TIM_THAY,
  PHONG_CHUA_CAP_QUYEN: THONG_DIEP_LOI_CHUNG.PHONG_CHUA_CAP_QUYEN,
};

type DongCanGiao = {
  maLoai: string;
  tenLoai: string;
  soLuong: number;
  daThem: number;
  dsViTri: ViTriLayHang[];
};

function viTri(dsViTri: ReadonlyArray<ViTriLayHang>): string {
  if (dsViTri.length === 0) return GIA_TRI_THIEU;
  return dsViTri
    .map((v) =>
      v.viTriKe == null && v.viTriTu == null
        ? `${v.tenPhong} · ${THONG_DIEP_GIAO_THIET_BI.CHUA_GHI_VI_TRI}`
        : [
            v.tenPhong,
            v.viTriKe != null ? `Kệ ${v.viTriKe}` : null,
            v.viTriTu != null ? `Tủ ${v.viTriTu}` : null,
          ]
            .filter((x) => x !== null)
            .join(" · "),
    )
    .join("; ");
}

export function GiaoThietBiThietBiScreen() {
  const duocHienThi = useBaoVeBuoc(3);
  if (!duocHienThi) return null;
  return (
    <KhungBuocGiao buoc={3}>
      <ManHinhThietBi />
    </KhungBuocGiao>
  );
}

function ManHinhThietBi() {
  const { nguon, dsThietBi, themThietBi, capNhatThietBi, xoaThietBi } =
    useLuongGiaoThietBi();
  const kiemTra = useKiemTraThietBiMutation();
  const dsLoai = nguon?.ketQua.dsLoaiVaSoLuong ?? [];
  const [maLoaiDich, setMaLoaiDich] = useState<string | null>(
    dsLoai[0]?.maLoai ?? null,
  );
  const [trangThaiO, setTrangThaiO] = useState<TrangThaiScanInput>("CHO_NHAP");
  const [loiO, setLoiO] = useState<string | undefined>(undefined);
  const [thongBao, setThongBao] = useState<ThongBao | null>(null);

  // useBaoVeBuoc(3) đã bảo đảm có nguồn.
  if (nguon === null) return null;

  const dsCanGiao: DongCanGiao[] = dsLoai.map((l) => ({
    maLoai: l.maLoai,
    tenLoai: l.tenLoai,
    soLuong: l.soLuong,
    daThem: soDaThemTheoLoai(dsThietBi, l.maLoai),
    dsViTri: nguon.ketQua.dsViTriLayHang.filter((v) => v.maLoai === l.maLoai),
  }));

  const baoLoiO = (noiDung: string) => {
    setLoiO(noiDung);
    setTrangThaiO("LOI");
  };

  const them = (tb: ThietBiKiemTra) => {
    // Máy chủ có thể trả mã chuẩn hóa khác chữ NV gõ: kiểm tra trùng lần nữa theo mã trả về.
    if (daCoTrongBanNhap(dsThietBi, tb.maThietBi)) {
      baoLoiO(THONG_DIEP_GIAO_THIET_BI.THIET_BI_DA_CO);
      return;
    }
    themThietBi(tb);
    setTrangThaiO("CHO_NHAP");
  };

  const xacNhan = (maThietBi: string) => {
    setThongBao(null);
    setLoiO(undefined);
    if (daCoTrongBanNhap(dsThietBi, maThietBi)) {
      baoLoiO(THONG_DIEP_GIAO_THIET_BI.THIET_BI_DA_CO);
      return;
    }
    if (maLoaiDich === null) return;
    setTrangThaiO("DANG_TRA_CUU");
    kiemTra.mutate(
      { maThietBi, maPhong: nguon.ketQua.maPhong, maLoai: maLoaiDich },
      {
        onSuccess: them,
        onError: (loi) => {
          const rieng =
            loi.maLoi !== undefined ? LOI_THIET_BI[loi.maLoi] : undefined;
          if (rieng !== undefined) {
            baoLoiO(rieng);
            return;
          }
          setThongBao(thongBaoTheoLoi(loi));
          setTrangThaiO("LOI");
        },
      },
    );
  };

  const tenLoaiDich =
    dsCanGiao.find((d) => d.maLoai === maLoaiDich)?.tenLoai ?? "";

  return (
    <LapPhieuMuon>
      <div className="grid grid-cols-[minmax(0,2fr)_minmax(0,3fr)] items-start gap-section">
        <section
          aria-labelledby="tieu-de-can-giao"
          className="flex flex-col gap-3"
        >
          <h2
            id="tieu-de-can-giao"
            className="type-title-section text-text-primary"
          >
            Danh sách cần giao
          </h2>
          <DataTable<DongCanGiao>
            tieuDe="Loại cần giao, số đã thêm và vị trí lấy hàng"
            dsCot={[
              { khoa: "tenLoai", tieuDe: "Loại", hienThi: (d) => d.tenLoai },
              {
                khoa: "soLuong",
                tieuDe: "Cần giao",
                canLe: "right",
                hienThi: (d) => d.soLuong,
              },
              {
                khoa: "daThem",
                tieuDe: "Đã thêm",
                canLe: "right",
                hienThi: (d) => d.daThem,
              },
              {
                khoa: "viTri",
                tieuDe: "Vị trí lấy hàng",
                hienThi: (d) => viTri(d.dsViTri),
              },
            ]}
            dsDong={dsCanGiao}
            khoaDong={(d) => d.maLoai}
            chonMot={{
              ten: "loaiDich",
              tieuDeCot: "Đang nhận",
              khoaDaChon: maLoaiDich,
              onChon: (d) => setMaLoaiDich(d.maLoai),
              nhanTruyCap: (d) => `Nhận thiết bị cho loại ${d.tenLoai}`,
            }}
          />
          <p className="type-caption text-text-secondary">
            {THONG_DIEP_GIAO_THIET_BI.GHI_CHU_G2}
          </p>
        </section>

        <section
          aria-labelledby="tieu-de-thiet-bi"
          className="flex flex-col gap-4"
        >
          <h2 id="tieu-de-thiet-bi" className="sr-only">
            Thiết bị đã thêm
          </h2>
          <div className="flex flex-col gap-2">
            <ScanInput
              id="maThietBi"
              nhan="Mã thiết bị"
              trangThai={trangThaiO}
              {...(loiO !== undefined ? { loi: loiO } : {})}
              onXacNhan={xacNhan}
            />
            <p className="type-caption text-text-secondary">
              Thiết bị được gắn vào loại đang nhận:{" "}
              <span className="type-label">{tenLoaiDich}</span>
            </p>
          </div>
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

          {dsThietBi.length === 0 ? (
            <p className="type-body text-text-secondary">
              {THONG_DIEP_GIAO_THIET_BI.CHUA_CO_THIET_BI}
            </p>
          ) : (
            <ul className="flex flex-col gap-4" aria-label="Thiết bị đã thêm">
              {dsThietBi.map((tb) => {
                const t = tb.thietBi;
                const idMoTa = `moTa-${t.maThietBi}`;
                return (
                  <li key={t.maThietBi}>
                    <Card bienThe="TINH">
                      <div className="flex items-start justify-between gap-4">
                        <p className="type-title-card text-text-primary">
                          <span className="type-code">{t.maThietBi}</span> ·{" "}
                          {t.tenThietBi}
                        </p>
                        <Button
                          bienThe="tertiary"
                          kichThuoc="sm"
                          onClick={() => xoaThietBi(t.maThietBi)}
                        >
                          Xóa
                        </Button>
                      </div>
                      <KeyValueList
                        dsDong={[
                          { ten: "Loại", giaTri: t.tenLoai },
                          {
                            ten: "Vị trí",
                            giaTri: [
                              t.tenPhong,
                              t.viTriKe != null ? `Kệ ${t.viTriKe}` : null,
                              t.viTriTu != null ? `Tủ ${t.viTriTu}` : null,
                            ]
                              .filter((x) => x !== null)
                              .join(" · "),
                          },
                        ]}
                      />
                      <FormField
                        id={idMoTa}
                        nhan="Mô tả tình trạng ban đầu"
                        batBuoc
                      >
                        {(tt) => (
                          <TextArea
                            {...tt}
                            value={tb.moTa}
                            onChange={(e) =>
                              capNhatThietBi(t.maThietBi, {
                                moTa: e.target.value,
                              })
                            }
                          />
                        )}
                      </FormField>
                      <AnhUploader
                        key={t.maThietBi}
                        giaiDoan="BAN_DAU"
                        tenThietBi={`${t.maThietBi} ${t.tenThietBi}`}
                        onThayDoi={(gt) =>
                          capNhatThietBi(t.maThietBi, {
                            dsMaAnh: gt.dsMaAnh,
                            anhXong: gt.coTheGui,
                          })
                        }
                      />
                    </Card>
                  </li>
                );
              })}
            </ul>
          )}
        </section>
      </div>
    </LapPhieuMuon>
  );
}
