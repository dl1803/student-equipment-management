// Hàm API lập biên bản vi phạm (SCR-NV-10; FA 4.6; FC 5.4). Sở hữu: Thịnh.
// Tên hàm trùng operationId; số tiền, số ngày trễ do máy chủ tính (BR-62), client không tính.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  BienBanViPham,
  DeXuatBienBan,
  KhungPhatPage,
  LapBienBanRequest,
} from "@/shared/api/types";

type TuChon = { signal?: AbortSignal };

export const khoaBienBan = {
  deXuat: (maPhieu: string) =>
    [...TIEN_TO_KHOA.quayBienBan, "de-xuat", maPhieu] as const,
  khungPhat: () => [...TIEN_TO_KHOA.quayBienBan, "khung-phat"] as const,
};

export async function quayDeXuatBienBan(
  maPhieu: string,
  tuyChon?: TuChon,
): Promise<DeXuatBienBan> {
  const res = await apiClient.get<DeXuatBienBan>(
    `/quay/phieu-muon/${encodeURIComponent(maPhieu)}/de-xuat-bien-ban`,
    { signal: tuyChon?.signal },
  );
  return res.data;
}

/** Khung phạt hư hỏng; màn hình chỉ cho chọn khung `dangSuDung`. */
export async function quayDsKhungPhat(
  tuyChon?: TuChon,
): Promise<KhungPhatPage> {
  const res = await apiClient.get<KhungPhatPage>("/quay/khung-phat", {
    params: { trang: 1, kichThuoc: 100 },
    signal: tuyChon?.signal,
  });
  return res.data;
}

/** Lập biên bản; số tiền chính thức do máy chủ tính lại theo khung được gửi. */
export async function quayLapBienBanViPham(
  yeuCau: LapBienBanRequest,
): Promise<BienBanViPham> {
  const res = await apiClient.post<BienBanViPham>(
    "/quay/bien-ban-vi-pham",
    yeuCau,
  );
  return res.data;
}
