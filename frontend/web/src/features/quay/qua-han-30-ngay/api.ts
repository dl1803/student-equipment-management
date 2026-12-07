// Hàm API của SCR-NV-12 Phiếu chưa trả quá 30 ngày (FA 4.6; FC 5.4). Sở hữu: Thịnh.
// Tên hàm trùng operationId. Điều kiện quá 30 ngày, số ngày trễ và số tiền khoản Mất do máy chủ tính
// (BR-61, BR-62); client không tính.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  BienBanViPham,
  LapBienBanRequest,
  operations,
  PhieuQuaHan30NgayPage,
} from "@/shared/api/types";

type TuyChon = { signal?: AbortSignal };

export type DsQuaHan30NgayParams = NonNullable<
  operations["quayDsPhieuQuaHan30Ngay"]["parameters"]["query"]
>;

export const khoaQuaHan30Ngay = {
  ds: (tham: DsQuaHan30NgayParams) =>
    [...TIEN_TO_KHOA.quayPhieuMuon, "qua-han-30-ngay", tham] as const,
};

export async function quayDsPhieuQuaHan30Ngay(
  tham: DsQuaHan30NgayParams,
  tuyChon?: TuyChon,
): Promise<PhieuQuaHan30NgayPage> {
  const res = await apiClient.get<PhieuQuaHan30NgayPage>(
    "/quay/phieu-muon/qua-han-30-ngay",
    { params: tham, signal: tuyChon?.signal },
  );
  return res.data;
}

/** Lập biên bản với các khoản MAT; số tiền 100% giá trị hiện hành do máy chủ tính. */
export async function quayLapBienBanViPham(
  yeuCau: LapBienBanRequest,
): Promise<BienBanViPham> {
  const res = await apiClient.post<BienBanViPham>(
    "/quay/bien-ban-vi-pham",
    yeuCau,
  );
  return res.data;
}
