// Hàm API tài khoản nhân viên (SCR-QT-09; FA 4.6; FC 5.4).
// Sở hữu: Long.
// Tên hàm trùng operationId; đường dẫn tương đối, không lặp /api/v1.
import { apiClient } from "@/shared/api/client";
import { TIEN_TO_KHOA } from "@/shared/api/tienToKhoa";
import type { components, operations } from "@/shared/api/types";

type Schemas = components["schemas"];

export type NhanVien = Schemas["NhanVien"];
export type NhanVienPage = Schemas["NhanVienPage"];
export type NhanVienTaoMoiRequest = Schemas["NhanVienTaoMoiRequest"];
export type NhanVienCapNhatRequest = Schemas["NhanVienCapNhatRequest"];

type TuyChon = { signal?: AbortSignal };

export type DsNhanVienParams = NonNullable<
  operations["qtDsNhanVien"]["parameters"]["query"]
>;

export const khoaNhanVien = {
  ds: (tham: DsNhanVienParams) =>
    [...TIEN_TO_KHOA.quanTriNhanVien, tham] as const,
};

function maHoa(ma: string): string {
  return encodeURIComponent(ma);
}

export async function qtDsNhanVien(
  tham: DsNhanVienParams,
  tuyChon?: TuyChon,
): Promise<NhanVienPage> {
  const res = await apiClient.get<NhanVienPage>("/quan-tri/nhan-vien", {
    params: tham,
    signal: tuyChon?.signal,
  });
  return res.data;
}

export async function qtTaoNhanVien(
  yeuCau: NhanVienTaoMoiRequest,
): Promise<NhanVien> {
  const res = await apiClient.post<NhanVien>("/quan-tri/nhan-vien", yeuCau);
  return res.data;
}

export async function qtSuaNhanVien(
  maNguoiDung: string,
  yeuCau: NhanVienCapNhatRequest,
): Promise<NhanVien> {
  const res = await apiClient.put<NhanVien>(
    `/quan-tri/nhan-vien/${maHoa(maNguoiDung)}`,
    yeuCau,
  );
  return res.data;
}
