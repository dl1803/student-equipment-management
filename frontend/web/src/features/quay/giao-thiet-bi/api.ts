// Hàm API của luồng Giao thiết bị (SCR-NV-04..07; FA 4.6; FC 5.4). Sở hữu: Thịnh.
// Tên hàm trùng operationId; đường dẫn tương đối, không lặp /api/v1.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  DangKyChoQuayPage,
  KetQuaKiemTraNguon,
  KiemTraNguonRequest,
  KiemTraThietBiRequest,
  LapPhieuMuonRequest,
  operations,
  PhieuMuon,
  PhieuMuonQuayTomTatPage,
  PhieuYeuCauMuonQuayPage,
  SinhVienTheInfo,
  ThietBiKiemTra,
  TraCuuThietBiItemPage,
} from "@/shared/api/types";

type TuChon = { signal?: AbortSignal };

type ThamSo<T extends keyof operations> = NonNullable<
  operations[T]["parameters"]["query"]
>;
export type DsPhieuDaDuyetParams = ThamSo<"quayDsPhieuYeuCauMuon">;
export type DsDangKyChoParams = ThamSo<"quayDsDanhSachCho">;
export type DsLoaiThietBiParams = ThamSo<"quayDsLoaiThietBi">;
export type DsPhieuMuonParams = ThamSo<"quayDsPhieuMuon">;

export const khoaGiaoThietBi = {
  /** lan: số lần quét, để mỗi lần nhấn Enter là một lần tra cứu mới (kể cả quét lại cùng mã). */
  sinhVienTheoThe: (maThe: string, lan: number) =>
    [...TIEN_TO_KHOA.quaySinhVien, "the", maThe, lan] as const,
  phieuDaDuyet: (tham: DsPhieuDaDuyetParams) =>
    [...TIEN_TO_KHOA.quayPhieuYeuCau, "ds", tham] as const,
  dangKyCho: (tham: DsDangKyChoParams) =>
    [...TIEN_TO_KHOA.quayDanhSachCho, "ds", tham] as const,
  loaiThietBi: (tham: DsLoaiThietBiParams) =>
    [...TIEN_TO_KHOA.quayLoaiThietBi, "ds", tham] as const,
  phieuMuon: (tham: DsPhieuMuonParams) =>
    [...TIEN_TO_KHOA.quayPhieuMuon, "ds", tham] as const,
  chiTietPhieuMuon: (maPhieu: string) =>
    [...TIEN_TO_KHOA.quayPhieuMuon, "chi-tiet", maPhieu] as const,
};

/** Quét thẻ: maThe là MSSV (ĐX-KT-05). SV không hợp lệ vẫn trả 200 kèm hopLe = false và lý do. */
export async function quayLayThongTinSinhVien(
  maThe: string,
  tuyChon?: TuChon,
): Promise<SinhVienTheInfo> {
  const res = await apiClient.get<SinhVienTheInfo>(
    `/quay/sinh-vien/the/${encodeURIComponent(maThe)}`,
    { signal: tuyChon?.signal },
  );
  return res.data;
}

/** Phiếu yêu cầu của phòng (nguồn Phiếu yêu cầu dùng trangThai = DA_DUYET); không lọc theo SV. */
export async function quayDsPhieuYeuCauMuon(
  tham: DsPhieuDaDuyetParams,
  tuyChon?: TuChon,
): Promise<PhieuYeuCauMuonQuayPage> {
  const res = await apiClient.get<PhieuYeuCauMuonQuayPage>(
    "/quay/phieu-yeu-cau-muon",
    { params: tham, signal: tuyChon?.signal },
  );
  return res.data;
}

/** Danh sách chờ của phòng, thứ tự do máy chủ (đăng ký trước, phục vụ trước). */
export async function quayDsDanhSachCho(
  tham: DsDangKyChoParams,
  tuyChon?: TuChon,
): Promise<DangKyChoQuayPage> {
  const res = await apiClient.get<DangKyChoQuayPage>("/quay/danh-sach-cho", {
    params: tham,
    signal: tuyChon?.signal,
  });
  return res.data;
}

/** Loại thiết bị của phòng kèm số lượng khả dụng do máy chủ tính (gồm cả loại hết hàng). */
export async function quayDsLoaiThietBi(
  tham: DsLoaiThietBiParams,
  tuyChon?: TuChon,
): Promise<TraCuuThietBiItemPage> {
  const res = await apiClient.get<TraCuuThietBiItemPage>(
    "/quay/loai-thiet-bi",
    { params: tham, signal: tuyChon?.signal },
  );
  return res.data;
}

/** Kiểm tra nguồn giao; không tác dụng phụ. Thân là một trong ba biến thể theo `nguon`. */
export async function quayKiemTraNguonGiao(
  yeuCau: KiemTraNguonRequest,
): Promise<KetQuaKiemTraNguon> {
  const res = await apiClient.post<KetQuaKiemTraNguon>(
    "/quay/phieu-muon/kiem-tra-nguon",
    yeuCau,
  );
  return res.data;
}

/** Kiểm tra một thiết bị trước khi đưa vào bản nháp; không tác dụng phụ (SSD themThietBi). */
export async function quayKiemTraThietBiGiao(
  yeuCau: KiemTraThietBiRequest,
): Promise<ThietBiKiemTra> {
  const res = await apiClient.post<ThietBiKiemTra>(
    "/quay/phieu-muon/kiem-tra-thiet-bi",
    yeuCau,
  );
  return res.data;
}

/** Lập phiếu mượn nguyên tử (một giao dịch); thân = nguồn đã kiểm tra + dsThietBi. */
export async function quayLapPhieuMuon(
  yeuCau: LapPhieuMuonRequest,
): Promise<PhieuMuon> {
  const res = await apiClient.post<PhieuMuon>("/quay/phieu-muon", yeuCau);
  return res.data;
}

/** Phiếu mượn của quầy; dùng kiểm tra phiếu của SV sau khi mất phản hồi lập phiếu (ĐX-UF-06). */
export async function quayDsPhieuMuon(
  tham: DsPhieuMuonParams,
  tuyChon?: TuChon,
): Promise<PhieuMuonQuayTomTatPage> {
  const res = await apiClient.get<PhieuMuonQuayTomTatPage>("/quay/phieu-muon", {
    params: tham,
    signal: tuyChon?.signal,
  });
  return res.data;
}

/** Chi tiết một phiếu mượn (mở phiếu đã được lập sau khi mất phản hồi, ĐX-UF-06). */
export async function quayChiTietPhieuMuon(
  maPhieu: string,
  tuyChon?: TuChon,
): Promise<PhieuMuon> {
  const res = await apiClient.get<PhieuMuon>(
    `/quay/phieu-muon/${encodeURIComponent(maPhieu)}`,
    { signal: tuyChon?.signal },
  );
  return res.data;
}
