// Hàm API biên bản vi phạm của quản trị viên (SCR-QT-10; FA 4.6; FC 5.4). Sở hữu: Thịnh.
// Tên hàm trùng operationId. Tổng tiền do máy chủ tính lại sau điều chỉnh (BR-62); client không tính.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type {
  BienBanViPham,
  BienBanViPhamPage,
  DieuChinhBienBanRequest,
  operations,
} from "@/shared/api/types";

type TuyChon = { signal?: AbortSignal };

export type DsBienBanQuanTriParams = NonNullable<
  operations["qtDsBienBanViPham"]["parameters"]["query"]
>;

export const khoaBienBanQuanTri = {
  ds: (tham: DsBienBanQuanTriParams) =>
    [...TIEN_TO_KHOA.quanTriBienBan, "ds", tham] as const,
};

const duongDan = (maBienBan: string) =>
  `/quan-tri/bien-ban-vi-pham/${encodeURIComponent(maBienBan)}`;

/** Mọi biên bản, không giới hạn phòng; lọc maSV, trangThai (một giá trị). */
export async function qtDsBienBanViPham(
  tham: DsBienBanQuanTriParams,
  tuyChon?: TuyChon,
): Promise<BienBanViPhamPage> {
  const res = await apiClient.get<BienBanViPhamPage>(
    "/quan-tri/bien-ban-vi-pham",
    { params: tham, signal: tuyChon?.signal },
  );
  return res.data;
}

/** Chưa nộp hoặc Đã nộp → Đã hủy; không có body. */
export async function qtHuyBienBanViPham(
  maBienBan: string,
): Promise<BienBanViPham> {
  const res = await apiClient.post<BienBanViPham>(`${duongDan(maBienBan)}/huy`);
  return res.data;
}

/** Chỉ biên bản Chưa nộp; khoản không nêu giữ nguyên. */
export async function qtDieuChinhBienBanViPham({
  maBienBan,
  yeuCau,
}: {
  maBienBan: string;
  yeuCau: DieuChinhBienBanRequest;
}): Promise<BienBanViPham> {
  const res = await apiClient.put<BienBanViPham>(
    `${duongDan(maBienBan)}/dieu-chinh`,
    yeuCau,
  );
  return res.data;
}
