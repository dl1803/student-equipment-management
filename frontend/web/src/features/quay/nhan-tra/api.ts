// Hàm API của luồng Nhận trả (SCR-NV-08, SCR-NV-09; FA 4.6; FC 5.4). Sở hữu: Thịnh.
// Tên hàm trùng operationId; đường dẫn tương đối, không lặp /api/v1.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  BanGiaoThietBi,
  GhiKetQuaKiemTraRequest,
  KhungPhatPage,
  operations,
  PhieuMuon,
  PhieuMuonQuayTomTatPage,
} from "@/shared/api/types";

type TuChon = { signal?: AbortSignal };

export type DsPhieuMuonParams = NonNullable<
  operations["quayDsPhieuMuon"]["parameters"]["query"]
>;

export const khoaNhanTra = {
  /** lan: mỗi lần NV nhấn Enter là một lần tra cứu mới. */
  banGiao: (maThietBi: string, lan: number) =>
    [...TIEN_TO_KHOA.quayPhieuMuon, "ban-giao", maThietBi, lan] as const,
  dsPhieu: (tham: DsPhieuMuonParams) =>
    [...TIEN_TO_KHOA.quayPhieuMuon, "ds", tham] as const,
  chiTiet: (maPhieu: string) =>
    [...TIEN_TO_KHOA.quayPhieuMuon, "chi-tiet", maPhieu] as const,
  khungPhat: () => [...TIEN_TO_KHOA.quayPhieuMuon, "khung-phat"] as const,
};

/** Phiếu mượn đang hiệu lực của thiết bị SV mang trả. */
export async function quayBanGiaoThietBi(
  maThietBi: string,
  tuyChon?: TuChon,
): Promise<BanGiaoThietBi> {
  const res = await apiClient.get<BanGiaoThietBi>(
    `/quay/thiet-bi/${encodeURIComponent(maThietBi)}/ban-giao`,
    { signal: tuyChon?.signal },
  );
  return res.data;
}

/** Phiếu mượn của quầy; `trangThai` chỉ nhận một giá trị mỗi lần (một tab). */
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

/** Khung phạt hư hỏng; màn hình chỉ cho chọn khung `dangSuDung` (UI-Screens 6.9). */
export async function quayDsKhungPhat(
  tuyChon?: TuChon,
): Promise<KhungPhatPage> {
  const res = await apiClient.get<KhungPhatPage>("/quay/khung-phat", {
    params: { trang: 1, kichThuoc: 100 },
    signal: tuyChon?.signal,
  });
  return res.data;
}

/** Ghi kết quả kiểm tra một hoặc nhiều thiết bị cùng phiếu trong một giao dịch. */
export async function quayGhiKetQuaKiemTra(bien: {
  maPhieu: string;
  yeuCau: GhiKetQuaKiemTraRequest;
}): Promise<PhieuMuon> {
  const res = await apiClient.post<PhieuMuon>(
    `/quay/phieu-muon/${encodeURIComponent(bien.maPhieu)}/ket-qua-kiem-tra`,
    bien.yeuCau,
  );
  return res.data;
}
