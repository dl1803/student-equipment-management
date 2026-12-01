// Hàm API của luồng Nhận trả (SCR-NV-08, SCR-NV-09; FA 4.6; FC 5.4). Sở hữu: Thịnh.
// Tên hàm trùng operationId; đường dẫn tương đối, không lặp /api/v1.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  BanGiaoThietBi,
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
